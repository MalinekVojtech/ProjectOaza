using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Items
{
    /// <summary>One grenade.</summary>
    [CreateAssetMenu(fileName = "ShopGrenade", menuName = "Project Oaza/Shop/Grenade")]
    public sealed class GrenadeShopItem : ShopItem
    {
        public override bool IsAvailable(PlayerInventory player)
        {
            return player.Grenades.Count < player.Grenades.MaxCount;
        }

        protected override void Apply(PlayerInventory player)
        {
            player.Grenades.SetCount(player.Grenades.Count + 1);
        }
    }
}
