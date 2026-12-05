using ProjectOaza.Combat;
using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>Reduces damage from the front. Attack from behind or stagger the enemy to get through.</summary>
    [RequireComponent(typeof(Enemy))]
    public sealed class FrontalArmor : MonoBehaviour, IDamageModifier
    {
        private const float HalfAngle = 70f;

        [Tooltip("Bullets bouncing off the armor.")]
        [SerializeField] private SoundData blockSound;

        private Enemy enemy;

        private void Awake()
        {
            enemy = GetComponent<Enemy>();
        }

        public float GetDamageMultiplier(DamageInfo damage)
        {
            bool isFromFront = Vector3.Angle(transform.forward, -damage.Direction) <= HalfAngle;
            if (!isFromFront || enemy.IsStaggered)
            {
                return 1f;
            }

            GameAudio.Play(blockSound, transform.position + Vector3.up * 1.2f);
            return enemy.Data.FrontalDamageMultiplier;
        }
    }
}
