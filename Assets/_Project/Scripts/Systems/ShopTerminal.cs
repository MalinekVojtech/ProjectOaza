using System;
using System.Collections.Generic;
using ProjectOaza.Items;
using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>Vending machine. The shop screen listens to it.</summary>
    public sealed class ShopTerminal : MonoBehaviour, IInteractable
    {
        [SerializeField] private ShopItem[] items;

        public event Action<PlayerInventory> Opened;

        public IReadOnlyList<ShopItem> Items => items;
        public string Prompt => "Open shop";

        public void Interact(PlayerInventory player)
        {
            Opened?.Invoke(player);
        }
    }
}
