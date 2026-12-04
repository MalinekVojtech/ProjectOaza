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

        [Tooltip("Height of the weapon. Shots fly at this height, so the cursor aims at the body, not the feet.")]
        [SerializeField, Min(0f)] private float aimHeight = 1.2f;

        private PlayerInputReader input;
        private Camera mainCamera;

        /// <summary>Point where attacks start.</summary>
        public Vector3 AimOrigin => transform.position + Vector3.up * aimHeight;

        /// <summary>Exact horizontal direction to the cursor, without rotation smoothing.</summary>
        public Vector3 AimDirection { get; private set; }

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
            AimDirection = transform.forward;
        }

        private void Update()
        {
            Vector3 direction = GetAimDirection();
            if (direction.sqrMagnitude >= MinAimDistanceSqr)
            {
                AimDirection = direction.normalized;
            }

            float blend = 1f - Mathf.Exp(-rotationSharpness * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(AimDirection), blend);
        }

        /// <summary>Point on the ground under the cursor. With a gamepad, the stick covers the whole range.</summary>
        public Vector3 GetGroundPoint(float stickRange)
        {
            if (input.IsAimingWithStick)
            {
                return transform.position
                       + CameraRelativeInput.ToWorld(input.AimStick, mainCamera.transform) * stickRange;
            }

            Ray ray = mainCamera.ScreenPointToRay(input.PointerPosition);
            Plane ground = new Plane(Vector3.up, transform.position);
            return ground.Raycast(ray, out float distance) ? ray.GetPoint(distance) : transform.position;
        }

        private Vector3 GetAimDirection()
        {
            if (input.IsAimingWithStick)
            {
                return CameraRelativeInput.ToWorld(input.AimStick, mainCamera.transform);
            }

            Ray ray = mainCamera.ScreenPointToRay(input.PointerPosition);
            Plane aimPlane = new Plane(Vector3.up, AimOrigin);
            if (!aimPlane.Raycast(ray, out float distance))
            {
                return Vector3.zero;
            }

            Vector3 direction = ray.GetPoint(distance) - transform.position;
            direction.y = 0f;
            return direction;
        }
    }
}
