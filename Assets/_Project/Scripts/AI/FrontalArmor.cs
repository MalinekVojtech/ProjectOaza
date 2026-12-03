using ProjectOaza.Combat;
using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>Reduces damage from the front. Attack from behind or stagger the enemy to get through.</summary>
    [RequireComponent(typeof(Enemy))]
    public sealed class FrontalArmor : MonoBehaviour, IDamageModifier
    {
        private const float HalfAngle = 70f;

        private Enemy enemy;

        private void Awake()
        {
            enemy = GetComponent<Enemy>();
        }

        public float GetDamageMultiplier(DamageInfo damage)
        {
            bool isFromFront = Vector3.Angle(transform.forward, -damage.Direction) <= HalfAngle;
            return isFromFront && !enemy.IsStaggered ? enemy.Data.FrontalDamageMultiplier : 1f;
        }
    }
}
