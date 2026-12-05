using ProjectOaza.Core;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectOaza.UI
{
    /// <summary>Wide button with a label on the left and a detail on the right.</summary>
    public sealed class ListButton : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text label;
        [SerializeField] private TMP_Text detail;
        [SerializeField] private SoundData clickSound;

        public event Action Clicked;

        private void Awake()
        {
            button.onClick.AddListener(() =>
            {
                GameAudio.PlayUi(clickSound);
                Clicked?.Invoke();
            });
        }

        public void Show(string labelText, string detailText, bool isInteractable)
        {
            label.text = labelText;
            detail.text = detailText;
            button.interactable = isInteractable;
        }
    }
}
