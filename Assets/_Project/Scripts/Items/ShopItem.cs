using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Items
{
    /// <summary>One thing for sale. Subclasses decide what the player gets.</summary>
    public abstract class ShopItem : ScriptableObject
    {
        [SerializeField] private string displayName = "Item";
        [SerializeField, Min(0)] private int price = 20;

        protected string DisplayName => displayName;

        public virtual string GetLabel(PlayerInventory player)
        {
            return displayName;
        }

        public virtual int GetPrice(PlayerInventory player)
        {
            return price;
        }

        /// <summary>False when the item would be useless right now.</summary>
        public virtual bool IsAvailable(PlayerInventory player)
        {
            return true;
        }

        public void TryBuy(PlayerInventory player)
        {
            if (IsAvailable(player) && player.TrySpendCells(GetPrice(player)))
            {
                Apply(player);
            }
        }

        protected abstract void Apply(PlayerInventory player);
    }
}
