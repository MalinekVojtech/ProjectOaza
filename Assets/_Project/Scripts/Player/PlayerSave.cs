using ProjectOaza.Core;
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
            GameManager.Instance.WriteSave(new SaveData
            {
                scene = SceneManager.GetActiveScene().path,
                position = transform.position,
                health = inventory.Health.Current,
                cells = inventory.Cells,
                grenades = inventory.Grenades.Count,
                weapons = inventory.Weapons.Capture()
            });
            inventory.SetBankedCells(inventory.Cells);
        }

        /// <summary>Loads the last save after death. New cells are kept, except for the difficulty penalty.</summary>
        public void ReturnToLastSave()
        {
            GameManager game = GameManager.Instance;
            SaveData save = game.Save;
            save.cells += Mathf.RoundToInt(inventory.UnbankedCells * (1f - game.Difficulty.CellLossOnDeath));
            save.health = inventory.Health.Max;
            game.WriteSave(save);
            game.LoadLastSave();
        }

        private void Restore(SaveData save)
        {
            inventory.Health.SetCurrent(save.health);
            inventory.SetBankedCells(save.cells);
            inventory.Weapons.Restore(save.weapons);
            inventory.Grenades.SetCount(save.grenades);

            if (save.scene == SceneManager.GetActiveScene().path)
            {
                MoveTo(save.position);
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
