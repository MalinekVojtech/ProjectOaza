using UnityEngine;

namespace ProjectOaza.Combat
{
    /// <summary>Balance values shared by all weapons.</summary>
    public abstract class WeaponData : ScriptableObject
    {
        [SerializeField] private string displayName = "Weapon";
        [SerializeField, Min(0f)] private float damage = 20f;
        [SerializeField, Min(0f)] private float range = 20f;
        [SerializeField, Min(0f)] private float knockback = 2f;
        [Tooltip("Seconds between two attacks.")]
        [SerializeField, Min(0.02f)] private float attackInterval = 0.2f;
        [Tooltip("Keeps attacking while the button is held.")]
        [SerializeField] private bool isAutomatic;

        public string DisplayName => displayName;
        public float Damage => damage;
        public float Range => range;
        public float Knockback => knockback;
        public float AttackInterval => attackInterval;
        public bool IsAutomatic => isAutomatic;
    }
}
