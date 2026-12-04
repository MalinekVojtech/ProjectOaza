using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectOaza.UI
{
    /// <summary>Number of grenades. Dark when there are none.</summary>
    public sealed class GrenadeDisplay : HudElement
    {
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text text;
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color emptyColor = Color.gray;

        private void Start()
        {
            Player.Grenades.CountChanged += Show;
            Show(Player.Grenades.Count);
        }

        private void OnDestroy()
        {
            Player.Grenades.CountChanged -= Show;
        }

        private void Show(int count)
        {
            text.text = count.ToString();
            text.color = icon.color = count > 0 ? normalColor : emptyColor;
        }
    }
}
