using UnityEngine;

namespace ProjectOaza.Combat
{
    /// <summary>One hit: how much it hurts and where it pushes the victim.</summary>
    public readonly struct DamageInfo
    {
        public DamageInfo(float amount, Vector3 direction, float knockback)
        {
            Amount = amount;
            Direction = direction;
            Knockback = knockback;
        }

        public float Amount { get; }

        /// <summary>Normalized direction from the attacker to the victim.</summary>
        public Vector3 Direction { get; }

        /// <summary>Speed (m/s) the hit adds to the victim.</summary>
        public float Knockback { get; }
    }
}
