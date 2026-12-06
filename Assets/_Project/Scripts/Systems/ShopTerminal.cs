using System;
using System.Collections.Generic;
using ProjectOaza.Items;
using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>
    /// Boris' supply terminal. In the village Boris stands next to it; everywhere else he is reached over
    /// the radio and sends the goods to the bunker. The shop screen listens to it.
    /// </summary>
    public sealed class ShopTerminal : MonoBehaviour, IInteractable
    {
        [SerializeField] private ShopItem[] items;

        [Tooltip("On when Boris is not here in person and the player calls him over the radio.")]
        [SerializeField] private bool isRadio = true;
        [Tooltip("Shown only for the radio version.")]
        [SerializeField] private GameObject radioProp;
        [Tooltip("Arena only: the shop opens just in the breaks between waves.")]
        [SerializeField] private ArenaDirector arena;

        public event Action<PlayerInventory> Opened;

        public IReadOnlyList<ShopItem> Items => items;
        public bool IsRadio => isRadio;
        public string Prompt => IsClosed ? "Boris opens between waves" : isRadio ? "Radio Boris" : "Open shop";

        private bool IsClosed => arena != null && !arena.IsBreak;

        private void Awake()
        {
            if (radioProp != null)
            {
                radioProp.SetActive(isRadio);
            }
        }

        public void Interact(PlayerInventory player)
        {
            if (!IsClosed)
            {
                Opened?.Invoke(player);
            }
        }
    }
}
