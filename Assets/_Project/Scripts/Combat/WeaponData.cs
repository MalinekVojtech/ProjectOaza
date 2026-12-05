using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.Combat
{
    /// <summary>Balance values shared by all weapons.</summary>
    public abstract class WeaponData : ScriptableObject
    {
        [SerializeField] private string displayName = "Weapon";
        [SerializeField] private Sprite icon;
        [Tooltip("Jack's note about the weapon in the journal.")]
        [SerializeField, TextArea(2, 6)] private string description;
        [Tooltip("Number key that selects this weapon. Weapons with the same key take turns.")]
        [SerializeField, Range(1, 9)] private int slot = 1;
        [SerializeField, Min(0f)] private float damage = 20f;
        [SerializeField, Min(0f)] private float range = 20f;
        [SerializeField, Min(0f)] private float knockback = 2f;
        [Tooltip("Seconds between two attacks.")]
        [SerializeField, Min(0.02f)] private float attackInterval = 0.2f;
        [Tooltip("Keeps attacking while the button is held.")]
        [SerializeField] private bool isAutomatic;

        [Header("Upgrades")]
        [Tooltip("Improvement per upgrade level. 0.2 = 20 %.")]
        [SerializeField, Min(0f)] private float upgradeBonus = 0.2f;
        [SerializeField, Min(0)] private int maxUpgradeLevel = 3;

        [Header("Sound")]
        [Tooltip("A shot or a swing.")]
        [SerializeField] private SoundData attackSound;
        [Tooltip("When the attack hits someone.")]
        [SerializeField] private SoundData hitSound;
        [Tooltip("When the weapon is taken into the hands.")]
        [SerializeField] private SoundData equipSound;

        public SoundData AttackSound => attackSound;
        public SoundData HitSound => hitSound;
        public SoundData EquipSound => equipSound;
        public string DisplayName => displayName;
        public Sprite Icon => icon;
        public string Description => description;
        public int Slot => slot;
        public float Damage => damage;
        public float Range => range;
        public float Knockback => knockback;
        public float AttackInterval => attackInterval;
        public bool IsAutomatic => isAutomatic;
        public float UpgradeBonus => upgradeBonus;
        public int MaxUpgradeLevel => maxUpgradeLevel;
    }
}
