using System.Collections.Generic;
using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.Combat
{
    /// <summary>Hits everything in an arc in front of the attacker. Walls block the hit.</summary>
    public sealed class MeleeWeapon : Weapon
    {
        private const int MaxColliders = 32;

        [SerializeField] private MeleeWeaponData data;

        [Header("Impact")]
        [Tooltip("Real seconds the game almost stops when the swing hits something.")]
        [SerializeField, Min(0f)] private float hitStopDuration = 0.06f;
        [SerializeField, Range(0f, 1f)] private float hitShake = 0.15f;

        [Header("Swing visual")]
        [SerializeField] private Transform swingPivot;
        [SerializeField, Min(0.01f)] private float swingDuration = 0.18f;

        private readonly Collider[] overlaps = new Collider[MaxColliders];
        private readonly HashSet<IDamageable> alreadyHit = new HashSet<IDamageable>();
        private Quaternion restRotation;
        private float swingTimer;

        public override WeaponData Data => data;

        private void Awake()
        {
            restRotation = swingPivot.localRotation;
        }

        private void OnDisable()
        {
            swingTimer = 0f;
            swingPivot.localRotation = restRotation;
        }

        private void Update()
        {
            if (swingTimer <= 0f)
            {
                return;
            }

            swingTimer -= Time.deltaTime;
            float progress = 1f - swingTimer / swingDuration;
            float angle = Mathf.Lerp(data.ArcAngle * 0.5f, -data.ArcAngle * 0.5f, progress);
            swingPivot.localRotation = swingTimer > 0f ? Quaternion.Euler(0f, angle, 0f) : restRotation;
        }

        protected override void Attack(Vector3 origin, Vector3 direction)
        {
            swingTimer = swingDuration;
            alreadyHit.Clear();
            GameAudio.Play(data.AttackSound, origin);

            int count = Physics.OverlapSphereNonAlloc(
                origin, data.Range, overlaps, HitMask, QueryTriggerInteraction.Ignore);

            for (int i = 0; i < count; i++)
            {
                TryHit(overlaps[i], origin, direction);
            }

            if (alreadyHit.Count > 0)
            {
                GameAudio.Play(data.HitSound, origin + direction);
                ImpactFeedback.HitStop(hitStopDuration);
                ImpactFeedback.Shake(hitShake);
            }
        }

        private void TryHit(Collider target, Vector3 origin, Vector3 direction)
        {
            IDamageable damageable = target.GetComponentInParent<IDamageable>();
            if (damageable == null || alreadyHit.Contains(damageable))
            {
                return;
            }

            Vector3 toTarget = target.bounds.center - origin;
            toTarget.y = 0f;
            if (Vector3.Angle(direction, toTarget) > data.ArcAngle * 0.5f || IsBehindWall(target, origin))
            {
                return;
            }

            alreadyHit.Add(damageable);
            damageable.TakeDamage(new DamageInfo(Damage, toTarget.normalized, data.Knockback));
        }

        private bool IsBehindWall(Collider target, Vector3 origin)
        {
            // Other victims do not protect the target, only solid objects do.
            return Physics.Linecast(
                       origin, target.bounds.center, out RaycastHit hit, HitMask, QueryTriggerInteraction.Ignore)
                   && hit.collider != target
                   && hit.collider.GetComponentInParent<IDamageable>() == null;
        }
    }
}
