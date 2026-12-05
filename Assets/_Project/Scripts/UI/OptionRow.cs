using ProjectOaza.Core;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectOaza.UI
{
    /// <summary>One setting: a name, its value and arrows that step through the choices.</summary>
    public sealed class OptionRow : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;
        [SerializeField] private TMP_Text value;
        [SerializeField] private Button previousButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private SoundData clickSound;

        /// <summary>-1 for the previous choice, +1 for the next one.</summary>
        public event Action<int> Stepped;

        private void Awake()
        {
            previousButton.onClick.AddListener(() => Step(-1));
            nextButton.onClick.AddListener(() => Step(1));
        }

        private void Step(int direction)
        {
            GameAudio.PlayUi(clickSound);
            Stepped?.Invoke(direction);
        }

        public void Show(string labelText, string valueText)
        {
            label.text = labelText;
            value.text = valueText;
        }
    }
}
