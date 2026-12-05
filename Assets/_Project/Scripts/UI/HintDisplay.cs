using ProjectOaza.Player;
using TMPro;
using UnityEngine;

namespace ProjectOaza.UI
{
    /// <summary>Shows the current hint from PlayerHints and fades it in and out.</summary>
    public sealed class HintDisplay : HudElement
    {
        private const float FadeSpeed = 4f;

        [SerializeField] private CanvasGroup group;
        [SerializeField] private TMP_Text text;

        private PlayerHints hints;

        private void Start()
        {
            hints = Player.GetComponent<PlayerHints>();
            hints.HintChanged += Show;
            group.alpha = 0f;
            Show(hints.Current);
        }

        private void OnDestroy()
        {
            if (hints != null)
            {
                hints.HintChanged -= Show;
            }
        }

        private void Update()
        {
            float target = hints.Current != null ? 1f : 0f;
            group.alpha = Mathf.MoveTowards(group.alpha, target, FadeSpeed * Time.unscaledDeltaTime);
        }

        private void Show(string hint)
        {
            // The last hint stays visible while the panel fades out.
            if (hint != null)
            {
                text.text = hint;
            }
        }
    }
}
