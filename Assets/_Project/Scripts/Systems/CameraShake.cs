using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>
    /// Shakes the gameplay camera after the follow camera has placed it. Runs only while that camera is in control,
    /// so cutscenes stay steady.
    /// </summary>
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(IsometricCamera))]
    public sealed class CameraShake : MonoBehaviour
    {
        private const float NoiseSpeed = 22f;

        [SerializeField, Min(0f)] private float maxOffset = 0.9f;
        [SerializeField, Min(0f)] private float maxAngle = 1.5f;
        [Tooltip("How much shake fades away per second.")]
        [SerializeField, Min(0.1f)] private float decay = 1.6f;
        [Tooltip("Shakes from farther away than this, measured on the ground from the middle of the view, are not felt.")]
        [SerializeField, Min(1f)] private float hearingDistance = 30f;

        private IsometricCamera followCamera;
        private float trauma;

        private void Awake()
        {
            followCamera = GetComponent<IsometricCamera>();
        }

        private void OnEnable()
        {
            ImpactFeedback.ShakeRequested += AddTrauma;
        }

        private void OnDisable()
        {
            ImpactFeedback.ShakeRequested -= AddTrauma;
        }

        private void LateUpdate()
        {
            // The follow camera does not move the view while the game is paused, so an offset would add up.
            if (trauma <= 0f || Time.deltaTime <= 0f || !followCamera.enabled)
            {
                return;
            }

            trauma = Mathf.Max(0f, trauma - decay * Time.unscaledDeltaTime);
            float strength = trauma * trauma;
            float time = Time.unscaledTime * NoiseSpeed;

            Vector3 offset = new Vector3(Noise(time, 0f), Noise(time, 10f), 0f) * (maxOffset * strength);
            transform.position += transform.rotation * offset;
            transform.rotation *= Quaternion.Euler(0f, 0f, Noise(time, 20f) * maxAngle * strength);
        }

        private void AddTrauma(float strength, Vector3? position)
        {
            if (!GameSettings.CameraShake || !followCamera.enabled)
            {
                return;
            }

            if (position.HasValue)
            {
                float distance = Vector3.Distance(position.Value, GetViewCenter());
                strength *= 1f - Mathf.Clamp01(distance / hearingDistance);
            }

            trauma = Mathf.Clamp01(trauma + strength);
        }

        /// <summary>Where the middle of the view meets the ground.</summary>
        private Vector3 GetViewCenter()
        {
            Ray ray = new Ray(transform.position, transform.forward);
            return new Plane(Vector3.up, Vector3.zero).Raycast(ray, out float distance)
                ? ray.GetPoint(distance)
                : transform.position;
        }

        private static float Noise(float time, float seed)
        {
            return Mathf.PerlinNoise(seed, time) * 2f - 1f;
        }
    }
}
