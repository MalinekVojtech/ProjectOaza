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

        public override int GetPrice(PlayerInventory player)
        {
            return base.GetPrice(player) * (player.Weapons.Current.GetLevel(stat) + 1);
        }

        public override bool IsAvailable(PlayerInventory player)
        {
            return player.Weapons.Current.CanUpgrade(stat);
        }

        /// <summary>Melee weapons use no ammo, so those upgrades are not offered for them.</summary>
        public override bool IsVisible(PlayerInventory player)
        {
            return stat == WeaponStat.Damage || player.Weapons.Current is RangedWeapon;
        }

        public override string GetStock(PlayerInventory player)
        {
            Weapon weapon = player.Weapons.Current;
            return $"Level {weapon.GetLevel(stat)} / {weapon.GetMaxLevel(stat)}";
        }

        public override string GetPreview(PlayerInventory player)
        {
            Weapon weapon = player.Weapons.Current;
            int level = weapon.GetLevel(stat);
            bool canUpgrade = weapon.CanUpgrade(stat);
            float now = weapon.GetMultiplierAt(level);
            float next = weapon.GetMultiplierAt(level + 1);

            switch (stat)
            {
                case WeaponStat.MagazineSize:
                    int magazine = ((RangedWeaponData)weapon.Data).MagazineSize;
                    return Compare("Magazine", $"{Mathf.RoundToInt(magazine * now)}",
                        $"{Mathf.RoundToInt(magazine * next)}", canUpgrade);
                case WeaponStat.ReloadSpeed:
                    float reload = ((RangedWeaponData)weapon.Data).ReloadTime / ((RangedWeapon)weapon).PerkReloadSpeed;
                    return Compare("Reload", $"{reload / now:0.0#} s", $"{reload / next:0.0#} s", canUpgrade);
                case WeaponStat.AmmoCapacity:
                    RangedWeapon gun = (RangedWeapon)weapon;
                    return Compare("Spare rounds", $"{gun.GetMaxReserveAt(level)}",
                        $"{gun.GetMaxReserveAt(level + 1)}", canUpgrade);
                default:
                    float damage = weapon.Data.Damage * weapon.PerkDamageMultiplier;
                    return Compare("Damage", $"{damage * now:0}", $"{damage * next:0}", canUpgrade);
            }
        }

        public override string GetUnavailableReason(PlayerInventory player)
        {
            return "Max level";
        }

        protected override void Apply(PlayerInventory player)
        {
            player.Weapons.Current.Upgrade(stat);
        }

        private static string Compare(string name, string now, string next, bool canUpgrade)
        {
            return canUpgrade ? $"{name}  {now} > {next}" : $"{name}  {now}";
        }
    }
}
