using System;
using ProjectOaza.Core;
using ProjectOaza.Player;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace ProjectOaza.UI
{
    /// <summary>
    /// Pauses the game. Opens only while the player has control, so never in the shop, after death or in the ending.
    /// </summary>
    public sealed class PauseMenu : HudElement
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text lastSaveText;
        [SerializeField] private ListButton resumeButton;
        [SerializeField] private ListButton settingsButton;
        [SerializeField] private SettingsScreen settings;
        [SerializeField] private ListButton journalButton;
        [SerializeField] private JournalScreen journal;
        [SerializeField] private ListButton menuButton;
        [SerializeField] private ListButton quitButton;
        [SerializeField] private string menuScene = "MainMenu";

        private GameInputActions actions;
        private PlayerInputReader input;

        protected override void Awake()
        {
            base.Awake();
            input = Player.GetComponent<PlayerInputReader>();
            actions = new GameInputActions();
        }

        private void OnEnable()
        {
            input.PausePressed += Open;
            actions.UI.Cancel.performed += OnCancel;
            resumeButton.Clicked += Close;
            settingsButton.Clicked += OpenSettings;
            settings.Closed += OnSettingsClosed;
            journalButton.Clicked += OpenJournal;
            journal.Closed += OnSettingsClosed;
            menuButton.Clicked += GoToMenu;
            quitButton.Clicked += Quit;
        }

        private void OnDisable()
        {
            input.PausePressed -= Open;
            actions.UI.Cancel.performed -= OnCancel;
            actions.UI.Cancel.Disable();
            resumeButton.Clicked -= Close;
            settingsButton.Clicked -= OpenSettings;
            settings.Closed -= OnSettingsClosed;
            journalButton.Clicked -= OpenJournal;
            journal.Closed -= OnSettingsClosed;
            menuButton.Clicked -= GoToMenu;
            quitButton.Clicked -= Quit;
        }

        private void OnDestroy()
        {
            actions.Dispose();
        }

        private void Open()
        {
            lastSaveText.text = GameManager.Instance.IsArena
                ? "Arena run - nothing is saved"
                : $"Last save: {DescribeLastSave()}";
            SetOpen(true);
        }

        private void Close()
        {
            SetOpen(false);
        }

        private void OpenSettings()
        {
            panel.SetActive(false);
            settings.Open();
        }

        private void OpenJournal()
        {
            panel.SetActive(false);
            journal.Open();
        }

        /// <summary>Back from the settings or the journal.</summary>
        private void OnSettingsClosed()
        {
            // Closing the whole pause menu hides the settings too: the list stays hidden then.
            panel.SetActive(Time.timeScale == 0f);
        }

        /// <summary>Escape does what the Back button on screen does, one step at a time.</summary>
        private void OnCancel(InputAction.CallbackContext context)
        {
            if (settings.gameObject.activeSelf)
            {
                settings.Close();
            }
            else if (journal.gameObject.activeSelf)
            {
                journal.Close();
            }
            else
            {
                Close();
            }
        }

        private void SetOpen(bool isOpen)
        {
            panel.SetActive(isOpen);
            if (!isOpen)
            {
                settings.gameObject.SetActive(false);
                journal.gameObject.SetActive(false);
            }

            Time.timeScale = isOpen ? 0f : 1f;
            input.enabled = !isOpen;

            if (isOpen)
            {
                actions.UI.Cancel.Enable();
            }
            else
            {
                actions.UI.Cancel.Disable();
            }
        }

        private void GoToMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(menuScene);
        }

        private void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private static string DescribeLastSave()
        {
            long ticks = GameManager.Instance.Save?.savedAt ?? 0;
            if (ticks == 0)
            {
                return "unknown";
            }

            DateTime time = new DateTime(ticks, DateTimeKind.Utc);
            int minutes = (int)(DateTime.UtcNow - time).TotalMinutes;
            if (minutes < 1)
            {
                return "just now";
            }

            return minutes < 60 ? $"{minutes} min ago" : time.ToLocalTime().ToString("d.M.yyyy HH:mm");
        }
    }
}
