using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Items
{
    /// <summary>One ammo box for every owned gun.</summary>
    [CreateAssetMenu(fileName = "ShopAmmo", menuName = "Project Oaza/Shop/Ammo")]
    public sealed class AmmoShopItem : ShopItem
    {
        protected override void Apply(PlayerInventory player)
        {
            player.Weapons.AddAmmo(1f);
        }
    }
}
