using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectOaza.Core
{
    /// <summary>
    /// Plays every sound and the music. Lives on the game manager, so it survives scene changes.
    /// The ears follow the player instead of the far-away camera, so nearby sounds are loud
    /// and left and right still match the screen.
    /// </summary>
    public sealed class AudioManager : MonoBehaviour
    {
        private const string PlayerTag = "Player";
        private const float EarHeight = 1.6f;

        [SerializeField, Min(4)] private int voices = 28;
        [SerializeField] private MusicTrack[] music;
        [Tooltip("Seconds one music track takes to fade into the next.")]
        [SerializeField, Min(0.1f)] private float musicFade = 2.5f;

        private readonly Dictionary<SoundData, float> lastPlayed = new Dictionary<SoundData, float>();
        private readonly Dictionary<AudioClip, float> musicPositions = new Dictionary<AudioClip, float>();
        private AudioSource[] pool;
        private SoundData[] poolOwners;
        private float[] poolStarted;
        private AudioSource[] musicSources;
        private float[] musicVolumes;
        private int currentMusic;
        private float musicBlend = 1f;
        private Transform ears;
        private Transform player;

        public static AudioManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null)
            {
                return;
            }

            Instance = this;
            CreateEars();
            CreateVoices();
            GameAudio.PlayRequested += Play;
            GameAudio.MusicChanged += ChangeMusic;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy()
        {
            if (Instance != this)
            {
                return;
            }

            Instance = null;
            GameAudio.PlayRequested -= Play;
            GameAudio.MusicChanged -= ChangeMusic;
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void Start()
        {
            SilenceOtherEars();
            ChangeMusic(GameAudio.Music);
        }

        private void LateUpdate()
        {
            AudioListener.volume = GameSettings.MasterVolume;
            FollowPlayer();
            UpdateMusic();
        }

        private void CreateEars()
        {
            ears = new GameObject("Ears").transform;
            ears.SetParent(transform, false);
            ears.gameObject.AddComponent<AudioListener>();
        }

        private void CreateVoices()
        {
            pool = new AudioSource[voices];
            poolOwners = new SoundData[voices];
            poolStarted = new float[voices];
            for (int i = 0; i < voices; i++)
            {
                pool[i] = CreateSource("Voice" + i);
            }

            musicSources = new[] { CreateSource("MusicA"), CreateSource("MusicB") };
            musicVolumes = new float[2];
            foreach (AudioSource source in musicSources)
            {
                source.loop = true;
                source.spatialBlend = 0f;
                source.priority = 0;
            }
        }

        private AudioSource CreateSource(string sourceName)
        {
            GameObject child = new GameObject(sourceName);
            child.transform.SetParent(transform, false);
            AudioSource source = child.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.dopplerLevel = 0f;
            return source;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            player = null;
            SilenceOtherEars();
        }

        /// <summary>Every camera brings its own listener; only one may hear.</summary>
        private void SilenceOtherEars()
        {
            AudioListener mine = ears.GetComponent<AudioListener>();
            foreach (AudioListener listener in FindObjectsByType<AudioListener>(FindObjectsSortMode.None))
            {
                listener.enabled = listener == mine;
            }
        }

        private void FollowPlayer()
        {
            if (player == null)
            {
                GameObject found = GameObject.FindGameObjectWithTag(PlayerTag);
                player = found != null ? found.transform : null;
            }

            Camera view = Camera.main;
            if (player != null)
            {
                ears.position = player.position + Vector3.up * EarHeight;
            }
            else if (view != null)
            {
                ears.position = view.transform.position;
            }

            if (view != null)
            {
                ears.rotation = view.transform.rotation;
            }
        }

        private void Play(SoundData sound, Vector3? position, float volume)
        {
            if (!sound.HasClips || !IsReady(sound))
            {
                return;
            }

            int index = PickVoice();
            AudioSource source = pool[index];
            source.Stop();
            source.clip = sound.PickClip();
            source.volume = sound.Volume * volume * GameSettings.EffectsVolume;
            source.pitch = sound.PickPitch();
            bool isPlaced = sound.Is3D && position.HasValue;
            source.spatialBlend = isPlaced ? 1f : 0f;
            source.minDistance = sound.MinDistance;
            source.maxDistance = sound.MaxDistance;
            source.transform.position = isPlaced ? position.Value : ears.position;
            source.Play();

            poolOwners[index] = sound;
            poolStarted[index] = Time.unscaledTime;
            lastPlayed[sound] = Time.unscaledTime;
        }

        private bool IsReady(SoundData sound)
        {
            if (lastPlayed.TryGetValue(sound, out float last) && Time.unscaledTime - last < sound.Cooldown)
            {
                return false;
            }

            int playing = 0;
            for (int i = 0; i < pool.Length; i++)
            {
                if (poolOwners[i] == sound && pool[i].isPlaying)
                {
                    playing++;
                }
            }

            return playing < sound.MaxInstances;
        }

        /// <summary>A silent voice, or the one that has played the longest.</summary>
        private int PickVoice()
        {
            int oldest = 0;
            for (int i = 0; i < pool.Length; i++)
            {
                if (!pool[i].isPlaying)
                {
                    return i;
                }

                if (poolStarted[i] < poolStarted[oldest])
                {
                    oldest = i;
                }
            }

            return oldest;
        }

        private void ChangeMusic(MusicMood mood)
        {
            AudioClip clip = null;
            float volume = 0f;
            foreach (MusicTrack track in music)
            {
                if (track.Mood == mood)
                {
                    clip = track.Clip;
                    volume = track.Volume;
                }
            }

            AudioSource current = musicSources[currentMusic];
            if (clip != null && current.clip == clip && current.isPlaying)
            {
                return;
            }

            if (current.clip != null)
            {
                musicPositions[current.clip] = current.time;
            }

            currentMusic = 1 - currentMusic;
            AudioSource next = musicSources[currentMusic];
            next.Stop();
            next.clip = clip;
            musicVolumes[currentMusic] = volume;
            if (clip != null)
            {
                // Coming back to a track continues where it stopped instead of starting over.
                next.time = musicPositions.TryGetValue(clip, out float time) ? time % clip.length : 0f;
                next.volume = 0f;
                next.Play();
            }

            musicBlend = 0f;
        }

        private void UpdateMusic()
        {
            musicBlend = Mathf.MoveTowards(musicBlend, 1f, Time.unscaledDeltaTime / musicFade);
            float fadeIn = musicBlend * musicBlend * (3f - 2f * musicBlend);
            AudioSource incoming = musicSources[currentMusic];
            AudioSource outgoing = musicSources[1 - currentMusic];
            incoming.volume = musicVolumes[currentMusic] * fadeIn * GameSettings.MusicVolume;
            outgoing.volume = musicVolumes[1 - currentMusic] * (1f - fadeIn) * GameSettings.MusicVolume;
            if (musicBlend >= 1f && outgoing.isPlaying)
            {
                outgoing.Stop();
            }
        }

        [System.Serializable]
        private sealed class MusicTrack
        {
            [SerializeField] private MusicMood mood;
            [SerializeField] private AudioClip clip;
            [SerializeField, Range(0f, 1f)] private float volume = 0.6f;

            public MusicMood Mood => mood;
            public AudioClip Clip => clip;
            public float Volume => volume;
        }
    }
}
