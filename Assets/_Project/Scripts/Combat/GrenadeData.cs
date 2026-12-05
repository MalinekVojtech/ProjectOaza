using UnityEngine;

namespace ProjectOaza.Combat
{
    /// <summary>Balance values of a grenade.</summary>
    [CreateAssetMenu(fileName = "Grenade", menuName = "Project Oaza/Grenade")]
    public sealed class GrenadeData : ScriptableObject
    {
        [Header("Journal")]
        [SerializeField] private string displayName = "Grenade";
        [SerializeField] private Sprite icon;
        [SerializeField, TextArea(3, 8)] private string description;

        [Header("Explosion")]
        [Tooltip("For a molotov: damage dealt by the fire every tick.")]
        [SerializeField, Min(0f)] private float damage = 120f;
        [SerializeField, Min(0.1f)] private float radius = 4f;
        [SerializeField, Min(0f)] private float knockback = 10f;
        [Tooltip("Seconds between the first impact and the explosion. Zero breaks on impact, like a bottle.")]
        [SerializeField, Min(0f)] private float fuseTime = 0.6f;

        [Header("Throw")]
        [SerializeField, Min(1f)] private float maxRange = 15f;
        [Tooltip("Flight time of the shortest and the longest throw.")]
        [SerializeField] private Vector2 flightTime = new Vector2(0.6f, 1.1f);

        [Header("Inventory")]
        [SerializeField, Min(0)] private int startCount = 1;
        [Tooltip("How many the player can carry before any upgrade.")]
        [SerializeField, Min(1)] private int maxCount = 1;
        [Tooltip("How many extra slots the shop can add. Zero = never more than the base.")]
        [SerializeField, Min(0)] private int maxBonus;

        public string DisplayName => displayName;
        public Sprite Icon => icon;
        public string Description => description;

        public float Damage => damage;
        public float Radius => radius;
        public float Knockback => knockback;
        public float FuseTime => fuseTime;
        public float MaxRange => maxRange;
        public int StartCount => startCount;
        public int MaxCount => maxCount;
        public int MaxBonus => maxBonus;

        /// <summary>Velocity that brings the grenade exactly to the target.</summary>
        public Vector3 GetThrowVelocity(Vector3 from, Vector3 to)
        {
            Vector3 offset = to - from;
            float distance = new Vector2(offset.x, offset.z).magnitude;
            float time = Mathf.Lerp(flightTime.x, flightTime.y, distance / maxRange);

            // Physics moves in fixed steps, so one extra step of gravity has to be compensated.
            return offset / time - Physics.gravity * (0.5f * (time + Time.fixedDeltaTime));
        }
    }
}
