using ProjectOaza.Core;
using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>
    /// Distant isometric camera that smoothly follows the player, peeks toward the cursor and can be zoomed.
    /// </summary>
    public sealed class IsometricCamera : MonoBehaviour
    {
        [SerializeField] private PlayerAim target;

        [Header("View")]
        [SerializeField, Range(30f, 80f)] private float pitch = 50f;
        [SerializeField] private float yaw = 45f;

        [Header("Zoom")]
        [SerializeField, Min(1f)] private float startDistance = 40f;
        [SerializeField, Min(1f)] private float minDistance = 24f;
        [SerializeField, Min(1f)] private float maxDistance = 60f;
        [SerializeField, Min(0f)] private float zoomStep = 4f;
        [SerializeField, Min(0f)] private float zoomSmoothTime = 0.15f;

        [Header("Follow")]
        [SerializeField, Min(0f)] private float followSmoothTime = 0.12f;
        [SerializeField, Min(0f)] private float lookAheadDistance = 3f;
        [SerializeField, Min(0f)] private float lookAheadSmoothTime = 0.25f;

        private PlayerInputReader input;
        private Vector3 followPoint;
        private Vector3 followVelocity;
        private Vector3 lookAhead;
        private Vector3 lookAheadVelocity;
        private float distance;
        private float targetDistance;
        private float zoomVelocity;

        private void Awake()
        {
            input = target.GetComponent<PlayerInputReader>();
        }

        private void Start()
        {
            followPoint = target.transform.position;
            targetDistance = Mathf.Clamp(startDistance, minDistance, maxDistance);
            distance = targetDistance;
            ApplyView();
        }

        private void LateUpdate()
        {
            // SmoothDamp breaks when no time passes, which happens while the game is paused.
            if (Time.deltaTime <= 0f)
            {
                return;
            }

            UpdateZoom();

            followPoint = Vector3.SmoothDamp(
                followPoint, target.transform.position, ref followVelocity, followSmoothTime);

            Vector3 desiredLookAhead =
                CameraRelativeInput.ToWorld(target.ScreenOffset, transform) * lookAheadDistance;
            lookAhead = Vector3.SmoothDamp(
                lookAhead, desiredLookAhead, ref lookAheadVelocity, lookAheadSmoothTime);

            ApplyView();
        }

        private void UpdateZoom()
        {
            // Scrolling up zooms in, which means a shorter distance.
            targetDistance = Mathf.Clamp(targetDistance - input.Zoom * zoomStep, minDistance, maxDistance);
            distance = Mathf.SmoothDamp(distance, targetDistance, ref zoomVelocity, zoomSmoothTime);
        }

        private void ApplyView()
        {
            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 position = followPoint + lookAhead - rotation * Vector3.forward * distance;
            transform.SetPositionAndRotation(position, rotation);
        }
    }
}
