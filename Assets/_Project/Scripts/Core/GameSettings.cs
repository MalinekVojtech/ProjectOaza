using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ProjectOaza.Core
{
    /// <summary>Display options of this computer. Stored in PlayerPrefs, not in the save, so they belong to every game.</summary>
    public static class GameSettings
    {
        private const string ResolutionKey = "Settings.Resolution";
        private const string FullscreenKey = "Settings.Fullscreen";
        private const string QualityKey = "Settings.Quality";
        private const string RenderScaleKey = "Settings.RenderScale";
        private const string ShakeKey = "Settings.CameraShake";
        private const string DamageNumbersKey = "Settings.DamageNumbers";
        private const string ShowFpsKey = "Settings.ShowFps";
        private const string MasterVolumeKey = "Settings.MasterVolume";
        private const string MusicVolumeKey = "Settings.MusicVolume";
        private const string EffectsVolumeKey = "Settings.EffectsVolume";

        /// <summary>On Auto the game is drawn at most this many pixels tall and upscaled to the screen.</summary>
        private const float AutoRenderHeight = 1200f;
        private const float MinRenderScale = 0.5f;

        /// <summary>The render scale choices in percent. 0 = Auto.</summary>
        private static readonly int[] RenderScaleChoices = { 0, 100, 85, 75, 67, 50 };

        /// <summary>The render scale each pipeline asset had before the game changed it, to undo it in the editor.</summary>
        private static readonly Dictionary<UniversalRenderPipelineAsset, float> originalRenderScales =
            new Dictionary<UniversalRenderPipelineAsset, float>();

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

        public static int RenderScaleChoiceCount => RenderScaleChoices.Length;

        /// <summary>Which of the render scale choices is picked. 0 = Auto.</summary>
        public static int RenderScaleIndex
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(RenderScaleKey, 0), 0, RenderScaleChoices.Length - 1);
            set => PlayerPrefs.SetInt(RenderScaleKey, value);
        }

        /// <summary>The picked render scale as text, such as "Auto (75 %)" or "85 %".</summary>
        public static string RenderScaleName
        {
            get
            {
                int percent = Mathf.RoundToInt(GetRenderScale(TargetHeight) * 100f);
                return RenderScaleChoices[RenderScaleIndex] == 0 ? $"Auto ({percent} %)" : $"{percent} %";
            }
        }

        /// <summary>Height of the screen the game will show on, in pixels.</summary>
        private static int TargetHeight => Application.isEditor ? Screen.height : Resolutions[ResolutionIndex].y;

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

        /// <summary>Frames per second in the screen corner.</summary>
        public static bool ShowFps
        {
            get => PlayerPrefs.GetInt(ShowFpsKey, 0) == 1;
            set => PlayerPrefs.SetInt(ShowFpsKey, value ? 1 : 0);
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
            ApplyRenderScale();

            // The editor's game view decides its own size.
            if (!Application.isEditor)
            {
                Vector2Int size = Resolutions[ResolutionIndex];
                FullScreenMode mode = Fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
                Screen.SetResolution(size.x, size.y, mode);
            }

            PlayerPrefs.Save();
        }

        private static float GetRenderScale(int screenHeight)
        {
            int percent = RenderScaleChoices[RenderScaleIndex];
            if (percent > 0)
            {
                return percent / 100f;
            }

            return Mathf.Clamp(AutoRenderHeight / Mathf.Max(1, screenHeight), MinRenderScale, 1f);
        }

        /// <summary>
        /// Draws the game at a lower resolution and lets FSR upscale it: the biggest saving on weak graphics cards.
        /// </summary>
        private static void ApplyRenderScale()
        {
            if (!(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset pipeline))
            {
                return;
            }

            if (Application.isEditor && !originalRenderScales.ContainsKey(pipeline))
            {
                // Changes to an asset would stay in the project after play mode, so they are undone on exit.
                if (originalRenderScales.Count == 0)
                {
                    Application.quitting += RestoreRenderScales;
                }

                originalRenderScales.Add(pipeline, pipeline.renderScale);
            }

            pipeline.renderScale = GetRenderScale(TargetHeight);
        }

        private static void RestoreRenderScales()
        {
            Application.quitting -= RestoreRenderScales;
            foreach (KeyValuePair<UniversalRenderPipelineAsset, float> original in originalRenderScales)
            {
                if (original.Key != null)
                {
                    original.Key.renderScale = original.Value;
                }
            }

            originalRenderScales.Clear();
        }
    }
}
