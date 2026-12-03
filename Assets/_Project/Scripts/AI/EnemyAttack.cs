using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>What an enemy does when it attacks. One subclass per attack type.</summary>
    [RequireComponent(typeof(Enemy))]
    public abstract class EnemyAttack : MonoBehaviour
    {
        protected Enemy Enemy { get; private set; }

        protected virtual void Awake()
        {
            Enemy = GetComponent<Enemy>();
        }

        public virtual bool CanReachTarget()
        {
            return Enemy.ToTarget.magnitude <= Enemy.Data.AttackRange;
        }

        public virtual void BeginWindup()
        {
        }

        /// <summary>Called when the attack ends, even if it was interrupted.</summary>
        public virtual void EndWindup()
        {
        }

        public abstract void Execute();
    }
}
