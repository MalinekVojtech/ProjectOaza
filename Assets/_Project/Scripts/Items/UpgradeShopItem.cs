using ProjectOaza.Combat;
using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Items
{
    /// <summary>Permanently improves the weapon in the player's hands. Every level costs more.</summary>
    [CreateAssetMenu(fileName = "ShopUpgrade", menuName = "Project Oaza/Shop/Weapon Upgrade")]
    public sealed class UpgradeShopItem : ShopItem
    {
        [SerializeField] private WeaponStat stat;

        public override string GetLabel(PlayerInventory player)
        {
            Weapon weapon = player.Weapons.Current;
            return $"{weapon.Data.DisplayName}: {DisplayName} (level {weapon.GetLevel(stat)})";
        }

        public override int GetPrice(PlayerInventory player)
        {
            return base.GetPrice(player) * (player.Weapons.Current.GetLevel(stat) + 1);
        }

        public override bool IsAvailable(PlayerInventory player)
        {
            return player.Weapons.Current.CanUpgrade(stat);
        }

        protected override void Apply(PlayerInventory player)
        {
            player.Weapons.Current.Upgrade(stat);
        }
    }
}
