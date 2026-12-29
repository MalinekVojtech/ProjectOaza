using ProjectOaza.Combat;
using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Items
{
    /// <summary>Ammo boxes for every owned gun.</summary>
    [CreateAssetMenu(fileName = "ShopAmmo", menuName = "Project Oaza/Shop/Ammo")]
    public sealed class AmmoShopItem : ShopItem
    {
        [SerializeField, Min(1)] private int boxes = 1;

        public override bool IsAvailable(PlayerInventory player)
        {
            return player.Weapons.CanTakeAmmo();
        }

        public override string GetUnavailableReason(PlayerInventory player)
        {
            return CountGuns(player) > 0 ? "Full" : "No guns";
        }

        public override string GetStock(PlayerInventory player)
        {
            int guns = CountGuns(player);
            return guns == 1 ? "1 gun" : $"{guns} guns";
        }

        public override string GetPreview(PlayerInventory player)
        {
            string preview = string.Empty;
            foreach (Weapon weapon in player.Weapons.All)
            {
                if (weapon is RangedWeapon gun && player.Weapons.Owns(weapon.Data))
                {
                    int amount = ((RangedWeaponData)gun.Data).AmmoPerBox * boxes;
                    preview += $"{gun.Data.DisplayName}  {gun.Reserve} > {gun.GetReserveAfter(amount)} / {gun.MaxReserve}\n";
                }
            }

            return preview.TrimEnd();
        }

        protected override void Apply(PlayerInventory player)
        {
            for (int i = 0; i < boxes; i++)
            {
                player.Weapons.AddAmmo(1f);
            }
        }

        private static int CountGuns(PlayerInventory player)
        {
            int count = 0;
            foreach (Weapon weapon in player.Weapons.All)
            {
                if (weapon is RangedWeapon && player.Weapons.Owns(weapon.Data))
                {
                    count++;
                }
            }

            return count;
        }
    }
}
