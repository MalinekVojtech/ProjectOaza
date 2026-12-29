using ProjectOaza.Core;
using ProjectOaza.Player;

namespace ProjectOaza.Items
{
    /// <summary>Gives ammo to every gun the player owns. Stays on the ground while all of them are full.</summary>
    public sealed class AmmoPickup : Pickup
    {
        protected override bool CanCollect()
        {
            return Player.Weapons.CanTakeAmmo();
        }

        protected override void Collect()
        {
            PlayerPerks perks = Player.GetComponent<PlayerPerks>();
            float perkBonus = perks != null ? perks.AmmoFindMultiplier : 1f;
            Player.Weapons.AddAmmo(GameManager.Instance.Difficulty.AmmoDropMultiplier * perkBonus);
        }
    }
}
