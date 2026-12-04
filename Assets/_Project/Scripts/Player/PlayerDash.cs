using System;
using ProjectOaza.Combat;
using UnityEngine;

namespace ProjectOaza.Player
{
    /// <summary>
    /// Fast dash with recharging charges and short invulnerability. While dashing, the player is on
    /// the "PlayerDash" layer, which does not collide with the "Enemy" layer.
    /// </summary>
    [RequireComponent(typeof(PlayerMovement), typeof(PlayerInputReader))]
    public sealed class PlayerDash : MonoBehaviour, IDamageModifier
    {
        private const string DashLayerName = "PlayerDash";

        [SerializeField, Min(0f)] private float dashSpeed = 24f;
        [SerializeField, Min(0.01f)] private float dashDuration = 0.18f;
        [SerializeField, Min(0f)] private float invulnerabilityDuration = 0.25f;
        [SerializeField, Min(1)] private int maxCharges = 2;
        [SerializeField, Min(0.01f)] private float rechargeTime = 1.2f;

        private PlayerMovement movement;
        private PlayerInputReader input;
        private int normalLayer;
        private int dashLayer;
        private float dashTimer;
        private float invulnerabilityTimer;
        private float rechargeTimer;

        /// <summary>Current charges, maximum charges.</summary>
        public event Action<int, int> ChargesChanged;

        public int Charges { get; private set; }
        public int MaxCharges => maxCharges;
        public bool IsDashing { get; private set; }
        public bool IsInvulnerable => invulnerabilityTimer > 0f;

        private void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            input = GetComponent<PlayerInputReader>();
            normalLayer = gameObject.layer;
            dashLayer = LayerMask.NameToLayer(DashLayerName);
            Charges = maxCharges;
        }

        private void OnEnable()
        {
            input.DashPressed += TryDash;
        }

        private void OnDisable()
        {
            input.DashPressed -= TryDash;
            invulnerabilityTimer = 0f;
            EndDash();
        }

        private void Update()
        {
            invulnerabilityTimer = Mathf.Max(0f, invulnerabilityTimer - Time.deltaTime);
            UpdateDash();
            UpdateRecharge();
        }

        float IDamageModifier.GetDamageMultiplier(DamageInfo damage)
        {
            return IsInvulnerable ? 0f : 1f;
        }

        private void TryDash()
        {
            if (IsDashing || Charges <= 0 || Time.timeScale <= 0f)
            {
                return;
            }

            Vector3 direction = movement.MoveDirection;
            if (direction.sqrMagnitude < 0.01f)
            {
                direction = transform.forward;
            }

            IsDashing = true;
            dashTimer = dashDuration;
            invulnerabilityTimer = invulnerabilityDuration;
            gameObject.layer = dashLayer;
            movement.BeginForcedMove(direction.normalized * dashSpeed);
            SetCharges(Charges - 1);
        }

        private void UpdateDash()
        {
            if (!IsDashing)
            {
                return;
            }

            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0f)
            {
                EndDash();
            }
        }

        private void EndDash()
        {
            if (!IsDashing)
            {
                return;
            }

            IsDashing = false;
            gameObject.layer = normalLayer;
            movement.EndForcedMove();
        }

        private void UpdateRecharge()
        {
            if (Charges >= maxCharges)
            {
                return;
            }

            rechargeTimer += Time.deltaTime;
            if (rechargeTimer >= rechargeTime)
            {
                rechargeTimer = 0f;
                SetCharges(Charges + 1);
            }
        }

        private void SetCharges(int value)
        {
            Charges = value;
            ChargesChanged?.Invoke(Charges, maxCharges);
        }
    }
}
