using System;
using UnityEngine;

namespace ProjectOaza.Core
{
    /// <summary>
    /// Time of day on the island, in hours from 0 to 24. Shared by all areas and kept in the save.
    /// It moves only while an area with a <c>DayNightCycle</c> is loaded, so it stands still underground.
    /// </summary>
    public static class WorldClock
    {
        public const float NewGameHour = 8f;
        public const float SunriseHour = 6f;
        public const float SunsetHour = 20f;

        /// <summary>How long the light takes to change at dusk and dawn, in hours.</summary>
        private const float TwilightHours = 2f;

        private static float hours = NewGameHour;
        private static bool wasNight;

        /// <summary>True when night starts, false when the day comes back.</summary>
        public static event Action<bool> NightChanged;

        public static float Hours
        {
            get => hours;
            set
            {
                hours = Mathf.Repeat(value, 24f);
                wasNight = IsNight;
            }
        }

        public static bool IsNight => hours >= SunsetHour || hours < SunriseHour;

        /// <summary>True while the loaded area has a sky, so night really matters here.</summary>
        public static bool HasSky { get; set; }

        /// <summary>Night in an area with a sky. Use this for gameplay effects.</summary>
        public static bool IsNightHere => HasSky && IsNight;

        /// <summary>0 in full daylight, 1 in the middle of the night, smooth in between.</summary>
        public static float Darkness
        {
            get
            {
                // Dusk runs up to the sunset hour, dawn starts at the sunrise hour.
                float dusk = Mathf.InverseLerp(SunsetHour - TwilightHours, SunsetHour, hours);
                float dawn = 1f - Mathf.InverseLerp(SunriseHour, SunriseHour + TwilightHours, hours);
                float darkness = hours >= 12f ? dusk : dawn;
                return Mathf.SmoothStep(0f, 1f, darkness);
            }
        }

        public static void Advance(float deltaHours)
        {
            hours = Mathf.Repeat(hours + deltaHours, 24f);
            bool isNight = IsNight;
            if (isNight != wasNight)
            {
                wasNight = isNight;
                NightChanged?.Invoke(isNight);
            }
        }

        public static string Format()
        {
            int totalMinutes = Mathf.FloorToInt(hours * 60f);
            return $"{totalMinutes / 60:00}:{totalMinutes % 60:00}";
        }
    }
}
