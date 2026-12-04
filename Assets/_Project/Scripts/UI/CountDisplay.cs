using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectOaza.UI
{
    /// <summary>Icon and number of one kind of item. Dark when there are none.</summary>
    public abstract class CountDisplay : HudElement
    {
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text text;
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color emptyColor = Color.gray;

        protected void Show(int count)
        {
            text.text = count.ToString();
            text.color = icon.color = count > 0 ? normalColor : emptyColor;
        }
    }
}
