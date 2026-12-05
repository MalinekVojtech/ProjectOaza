using ProjectOaza.Combat;
using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Items
{
    /// <summary>Sells a weapon. Stays in the shop marked as owned once the player has it.</summary>
    [CreateAssetMenu(fileName = "ShopWeapon", menuName = "Project Oaza/Shop/Weapon")]
    public sealed class WeaponShopItem : ShopItem
    {
        [SerializeField] private WeaponData weapon;

        public override bool IsAvailable(PlayerInventory player)
        {
            return !player.Weapons.Owns(weapon);
        }

        public override string GetStock(PlayerInventory player)
        {
            return $"Key {weapon.Slot}";
        }

        public override string GetPreview(PlayerInventory player)
        {
            return $"Damage {weapon.Damage:0}   Reach {weapon.Range:0.#} m   {1f / weapon.AttackInterval:0.#} hits/s";
        }

        public override string GetUnavailableReason(PlayerInventory player)
        {
            return "Owned";
        }

        protected override void Apply(PlayerInventory player)
        {
            player.Weapons.Unlock(weapon);
        }
    }
}
