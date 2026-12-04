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
        }
    }
}
