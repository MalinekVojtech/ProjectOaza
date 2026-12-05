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
        [SerializeField] private OptionRow shakeRow;
        [SerializeField] private OptionRow damageNumbersRow;
        [SerializeField] private ListButton backButton;

        public event Action Closed;

        private void Awake()
        {
            resolutionRow.Stepped += step =>
                GameSettings.ResolutionIndex = Wrap(GameSettings.ResolutionIndex + step, GameSettings.Resolutions.Count);
            fullscreenRow.Stepped += _ => GameSettings.Fullscreen = !GameSettings.Fullscreen;
            qualityRow.Stepped += step =>
                GameSettings.Quality = Wrap(GameSettings.Quality + step, QualitySettings.names.Length);
            shakeRow.Stepped += _ => GameSettings.CameraShake = !GameSettings.CameraShake;
            damageNumbersRow.Stepped += _ => GameSettings.DamageNumbers = !GameSettings.DamageNumbers;

            foreach (OptionRow row in new[] { resolutionRow, fullscreenRow, qualityRow, shakeRow, damageNumbersRow })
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
            shakeRow.Show("Camera shake", OnOff(GameSettings.CameraShake));
            damageNumbersRow.Show("Damage numbers", OnOff(GameSettings.DamageNumbers));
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
