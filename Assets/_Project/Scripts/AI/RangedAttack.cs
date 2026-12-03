using ProjectOaza.Combat;
using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>Shoots a visible projectile the player can dodge.</summary>
    public sealed class RangedAttack : EnemyAttack
    {
        private const float AimHeight = 1.2f;

        [SerializeField] private Projectile projectilePrefab;
        [SerializeField] private ParticleSystem muzzleFlash;
        [Tooltip("Solid objects that block the view.")]
        [SerializeField] private LayerMask obstacleMask = 1;

        private Vector3 AimOrigin => transform.position + Vector3.up * AimHeight;

        public override bool CanReachTarget()
        {
            Vector3 targetPoint = Enemy.Target.transform.position + Vector3.up * AimHeight;
            return base.CanReachTarget()
                   && !Physics.Linecast(AimOrigin, targetPoint, obstacleMask, QueryTriggerInteraction.Ignore);
        }

        public override void Execute()
        {
            muzzleFlash.Play();

            Vector3 direction = Enemy.ToTarget.normalized;
            DamageInfo damage = new DamageInfo(Enemy.Data.AttackDamage, direction, Enemy.Data.AttackKnockback);
            Projectile projectile = Instantiate(projectilePrefab, AimOrigin, Quaternion.LookRotation(direction));
            projectile.Launch(damage, Enemy.Data.ProjectileSpeed);
        }
    }
}
