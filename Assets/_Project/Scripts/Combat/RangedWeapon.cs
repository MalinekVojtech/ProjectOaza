using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace ProjectOaza.Combat
{
    /// <summary>Hitscan gun with a magazine, reserve ammo and reloading.</summary>
    public sealed class RangedWeapon : Weapon
    {
        [SerializeField] private RangedWeaponData data;

        [Header("Effects")]
        [SerializeField] private Transform muzzle;
        [SerializeField] private ParticleSystem muzzleFlash;
        [SerializeField] private BulletTracer tracerPrefab;

        private BulletTracer[] tracers;
        private float reloadTimer;

        /// <summary>Raised when ammo or the reloading state changes.</summary>
        public event Action AmmoChanged;
        public event Action Fired;

        public override WeaponData Data => data;
        public int Magazine { get; private set; }
        public int Reserve { get; private set; }
        public bool IsReloading { get; private set; }

        private void Awake()
        {
            Magazine = data.MagazineSize;
            Reserve = data.StartingReserve;

            tracers = new BulletTracer[data.PelletCount];
            for (int i = 0; i < tracers.Length; i++)
            {
                tracers[i] = Instantiate(tracerPrefab, transform);
            }
        }

        private void OnDisable()
        {
            // Switching weapons cancels the reload.
            IsReloading = false;
        }

        private void Update()
        {
            if (!IsReloading)
            {
                return;
            }

            reloadTimer -= Time.deltaTime;
            if (reloadTimer <= 0f)
            {
                FinishReload();
            }
        }

        public void TryReload()
        {
            if (IsReloading || Reserve <= 0 || Magazine >= data.MagazineSize)
            {
                return;
            }

            IsReloading = true;
            reloadTimer = data.ReloadTime;
            AmmoChanged?.Invoke();
        }

        protected override bool PrepareAttack()
        {
            if (Magazine <= 0)
            {
                TryReload();
            }

            return !IsReloading && Magazine > 0;
        }

        protected override void Attack(Vector3 origin, Vector3 direction)
        {
            foreach (BulletTracer tracer in tracers)
            {
                float angle = Random.Range(-0.5f, 0.5f) * data.SpreadAngle;
                FirePellet(origin, Quaternion.AngleAxis(angle, Vector3.up) * direction, tracer);
            }

            muzzleFlash.Play();
            Fired?.Invoke();
            Magazine--;
            AmmoChanged?.Invoke();

            if (Magazine <= 0)
            {
                TryReload();
            }
        }

        private void FirePellet(Vector3 origin, Vector3 direction, BulletTracer tracer)
        {
            // The ray starts at the attacker, not at the muzzle, so a gun poking through a wall cannot shoot past it.
            Vector3 end = origin + direction * data.Range;
            if (Physics.Raycast(
                    origin, direction, out RaycastHit hit, data.Range, HitMask, QueryTriggerInteraction.Ignore))
            {
                end = hit.point;
                hit.collider.GetComponentInParent<IDamageable>()
                    ?.TakeDamage(new DamageInfo(data.Damage, direction, data.Knockback));
            }

            tracer.Show(muzzle.position, end);
        }

        private void FinishReload()
        {
            int loaded = Mathf.Min(data.MagazineSize - Magazine, Reserve);
            Magazine += loaded;
            Reserve -= loaded;
            IsReloading = false;
            AmmoChanged?.Invoke();
        }
    }
}
