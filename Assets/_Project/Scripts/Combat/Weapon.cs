using UnityEngine;

namespace ProjectOaza.Combat
{
    /// <summary>Base of all weapons. Handles the attack rate, subclasses handle the attack itself.</summary>
    public abstract class Weapon : MonoBehaviour
    {
        [Tooltip("Everything the attack can hit, including walls.")]
        [SerializeField] private LayerMask hitMask = ~0;

        [Header("Hands")]
        [SerializeField] private Transform rightHandGrip;
        [SerializeField] private Transform leftHandGrip;

        private float nextAttackTime;

        public abstract WeaponData Data { get; }
        public Transform RightHandGrip => rightHandGrip;
        public Transform LeftHandGrip => leftHandGrip;
        protected LayerMask HitMask => hitMask;

        public void TryAttack(Vector3 origin, Vector3 direction)
        {
            if (Time.time < nextAttackTime || !PrepareAttack())
            {
                return;
            }

            nextAttackTime = Time.time + Data.AttackInterval;
            Attack(origin, direction);
        }

        /// <summary>Returns false when the weapon cannot attack right now (for example, no ammo).</summary>
        protected virtual bool PrepareAttack()
        {
            return true;
        }

        protected abstract void Attack(Vector3 origin, Vector3 direction);
    }
}
