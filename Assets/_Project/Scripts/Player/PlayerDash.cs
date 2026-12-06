using System;
using ProjectOaza.Combat;
using UnityEngine;

namespace ProjectOaza.Player
{
    /// <summary>
    /// A short dodge with recharging charges. It starts fast and slows down, only its first moment is invulnerable,
    /// and the player is a little slower for a moment after it, so it cannot be chained for free. While dashing,
    /// the player is on the "PlayerDash" layer, which does not collide with the "Enemy" layer.
    /// </summary>
    [RequireComponent(typeof(PlayerMovement), typeof(PlayerInputReader))]
    public sealed class PlayerDash : MonoBehaviour, IDamageModifier
    {
        private const string DashLayerName = "PlayerDash";

        [Header("Movement")]
        [Tooltip("Speed at the very start of the dash.")]
        [SerializeField, Min(0f)] private float dashSpeed = 17f;
        [SerializeField, Min(0.01f)] private float dashDuration = 0.26f;
        [Tooltip("Speed over the dash, from 0 (start) to 1 (end). 1 on the vertical axis is the dash speed.")]
        [SerializeField] private AnimationCurve speedCurve = new AnimationCurve(
            new Keyframe(0f, 1f, 0f, 0f), new Keyframe(0.55f, 0.75f), new Keyframe(1f, 0.25f, -1.5f, 0f));

        [Header("Limits")]
        [Tooltip("Only the start of the dash dodges damage.")]
        [SerializeField, Min(0f)] private float invulnerabilityDuration = 0.14f;
        [Tooltip("Charges right after the dash is unlocked. Perks can add more.")]
        [SerializeField, Min(1)] private int maxCharges = 1;
        [Tooltip("Off in the real game: the dash is a perk picked after the first boss.")]
        [SerializeField] private bool unlockedByDefault;
        [Tooltip("Seconds to get one charge back.")]
        [SerializeField, Min(0.01f)] private float rechargeTime = 2.6f;
        [Tooltip("Shortest time between two dashes.")]
        [SerializeField, Min(0f)] private float minInterval = 0.5f;

        [Header("Recovery")]
        [Tooltip("Seconds after the dash in which the player walks slower.")]
        [SerializeField, Min(0f)] private float recoveryTime = 0.25f;
        [SerializeField, Range(0.1f, 1f)] private float recoverySpeed = 0.55f;

        private PlayerMovement movement;
        private PlayerInputReader input;
        private Vector3 direction;
        private int normalLayer;
        private int dashLayer;
        private float dashTimer;
        private float invulnerabilityTimer;
        private float rechargeTimer;
        private float intervalTimer;
        private float recoveryTimer;
        private int extraCharges;

        /// <summary>Current charges, maximum charges.</summary>
        public event Action<int, int> ChargesChanged;

        /// <summary>The direction of a dash that has just started.</summary>
        public event Action<Vector3> Dashed;

        public int Charges { get; private set; }
        /// <summary>Zero while the dash is locked.</summary>
        public int MaxCharges => IsUnlocked ? maxCharges + extraCharges : 0;
        public bool IsUnlocked { get; private set; }
        public bool IsUnlockedByDefault => unlockedByDefault;
        public bool IsDashing { get; private set; }
        public bool IsInvulnerable => invulnerabilityTimer > 0f;

        /// <summary>0 at the start of the dash, 1 at its end.</summary>
        public float Progress => IsDashing ? 1f - dashTimer / dashDuration : 1f;

        /// <summary>The direction of the current or the last dash.</summary>
        public Vector3 Direction => direction;

        /// <summary>How far the last charge is recharged, from 0 to 1.</summary>
        public float RechargeProgress => Charges >= MaxCharges ? 1f : rechargeTimer / rechargeTime;

        private void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            input = GetComponent<PlayerInputReader>();
            normalLayer = gameObject.layer;
            dashLayer = LayerMask.NameToLayer(DashLayerName);
            IsUnlocked = unlockedByDefault;
            Charges = MaxCharges;
            direction = transform.forward;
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
            recoveryTimer = 0f;
            movement.SpeedMultiplier = 1f;
        }

        private void Update()
        {
            invulnerabilityTimer = Mathf.Max(0f, invulnerabilityTimer - Time.deltaTime);
            intervalTimer = Mathf.Max(0f, intervalTimer - Time.deltaTime);
            UpdateDash();
            UpdateRecovery();
            UpdateRecharge();
        }

        /// <summary>Turns the dash on or off and sets the charges added by perks. Refills the charges.</summary>
        public void SetUnlocked(bool isUnlocked, int extra)
        {
            IsUnlocked = isUnlocked;
            extraCharges = extra;
            SetCharges(MaxCharges);
        }

        float IDamageModifier.GetDamageMultiplier(DamageInfo damage)
        {
            return IsInvulnerable ? 0f : 1f;
        }

        private void TryDash()
        {
            if (!IsUnlocked || IsDashing || Charges <= 0 || intervalTimer > 0f || Time.timeScale <= 0f)
            {
                return;
            }

            direction = movement.MoveDirection;
            if (direction.sqrMagnitude < 0.01f)
            {
                direction = transform.forward;
            }

            direction.y = 0f;
            direction.Normalize();
            IsDashing = true;
            dashTimer = dashDuration;
            intervalTimer = minInterval;
            invulnerabilityTimer = invulnerabilityDuration;
            gameObject.layer = dashLayer;
            movement.BeginForcedMove(direction * dashSpeed);
            SetCharges(Charges - 1);
            Dashed?.Invoke(direction);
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
                return;
            }

            movement.BeginForcedMove(direction * (dashSpeed * speedCurve.Evaluate(Progress)));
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
            recoveryTimer = recoveryTime;
        }

        private void UpdateRecovery()
        {
            if (recoveryTimer <= 0f)
            {
                return;
            }

            recoveryTimer -= Time.deltaTime;
            float progress = recoveryTime > 0f ? 1f - Mathf.Clamp01(recoveryTimer / recoveryTime) : 1f;
            movement.SpeedMultiplier = Mathf.Lerp(recoverySpeed, 1f, progress);
        }

        private void UpdateRecharge()
        {
            if (Charges >= MaxCharges)
            {
                rechargeTimer = 0f;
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
            ChargesChanged?.Invoke(Charges, MaxCharges);
        }
    }
}
