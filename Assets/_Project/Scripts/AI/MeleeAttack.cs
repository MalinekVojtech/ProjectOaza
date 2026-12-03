using ProjectOaza.Combat;
using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>Hits the player if they are still close and in front.</summary>
    public sealed class MeleeAttack : EnemyAttack
    {
        private const float ReachTolerance = 0.4f;
        private const float HalfAngle = 70f;

        public override void Execute()
        {
            Vector3 toTarget = Enemy.ToTarget;
            if (toTarget.magnitude > Enemy.Data.AttackRange + ReachTolerance
                || Vector3.Angle(transform.forward, toTarget) > HalfAngle)
            {
                return;
            }

            Enemy.Target.TakeDamage(
                new DamageInfo(Enemy.Data.AttackDamage, toTarget.normalized, Enemy.Data.AttackKnockback));
        }
    }
}
