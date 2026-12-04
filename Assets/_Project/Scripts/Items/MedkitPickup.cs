using UnityEngine;

namespace ProjectOaza.Items
{
    /// <summary>Heals immediately. Stays on the ground while the player is healthy.</summary>
    public sealed class MedkitPickup : Pickup
    {
        [SerializeField, Min(1f)] private float healAmount = 30f;

        protected override bool CanCollect()
        {
            return Player.Health.Current < Player.Health.Max;
        }

        protected override void Collect()
        {
            Player.Health.Heal(healAmount);
        }
    }
}
