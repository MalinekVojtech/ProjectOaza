using ProjectOaza.Items;
using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>How a rare, glowing elite variant of a common enemy differs from the normal one.</summary>
    [CreateAssetMenu(fileName = "EliteData", menuName = "Project Oaza/Elite")]
    public sealed class EliteData : ScriptableObject
    {
        [Header("Chance")]
        [Tooltip("Chance that an enemy turns out to be an elite. 0.07 = 7 %.")]
        [SerializeField, Range(0f, 1f)] private float chance = 0.07f;
        [Tooltip("The chance is multiplied by this at night.")]
        [SerializeField, Min(1f)] private float nightChanceMultiplier = 2.5f;

        [Header("Strength")]
        [SerializeField, Min(1f)] private float healthMultiplier = 2.5f;
        [SerializeField, Min(1f)] private float damageMultiplier = 1.3f;
        [SerializeField, Min(0.1f)] private float speedMultiplier = 1.1f;
        [SerializeField, Min(1f)] private float sizeMultiplier = 1.2f;

        [Header("Look")]
        [Tooltip("Multiplies the colors of the model.")]
        [SerializeField] private Color tint = new Color(1f, 0.85f, 0.7f);
        [ColorUsage(false, true)]
        [SerializeField] private Color glow = new Color(0.9f, 0.35f, 0.05f);
        [Tooltip("Particles and a light added to the enemy.")]
        [SerializeField] private GameObject auraPrefab;

        [Header("Reward")]
        [Tooltip("Dropped on top of the normal loot.")]
        [SerializeField] private LootTable bonusLoot;

        public float Chance => chance;
        public float NightChanceMultiplier => nightChanceMultiplier;
        public float HealthMultiplier => healthMultiplier;
        public float DamageMultiplier => damageMultiplier;
        public float SpeedMultiplier => speedMultiplier;
        public float SizeMultiplier => sizeMultiplier;
        public Color Tint => tint;
        public Color Glow => glow;
        public GameObject AuraPrefab => auraPrefab;
        public LootTable BonusLoot => bonusLoot;
    }
}
