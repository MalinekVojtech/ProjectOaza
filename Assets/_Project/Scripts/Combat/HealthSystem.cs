using System;
using UnityEngine;

namespace ProjectOaza.Combat
{
    /// <summary>Reusable health for everything that can be damaged.</summary>
    public sealed class HealthSystem : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1f)] private float maxHealth = 100f;

        private IDamageModifier[] modifiers;

        /// <summary>Current health, maximum health.</summary>
        public event Action<float, float> HealthChanged;
        public event Action<DamageInfo> Damaged;
        public event Action Died;

        public float Current { get; private set; }

        /// <summary>How much the last hit really took, after armor and other modifiers.</summary>
        public float LastDamageAmount { get; private set; }
        public float Max => maxHealth;
        public bool IsDead => Current <= 0f;

        private void Awake()
        {
            modifiers = GetComponents<IDamageModifier>();
            Current = maxHealth;
        }

        public void TakeDamage(DamageInfo damage)
        {
            if (IsDead)
            {
                return;
            }

            float amount = damage.Amount;
            foreach (IDamageModifier modifier in modifiers)
            {
                amount *= modifier.GetDamageMultiplier(damage);
            }

            if (amount <= 0f)
            {
                return;
            }

            LastDamageAmount = Mathf.Min(amount, Current);
            SetCurrent(Current - amount);
            Damaged?.Invoke(damage);

            if (IsDead)
            {
                Died?.Invoke();
            }
        }

        public void SetMax(float value)
        {
            maxHealth = value;
            RestoreFull();
        }

        public void RestoreFull()
        {
            SetCurrent(maxHealth);
        }

        public void Heal(float amount)
        {
            if (!IsDead)
            {
                SetCurrent(Current + amount);
            }
        }

        /// <summary>Sets the health directly, without damage events. Used for loading.</summary>
        public void SetCurrent(float value)
        {
            Current = Mathf.Clamp(value, 0f, maxHealth);
            HealthChanged?.Invoke(Current, maxHealth);
        }
    }
}
