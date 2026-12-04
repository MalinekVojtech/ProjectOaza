using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectOaza.UI
{
    /// <summary>Small picture of one weapon with its number key.</summary>
    public sealed class WeaponSlot : MonoBehaviour
    {
        [SerializeField] private Image background;
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text number;
        [SerializeField] private Color normalColor = Color.black;
        [SerializeField] private Color selectedColor = Color.white;

        public void SetWeapon(Sprite sprite, int key)
        {
            icon.sprite = sprite;
            number.text = key.ToString();
        }

        public void Show(bool isOwned, bool isSelected)
        {
            icon.enabled = isOwned;
            background.color = isSelected ? selectedColor : normalColor;
        }
    }
}
