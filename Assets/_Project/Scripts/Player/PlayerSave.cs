using System;
using System.Collections.Generic;
using ProjectOaza.Core;
using ProjectOaza.Systems;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectOaza.Player
{
    /// <summary>Moves the player's state to and from the save. Runs early, so the camera starts at the right place.</summary>
    [DefaultExecutionOrder(-50)]
    [RequireComponent(typeof(PlayerInventory), typeof(CharacterController))]
    public sealed class PlayerSave : MonoBehaviour
    {
        private PlayerInventory inventory;

        private void Awake()
        {
            inventory = GetComponent<PlayerInventory>();
        }

        private void Start()
        {
            if (GameManager.Instance.Save == null)
            {
                // A new game saves itself right away, so there is always a place to return to after death.
                Save();
            }
            else
            {
                Restore(GameManager.Instance.Save);
            }
        }

        public void Save()
        {
            GameManager.Instance.WriteSave(Capture());
            inventory.SetBankedCells(inventory.Cells);
        }

        /// <summary>Saves the game and continues in another area.</summary>
        public void TravelTo(string scene)
        {
            SaveData save = Capture();
            save.scene = scene;
            save.previousScene = SceneManager.GetActiveScene().name;
            GameManager.Instance.WriteSave(save);
            GameManager.Instance.LoadLastSave();
        }

        private SaveData Capture()
        {
            return new SaveData
            {
                savedAt = DateTime.UtcNow.Ticks,
                scene = SceneManager.GetActiveScene().path,
                position = transform.position,
                timeOfDay = WorldClock.Hours,
                health = inventory.Health.Current,
                cells = inventory.Cells,
                grenades = inventory.Grenades.GetCount(inventory.Grenades.GetData(0)),
                molotovs = inventory.Grenades.GetCount(inventory.Grenades.GetData(1)),
                medkits = inventory.Medkits.Count,
                medkitBonus = inventory.Medkits.Bonus,
                grenadeBonus = inventory.Grenades.GetBonus(inventory.Grenades.GetData(0)),
                weapons = inventory.Weapons.Capture(),
                perks = GetComponent<PlayerPerks>().Capture(),
                pendingPerks = GetComponent<PlayerPerks>().Pending,
                defeatedBosses = GameManager.Instance.Save?.defeatedBosses ?? new List<string>(),
                heardDialogues = GameManager.Instance.Save?.heardDialogues ?? new List<string>(),
                killedEnemies = GameManager.Instance.Save?.killedEnemies ?? new List<string>(),
                triggeredEvents = GameManager.Instance.Save?.triggeredEvents ?? new List<string>()
            };
        }

        /// <summary>Loads the last save after death. New cells are kept, except for the difficulty penalty.</summary>
        public void ReturnToLastSave()
        {
            GameManager game = GameManager.Instance;
            game.RecordDeath();
            SaveData save = game.Save;
            save.cells += Mathf.RoundToInt(inventory.UnbankedCells * (1f - game.Difficulty.CellLossOnDeath));
            save.health = inventory.Health.Max;
            game.WriteSave(save);
            game.LoadLastSave();
        }

        private void Restore(SaveData save)
        {
            // Perks first: they change the maximum health the saved health is clamped to.
            GetComponent<PlayerPerks>().Restore(save.perks ?? new List<string>(), save.pendingPerks);
            inventory.Health.SetCurrent(save.health);
            inventory.SetBankedCells(save.cells);
            inventory.Weapons.Restore(save.weapons);
            // Bigger pouches first, so the counts fit in.
            inventory.Medkits.SetBonus(save.medkitBonus);
            inventory.Grenades.SetBonus(inventory.Grenades.GetData(0), save.grenadeBonus);
            inventory.Grenades.SetCount(inventory.Grenades.GetData(0), save.grenades);
            inventory.Grenades.SetCount(inventory.Grenades.GetData(1), save.molotovs);
            inventory.Medkits.SetCount(save.medkits);

            if (!string.IsNullOrEmpty(save.previousScene))
            {
                MoveToDoor(save.previousScene);
            }
            else if (save.scene == SceneManager.GetActiveScene().path)
            {
                MoveTo(save.position);
            }
        }

        private void MoveToDoor(string previousScene)
        {
            foreach (AreaDoor door in FindObjectsByType<AreaDoor>(FindObjectsSortMode.None))
            {
                if (door.Scene == previousScene)
                {
                    MoveTo(door.ArrivalPoint);
                    return;
                }
            }
        }

        private void MoveTo(Vector3 position)
        {
            // An enabled CharacterController would move the player back.
            CharacterController controller = GetComponent<CharacterController>();
            controller.enabled = false;
            transform.position = position;
            controller.enabled = true;
        }
    }
}
