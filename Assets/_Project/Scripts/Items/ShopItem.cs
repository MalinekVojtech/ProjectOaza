using ProjectOaza.Core;
using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Items
{
    /// <summary>One thing for sale. Subclasses decide what the player gets.</summary>
    public abstract class ShopItem : ScriptableObject
    {
        [SerializeField] private string displayName = "Item";
        [SerializeField, Min(0)] private int price = 20;

        [Header("Shop screen")]
        [SerializeField] private ShopCategory category;
        [SerializeField] private Sprite icon;
        [SerializeField, TextArea(2, 5)] private string description;

        public ShopCategory Category => category;
        public Sprite Icon => icon;
        public string Description => description;
        protected string DisplayName => displayName;

        public virtual string GetLabel(PlayerInventory player)
        {
            return displayName;
        }

        public virtual int GetPrice(PlayerInventory player)
        {
            return Mathf.RoundToInt(price * GameManager.Instance.Difficulty.ShopPriceMultiplier);
        }

        /// <summary>False when the item would be useless right now.</summary>
        public virtual bool IsAvailable(PlayerInventory player)
        {
            return true;
        }

        /// <summary>Hidden items do not appear in the shop at all, for example ammo for a gun the player lacks.</summary>
        public virtual bool IsVisible(PlayerInventory player)
        {
            return true;
        }

        /// <summary>Short state shown on the card, such as "1 / 2". Empty when there is nothing to say.</summary>
        public virtual string GetStock(PlayerInventory player)
        {
            return string.Empty;
        }

        /// <summary>What changes after buying, such as "Damage 26 > 31". Empty when there is nothing to compare.</summary>
        public virtual string GetPreview(PlayerInventory player)
        {
            return string.Empty;
        }

        /// <summary>Why the item cannot be bought, shown instead of the price.</summary>
        public virtual string GetUnavailableReason(PlayerInventory player)
        {
            return "Full";
        }

        public bool TryBuy(PlayerInventory player)
        {
            if (IsAvailable(player) && player.TrySpendCells(GetPrice(player)))
            {
                Apply(player);
                return true;
            }

            return false;
        }

        protected abstract void Apply(PlayerInventory player);
    }
}
