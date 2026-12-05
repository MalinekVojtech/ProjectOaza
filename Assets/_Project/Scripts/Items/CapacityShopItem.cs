using ProjectOaza.Combat;
using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Items
{
    /// <summary>A bigger pouch: one more medkit or grenade the player can carry. Every level costs more.</summary>
    [CreateAssetMenu(fileName = "ShopCapacity", menuName = "Project Oaza/Shop/Capacity")]
    public sealed class CapacityShopItem : ShopItem
    {
        [Tooltip("Leave empty for the medkit pouch.")]
        [SerializeField] private GrenadeData grenade;

        public override int GetPrice(PlayerInventory player)
        {
            return base.GetPrice(player) * (GetBonus(player) + 1);
        }

        public override bool IsAvailable(PlayerInventory player)
        {
            return GetBonus(player) < GetMaxBonus(player);
        }

        public override string GetStock(PlayerInventory player)
        {
            return $"Level {GetBonus(player)} / {GetMaxBonus(player)}";
        }

        public override string GetPreview(PlayerInventory player)
        {
            int max = GetMaxCount(player);
            return IsAvailable(player) ? $"Carry {max} > {max + 1}" : $"Carry {max}";
        }

        public override string GetUnavailableReason(PlayerInventory player)
        {
            return "Max level";
        }

        protected override void Apply(PlayerInventory player)
        {
            if (grenade == null)
            {
                player.Medkits.SetBonus(player.Medkits.Bonus + 1);
            }
            else
            {
                player.Grenades.SetBonus(grenade, player.Grenades.GetBonus(grenade) + 1);
            }
        }

        private int GetBonus(PlayerInventory player)
        {
            return grenade == null ? player.Medkits.Bonus : player.Grenades.GetBonus(grenade);
        }

        private int GetMaxBonus(PlayerInventory player)
        {
            return grenade == null ? player.Medkits.MaxBonus : grenade.MaxBonus;
        }

        private int GetMaxCount(PlayerInventory player)
        {
            return grenade == null ? player.Medkits.MaxCount : player.Grenades.GetMaxCount(grenade);
        }
    }
}
