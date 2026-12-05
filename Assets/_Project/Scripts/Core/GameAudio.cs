using System;
using UnityEngine;

namespace ProjectOaza.Core
{
    /// <summary>
    /// Lets the game ask for sounds and music without knowing who plays them. The audio manager listens.
    /// Calls with a missing sound are ignored, so a sound can be left empty in the Inspector.
    /// </summary>
    public static class GameAudio
    {
        /// <summary>The sound, where it plays (null for the player's ears) and a volume multiplier.</summary>
        public static event Action<SoundData, Vector3?, float> PlayRequested;

        public static event Action<MusicMood> MusicChanged;

        public static MusicMood Music { get; private set; } = MusicMood.Silence;

        /// <summary>Steps of the current ground, such as grass. Null means the player's own steps.</summary>
        public static SoundData Footsteps { get; set; }

        public static void Play(SoundData sound, Vector3 position, float volume = 1f)
        {
            if (sound != null)
            {
                PlayRequested?.Invoke(sound, position, volume);
            }
        }

        /// <summary>A sound without a place, such as a menu click.</summary>
        public static void PlayUi(SoundData sound, float volume = 1f)
        {
            if (sound != null)
            {
                PlayRequested?.Invoke(sound, null, volume);
            }
        }

        public static void SetMusic(MusicMood mood)
        {
            if (mood != Music)
            {
                Music = mood;
                MusicChanged?.Invoke(mood);
            }
        }
    }
}
