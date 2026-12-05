using ProjectOaza.Combat;
using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>Shoots a visible projectile the player can dodge.</summary>
    public sealed class RangedAttack : EnemyAttack
    {
        [SerializeField] private Projectile projectilePrefab;
        [SerializeField] private ParticleSystem muzzleFlash;
        [SerializeField] private SoundData fireSound;
        [Tooltip("Solid objects that block the view.")]
        [SerializeField] private LayerMask obstacleMask = 1;

        public override bool CanReachTarget()
        {
            return base.CanReachTarget() && CanSeeTarget(obstacleMask);
        }

        public override SoundData ExecuteSound => fireSound;

        public override void Execute()
        {
            muzzleFlash.Play();

            Vector3 direction = Enemy.ToTarget.normalized;
            DamageInfo damage = new DamageInfo(Enemy.AttackDamage, direction, Enemy.Data.AttackKnockback);
            Projectile projectile = Instantiate(projectilePrefab, AimOrigin, Quaternion.LookRotation(direction));
            projectile.Launch(damage, Enemy.Data.ProjectileSpeed);
        }
    }
}
