using ProjectOaza.Core;
using TMPro;
using UnityEngine;

namespace ProjectOaza.UI
{
    /// <summary>Time of day on the island. Hidden underground, where there is no sky.</summary>
    public sealed class ClockDisplay : HudElement
    {
        private const float RefreshInterval = 0.25f;

        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text timeText;
        [SerializeField] private TMP_Text phaseText;
        [SerializeField] private Color dayColor = new Color(1f, 0.85f, 0.45f);
        [SerializeField] private Color nightColor = new Color(0.55f, 0.65f, 1f);

        private float timer;

        private void Update()
        {
            timer -= Time.unscaledDeltaTime;
            if (timer > 0f)
            {
                return;
            }

            timer = RefreshInterval;
            root.SetActive(WorldClock.HasSky);
            if (!WorldClock.HasSky)
            {
                return;
            }

            bool isNight = WorldClock.IsNight;
            timeText.text = WorldClock.Format();
            phaseText.text = isNight ? "NIGHT" : "DAY";
            phaseText.color = isNight ? nightColor : dayColor;
        }
    }
}
