using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Items
{
    /// <summary>One medkit.</summary>
    [CreateAssetMenu(fileName = "ShopMedkit", menuName = "Project Oaza/Shop/Medkit")]
    public sealed class MedkitShopItem : ShopItem
    {
        public override bool IsAvailable(PlayerInventory player)
        {
            return player.Medkits.Count < player.Medkits.MaxCount;
        }

        protected override void Apply(PlayerInventory player)
        {
            player.Medkits.SetCount(player.Medkits.Count + 1);
        }
    }
}
