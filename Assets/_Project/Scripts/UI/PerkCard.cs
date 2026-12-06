using System;
using ProjectOaza.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectOaza.UI
{
    /// <summary>One perk on the choice screen. Click to take it.</summary>
    public sealed class PerkCard : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image stripe;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private TMP_Text levelText;

        private PerkData perk;

        public event Action<PerkData> Chosen;

        private void Awake()
        {
            button.onClick.AddListener(() => Chosen?.Invoke(perk));
        }

        public void Show(PerkData data, int owned)
        {
            perk = data;
            stripe.color = data.Color;
            nameText.text = data.DisplayName;
            descriptionText.text = data.Description;
            levelText.text = data.MaxStacks > 1 ? $"Level {owned + 1} / {data.MaxStacks}" : string.Empty;
        }
    }
}
