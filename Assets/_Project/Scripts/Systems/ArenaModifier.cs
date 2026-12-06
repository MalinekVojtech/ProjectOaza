using ProjectOaza.AI;
using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>A twist for one arena wave, such as runners only or a sudden blackout.</summary>
    [CreateAssetMenu(fileName = "ArenaModifier", menuName = "Project Oaza/Arena Modifier")]
    public sealed class ArenaModifier : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField, TextArea] private string description;
        [SerializeField] private Color color = new Color(0.98f, 0.85f, 0.3f);

        [Header("Wave")]
        [Tooltip("Only these come. Empty keeps the normal mix.")]
        [SerializeField] private Enemy[] onlyEnemies;
        [SerializeField, Min(0.1f)] private float countMultiplier = 1f;
        [Tooltip("Chance of an elite. Below zero keeps the normal chance.")]
        [SerializeField, Range(-1f, 1f)] private float eliteChance = -1f;
        [Tooltip("Turns the clock to this hour when the wave starts, for example 0 for a dark night. Below zero leaves it.")]
        [SerializeField, Range(-1f, 24f)] private float setHour = -1f;

        public string DisplayName => displayName;
        public string Description => description;
        public Color Color => color;
        public float CountMultiplier => countMultiplier;
        public float EliteChance => eliteChance;
        public float SetHour => setHour;

        /// <summary>A random enemy of the modifier, or null for the normal mix.</summary>
        public Enemy PickEnemy()
        {
            return onlyEnemies.Length > 0 ? onlyEnemies[Random.Range(0, onlyEnemies.Length)] : null;
        }
    }
}
