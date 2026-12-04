using System;
using ProjectOaza.Combat;
using UnityEngine;

namespace ProjectOaza.Player
{
    /// <summary>Medkits the player carries and uses when needed.</summary>
    [RequireComponent(typeof(PlayerInputReader), typeof(HealthSystem))]
    public sealed class PlayerMedkits : MonoBehaviour
    {
        [SerializeField, Min(0)] private int startCount = 1;
        [SerializeField, Min(1)] private int maxCount = 2;
        [SerializeField, Min(1f)] private float healAmount = 50f;

        private PlayerInputReader input;
        private HealthSystem health;

        public event Action<int> CountChanged;

        public int Count { get; private set; }
        public int MaxCount => maxCount;

        private void Awake()
        {
            input = GetComponent<PlayerInputReader>();
            health = GetComponent<HealthSystem>();
            Count = startCount;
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
            Count = Mathf.Clamp(value, 0, maxCount);
            CountChanged?.Invoke(Count);
        }

        private void TryUse()
        {
            if (Count > 0 && !health.IsDead && health.Current < health.Max)
            {
                health.Heal(healAmount);
                SetCount(Count - 1);
            }
        }
    }
}
