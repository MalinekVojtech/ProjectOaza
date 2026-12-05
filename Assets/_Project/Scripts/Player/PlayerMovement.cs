using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.Player
{
    /// <summary>
    /// Moves the CharacterController relative to the camera. Other systems (dash, later knockback)
    /// can temporarily take over through <see cref="BeginForcedMove"/>.
    /// </summary>
    [RequireComponent(typeof(CharacterController), typeof(PlayerInputReader))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        // Keeps the controller pressed to the ground so it does not hop when walking down slopes.
        private const float GroundedVerticalSpeed = -4f;

        [SerializeField, Min(0.1f)] private float moveSpeed = 6f;
        [SerializeField, Min(0f)] private float acceleration = 70f;
        [SerializeField, Min(0f)] private float deceleration = 90f;
        [SerializeField] private float gravity = -25f;

        private CharacterController controller;
        private PlayerInputReader input;
        private Transform cameraTransform;
        private Vector3 planarVelocity;
        private float verticalSpeed;
        private bool isForced;

        /// <summary>Direction the player wants to walk in, in world space. Zero when idle.</summary>
        public Vector3 MoveDirection => CameraRelativeInput.ToWorld(input.Move, cameraTransform);

        /// <summary>World velocity where length 1 means full running speed.</summary>
        public Vector3 NormalizedVelocity => Vector3.ClampMagnitude(planarVelocity / moveSpeed, 1f);

        /// <summary>Slows walking down for a moment, for example right after a dash. 1 is normal speed.</summary>
        public float SpeedMultiplier { get; set; } = 1f;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            input = GetComponent<PlayerInputReader>();
            cameraTransform = Camera.main.transform;
        }

        private void Update()
        {
            if (!isForced)
            {
                Vector3 targetVelocity = MoveDirection * (moveSpeed * SpeedMultiplier);
                float rate = targetVelocity.sqrMagnitude > 0f ? acceleration : deceleration;
                planarVelocity = Vector3.MoveTowards(planarVelocity, targetVelocity, rate * Time.deltaTime);
            }

            verticalSpeed = controller.isGrounded && verticalSpeed <= 0f
                ? GroundedVerticalSpeed
                : verticalSpeed + gravity * Time.deltaTime;

            controller.Move((planarVelocity + Vector3.up * verticalSpeed) * Time.deltaTime);
        }

        /// <summary>Takes over the walking. Call again every frame to change the velocity.</summary>
        public void BeginForcedMove(Vector3 velocity)
        {
            isForced = true;
            planarVelocity = velocity;
        }

        public void EndForcedMove()
        {
            isForced = false;
            planarVelocity = Vector3.ClampMagnitude(planarVelocity, moveSpeed);
        }
    }
}
