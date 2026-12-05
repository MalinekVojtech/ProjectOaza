using System.Collections;
using ProjectOaza.AI;
using ProjectOaza.Core;
using ProjectOaza.Player;
using ProjectOaza.Systems;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ProjectOaza.UI
{
    /// <summary>
    /// Shows the boss when it notices the player. Part of the boss. The game stands still, only the boss moves.
    /// </summary>
    public sealed class BossIntro : MonoBehaviour
    {
        private const float ShakeSpeed = 25f;

        [SerializeField] private Enemy boss;
        [SerializeField] private Animator animator;
        [SerializeField] private GameObject overlay;
        [SerializeField] private CanvasGroup title;

        [Header("Camera")]
        [SerializeField, Min(1f)] private float distance = 13f;
        [SerializeField, Min(0f)] private float height = 2.2f;
        [SerializeField, Min(0f)] private float lookHeight = 2.6f;
        [Tooltip("How much closer the camera gets during the roar.")]
        [SerializeField, Min(0f)] private float pushIn = 2f;
        [SerializeField, Min(0f)] private float shake = 0.08f;

        [Header("Timing")]
        [SerializeField, Min(0.1f)] private float moveTime = 0.9f;
        [SerializeField, Min(0.1f)] private float roarTime = 3.2f;

        private GameInputActions actions;
        private PlayerInputReader input;
        private IsometricCamera gameCamera;
        private Canvas hud;
        private bool hasPlayed;
        private bool isSkipped;

        private void Awake()
        {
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

        private void Update()
        {
            if (!hasPlayed && boss.IsFighting)
            {
                hasPlayed = true;
                StartCoroutine(Play());
            }
        }

        private void OnSkip(InputAction.CallbackContext context)
        {
            isSkipped = true;
        }

        private IEnumerator Play()
        {
            input = boss.Target.GetComponent<PlayerInputReader>();
            gameCamera = Camera.main.GetComponent<IsometricCamera>();
            hud = FindAnyObjectByType<PlayerHud>().GetComponent<Canvas>();
            SetPlaying(true);

            Transform view = gameCamera.transform;
            Vector3 startPosition = view.position;
            Quaternion startRotation = view.rotation;

            Vector3 forward = boss.ToTarget.normalized;
            boss.transform.rotation = Quaternion.LookRotation(forward);
            Vector3 focus = boss.transform.position + Vector3.up * lookHeight;
            Vector3 shotPosition = boss.transform.position + forward * distance + Vector3.up * height;
            Quaternion shotRotation = Quaternion.LookRotation(focus - shotPosition);

            boss.Animator.PlayRoar();
            if (boss.Data.Voice != null)
            {
                GameAudio.PlayUi(boss.Data.Voice.Alert);
            }
            yield return Move(view, startPosition, startRotation, shotPosition, shotRotation);

            for (float time = 0f; time < roarTime && !isSkipped; time += Time.unscaledDeltaTime)
            {
                float progress = time / roarTime;
                Vector3 offset = new Vector3(Noise(0f), Noise(10f), Noise(20f)) * shake;
                view.position = shotPosition - forward * (pushIn * progress) + offset;
                title.alpha = Mathf.Clamp01(progress * 5f);
                yield return null;
            }

            title.alpha = 0f;
            yield return Move(view, view.position, view.rotation, startPosition, startRotation);

            boss.Animator.PlayLocomotion();
            SetPlaying(false);
        }

        private IEnumerator Move(Transform view, Vector3 from, Quaternion fromRotation, Vector3 to, Quaternion toRotation)
        {
            for (float time = 0f; time < moveTime && !isSkipped; time += Time.unscaledDeltaTime)
            {
                float progress = Mathf.SmoothStep(0f, 1f, time / moveTime);
                view.SetPositionAndRotation(
                    Vector3.Lerp(from, to, progress), Quaternion.Slerp(fromRotation, toRotation, progress));
                yield return null;
            }

            view.SetPositionAndRotation(to, toRotation);
        }

        private void SetPlaying(bool isPlaying)
        {
            Time.timeScale = isPlaying ? 0f : 1f;
            animator.updateMode = isPlaying ? AnimatorUpdateMode.UnscaledTime : AnimatorUpdateMode.Normal;
            boss.enabled = !isPlaying;
            input.enabled = !isPlaying;
            gameCamera.enabled = !isPlaying;
            hud.enabled = !isPlaying;
            title.alpha = 0f;
            overlay.SetActive(isPlaying);

            if (isPlaying)
            {
                actions.UI.Cancel.Enable();
            }
            else
            {
                actions.UI.Cancel.Disable();
            }
        }

        private static float Noise(float seed)
        {
            return Mathf.PerlinNoise(seed, Time.unscaledTime * ShakeSpeed) * 2f - 1f;
        }
    }
}
