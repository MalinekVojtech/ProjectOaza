using ProjectOaza.Player;
using ProjectOaza.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectOaza.UI
{
    /// <summary>Subtitles with the name and portrait of the speaker. The text appears letter by letter.</summary>
    public sealed class SubtitleDisplay : HudElement
    {
        private const float FadeSpeed = 6f;
        private const float LettersPerSecond = 50f;

        [SerializeField] private CanvasGroup group;
        [SerializeField] private Image portrait;
        [SerializeField] private Image accent;
        [SerializeField] private TMP_Text speakerName;
        [SerializeField] private TMP_Text text;

        private PlayerDialogue dialogue;
        private float visibleLetters;

        private void Start()
        {
            dialogue = Player.GetComponent<PlayerDialogue>();
            dialogue.LineChanged += Show;
            Show(dialogue.Current);
        }

        private void OnDestroy()
        {
            dialogue.LineChanged -= Show;
        }

        private void Update()
        {
            float target = dialogue.Current != null ? 1f : 0f;
            group.alpha = Mathf.MoveTowards(group.alpha, target, FadeSpeed * Time.deltaTime);

            visibleLetters += LettersPerSecond * Time.deltaTime;
            text.maxVisibleCharacters = (int)visibleLetters;
        }

        private void Show(DialogueLine line)
        {
            // The last line stays visible while the panel fades out.
            if (line == null)
            {
                return;
            }

            portrait.sprite = line.Speaker.Portrait;
            accent.color = speakerName.color = line.Speaker.Color;
            speakerName.text = line.Speaker.DisplayName;
            text.text = line.Text;
            text.maxVisibleCharacters = 0;
            visibleLetters = 0f;
        }
    }
}
