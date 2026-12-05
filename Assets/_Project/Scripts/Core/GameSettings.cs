using System.Collections.Generic;
using UnityEngine;

namespace ProjectOaza.Core
{
    /// <summary>Display options of this computer. Stored in PlayerPrefs, not in the save, so they belong to every game.</summary>
    public static class GameSettings
    {
        private const string ResolutionKey = "Settings.Resolution";
        private const string FullscreenKey = "Settings.Fullscreen";
        private const string QualityKey = "Settings.Quality";
        private const string ShakeKey = "Settings.CameraShake";
        private const string DamageNumbersKey = "Settings.DamageNumbers";
        private const string MasterVolumeKey = "Settings.MasterVolume";
        private const string MusicVolumeKey = "Settings.MusicVolume";
        private const string EffectsVolumeKey = "Settings.EffectsVolume";

        /// <summary>Distinct sizes the screen supports, smallest first.</summary>
        public static IReadOnlyList<Vector2Int> Resolutions
        {
            get
            {
                List<Vector2Int> sizes = new List<Vector2Int>();
                foreach (Resolution resolution in Screen.resolutions)
                {
                    Vector2Int size = new Vector2Int(resolution.width, resolution.height);
                    if (!sizes.Contains(size))
                    {
                        sizes.Add(size);
                    }
                }

                if (sizes.Count == 0)
                {
                    sizes.Add(new Vector2Int(Screen.width, Screen.height));
                }

                return sizes;
            }
        }

        public static int ResolutionIndex
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(ResolutionKey, Resolutions.Count - 1), 0, Resolutions.Count - 1);
            set => PlayerPrefs.SetInt(ResolutionKey, value);
        }

        public static bool Fullscreen
        {
            get => PlayerPrefs.GetInt(FullscreenKey, 1) == 1;
            set => PlayerPrefs.SetInt(FullscreenKey, value ? 1 : 0);
        }

        public static int Quality
        {
            get => Mathf.Clamp(
                PlayerPrefs.GetInt(QualityKey, QualitySettings.GetQualityLevel()), 0, QualitySettings.names.Length - 1);
            set => PlayerPrefs.SetInt(QualityKey, value);
        }

        public static bool CameraShake
        {
            get => PlayerPrefs.GetInt(ShakeKey, 1) == 1;
            set => PlayerPrefs.SetInt(ShakeKey, value ? 1 : 0);
        }

        public static bool DamageNumbers
        {
            get => PlayerPrefs.GetInt(DamageNumbersKey, 1) == 1;
            set => PlayerPrefs.SetInt(DamageNumbersKey, value ? 1 : 0);
        }

        /// <summary>Loudness of everything, from 0 to 1.</summary>
        public static float MasterVolume
        {
            get => PlayerPrefs.GetFloat(MasterVolumeKey, 1f);
            set => PlayerPrefs.SetFloat(MasterVolumeKey, Mathf.Clamp01(value));
        }

        public static float MusicVolume
        {
            get => PlayerPrefs.GetFloat(MusicVolumeKey, 0.7f);
            set => PlayerPrefs.SetFloat(MusicVolumeKey, Mathf.Clamp01(value));
        }

        /// <summary>Loudness of sound effects and ambience, from 0 to 1.</summary>
        public static float EffectsVolume
        {
            get => PlayerPrefs.GetFloat(EffectsVolumeKey, 1f);
            set => PlayerPrefs.SetFloat(EffectsVolumeKey, Mathf.Clamp01(value));
        }

        public static void Apply()
        {
            QualitySettings.SetQualityLevel(Quality, true);

            // The editor's game view decides its own size.
            if (!Application.isEditor)
            {
                Vector2Int size = Resolutions[ResolutionIndex];
                FullScreenMode mode = Fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
                Screen.SetResolution(size.x, size.y, mode);
            }

            PlayerPrefs.Save();
        }
    }
}
