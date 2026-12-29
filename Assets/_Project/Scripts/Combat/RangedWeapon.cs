using System;
using ProjectOaza.Core;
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
        public int MaxReserve => GetMaxReserveAt(GetLevel(WeaponStat.AmmoCapacity));
        public bool IsAmmoFull => Reserve >= MaxReserve;
        public bool IsReloading { get; private set; }
        public int MagazineSize => Mathf.RoundToInt(data.MagazineSize * GetMultiplier(WeaponStat.MagazineSize));

        /// <summary>0 = just started, 1 = done.</summary>
        public float ReloadProgress => 1f - reloadTimer / ReloadTime;

        private float ReloadTime => data.ReloadTime / (GetMultiplier(WeaponStat.ReloadSpeed) * PerkReloadSpeed);

        /// <summary>Set by the player's perks: 1.2 reloads 20 % faster.</summary>
        public float PerkReloadSpeed { get; set; } = 1f;

        private void Awake()
        {
            Magazine = data.MagazineSize;
            Reserve = Mathf.Min(data.StartingReserve, MaxReserve);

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
            if (IsReloading || Reserve <= 0 || Magazine >= MagazineSize)
            {
                return;
            }

            IsReloading = true;
            reloadTimer = ReloadTime;
            GameAudio.Play(data.ReloadSound, transform.position);
            AmmoChanged?.Invoke();
        }

        /// <summary>
        /// Adds one ammo box, up to the most the player can carry. The multiplier comes from the difficulty.
        /// </summary>
        public void AddAmmo(float multiplier)
        {
            Reserve = GetReserveAfter(Mathf.Max(1, Mathf.RoundToInt(data.AmmoPerBox * multiplier)));
            AmmoChanged?.Invoke();
        }

        /// <summary>The most spare rounds at the given level of the capacity upgrade.</summary>
        public int GetMaxReserveAt(int level)
        {
            return data.MaxReserve + level * data.ReservePerUpgrade;
        }

        public override int GetMaxLevel(WeaponStat stat)
        {
            return stat == WeaponStat.AmmoCapacity ? data.MaxReserveUpgrades : base.GetMaxLevel(stat);
        }

        /// <summary>Spare rounds after picking up this many more.</summary>
        public int GetReserveAfter(int rounds)
        {
            return Mathf.Min(Reserve + rounds, MaxReserve);
        }

        public override WeaponSave Capture()
        {
            WeaponSave save = base.Capture();
            save.magazine = Magazine;
            save.reserve = Reserve;
            return save;
        }

        public override void Restore(WeaponSave save)
        {
            base.Restore(save);
            Magazine = save.magazine;
            // Saves from before the limit can hold more. The upgrades are already restored above.
            Reserve = Mathf.Min(save.reserve, MaxReserve);
            AmmoChanged?.Invoke();
        }

        protected override bool HasStat(WeaponStat stat)
        {
            return true;
        }

        protected override bool PrepareAttack()
        {
            if (Magazine <= 0)
            {
                TryReload();
                if (!IsReloading)
                {
                    GameAudio.Play(data.EmptySound, transform.position);
                }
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

            GameAudio.Play(data.AttackSound, muzzle.position);

            muzzleFlash.Play();
            ImpactFeedback.Shake(data.FireShake);
            GameNoise.Make(transform.position, data.NoiseRadius);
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
                IDamageable damageable = hit.collider.GetComponentInParent<IDamageable>();
                if (damageable != null)
                {
                    damageable.TakeDamage(new DamageInfo(Damage, direction, data.Knockback));
                    GameAudio.Play(data.HitSound, hit.point);
                }
            }

            tracer.Show(muzzle.position, end);
        }

        private void FinishReload()
        {
            int loaded = Mathf.Min(MagazineSize - Magazine, Reserve);
            Magazine += loaded;
            Reserve -= loaded;
            IsReloading = false;
            GameAudio.Play(data.ReloadDoneSound, transform.position);
            AmmoChanged?.Invoke();
        }
    }
}
