using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.Player
{
    /// <summary>Rotates the player toward the mouse cursor (or the right gamepad stick).</summary>
    [RequireComponent(typeof(PlayerInputReader))]
    public sealed class PlayerAim : MonoBehaviour
    {
        private const float MinAimDistanceSqr = 0.04f;

        [SerializeField, Min(0f)] private float rotationSharpness = 25f;

        private PlayerInputReader input;
        private Camera mainCamera;

        /// <summary>
        /// Where the player looks on the screen: (0,0) is the center, length 1 is the edge.
        /// Based on the screen, not the world, so the camera can use it without feedback jitter.
        /// </summary>
        public Vector2 ScreenOffset
        {
            get
            {
                if (input.IsAimingWithStick)
                {
                    return Vector2.ClampMagnitude(input.AimStick, 1f);
                }

                Vector3 viewport = mainCamera.ScreenToViewportPoint(input.PointerPosition);
                return Vector2.ClampMagnitude(new Vector2(viewport.x * 2f - 1f, viewport.y * 2f - 1f), 1f);
            }
        }

        private void Awake()
        {
            input = GetComponent<PlayerInputReader>();
            mainCamera = Camera.main;
        }

        private void Update()
        {
            Vector3 direction = GetAimDirection();
            if (direction.sqrMagnitude < MinAimDistanceSqr)
            {
                return;
            }

            float blend = 1f - Mathf.Exp(-rotationSharpness * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), blend);
        }

        private Vector3 GetAimDirection()
        {
            if (input.IsAimingWithStick)
            {
                return CameraRelativeInput.ToWorld(input.AimStick, mainCamera.transform);
            }

            Ray ray = mainCamera.ScreenPointToRay(input.PointerPosition);
            Plane ground = new Plane(Vector3.up, transform.position);
            if (!ground.Raycast(ray, out float distance))
            {
                return Vector3.zero;
            }

            Vector3 direction = ray.GetPoint(distance) - transform.position;
            direction.y = 0f;
            return direction;
        }
    }
}
