using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>One camera shot of a moving vehicle. Move the four points in the scene to change it.</summary>
    public sealed class CutsceneShot : MonoBehaviour
    {
        private const float SwayAngle = 2f;
        private const float SwaySpeed = 1.7f;

        [SerializeField, Min(0.1f)] private float duration = 7f;
        [SerializeField] private string caption;
        [Tooltip("How far along the way the vehicle and the camera are over time. Both axes go from 0 to 1.")]
        [SerializeField] private AnimationCurve motion = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        [Tooltip("The camera keeps looking at the vehicle instead of turning between its two points.")]
        [SerializeField] private bool followVehicle;
        [SerializeField] private Vector3 followOffset = new Vector3(0f, 1.5f, 0f);

        [Header("Points")]
        [SerializeField] private Transform vehicleStart;
        [SerializeField] private Transform vehicleEnd;
        [SerializeField] private Transform cameraStart;
        [SerializeField] private Transform cameraEnd;

        public float Duration => duration;
        public string Caption => caption;

        /// <summary>Places the vehicle and the camera where they are at this time of the shot.</summary>
        public void Apply(float time, Transform vehicle, Transform view)
        {
            float progress = motion.Evaluate(Mathf.Clamp01(time / duration));
            Quaternion sway = Quaternion.Euler(0f, 0f, Mathf.Sin(time * SwaySpeed) * SwayAngle);

            vehicle.SetPositionAndRotation(
                Vector3.Lerp(vehicleStart.position, vehicleEnd.position, progress),
                Quaternion.Slerp(vehicleStart.rotation, vehicleEnd.rotation, progress) * sway);
            Vector3 viewPosition = Vector3.Lerp(cameraStart.position, cameraEnd.position, progress);
            Quaternion viewRotation = followVehicle
                ? Quaternion.LookRotation(vehicle.position + followOffset - viewPosition)
                : Quaternion.Slerp(cameraStart.rotation, cameraEnd.rotation, progress);
            view.SetPositionAndRotation(viewPosition, viewRotation);
        }
    }
}
