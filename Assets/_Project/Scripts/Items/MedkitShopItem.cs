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

        public override string GetStock(PlayerInventory player)
        {
            return $"{player.Medkits.Count} / {player.Medkits.MaxCount}";
        }

        public override string GetPreview(PlayerInventory player)
        {
            return $"Heals {player.Medkits.HealAmount:0} health. Press H to use.";
        }

        public override string GetUnavailableReason(PlayerInventory player)
        {
            return "Pouch full";
        }

        protected override void Apply(PlayerInventory player)
        {
            player.Medkits.SetCount(player.Medkits.Count + 1);
        }
    }
}
