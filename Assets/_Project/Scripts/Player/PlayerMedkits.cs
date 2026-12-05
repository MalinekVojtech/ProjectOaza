using System;
using ProjectOaza.Combat;
using UnityEngine;
using UnityEngine.Serialization;

namespace ProjectOaza.Player
{
    /// <summary>Medkits the player carries and uses when needed. A bigger pouch can be bought in the shop.</summary>
    [RequireComponent(typeof(PlayerInputReader), typeof(HealthSystem))]
    public sealed class PlayerMedkits : MonoBehaviour
    {
        [SerializeField, Min(0)] private int startCount = 1;
        [Tooltip("How many fit in the pouch before any upgrade.")]
        [FormerlySerializedAs("maxCount")]
        [SerializeField, Min(1)] private int baseMaxCount = 1;
        [Tooltip("How many extra slots the shop can add.")]
        [SerializeField, Min(0)] private int maxBonus = 1;
        [SerializeField, Min(1f)] private float healAmount = 50f;

        private PlayerInputReader input;
        private HealthSystem health;

        public event Action<int> CountChanged;

        /// <summary>A medkit has just been used.</summary>
        public event Action Used;

        public int Count { get; private set; }
        public int Bonus { get; private set; }
        public int MaxBonus => maxBonus;
        public int MaxCount => baseMaxCount + Bonus;
        public float HealAmount => healAmount;

        private void Awake()
        {
            input = GetComponent<PlayerInputReader>();
            health = GetComponent<HealthSystem>();
            Count = Mathf.Min(startCount, MaxCount);
        }

        private void OnEnable()
        {
            input.HealPressed += TryUse;
        }

        private void OnDisable()
        {
            input.HealPressed -= TryUse;
        }

        public void SetCount(int value)
        {
            Count = Mathf.Clamp(value, 0, MaxCount);
            CountChanged?.Invoke(Count);
        }

        /// <summary>Extra pouch slots, from 0 to <see cref="MaxBonus"/>.</summary>
        public void SetBonus(int value)
        {
            Bonus = Mathf.Clamp(value, 0, maxBonus);
            CountChanged?.Invoke(Count);
        }

        private void TryUse()
        {
            if (Count > 0 && !health.IsDead && health.Current < health.Max)
            {
                health.Heal(healAmount);
                SetCount(Count - 1);
                Used?.Invoke();
            }
        }
    }
}
