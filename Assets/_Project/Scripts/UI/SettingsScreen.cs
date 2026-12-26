using System;
using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.UI
{
    /// <summary>Display and gameplay options. Every change applies and saves right away.</summary>
    public sealed class SettingsScreen : MonoBehaviour
    {
        [SerializeField] private OptionRow resolutionRow;
        [SerializeField] private OptionRow fullscreenRow;
        [SerializeField] private OptionRow qualityRow;
        [SerializeField] private OptionRow renderScaleRow;
        [SerializeField] private OptionRow showFpsRow;
        [SerializeField] private OptionRow shakeRow;
        [SerializeField] private OptionRow damageNumbersRow;
        [SerializeField] private OptionRow masterVolumeRow;
        [SerializeField] private OptionRow musicVolumeRow;
        [SerializeField] private OptionRow effectsVolumeRow;
        [SerializeField] private ListButton backButton;

        public event Action Closed;

        private void Awake()
        {
            resolutionRow.Stepped += step =>
                GameSettings.ResolutionIndex = Wrap(GameSettings.ResolutionIndex + step, GameSettings.Resolutions.Count);
            fullscreenRow.Stepped += _ => GameSettings.Fullscreen = !GameSettings.Fullscreen;
            qualityRow.Stepped += step =>
                GameSettings.Quality = Wrap(GameSettings.Quality + step, QualitySettings.names.Length);
            renderScaleRow.Stepped += step => GameSettings.RenderScaleIndex =
                Wrap(GameSettings.RenderScaleIndex + step, GameSettings.RenderScaleChoiceCount);
            showFpsRow.Stepped += _ => GameSettings.ShowFps = !GameSettings.ShowFps;
            shakeRow.Stepped += _ => GameSettings.CameraShake = !GameSettings.CameraShake;
            damageNumbersRow.Stepped += _ => GameSettings.DamageNumbers = !GameSettings.DamageNumbers;
            masterVolumeRow.Stepped += step => GameSettings.MasterVolume = StepVolume(GameSettings.MasterVolume, step);
            musicVolumeRow.Stepped += step => GameSettings.MusicVolume = StepVolume(GameSettings.MusicVolume, step);
            effectsVolumeRow.Stepped += step =>
                GameSettings.EffectsVolume = StepVolume(GameSettings.EffectsVolume, step);

            OptionRow[] rows =
            {
                resolutionRow, fullscreenRow, qualityRow, renderScaleRow, showFpsRow, shakeRow, damageNumbersRow,
                masterVolumeRow, musicVolumeRow, effectsVolumeRow
            };
            foreach (OptionRow row in rows)
            {
                row.Stepped += _ => ApplyAndRefresh();
            }

            backButton.Show("Back", "", true);
            backButton.Clicked += Close;
        }

        private void OnEnable()
        {
            Refresh();
        }

        public void Open()
        {
            gameObject.SetActive(true);
        }

        public void Close()
        {
            gameObject.SetActive(false);
            Closed?.Invoke();
        }

        private void ApplyAndRefresh()
        {
            GameSettings.Apply();
            Refresh();
        }

        private void Refresh()
        {
            Vector2Int size = GameSettings.Resolutions[GameSettings.ResolutionIndex];
            string resolution = Application.isEditor ? $"{size.x} x {size.y} (in build)" : $"{size.x} x {size.y}";
            resolutionRow.Show("Resolution", resolution);
            fullscreenRow.Show("Fullscreen", OnOff(GameSettings.Fullscreen));
            qualityRow.Show("Graphics quality", QualitySettings.names[GameSettings.Quality]);
            renderScaleRow.Show("Render scale", GameSettings.RenderScaleName);
            showFpsRow.Show("Show FPS", OnOff(GameSettings.ShowFps));
            shakeRow.Show("Camera shake", OnOff(GameSettings.CameraShake));
            damageNumbersRow.Show("Damage numbers", OnOff(GameSettings.DamageNumbers));
            masterVolumeRow.Show("Master volume", Percent(GameSettings.MasterVolume));
            musicVolumeRow.Show("Music volume", Percent(GameSettings.MusicVolume));
            effectsVolumeRow.Show("Effects volume", Percent(GameSettings.EffectsVolume));
        }

        /// <summary>Goes up or down by a tenth and stops at both ends.</summary>
        private static float StepVolume(float volume, int step)
        {
            return Mathf.Clamp01(Mathf.Round(volume * 10f + step) / 10f);
        }

        private static string Percent(float volume)
        {
            return $"{Mathf.RoundToInt(volume * 100f)} %";
        }

        private static string OnOff(bool value)
        {
            return value ? "On" : "Off";
        }

        private static int Wrap(int value, int count)
        {
            return (value % count + count) % count;
        }
    }
}
