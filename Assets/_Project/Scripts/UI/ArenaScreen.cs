using System.Collections;
using ProjectOaza.AI;
using ProjectOaza.Core;
using ProjectOaza.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectOaza.UI
{
    /// <summary>The arena's own HUD: the wave, the enemies left, the break countdown and the results.</summary>
    public sealed class ArenaScreen : MonoBehaviour
    {
        private const string RecordColor = "#9BE564";
        private const string BossColor = "#D9452C";

        [SerializeField] private ArenaDirector director;
        [SerializeField] private string menuScene = "MainMenu";

        [Header("During the run")]
        [SerializeField] private TMP_Text waveText;
        [SerializeField] private TMP_Text infoText;
        [SerializeField] private CanvasGroup banner;
        [SerializeField] private TMP_Text bannerText;
        [SerializeField, Min(0.1f)] private float bannerTime = 2.5f;
        [Tooltip("How far the wave text moves down to make room for a boss health bar.")]
        [SerializeField, Min(0f)] private float bossBarRoom = 105f;

        [Header("Results")]
        [SerializeField] private GameObject resultsPanel;
        [SerializeField] private TMP_Text resultsTitle;
        [SerializeField] private TMP_Text resultsText;
        [SerializeField] private ListButton retryButton;
        [SerializeField] private ListButton menuButton;
        [Tooltip("Seconds of watching Jack fall before the results show.")]
        [SerializeField, Min(0f)] private float resultsDelay = 2.5f;

        [Header("Sound")]
        [SerializeField] private SoundData waveSound;
        [SerializeField] private SoundData clearedSound;

        private Coroutine bannerRoutine;
        private Enemy boss;
        private Vector2 wavePosition;
        private Vector2 infoPosition;

        private void Awake()
        {
            wavePosition = waveText.rectTransform.anchoredPosition;
            infoPosition = infoText.rectTransform.anchoredPosition;
            resultsPanel.SetActive(false);
            banner.alpha = 0f;
            retryButton.Show("Try again", "A new run from wave 1", true);
            menuButton.Show("Main menu", "Back to the story", true);
        }

        private void OnEnable()
        {
            director.WaveStarted += OnWaveStarted;
            director.WaveCleared += OnWaveCleared;
            director.Ended += OnEnded;
            retryButton.Clicked += Retry;
            menuButton.Clicked += GoToMenu;
        }

        private void OnDisable()
        {
            director.WaveStarted -= OnWaveStarted;
            director.WaveCleared -= OnWaveCleared;
            director.Ended -= OnEnded;
            retryButton.Clicked -= Retry;
            menuButton.Clicked -= GoToMenu;
        }

        private void Update()
        {
            waveText.text = director.Wave > 0 ? $"WAVE {director.Wave}" : "ARENA";
            if (director.Modifier != null && !director.IsBreak)
            {
                string color = ColorUtility.ToHtmlStringRGB(director.Modifier.Color);
                waveText.text += $"  <size=60%><color=#{color}>{director.Modifier.DisplayName}</color></size>";
            }
            infoText.text = director.IsBreak
                ? $"Next wave in {Mathf.CeilToInt(director.BreakTimeLeft)}"
                : $"Enemies left: {director.Remaining}";

            Vector2 offset = boss != null && boss.IsFighting ? Vector2.down * bossBarRoom : Vector2.zero;
            waveText.rectTransform.anchoredPosition = wavePosition + offset;
            infoText.rectTransform.anchoredPosition = infoPosition + offset;
        }

        private void OnWaveStarted(int wave, Enemy waveBoss, ArenaModifier modifier)
        {
            boss = waveBoss;
            string text = $"WAVE {wave}";
            if (boss != null)
            {
                text += $"\n<size=55%><color={BossColor}>{boss.Data.DisplayName} is coming</color></size>";
            }
            else if (modifier != null)
            {
                string color = ColorUtility.ToHtmlStringRGB(modifier.Color);
                text += $"\n<size=55%><color=#{color}>{modifier.DisplayName}</color></size>" +
                        $"\n<size=35%>{modifier.Description}</size>";
            }

            GameAudio.PlayUi(waveSound);
            ShowBanner(text);
        }

        private void OnWaveCleared(int wave)
        {
            GameAudio.PlayUi(clearedSound);
            ShowBanner($"WAVE {wave} CLEARED\n<size=50%>Ammo, a medkit and a grenade. Boris is open.</size>");
        }

        private void OnEnded(int waves, int kills, bool isRecord)
        {
            StartCoroutine(ShowResults(waves, kills, isRecord));
        }

        private IEnumerator ShowResults(int waves, int kills, bool isRecord)
        {
            yield return new WaitForSeconds(resultsDelay);
            resultsTitle.text = isRecord ? $"<color={RecordColor}>NEW RECORD</color>" : "YOU DIED";
            resultsText.text =
                $"Waves survived: {waves}\nKills: {kills}\n\n" +
                $"<size=80%>Best here: {ArenaRecords.GetBestWave(gameObject.scene.name)} waves, " +
                $"{ArenaRecords.GetBestKills(gameObject.scene.name)} kills</size>";
            // The usual death screen talks about loading a save, which the arena does not do.
            DeathScreen deathScreen = FindAnyObjectByType<DeathScreen>();
            if (deathScreen != null)
            {
                deathScreen.gameObject.SetActive(false);
            }

            waveText.gameObject.SetActive(false);
            infoText.gameObject.SetActive(false);
            resultsPanel.SetActive(true);
        }

        private void ShowBanner(string text)
        {
            if (bannerRoutine != null)
            {
                StopCoroutine(bannerRoutine);
            }

            bannerText.text = text;
            bannerRoutine = StartCoroutine(FadeBanner());
        }

        private IEnumerator FadeBanner()
        {
            for (float time = 0f; time < bannerTime; time += Time.deltaTime)
            {
                // Quick in, hold, slow out.
                float t = time / bannerTime;
                banner.alpha = t < 0.1f ? t / 0.1f : 1f - Mathf.Clamp01((t - 0.6f) / 0.4f);
                yield return null;
            }

            banner.alpha = 0f;
        }

        private void Retry()
        {
            GameManager.Instance.StartArena(gameObject.scene.name);
        }

        private void GoToMenu()
        {
            SceneManager.LoadScene(menuScene);
        }
    }
}
