using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>How long a day and a night take and how the night looks. Shared by all areas.</summary>
    [CreateAssetMenu(fileName = "DayNight", menuName = "Project Oaza/Day Night")]
    public sealed class DayNightData : ScriptableObject
    {
        [Header("Length (real minutes)")]
        [SerializeField, Min(0.1f)] private float dayMinutes = 10f;
        [SerializeField, Min(0.1f)] private float nightMinutes = 4f;

        [Header("Night look")]
        [Tooltip("Part of the sunlight left at midnight.")]
        [SerializeField, Range(0f, 1f)] private float moonIntensity = 0.25f;
        [SerializeField] private Color moonColor = new Color(0.55f, 0.65f, 1f);
        [Tooltip("Part of the ambient light left at midnight.")]
        [SerializeField, Range(0f, 1f)] private float nightAmbient = 0.45f;
        [SerializeField] private Color nightAmbientTint = new Color(0.65f, 0.75f, 1f);
        [SerializeField] private Color nightFog = new Color(0.04f, 0.05f, 0.08f);

        [Header("Dusk")]
        [Tooltip("Color of the sun shortly before the night.")]
        [SerializeField] private Color sunsetColor = new Color(1f, 0.5f, 0.25f);

        public float DayMinutes => dayMinutes;
        public float NightMinutes => nightMinutes;
        public float MoonIntensity => moonIntensity;
        public Color MoonColor => moonColor;
        public float NightAmbient => nightAmbient;
        public Color NightAmbientTint => nightAmbientTint;
        public Color NightFog => nightFog;
        public Color SunsetColor => sunsetColor;

        /// <summary>How many in-game hours pass in one real second, by day or by night.</summary>
        public float GetHoursPerSecond(bool isNight)
        {
            float dayHours = WorldClock.SunsetHour - WorldClock.SunriseHour;
            float hours = isNight ? 24f - dayHours : dayHours;
            float minutes = isNight ? nightMinutes : dayMinutes;
            return hours / (minutes * 60f);
        }
    }
}
