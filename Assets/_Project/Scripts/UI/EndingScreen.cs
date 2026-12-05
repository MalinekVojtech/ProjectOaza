using System.Collections;
using System.Collections.Generic;
using ProjectOaza.Core;
using ProjectOaza.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace ProjectOaza.UI
{
    /// <summary>
    /// The end of the story: the helicopter flies away while Elias says goodbye over the radio,
    /// then the last pages and the credits. Escape skips the current part.
    /// </summary>
    public sealed class EndingScreen : MonoBehaviour
    {
        private const float LettersPerSecond = 50f;

        [Header("Scene")]
        [SerializeField] private EscapeHelicopter helicopter;
        [SerializeField] private GameObject hud;
        [SerializeField] private IsometricCamera gameCamera;
        [SerializeField] private CutsceneShot[] shots;

        [Header("Radio")]
        [SerializeField] private DialogueData farewell;
        [SerializeField] private CanvasGroup radio;
        [SerializeField] private TMP_Text radioText;
        [Tooltip("Seconds from the start of the flight until the radio speaks.")]
        [SerializeField, Min(0f)] private float farewellDelay = 4f;
        [SerializeField, Min(0f)] private float baseLineTime = 2f;
        [SerializeField, Min(0f)] private float timePerCharacter = 0.055f;

        [Header("Screen")]
        [Tooltip("Everything that is visible only during the ending.")]
        [SerializeField] private GameObject overlay;
        [SerializeField] private CanvasGroup background;
        [SerializeField] private CanvasGroup page;
        [SerializeField] private TMP_Text pageText;
        [SerializeField, TextArea] private string[] pages;
        [Tooltip("Shown before the last page. {0} play time, {1} kills, {2} deaths, {3} difficulty.")]
        [SerializeField, TextArea] private string statsPage =
            "Time on the island: {0}\nZombies killed: {1}\nDeaths: {2}\nDifficulty: {3}";
        [SerializeField] private RectTransform credits;
        [SerializeField] private TMP_Text creditsText;
        [SerializeField] private string menuScene = "MainMenu";

        [Header("Timing")]
        [SerializeField, Min(0.1f)] private float fadeTime = 1.5f;
        [SerializeField, Min(0f)] private float pageTime = 5f;
        [Tooltip("How fast the credits roll, in canvas pixels per second.")]
        [SerializeField, Min(1f)] private float creditsSpeed = 70f;

        private GameInputActions actions;
        private bool isSkipped;

        private void Awake()
        {
            actions = new GameInputActions();
            overlay.SetActive(false);
        }

        private void OnEnable()
        {
            helicopter.Escaped += Play;
            actions.UI.Cancel.performed += OnSkip;
        }

        private void OnDisable()
        {
            helicopter.Escaped -= Play;
            actions.UI.Cancel.performed -= OnSkip;
            actions.UI.Cancel.Disable();
        }

        private void OnDestroy()
        {
            actions.Dispose();
        }

        private void OnSkip(InputAction.CallbackContext context)
        {
            isSkipped = true;
        }

        private void Play()
        {
            hud.SetActive(false);
            gameCamera.enabled = false;
            overlay.SetActive(true);
            actions.UI.Cancel.Enable();
            StartCoroutine(PlayEnding());
        }

        private IEnumerator PlayEnding()
        {
            yield return Fade(background, 1f);

            isSkipped = false;
            Coroutine farewellRadio = StartCoroutine(PlayFarewell());
            yield return PlayFlight();
            StopCoroutine(farewellRadio);
            radio.alpha = 0f;

            isSkipped = false;
            yield return PlayPages();

            isSkipped = false;
            yield return PlayCredits();

            SceneManager.LoadScene(menuScene);
        }

        private IEnumerator PlayFlight()
        {
            Transform view = gameCamera.transform;
            foreach (CutsceneShot shot in shots)
            {
                for (float time = 0f; time < shot.Duration; time += Time.deltaTime)
                {
                    if (isSkipped)
                    {
                        yield return Fade(background, 1f);
                        yield break;
                    }

                    shot.Apply(time, helicopter.transform, view);
                    background.alpha = 1f - Mathf.Clamp01(Mathf.Min(time, shot.Duration - time) / fadeTime);
                    yield return null;
                }
            }

            background.alpha = 1f;
        }

        private IEnumerator PlayFarewell()
        {
            yield return new WaitForSeconds(farewellDelay);

            foreach (DialogueLine line in farewell.Lines)
            {
                string color = ColorUtility.ToHtmlStringRGB(line.Speaker.Color);
                radioText.text = $"<color=#{color}>{line.Speaker.DisplayName}</color>\n{line.Text}";
                radioText.maxVisibleCharacters = 0;
                radio.alpha = 1f;

                float lineTime = baseLineTime + line.Text.Length * timePerCharacter;
                for (float time = 0f; time < lineTime; time += Time.deltaTime)
                {
                    // TMP counts only visible characters, so the color tags do not slow the text down.
                    radioText.maxVisibleCharacters = (int)(time * LettersPerSecond);
                    yield return null;
                }
            }

            radio.alpha = 0f;
        }

        private IEnumerator PlayPages()
        {
            foreach (string content in BuildPages())
            {
                pageText.text = content;
                yield return Fade(page, 1f);
                for (float time = 0f; time < pageTime && !isSkipped; time += Time.deltaTime)
                {
                    yield return null;
                }

                yield return Fade(page, 0f);
                if (isSkipped)
                {
                    yield break;
                }
            }
        }

        private List<string> BuildPages()
        {
            GameManager game = GameManager.Instance;
            GameStats stats = game.Stats;
            System.TimeSpan time = System.TimeSpan.FromSeconds(stats.playSeconds);
            string statsText = string.Format(statsPage,
                $"{(int)time.TotalHours}:{time.Minutes:00}:{time.Seconds:00}",
                stats.kills, stats.deaths, game.Difficulty.DisplayName);

            List<string> all = new List<string>(pages);
            all.Insert(Mathf.Max(0, all.Count - 1), statsText);
            return all;
        }

        private IEnumerator PlayCredits()
        {
            credits.gameObject.SetActive(true);
            float screenHeight = ((RectTransform)credits.parent).rect.height;
            float end = screenHeight + creditsText.preferredHeight;

            // The credits start just below the bottom edge and roll until they leave over the top.
            for (float y = 0f; y < end && !isSkipped; y += creditsSpeed * Time.deltaTime)
            {
                credits.anchoredPosition = new Vector2(0f, y);
                yield return null;
            }
        }

        private IEnumerator Fade(CanvasGroup group, float target)
        {
            while (!Mathf.Approximately(group.alpha, target))
            {
                group.alpha = Mathf.MoveTowards(group.alpha, target, Time.deltaTime / fadeTime);
                yield return null;
            }
        }
    }
}
