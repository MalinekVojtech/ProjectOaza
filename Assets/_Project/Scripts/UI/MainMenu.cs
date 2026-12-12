using ProjectOaza.Core;
using ProjectOaza.Systems;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ProjectOaza.UI
{
    /// <summary>Continues the saved game or starts a new one with the chosen difficulty.</summary>
    public sealed class MainMenu : MonoBehaviour
    {
        [SerializeField] private ListButton continueButton;
        [SerializeField] private Transform difficultyList;
        [SerializeField] private ListButton difficultyButtonPrefab;
        [SerializeField] private ListButton settingsButton;
        [SerializeField] private SettingsScreen settings;
        [SerializeField] private ListButton journalButton;
        [SerializeField] private JournalScreen journal;

        [Header("Arena")]
        [SerializeField] private ListButton arenaButton;
        [Tooltip("Reading all of them opens the arena.")]
        [SerializeField] private NoteData[] notes;
        [SerializeField] private ArenaMapData[] arenaMaps;
        [Tooltip("The list of arena maps, shown instead of the menu.")]
        [SerializeField] private GameObject arenaPanel;
        [SerializeField] private Transform arenaList;
        [SerializeField] private ListButton arenaBackButton;
        [Tooltip("Hidden while the settings are open.")]
        [SerializeField] private GameObject menuPanel;

        private GameInputActions actions;

        private void Awake()
        {
            actions = new GameInputActions();
        }

        private void OnEnable()
        {
            actions.UI.Cancel.performed += OnCancel;
            actions.UI.Cancel.Enable();
        }

        private void OnDisable()
        {
            actions.UI.Cancel.performed -= OnCancel;
            actions.UI.Cancel.Disable();
        }

        private void OnDestroy()
        {
            actions.Dispose();
        }

        private void Start()
        {
            GameManager game = GameManager.Instance;
            bool hasSave = game.Save != null;
            continueButton.Show("Continue", hasSave ? game.Difficulty.DisplayName : "No save", hasSave);
            continueButton.Clicked += game.LoadLastSave;

            foreach (DifficultyData difficulty in game.Difficulties)
            {
                ListButton button = Instantiate(difficultyButtonPrefab, difficultyList);
                button.Show(difficulty.DisplayName, difficulty.Description, true);
                button.Clicked += () => game.StartNewGame(difficulty);
            }

            settingsButton.Show("Settings", "Display and gameplay options", true);
            settingsButton.Clicked += OpenSettings;
            settings.Closed += () => menuPanel.SetActive(true);
            settings.gameObject.SetActive(false);

            ShowArena(game);

            journalButton.Show("Journal", "Every enemy you have met", true);
            journalButton.Clicked += OpenJournal;
            journal.Closed += () => menuPanel.SetActive(true);
            journal.gameObject.SetActive(false);
        }

        private void ShowArena(GameManager game)
        {
            int read = 0;
            foreach (NoteData note in notes)
            {
                if (NoteArchive.IsRead(note.name))
                {
                    read++;
                }
            }

            bool isOpen = notes.Length > 0 && read == notes.Length;
            string detail = isOpen
                ? "Endless waves of the infected. How long can you last?"
                : $"Collect all notes to unlock this mode ({read}/{notes.Length})";
            arenaButton.Show(isOpen ? "Arena" : "Arena  <size=70%>(locked)</size>", detail, isOpen);
            arenaButton.Clicked += OpenArena;

            foreach (ArenaMapData map in arenaMaps)
            {
                ListButton button = Instantiate(difficultyButtonPrefab, arenaList);
                int best = ArenaRecords.GetBestWave(map.Scene);
                string record = best > 0 ? $"Best: {best} waves, {ArenaRecords.GetBestKills(map.Scene)} kills" : map.Description;
                button.Show(map.DisplayName, record, true);
                button.Clicked += () => game.StartArena(map.Scene);
            }

            arenaBackButton.Show("Back", "", true);
            arenaBackButton.Clicked += CloseArena;
            arenaPanel.SetActive(false);
        }

        /// <summary>Escape does what the Back button of the open screen does.</summary>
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
            else if (arenaPanel.activeSelf)
            {
                CloseArena();
            }
        }

        private void OpenArena()
        {
            menuPanel.SetActive(false);
            arenaPanel.SetActive(true);
        }

        private void CloseArena()
        {
            arenaPanel.SetActive(false);
            menuPanel.SetActive(true);
        }

        private void OpenJournal()
        {
            menuPanel.SetActive(false);
            journal.Open();
        }

        private void OpenSettings()
        {
            menuPanel.SetActive(false);
            settings.Open();
        }
    }
}
