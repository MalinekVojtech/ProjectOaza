using System;
using ProjectOaza.Core;
using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>A note lying in the world. Glows until the player has read it for the first time.</summary>
    public sealed class Note : MonoBehaviour, IInteractable
    {
        [SerializeField] private NoteData data;
        [Tooltip("Light and sparkles that mark a note nobody has read yet.")]
        [SerializeField] private GameObject unreadMarker;

        /// <summary>The player has opened a note.</summary>
        public static event Action<NoteData> Opened;

        public NoteData Data => data;
        public string Prompt => "Read note";

        private void Start()
        {
            unreadMarker.SetActive(!NoteArchive.IsRead(data.name));
        }

        public void Interact(PlayerInventory player)
        {
            NoteArchive.MarkRead(data.name);
            unreadMarker.SetActive(false);
            Opened?.Invoke(data);
        }
    }
}
