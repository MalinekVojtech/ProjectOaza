using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Items
{
    /// <summary>Heals the player right in the shop.</summary>
    [CreateAssetMenu(fileName = "ShopMedkit", menuName = "Project Oaza/Shop/Medkit")]
    public sealed class MedkitShopItem : ShopItem
    {
        [SerializeField, Min(1f)] private float healAmount = 50f;

        public override bool IsAvailable(PlayerInventory player)
        {
            return player.Health.Current < player.Health.Max;
        }

        protected override void Apply(PlayerInventory player)
        {
            player.Health.Heal(healAmount);
        }
    }
}
