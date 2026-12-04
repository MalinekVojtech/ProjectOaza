using System.Collections;
using ProjectOaza.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectOaza.UI
{
    /// <summary>Tells the end of the story after the escape and returns to the main menu.</summary>
    public sealed class EndingScreen : MonoBehaviour
    {
        [SerializeField] private EscapeHelicopter helicopter;
        [SerializeField] private GameObject hud;
        [SerializeField] private CanvasGroup background;
        [SerializeField] private CanvasGroup page;
        [SerializeField] private TMP_Text text;
        [SerializeField, TextArea] private string[] pages;
        [SerializeField] private string menuScene = "MainMenu";

        [Header("Timing")]
        [SerializeField, Min(0f)] private float flightTime = 6f;
        [SerializeField, Min(0.1f)] private float fadeTime = 1.5f;
        [SerializeField, Min(0f)] private float pageTime = 5f;

        private void OnEnable()
        {
            helicopter.Escaped += Play;
        }

        private void OnDisable()
        {
            helicopter.Escaped -= Play;
        }

        private void Play()
        {
            hud.SetActive(false);
            StartCoroutine(PlayPages());
        }

        private IEnumerator PlayPages()
        {
            yield return new WaitForSeconds(flightTime);
            yield return Fade(background, 1f);

            foreach (string content in pages)
            {
                text.text = content;
                yield return Fade(page, 1f);
                yield return new WaitForSeconds(pageTime);
                yield return Fade(page, 0f);
            }

            SceneManager.LoadScene(menuScene);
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
