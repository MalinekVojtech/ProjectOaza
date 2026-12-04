using ProjectOaza.Core;
using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>Plays a dialogue when the player comes here for the first time. Needs a trigger collider.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class StoryTrigger : MonoBehaviour
    {
        [SerializeField] private DialogueData dialogue;

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out PlayerDialogue listener)
                && !GameManager.Instance.IsDialogueHeard(dialogue.name))
            {
                GameManager.Instance.MarkDialogueHeard(dialogue.name);
                listener.Add(dialogue);
            }
        }
    }
}
