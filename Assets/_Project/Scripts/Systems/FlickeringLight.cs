using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>Makes a light behave like fire.</summary>
    [RequireComponent(typeof(Light))]
    public sealed class FlickeringLight : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] private float amount = 0.35f;
        [SerializeField, Min(0f)] private float speed = 4f;

        /// <summary>Extra multiplier, for example to let the fire die down.</summary>
        public float Strength { get; set; } = 1f;

        private Light source;
        private float baseIntensity;
        private float seed;

        private void Awake()
        {
            source = GetComponent<Light>();
            baseIntensity = source.intensity;
            seed = Random.value * 100f;
        }

        private void Update()
        {
            float noise = Mathf.PerlinNoise(seed, Time.time * speed);
            source.intensity = baseIntensity * Strength * (1f - amount * noise);
        }
    }
}
