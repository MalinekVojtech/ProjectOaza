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
        [Tooltip("Time spent here does not count as play time.")]
        [SerializeField] private string menuScene = "MainMenu";

        [Header("Arena")]
        [Tooltip("The arena is always played on this difficulty.")]
        [SerializeField] private DifficultyData arenaDifficulty;
        [SerializeField, Range(0f, 24f)] private float arenaHour = 19.5f;

        public static GameManager Instance { get; private set; }

        public IReadOnlyList<DifficultyData> Difficulties => difficulties;
        public DifficultyData Difficulty { get; private set; }

        /// <summary>The last save. Null at the start of a new game.</summary>
        public SaveData Save { get; private set; }

        /// <summary>Kept in memory between saves, so dying never takes the numbers back.</summary>
        public GameStats Stats { get; private set; }

        /// <summary>
        /// True during an arena run. The story save is then left alone: nothing is saved,
        /// and it comes back when the player returns to the menu.
        /// </summary>
        public bool IsArena { get; private set; }

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;

            LoadStory();
            GameSettings.Apply();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                SceneManager.sceneLoaded -= OnSceneLoaded;
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (IsArena && scene.name == menuScene)
            {
                IsArena = false;
                LoadStory();
            }
        }

        private void LoadStory()
        {
            Save = SaveFile.Load();
            Difficulty = FindDifficulty(Save?.difficulty);
            Stats = Save?.stats ?? new GameStats();
            WorldClock.Hours = Save?.timeOfDay ?? WorldClock.NewGameHour;
        }

        private void Update()
        {
            if (SceneManager.GetActiveScene().name != menuScene)
            {
                // Stands still while the game is paused, because the time scale is zero then.
                Stats.playSeconds += Time.deltaTime;
            }
        }

        public void StartNewGame(DifficultyData difficulty)
        {
            IsArena = false;
            Difficulty = difficulty;
            Save = null;
            Stats = new GameStats();
            WorldClock.Hours = WorldClock.NewGameHour;
            SceneManager.LoadScene(firstScene);
        }

        /// <summary>Starts a fresh arena run. The story save stays untouched on the disk.</summary>
        public void StartArena(string scene)
        {
            IsArena = false;
            EnterArena();
            SceneManager.LoadScene(scene);
        }

        /// <summary>
        /// Switches to arena rules without loading anything. The arena scene calls it too,
        /// so it also works when the scene is opened straight from the editor.
        /// </summary>
        public void EnterArena()
        {
            if (IsArena)
            {
                return;
            }

            IsArena = true;
            Save = null;
            Difficulty = arenaDifficulty != null ? arenaDifficulty : defaultDifficulty;
            Stats = new GameStats();
            WorldClock.Hours = arenaHour;
        }

        public void LoadLastSave()
        {
            WorldClock.Hours = Save.timeOfDay;
            SceneManager.LoadScene(Save.scene);
        }

        public void WriteSave(SaveData data)
        {
            if (IsArena)
            {
                return;
            }

            data.difficulty = Difficulty.name;
            data.stats = Stats;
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
            if (Save == null)
            {
                return;
            }

            Save.defeatedBosses.Add(id);
            WriteSave(Save);
        }

        /// <summary>Stores the picked perks in the save at once. Nothing happens in the arena.</summary>
        public void RecordPerks(List<string> perks, int pending)
        {
            if (Save == null || IsArena)
            {
                return;
            }

            Save.perks = perks;
            Save.pendingPerks = pending;
            WriteSave(Save);
        }

        public bool IsDialogueHeard(string id)
        {
            return Save != null && Save.heardDialogues.Contains(id);
        }

        public void MarkDialogueHeard(string id)
        {
            if (Save == null)
            {
                return;
            }

            Save.heardDialogues.Add(id);
            WriteSave(Save);
        }

        public bool IsEnemyKilled(string id)
        {
            return Save != null && Save.killedEnemies.Contains(id);
        }

        /// <summary>Written right away, so killing the same enemies again after dying gives nothing.</summary>
        public void MarkEnemyKilled(string id)
        {
            if (Save != null && !Save.killedEnemies.Contains(id))
            {
                Save.killedEnemies.Add(id);
                WriteSave(Save);
            }
        }

        /// <summary>Things that happen once per playthrough, such as hints and hordes.</summary>
        public bool IsEventTriggered(string id)
        {
            // The arena is for players who know the game: no tutorial hints there.
            return IsArena || (Save != null && Save.triggeredEvents.Contains(id));
        }

        public void MarkEventTriggered(string id)
        {
            if (Save != null && !Save.triggeredEvents.Contains(id))
            {
                Save.triggeredEvents.Add(id);
                WriteSave(Save);
            }
        }

        public void RecordKill()
        {
            Stats.kills++;
        }

        public void RecordDeath()
        {
            Stats.deaths++;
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
