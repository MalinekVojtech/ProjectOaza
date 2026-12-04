using System.Collections;
using ProjectOaza.Core;
using ProjectOaza.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ProjectOaza.UI
{
    /// <summary>
    /// Tells the beginning of the story in a new game. Runs late, so everything else is ready before the player hides.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public sealed class IntroScreen : MonoBehaviour
    {
        [Header("Scene")]
        [SerializeField] private GameObject player;
        [SerializeField] private Canvas hud;
        [SerializeField] private IsometricCamera gameCamera;
        [SerializeField] private Transform boat;
        [Tooltip("Stands on the boat instead of the player.")]
        [SerializeField] private GameObject passenger;
        [SerializeField] private CutsceneShot[] shots;

        [Header("Screen")]
        [Tooltip("Everything that is visible only during the intro.")]
        [SerializeField] private GameObject overlay;
        [SerializeField] private CanvasGroup background;
        [SerializeField] private CanvasGroup page;
        [SerializeField] private TMP_Text pageText;
        [SerializeField] private TMP_Text caption;
        [SerializeField, TextArea] private string[] pages;

        [Header("Timing")]
        [SerializeField, Min(0.1f)] private float fadeTime = 1f;
        [SerializeField, Min(0f)] private float pageTime = 3.5f;

        private GameInputActions actions;
        private Vector3 dockedPosition;
        private Quaternion dockedRotation;
        private bool isNewGame;

        private void Awake()
        {
            // The player saves a new game in Start, so this is the last chance to recognize it.
            isNewGame = GameManager.Instance.Save == null;
            actions = new GameInputActions();
        }

        private void OnEnable()
        {
            actions.UI.Cancel.performed += OnSkip;
        }

        private void OnDisable()
        {
            actions.UI.Cancel.performed -= OnSkip;
            actions.UI.Cancel.Disable();
        }

        private void OnDestroy()
        {
            actions.Dispose();
        }

        private void Start()
        {
            if (!isNewGame)
            {
                gameObject.SetActive(false);
                return;
            }

            dockedPosition = boat.position;
            dockedRotation = boat.rotation;
            background.alpha = 1f;
            SetPlaying(true);
            actions.UI.Cancel.Enable();
            StartCoroutine(Play());
        }

        private void OnSkip(InputAction.CallbackContext context)
        {
            StopAllCoroutines();
            StartCoroutine(Finish());
        }

        private IEnumerator Play()
        {
            foreach (string content in pages)
            {
                pageText.text = content;
                yield return Fade(page, 1f);
                yield return new WaitForSeconds(pageTime);
                yield return Fade(page, 0f);
            }

            foreach (CutsceneShot shot in shots)
            {
                caption.text = shot.Caption;
                for (float time = 0f; time < shot.Duration; time += Time.deltaTime)
                {
                    shot.Apply(time, boat, gameCamera.transform);
                    caption.alpha = Mathf.Clamp01(Mathf.Min(time, shot.Duration - time) / fadeTime);
                    background.alpha = 1f - caption.alpha;
                    yield return null;
                }
            }

            yield return Finish();
        }

        private IEnumerator Finish()
        {
            actions.UI.Cancel.Disable();
            yield return Fade(background, 1f);

            boat.SetPositionAndRotation(dockedPosition, dockedRotation);
            SetPlaying(false);
            yield return Fade(background, 0f);
            gameObject.SetActive(false);
        }

        private void SetPlaying(bool isPlaying)
        {
            overlay.SetActive(isPlaying);
            passenger.SetActive(isPlaying);
            player.SetActive(!isPlaying);
            hud.enabled = !isPlaying;
            gameCamera.enabled = !isPlaying;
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
