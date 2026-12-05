using ProjectOaza.Core;
using ProjectOaza.Player;
using ProjectOaza.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ProjectOaza.UI
{
    /// <summary>Shows a note the player picked up. The game waits until it is closed.</summary>
    public sealed class NoteScreen : HudElement
    {
        /// <summary>Ignores the key press that opened the note.</summary>
        private const float InputDelay = 0.2f;

        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text authorText;
        [SerializeField] private TMP_Text bodyText;
        [SerializeField] private Button closeButton;

        private GameInputActions actions;
        private PlayerInputReader input;
        private float openTime;

        protected override void Awake()
        {
            base.Awake();
            input = Player.GetComponent<PlayerInputReader>();
            actions = new GameInputActions();
            panel.SetActive(false);
        }

        private void OnEnable()
        {
            Note.Opened += Open;
            actions.UI.Cancel.performed += OnClosePressed;
            actions.UI.Submit.performed += OnClosePressed;
            actions.Player.Interact.performed += OnClosePressed;
            closeButton.onClick.AddListener(Close);
        }

        private void OnDisable()
        {
            Note.Opened -= Open;
            actions.UI.Cancel.performed -= OnClosePressed;
            actions.UI.Submit.performed -= OnClosePressed;
            actions.Player.Interact.performed -= OnClosePressed;
            closeButton.onClick.RemoveListener(Close);
            actions.Disable();
        }

        private void OnDestroy()
        {
            actions.Dispose();
        }

        private void Open(NoteData note)
        {
            titleText.text = note.Title;
            authorText.text = note.Author;
            bodyText.text = note.Text;
            openTime = Time.unscaledTime;
            SetOpen(true);
        }

        private void Close()
        {
            SetOpen(false);
        }

        private void OnClosePressed(InputAction.CallbackContext context)
        {
            if (Time.unscaledTime - openTime >= InputDelay)
            {
                Close();
            }
        }

        private void SetOpen(bool isOpen)
        {
            panel.SetActive(isOpen);
            Time.timeScale = isOpen ? 0f : 1f;
            input.enabled = !isOpen;

            if (isOpen)
            {
                actions.UI.Cancel.Enable();
                actions.UI.Submit.Enable();
                actions.Player.Interact.Enable();
            }
            else
            {
                actions.Disable();
            }
        }
    }
}
