using ProjectOaza.Player;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectOaza.UI
{
    /// <summary>One icon per dash charge. Used charges are dark.</summary>
    public sealed class DashDisplay : HudElement
    {
        [SerializeField] private Image[] icons;
        [Tooltip("Hidden while the dash is locked.")]
        [SerializeField] private GameObject label;
        [SerializeField] private Color readyColor = Color.white;
        [SerializeField] private Color usedColor = Color.gray;

        private PlayerDash dash;

        private void Start()
        {
            dash = Player.GetComponent<PlayerDash>();
            dash.ChargesChanged += Show;
            Show(dash.Charges, dash.MaxCharges);
        }

        private void OnDestroy()
        {
            dash.ChargesChanged -= Show;
        }

        private void Show(int charges, int maxCharges)
        {
            if (label != null)
            {
                label.SetActive(maxCharges > 0);
            }

            for (int i = 0; i < icons.Length; i++)
            {
                icons[i].gameObject.SetActive(i < maxCharges);
                icons[i].color = i < charges ? readyColor : usedColor;
            }
        }
    }
}
