using UnityEngine;

namespace ProjectOaza.Player
{
    /// <summary>One perk the player can pick after a boss. Its strength is tuned here.</summary>
    [CreateAssetMenu(fileName = "Perk", menuName = "Project Oaza/Perk")]
    public sealed class PerkData : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField, TextArea(2, 4)] private string description;
        [SerializeField] private Color color = Color.white;
        [SerializeField] private PerkEffect effect;
        [Tooltip("Per pick. Percent effects use 0.2 for 20 %. Health is in points.")]
        [SerializeField] private float value = 0.2f;
        [Tooltip("How many times it can be picked.")]
        [SerializeField, Min(1)] private int maxStacks = 1;
        [Tooltip("Offered only after this perk is taken.")]
        [SerializeField] private PerkData requires;
        [Tooltip("Shown first when the player has not taken it yet.")]
        [SerializeField] private bool isOfferedFirst;
        [Tooltip("Shown once after picking it, to explain the controls.")]
        [SerializeField, TextArea] private string hint;

        public string DisplayName => displayName;
        public string Description => description;
        public Color Color => color;
        public PerkEffect Effect => effect;
        public float Value => value;
        public int MaxStacks => maxStacks;
        public PerkData Requires => requires;
        public bool IsOfferedFirst => isOfferedFirst;
        public string Hint => hint;
    }
}
