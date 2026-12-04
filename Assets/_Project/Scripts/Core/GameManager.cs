using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectOaza.Core
{
    /// <summary>Survives scene changes and remembers the chosen difficulty and the last save.</summary>
    [DefaultExecutionOrder(-100)]
    public sealed class GameManager : MonoBehaviour
    {
        [SerializeField] private DifficultyData[] difficulties;
        [SerializeField] private DifficultyData defaultDifficulty;
        [SerializeField] private string firstScene = "MovementSandbox";

        public static GameManager Instance { get; private set; }

        public IReadOnlyList<DifficultyData> Difficulties => difficulties;
        public DifficultyData Difficulty { get; private set; }

        /// <summary>The last save. Null at the start of a new game.</summary>
        public SaveData Save { get; private set; }

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            Save = SaveFile.Load();
            Difficulty = FindDifficulty(Save?.difficulty);
        }

        public void StartNewGame(DifficultyData difficulty)
        {
            Difficulty = difficulty;
            Save = null;
            SceneManager.LoadScene(firstScene);
        }

        public void LoadLastSave()
        {
            SceneManager.LoadScene(Save.scene);
        }

        public void WriteSave(SaveData data)
        {
            data.difficulty = Difficulty.name;
            Save = data;
            SaveFile.Write(data);
        }

        public bool IsBossDefeated(string id)
        {
            return Save != null && Save.defeatedBosses.Contains(id);
        }

        /// <summary>Written right away, so a boss stays dead even if the player dies before saving.</summary>
        public void MarkBossDefeated(string id)
        {
            Save.defeatedBosses.Add(id);
            SaveFile.Write(Save);
        }

        public bool IsDialogueHeard(string id)
        {
            return Save != null && Save.heardDialogues.Contains(id);
        }

        public void MarkDialogueHeard(string id)
        {
            Save.heardDialogues.Add(id);
            SaveFile.Write(Save);
        }

        private DifficultyData FindDifficulty(string id)
        {
            foreach (DifficultyData difficulty in difficulties)
            {
                if (difficulty.name == id)
                {
                    return difficulty;
                }
            }

            return defaultDifficulty;
        }
    }
}
