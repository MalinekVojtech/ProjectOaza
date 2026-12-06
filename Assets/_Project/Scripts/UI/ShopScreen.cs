using System.Collections.Generic;
using ProjectOaza.Combat;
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
    /// <summary>
    /// Boris' shop. Items are sorted into tabs and shown as cards; the selected card is described on the right
    /// with what buying it changes. Pauses the game while open.
    /// </summary>
    public sealed class ShopScreen : MonoBehaviour
    {
        private const string SelectedColor = "#9BE564";
        private const float PopupTime = 0.9f;
        private const float PopupRise = 70f;
        private const float CellsPunchTime = 0.3f;

        [SerializeField] private ShopTerminal terminal;
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text cellsText;
        [SerializeField] private TMP_Text quoteText;
        [SerializeField] private Button closeButton;

        [Header("Tabs, in the order of the categories")]
        [SerializeField] private ListButton[] tabs;
        [Tooltip("Shown under the tabs, one line per category. Upgrades show the weapon choice instead.")]
        [SerializeField] private TMP_Text categoryHint;
        [SerializeField] private string[] categoryHints;

        [Header("Cards")]
        [SerializeField] private Transform cardGrid;
        [SerializeField] private ShopCard cardPrefab;
        [SerializeField] private TMP_Text emptyText;

        [Header("Weapon choice for upgrades")]
        [SerializeField] private GameObject weaponBar;
        [SerializeField] private Transform weaponList;
        [SerializeField] private ListButton weaponButtonPrefab;
        [SerializeField, Min(50f)] private float weaponButtonWidth = 220f;

        [Header("Detail")]
        [SerializeField] private Image detailIcon;
        [SerializeField] private TMP_Text detailName;
        [SerializeField] private TMP_Text detailStock;
        [SerializeField] private TMP_Text detailDescription;
        [SerializeField] private TMP_Text detailPreview;
        [SerializeField] private Button buyButton;
        [SerializeField] private TMP_Text buyLabel;

        [Header("Feedback")]
        [SerializeField] private TMP_Text costPopup;
        [SerializeField] private Color affordableColor = new Color(0.61f, 0.9f, 0.39f);
        [SerializeField] private Color tooExpensiveColor = new Color(0.85f, 0.27f, 0.17f);
        [SerializeField] private Color unavailableColor = new Color(0.9f, 0.88f, 0.81f, 0.6f);

        [Header("Sound")]
        [SerializeField] private SoundData openSound;
        [Tooltip("Played instead of the open sound when Boris is on the radio.")]
        [SerializeField] private SoundData radioSound;
        [SerializeField] private SoundData closeSound;
        [SerializeField] private SoundData selectSound;
        [SerializeField] private SoundData buySound;
        [Tooltip("Played on top of the buy sound for weapons, upgrades and bigger pouches.")]
        [SerializeField] private SoundData upgradeSound;
        [SerializeField] private SoundData denySound;

        [Header("Boris")]
        [SerializeField] private string title = "BORIS' SUPPLY";
        [SerializeField] private string radioTitle = "BORIS' SUPPLY DROP";
        [Tooltip("Put in front of every line when Boris talks over the radio.")]
        [SerializeField] private string radioPrefix = "<color=#9BE564>RADIO</color>  ";
        [Tooltip("Radio noise sometimes added to the end of a line.")]
        [SerializeField] private string[] radioStatic = { " ...krrsh...", " ...over." };
        [SerializeField, TextArea] private string[] greetings;
        [Tooltip("Greetings over the radio, used instead of the normal ones.")]
        [SerializeField, TextArea] private string[] radioGreetings;
        [SerializeField, TextArea] private string[] thanks;
        [SerializeField, TextArea] private string[] tooPoor;

        private readonly List<ShopCard> cards = new List<ShopCard>();
        private readonly List<ListButton> weaponButtons = new List<ListButton>();
        private readonly List<WeaponData> weaponChoices = new List<WeaponData>();
        private GameInputActions actions;
        private PlayerInventory player;
        private ShopCategory category;
        private ShopItem selected;
        private bool hasBought;
        private Vector2 popupStart;
        private float popupTimer;
        private float cellsPunchTimer;

        private void Awake()
        {
            actions = new GameInputActions();
            actions.UI.Cancel.performed += OnCancel;
            terminal.Opened += Open;
            closeButton.onClick.AddListener(Close);
            buyButton.onClick.AddListener(BuySelected);

            for (int i = 0; i < tabs.Length; i++)
            {
                ShopCategory tabCategory = (ShopCategory)i;
                tabs[i].Clicked += () => SelectCategory(tabCategory);
            }

            foreach (ShopItem item in terminal.Items)
            {
                ShopCard card = Instantiate(cardPrefab, cardGrid);
                card.Clicked += () => Select(item);
                cards.Add(card);
            }

            popupStart = costPopup.rectTransform.anchoredPosition;
            costPopup.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            terminal.Opened -= Open;
            actions.UI.Cancel.performed -= OnCancel;
            actions.Dispose();
        }

        private void Update()
        {
            if (!panel.activeSelf)
            {
                return;
            }

            AnimatePopup();
            if (cellsPunchTimer > 0f)
            {
                cellsPunchTimer -= Time.unscaledDeltaTime;
                float progress = 1f - Mathf.Clamp01(cellsPunchTimer / CellsPunchTime);
                cellsText.transform.localScale = Vector3.one * (1f + 0.2f * Mathf.Sin(progress * Mathf.PI));
            }
        }

        private void Open(PlayerInventory customer)
        {
            player = customer;
            selected = null;
            hasBought = false;
            titleText.text = terminal.IsRadio ? radioTitle : title;
            GameAudio.PlayUi(terminal.IsRadio ? radioSound : openSound);
            SetOpen(true);
            Say(terminal.IsRadio && radioGreetings.Length > 0 ? radioGreetings : greetings);
            SelectCategory(ShopCategory.Supplies);
        }

        private void Close()
        {
            GameAudio.PlayUi(closeSound);
            SetOpen(false);
            if (hasBought && !GameManager.Instance.IsArena)
            {
                // Shops stand in safehouses: what was bought is saved, so dying later never takes it back.
                player.GetComponent<PlayerSave>().Save();
            }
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
                costPopup.gameObject.SetActive(false);
            }
        }

        private void OnCancel(InputAction.CallbackContext context)
        {
            Close();
        }

        private void SelectCategory(ShopCategory newCategory)
        {

            category = newCategory;
            selected = null;
            Refresh();
        }

        private void Select(ShopItem item)
        {
            GameAudio.PlayUi(selectSound);
            selected = item;
            Refresh();
        }

        private void SelectWeapon(WeaponData weapon)
        {
            player.Weapons.Equip(weapon);
            Refresh();
        }

        private void BuySelected()
        {
            if (selected == null || !selected.IsAvailable(player))
            {
                return;
            }

            int price = selected.GetPrice(player);
            if (selected.TryBuy(player))
            {
                hasBought = true;
                GameAudio.PlayUi(buySound);
                if (selected.Category == ShopCategory.Upgrades || selected.Category == ShopCategory.Weapons ||
                    selected is CapacityShopItem)
                {
                    GameAudio.PlayUi(upgradeSound);
                }
                Say(thanks);
                ShowPopup($"-{price}");
                cards[IndexOf(selected)].Pulse();
            }
            else
            {
                GameAudio.PlayUi(denySound);
                Say(tooPoor);
            }

            Refresh();
        }

        private void Refresh()
        {
            cellsText.text = player.Cells.ToString();
            RefreshTabs();
            RefreshWeaponBar();

            ShopItem first = null;
            bool isSelectedVisible = false;
            for (int i = 0; i < cards.Count; i++)
            {
                ShopItem item = terminal.Items[i];
                bool isVisible = item.Category == category && item.IsVisible(player);
                cards[i].gameObject.SetActive(isVisible);
                if (!isVisible)
                {
                    continue;
                }

                first ??= item;
                isSelectedVisible |= item == selected;
                ShowCard(cards[i], item);
            }

            if (!isSelectedVisible)
            {
                selected = first;
            }

            for (int i = 0; i < cards.Count; i++)
            {
                cards[i].SetSelected(terminal.Items[i] == selected);
            }

            emptyText.gameObject.SetActive(first == null);
            ShowDetail();
        }

        private void ShowCard(ShopCard card, ShopItem item)
        {
            bool isAvailable = item.IsAvailable(player);
            int price = item.GetPrice(player);
            string priceText = isAvailable ? $"{price} <size=60%>CELLS</size>" : item.GetUnavailableReason(player);
            Color priceColor = !isAvailable ? unavailableColor
                : player.Cells >= price ? affordableColor : tooExpensiveColor;
            card.Show(item.Icon, item.GetLabel(player), priceText, priceColor, item.GetStock(player), !isAvailable);
        }

        private void ShowDetail()
        {
            bool hasItem = selected != null;
            detailIcon.enabled = hasItem && selected.Icon != null;
            buyButton.gameObject.SetActive(hasItem);
            if (!hasItem)
            {
                detailName.text = string.Empty;
                detailStock.text = string.Empty;
                detailDescription.text = string.Empty;
                detailPreview.text = string.Empty;
                return;
            }

            detailIcon.sprite = selected.Icon;
            detailName.text = selected.GetLabel(player);
            detailStock.text = selected.GetStock(player);
            detailDescription.text = selected.Description;
            detailPreview.text = selected.GetPreview(player);

            bool isAvailable = selected.IsAvailable(player);
            int price = selected.GetPrice(player);
            bool canAfford = player.Cells >= price;
            buyButton.interactable = isAvailable && canAfford;
            buyLabel.text = !isAvailable ? selected.GetUnavailableReason(player).ToUpperInvariant()
                : canAfford ? $"BUY  -  {price} CELLS" : $"NEED {price - player.Cells} MORE CELLS";
        }

        private void RefreshTabs()
        {
            for (int i = 0; i < tabs.Length; i++)
            {
                string label = ((ShopCategory)i).ToString();
                bool isCurrent = (ShopCategory)i == category;
                tabs[i].Show(isCurrent ? $"<color={SelectedColor}>{label}</color>" : label, string.Empty, true);
            }
        }

        private void RefreshWeaponBar()
        {
            bool isUpgrades = category == ShopCategory.Upgrades;
            weaponBar.SetActive(isUpgrades);
            categoryHint.gameObject.SetActive(!isUpgrades);
            int hint = (int)category;
            categoryHint.text = hint < categoryHints.Length ? categoryHints[hint] : string.Empty;
            if (!isUpgrades)
            {
                return;
            }

            weaponChoices.Clear();
            foreach (Weapon weapon in player.Weapons.All)
            {
                if (player.Weapons.Owns(weapon.Data))
                {
                    weaponChoices.Add(weapon.Data);
                }
            }

            while (weaponButtons.Count < weaponChoices.Count)
            {
                ListButton button = Instantiate(weaponButtonPrefab, weaponList);
                LayoutElement layout = button.GetComponent<LayoutElement>();
                if (layout != null)
                {
                    layout.ignoreLayout = false;
                    layout.preferredWidth = weaponButtonWidth;
                }

                int index = weaponButtons.Count;
                button.Clicked += () => SelectWeapon(weaponChoices[index]);
                weaponButtons.Add(button);
            }

            for (int i = 0; i < weaponButtons.Count; i++)
            {
                bool isUsed = i < weaponChoices.Count;
                weaponButtons[i].gameObject.SetActive(isUsed);
                if (isUsed)
                {
                    string label = weaponChoices[i].DisplayName;
                    bool isCurrent = player.Weapons.Current.Data == weaponChoices[i];
                    weaponButtons[i].Show(isCurrent ? $"<color={SelectedColor}>{label}</color>" : label, string.Empty, true);
                }
            }
        }

        private int IndexOf(ShopItem item)
        {
            for (int i = 0; i < terminal.Items.Count; i++)
            {
                if (terminal.Items[i] == item)
                {
                    return i;
                }
            }

            return -1;
        }

        private void Say(string[] lines)
        {
            if (lines.Length == 0)
            {
                return;
            }

            string line = $"\"{lines[Random.Range(0, lines.Length)]}\"";
            if (terminal.IsRadio)
            {
                string noise = radioStatic.Length > 0 && Random.value < 0.5f
                    ? radioStatic[Random.Range(0, radioStatic.Length)]
                    : string.Empty;
                line = radioPrefix + line + noise;
            }

            quoteText.text = line;
        }

        private void ShowPopup(string text)
        {
            costPopup.text = text;
            costPopup.gameObject.SetActive(true);
            popupTimer = PopupTime;
            cellsPunchTimer = CellsPunchTime;
        }

        private void AnimatePopup()
        {
            if (popupTimer <= 0f)
            {
                return;
            }

            popupTimer -= Time.unscaledDeltaTime;
            float progress = 1f - Mathf.Clamp01(popupTimer / PopupTime);
            costPopup.rectTransform.anchoredPosition = popupStart + Vector2.down * (PopupRise * progress);
            costPopup.alpha = 1f - progress * progress;
            if (popupTimer <= 0f)
            {
                costPopup.gameObject.SetActive(false);
            }
        }
    }
}
