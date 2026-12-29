using ProjectOaza.Combat;
using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Items
{
    /// <summary>Ammo for one gun only. Shown only once the player owns that gun.</summary>
    [CreateAssetMenu(fileName = "ShopGunAmmo", menuName = "Project Oaza/Shop/Gun Ammo")]
    public sealed class GunAmmoShopItem : ShopItem
    {
        [SerializeField] private RangedWeaponData gun;
        [SerializeField, Min(1)] private int boxes = 2;

        private int Amount => gun.AmmoPerBox * boxes;

        public override bool IsVisible(PlayerInventory player)
        {
            return player.Weapons.Owns(gun);
        }

        public override bool IsAvailable(PlayerInventory player)
        {
            return player.Weapons.Owns(gun) && !Find(player).IsAmmoFull;
        }

        public override string GetLabel(PlayerInventory player)
        {
            return $"{DisplayName} +{Amount}";
        }

        public override string GetStock(PlayerInventory player)
        {
            RangedWeapon weapon = Find(player);
            return $"{weapon.Reserve} / {weapon.MaxReserve}";
        }

        public override string GetPreview(PlayerInventory player)
        {
            RangedWeapon weapon = Find(player);
            return weapon.IsAmmoFull
                ? $"Spare rounds  {weapon.Reserve}"
                : $"Spare rounds  {weapon.Reserve} > {weapon.GetReserveAfter(Amount)}";
        }

        public override string GetUnavailableReason(PlayerInventory player)
        {
            return player.Weapons.Owns(gun) ? "Full" : "No gun";
        }

        protected override void Apply(PlayerInventory player)
        {
            RangedWeapon weapon = Find(player);
            for (int i = 0; i < boxes; i++)
            {
                weapon.AddAmmo(1f);
            }
        }

        private RangedWeapon Find(PlayerInventory player)
        {
            return (RangedWeapon)player.Weapons.Find(gun);
        }
    }
}
