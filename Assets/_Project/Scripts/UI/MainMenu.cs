using ProjectOaza.Core;
using UnityEngine;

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
        [Tooltip("Hidden while the settings are open.")]
        [SerializeField] private GameObject menuPanel;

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

            journalButton.Show("Journal", "Every enemy you have met", true);
            journalButton.Clicked += OpenJournal;
            journal.Closed += () => menuPanel.SetActive(true);
            journal.gameObject.SetActive(false);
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
