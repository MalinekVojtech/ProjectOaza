using UnityEngine;

namespace ProjectOaza.Core
{
    /// <summary>
    /// One sound effect: a few variations of the clip and how loud and how far it is heard.
    /// Played through <see cref="GameAudio"/>, so gameplay never needs to know who plays it.
    /// </summary>
    [CreateAssetMenu(fileName = "Sound", menuName = "Project Oaza/Audio/Sound")]
    public sealed class SoundData : ScriptableObject
    {
        [Tooltip("One is picked at random, never the same one twice in a row.")]
        [SerializeField] private AudioClip[] clips;
        [SerializeField, Range(0f, 1f)] private float volume = 1f;
        [Tooltip("Random pitch between these two, so repeated sounds do not sound like a machine.")]
        [SerializeField] private Vector2 pitch = new Vector2(0.95f, 1.05f);

        [Header("Space")]
        [Tooltip("Off for menus and the player's own voice: heard the same everywhere.")]
        [SerializeField] private bool is3D = true;
        [Tooltip("Full volume closer than this, in meters.")]
        [SerializeField, Min(0.1f)] private float minDistance = 4f;
        [Tooltip("Silent further than this, in meters.")]
        [SerializeField, Min(1f)] private float maxDistance = 30f;

        [Header("Limits")]
        [Tooltip("Seconds before the same sound can start again. Stops a shotgun's pellets from playing eight hits.")]
        [SerializeField, Min(0f)] private float cooldown = 0.04f;
        [Tooltip("How many copies can play at once.")]
        [SerializeField, Min(1)] private int maxInstances = 4;

        private int lastClip = -1;

        public float Volume => volume;
        public bool Is3D => is3D;
        public float MinDistance => minDistance;
        public float MaxDistance => maxDistance;
        public float Cooldown => cooldown;
        public int MaxInstances => maxInstances;
        public bool HasClips => clips != null && clips.Length > 0;

        public AudioClip PickClip()
        {
            if (!HasClips)
            {
                return null;
            }

            int index = Random.Range(0, clips.Length);
            if (clips.Length > 1 && index == lastClip)
            {
                index = (index + 1) % clips.Length;
            }

            lastClip = index;
            return clips[index];
        }

        public float PickPitch()
        {
            return Random.Range(pitch.x, pitch.y);
        }
    }
}
