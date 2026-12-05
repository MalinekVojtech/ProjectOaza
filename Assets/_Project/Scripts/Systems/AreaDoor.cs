using ProjectOaza.AI;
using ProjectOaza.Core;
using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>Saves the game and takes the player to another area. Can be locked until a boss is defeated.</summary>
    public sealed class AreaDoor : MonoBehaviour, IInteractable
    {
        [SerializeField] private string prompt = "Enter";
        [Tooltip("Name of the scene. It must be in the build settings.")]
        [SerializeField] private string scene;
        [Tooltip("Where the player appears after coming back, in front of the door.")]
        [SerializeField, Min(0f)] private float arrivalDistance = 2.5f;
        [SerializeField] private SoundData openSound;
        [SerializeField] private SoundData lockedSound;

        [Header("Lock (optional)")]
        [SerializeField] private EnemyData requiredBoss;
        [SerializeField] private string lockedPrompt = "Locked";

        public string Prompt => IsLocked ? lockedPrompt : prompt;
        public string Scene => scene;
        public Vector3 ArrivalPoint => transform.position - transform.forward * arrivalDistance;

        private bool IsLocked => requiredBoss != null && !GameManager.Instance.IsBossDefeated(requiredBoss.name);

        public void Interact(PlayerInventory player)
        {
            if (IsLocked)
            {
                GameAudio.PlayUi(lockedSound);
                return;
            }

            GameAudio.PlayUi(openSound);
            player.GetComponent<PlayerSave>().TravelTo(scene);
        }
    }
}
