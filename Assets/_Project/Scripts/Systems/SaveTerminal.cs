using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>Saves the game when used.</summary>
    public sealed class SaveTerminal : MonoBehaviour, IInteractable
    {
        private const float MessageDuration = 2f;

        private float messageEndTime;

        public string Prompt => Time.time < messageEndTime ? "Game saved" : "Save game";

        public void Interact(PlayerInventory player)
        {
            player.GetComponent<PlayerSave>().Save();
            messageEndTime = Time.time + MessageDuration;
        }
    }
}
