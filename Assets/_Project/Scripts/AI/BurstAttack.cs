using ProjectOaza.Combat;
using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>Fires several bullets in a row, slightly spread.</summary>
    public sealed class BurstAttack : SpecialAttack
    {
        [SerializeField] private Projectile projectilePrefab;
        [SerializeField] private ParticleSystem muzzleFlash;
        [Tooltip("Solid objects that block the view.")]
        [SerializeField] private LayerMask obstacleMask = 1;

        private int remainingShots;
        private float timer;

        public override float Duration => base.Duration + Data.Count * Data.Interval;

        public override bool CanReachTarget()
        {
            return base.CanReachTarget() && CanSeeTarget(obstacleMask);
        }

        public override void Execute()
        {
            remainingShots = Data.Count;
            timer = 0f;
        }

        public override void Continue()
        {
            if (remainingShots <= 0)
            {
                return;
            }

            Enemy.FaceTarget();
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                timer += Data.Interval;
                remainingShots--;
                Shoot();
            }
        }

        /// <summary>Every bullet plays the sound, not only the first one.</summary>
        public override SoundData ExecuteSound => null;

        private void Shoot()
        {
            muzzleFlash.Play();
            GameAudio.Play(Data.ExecuteSound, AimOrigin);

            float angle = Random.Range(-0.5f, 0.5f) * Data.Spread;
            Vector3 direction = Quaternion.Euler(0f, angle, 0f) * Enemy.ToTarget.normalized;
            DamageInfo damage = new DamageInfo(Enemy.ScaleDamage(Data.Damage), direction, Data.Knockback);
            Projectile projectile = Instantiate(projectilePrefab, AimOrigin, Quaternion.LookRotation(direction));
            projectile.Launch(damage, Data.ProjectileSpeed);
        }
    }
}
