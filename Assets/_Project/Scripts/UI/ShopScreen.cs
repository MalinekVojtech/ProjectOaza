using System.Collections.Generic;
using ProjectOaza.Core;
using ProjectOaza.Items;
using ProjectOaza.Player;
using ProjectOaza.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ProjectOaza.UI
{
    /// <summary>Shows the goods of a shop terminal and pauses the game while open.</summary>
    public sealed class ShopScreen : MonoBehaviour
    {
        [SerializeField] private ShopTerminal terminal;
        [SerializeField] private GameObject panel;
        [SerializeField] private Transform itemList;
        [SerializeField] private ListButton itemButtonPrefab;
        [SerializeField] private TMP_Text cellsText;
        [SerializeField] private Button nextWeaponButton;
        [SerializeField] private Button closeButton;

        private readonly List<ListButton> itemButtons = new List<ListButton>();
        private GameInputActions actions;
        private PlayerInventory player;

        private void Awake()
        {
            actions = new GameInputActions();
            actions.UI.Cancel.performed += OnCancel;
            terminal.Opened += Open;
            nextWeaponButton.onClick.AddListener(ShowNextWeapon);
            closeButton.onClick.AddListener(Close);

            foreach (ShopItem item in terminal.Items)
            {
                ListButton button = Instantiate(itemButtonPrefab, itemList);
                button.Clicked += () => Buy(item);
                itemButtons.Add(button);
            }
        }

        private void OnDestroy()
        {
            terminal.Opened -= Open;
            actions.UI.Cancel.performed -= OnCancel;
            actions.Dispose();
        }

        private void Open(PlayerInventory customer)
        {
            player = customer;
            SetOpen(true);
            Refresh();
        }

        private void Close()
        {
            SetOpen(false);
        }

        private void SetOpen(bool isOpen)
        {
            panel.SetActive(isOpen);
            Time.timeScale = isOpen ? 0f : 1f;
            player.GetComponent<PlayerInputReader>().enabled = !isOpen;

            if (isOpen)
            {
                actions.UI.Cancel.Enable();
            }
            else
            {
                actions.UI.Cancel.Disable();
            }
        }

        private void OnCancel(InputAction.CallbackContext context)
        {
            Close();
        }

        private void Buy(ShopItem item)
        {
            item.TryBuy(player);
            Refresh();
        }

        private void ShowNextWeapon()
        {
            player.Weapons.EquipNext();
            Refresh();
        }

        private void Refresh()
        {
            cellsText.text = player.Cells.ToString();

            for (int i = 0; i < itemButtons.Count; i++)
            {
                ShopItem item = terminal.Items[i];
                int price = item.GetPrice(player);
                bool isAvailable = item.IsAvailable(player);
                itemButtons[i].Show(
                    item.GetLabel(player), isAvailable ? $"{price} cells" : "-", isAvailable && player.Cells >= price);
            }
        }
    }
}
