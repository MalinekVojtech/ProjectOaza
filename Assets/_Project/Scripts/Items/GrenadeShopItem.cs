using ProjectOaza.Combat;
using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Items
{
    /// <summary>One grenade or molotov.</summary>
    [CreateAssetMenu(fileName = "ShopGrenade", menuName = "Project Oaza/Shop/Grenade")]
    public sealed class GrenadeShopItem : ShopItem
    {
        [SerializeField] private GrenadeData type;

        public override bool IsAvailable(PlayerInventory player)
        {
            return player.Grenades.CanAdd(type);
        }

        public override string GetStock(PlayerInventory player)
        {
            return $"{player.Grenades.GetCount(type)} / {player.Grenades.GetMaxCount(type)}";
        }

        public override string GetUnavailableReason(PlayerInventory player)
        {
            return "Full";
        }

        protected override void Apply(PlayerInventory player)
        {
            player.Grenades.SetCount(type, player.Grenades.GetCount(type) + 1);
        }
    }
}
