using UnityEngine;

namespace ProjectOaza.Core
{
    /// <summary>
    /// A sound that plays on repeat from this object, such as a fire or a helicopter.
    /// Follows the effects volume from the settings.
    /// </summary>
    public sealed class LoopingSound : MonoBehaviour
    {
        [SerializeField] private SoundData sound;
        [Tooltip("Seconds to fade in when it starts.")]
        [SerializeField, Min(0f)] private float fadeIn = 0.3f;

        private AudioSource source;
        private float fade;

        /// <summary>Extra volume multiplier, for example to fade ambience between day and night.</summary>
        public float Volume { get; set; } = 1f;

        public SoundData Sound
        {
            get => sound;
            set
            {
                sound = value;
                Begin();
            }
        }

        private void OnEnable()
        {
            Begin();
        }

        private void OnDisable()
        {
            if (source != null)
            {
                source.Stop();
            }
        }

        private void Update()
        {
            if (source == null || sound == null)
            {
                return;
            }

            fade = fadeIn > 0f ? Mathf.MoveTowards(fade, 1f, Time.unscaledDeltaTime / fadeIn) : 1f;
            source.volume = sound.Volume * Volume * fade * GameSettings.EffectsVolume;
        }

        private void Begin()
        {
            if (sound == null || !sound.HasClips || !isActiveAndEnabled)
            {
                return;
            }

            if (source == null)
            {
                source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.loop = true;
                source.dopplerLevel = 0f;
                source.rolloffMode = AudioRolloffMode.Linear;
            }

            source.clip = sound.PickClip();
            source.spatialBlend = sound.Is3D ? 1f : 0f;
            source.minDistance = sound.MinDistance;
            source.maxDistance = sound.MaxDistance;
            source.pitch = sound.PickPitch();
            source.volume = 0f;
            fade = 0f;
            // A random start, so two fires next to each other do not crackle in sync.
            source.time = Random.Range(0f, source.clip.length);
            source.Play();
        }
    }
}
