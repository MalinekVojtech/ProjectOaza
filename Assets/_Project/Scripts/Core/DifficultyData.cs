using UnityEngine;

namespace ProjectOaza.Core
{
    /// <summary>Multipliers of one difficulty mode.</summary>
    [CreateAssetMenu(fileName = "Difficulty", menuName = "Project Oaza/Difficulty")]
    public sealed class DifficultyData : ScriptableObject
    {
        [SerializeField] private string displayName = "Survivor";
        [SerializeField] private string description = "The way it was meant to be.";
        [SerializeField, Min(0f)] private float ammoDropMultiplier = 1f;
        [SerializeField, Min(0f)] private float enemyDamageMultiplier = 1f;
        [SerializeField, Min(0.1f)] private float enemySpeedMultiplier = 1f;
        [Tooltip("How many enemies the spawners create. 1.25 = 25 % more.")]
        [SerializeField, Min(0f)] private float enemyCountMultiplier = 1f;
        [Tooltip("Multiplies every price in the shop.")]
        [SerializeField, Min(0f)] private float shopPriceMultiplier = 1f;
        [Tooltip("Part of the cells collected since the last save that is lost on death. 0.3 = 30 %.")]
        [SerializeField, Range(0f, 1f)] private float cellLossOnDeath;

        public string DisplayName => displayName;
        public string Description => description;
        public float AmmoDropMultiplier => ammoDropMultiplier;
        public float EnemyDamageMultiplier => enemyDamageMultiplier;
        public float EnemySpeedMultiplier => enemySpeedMultiplier;
        public float EnemyCountMultiplier => enemyCountMultiplier;
        public float ShopPriceMultiplier => shopPriceMultiplier;
        public float CellLossOnDeath => cellLossOnDeath;
    }
}
