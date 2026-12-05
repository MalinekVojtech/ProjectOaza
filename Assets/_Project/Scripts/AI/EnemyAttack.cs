using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>What an enemy does when it attacks. One subclass per attack type.</summary>
    [RequireComponent(typeof(Enemy))]
    public abstract class EnemyAttack : MonoBehaviour
    {
        private const float AimHeight = 1.2f;

        protected Enemy Enemy { get; private set; }
        protected Vector3 AimOrigin => transform.position + Vector3.up * AimHeight;

        /// <summary>Warning time before the attack lands.</summary>
        public virtual float Windup => Enemy.Data.AttackWindup;

        /// <summary>Part of the windup during which the enemy keeps turning to the player.</summary>
        public virtual float AimTime => Windup;

        /// <summary>Length of the whole attack including the rest after it.</summary>
        public virtual float Duration => Enemy.Data.AttackDuration;

        /// <summary>Played when the attack starts winding up, such as a roar before a slam.</summary>
        public virtual SoundData WindupSound => null;

        /// <summary>Played the moment the attack lands or fires.</summary>
        public virtual SoundData ExecuteSound => null;

        protected virtual void Awake()
        {
            Enemy = GetComponent<Enemy>();
        }

        public virtual bool CanReachTarget()
        {
            return Enemy.ToTarget.magnitude <= Enemy.Data.AttackRange;
        }

        protected bool CanSeeTarget(LayerMask obstacleMask)
        {
            Vector3 targetPoint = Enemy.Target.transform.position + Vector3.up * AimHeight;
            return !Physics.Linecast(AimOrigin, targetPoint, obstacleMask, QueryTriggerInteraction.Ignore);
        }

        public virtual void BeginWindup()
        {
            Enemy.Animator.PlayAttack(Windup);
        }

        /// <summary>Called when the attack ends, even if it was interrupted.</summary>
        public virtual void EndWindup()
        {
        }

        public abstract void Execute();

        /// <summary>Called every frame after <see cref="Execute"/> until the attack ends.</summary>
        public virtual void Continue()
        {
        }
    }
}
