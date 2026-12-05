using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>
    /// Moves the island clock while this area is loaded and darkens the area's own lighting at night.
    /// Every area keeps its mood: the night only dims and cools the light the area was built with.
    /// </summary>
    public sealed class DayNightCycle : MonoBehaviour
    {
        [SerializeField] private DayNightData data;
        [SerializeField] private Light sun;
        [Tooltip("How much the night changes this area. Lower for areas that are already dark.")]
        [SerializeField, Range(0f, 1f)] private float nightStrength = 1f;

        private float dayIntensity;
        private Color dayColor;
        private Color dayAmbient;
        private Color dayFog;

        private void Awake()
        {
            dayIntensity = sun.intensity;
            dayColor = sun.color;
            dayAmbient = RenderSettings.ambientLight;
            dayFog = RenderSettings.fogColor;
        }

        private void OnEnable()
        {
            WorldClock.HasSky = true;
        }

        private void OnDisable()
        {
            WorldClock.HasSky = false;

            // The scene file must not keep night colors when play mode stops in the editor.
            RenderSettings.ambientLight = dayAmbient;
            RenderSettings.fogColor = dayFog;
        }

        private void Update()
        {
            WorldClock.Advance(data.GetHoursPerSecond(WorldClock.IsNight) * Time.deltaTime);
            ApplyLight();
        }

        private void ApplyLight()
        {
            float darkness = WorldClock.Darkness * nightStrength;

            // A warm sunset in the evening, a cold light at dawn.
            float twilight = 4f * darkness * (1f - darkness);
            Color sunColor = Color.Lerp(dayColor, data.MoonColor, darkness);
            if (WorldClock.Hours >= 12f)
            {
                sunColor = Color.Lerp(sunColor, data.SunsetColor, twilight * 0.6f);
            }

            sun.color = sunColor;
            sun.intensity = dayIntensity * Mathf.Lerp(1f, data.MoonIntensity, darkness);

            Color nightAmbient = dayAmbient * data.NightAmbientTint * data.NightAmbient;
            RenderSettings.ambientLight = Color.Lerp(dayAmbient, nightAmbient, darkness);
            RenderSettings.fogColor = Color.Lerp(dayFog, data.NightFog, darkness);
        }
    }
}
