using ProjectOaza.Core;
using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>Saves the game when used.</summary>
    public sealed class SaveTerminal : MonoBehaviour, IInteractable
    {
        private const float MessageDuration = 2f;

        [SerializeField] private SoundData savedSound;

        private float messageEndTime;

        public string Prompt => Time.time < messageEndTime ? "Game saved" : "Save game";

        public void Interact(PlayerInventory player)
        {
            player.GetComponent<PlayerSave>().Save();
            GameAudio.PlayUi(savedSound);
            messageEndTime = Time.time + MessageDuration;
        }
    }
}
