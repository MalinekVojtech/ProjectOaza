using ProjectOaza.Core;

namespace ProjectOaza.Items
{
    /// <summary>Gives ammo to every gun the player owns.</summary>
    public sealed class AmmoPickup : Pickup
    {
        protected override void Collect()
        {
            Player.Weapons.AddAmmo(GameManager.Instance.Difficulty.AmmoDropMultiplier);
        }
    }
}
