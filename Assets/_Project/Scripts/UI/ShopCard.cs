using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectOaza.UI
{
    /// <summary>One item in the shop grid: icon, name, price and how many the player has.</summary>
    public sealed class ShopCard : MonoBehaviour
    {
        private const float PulseTime = 0.25f;
        private const float PulseScale = 0.08f;

        [SerializeField] private Button button;
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text priceText;
        [SerializeField] private TMP_Text stockText;
        [SerializeField] private GameObject selectedFrame;
        [SerializeField] private CanvasGroup group;
        [Tooltip("Transparency of items that cannot be bought now.")]
        [SerializeField, Range(0f, 1f)] private float dimmedAlpha = 0.45f;

        private float pulseTimer;

        public event Action Clicked;

        private void Awake()
        {
            button.onClick.AddListener(() => Clicked?.Invoke());
        }

        private void OnDisable()
        {
            pulseTimer = 0f;
            transform.localScale = Vector3.one;
        }

        private void Update()
        {
            // The shop pauses the game, so the animation runs on real time.
            if (pulseTimer <= 0f)
            {
                return;
            }

            pulseTimer -= Time.unscaledDeltaTime;
            float progress = 1f - Mathf.Clamp01(pulseTimer / PulseTime);
            transform.localScale = Vector3.one * (1f + PulseScale * Mathf.Sin(progress * Mathf.PI));
        }

        public void Show(Sprite sprite, string itemName, string price, Color priceColor, string stock, bool isDimmed)
        {
            icon.sprite = sprite;
            icon.enabled = sprite != null;
            nameText.text = itemName;
            priceText.text = price;
            priceText.color = priceColor;
            stockText.text = stock;
            group.alpha = isDimmed ? dimmedAlpha : 1f;
        }

        public void SetSelected(bool isSelected)
        {
            selectedFrame.SetActive(isSelected);
        }

        public void Pulse()
        {
            pulseTimer = PulseTime;
        }
    }
}
