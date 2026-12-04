using ProjectOaza.Core;
using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>A survivor the player can talk to.</summary>
    public sealed class Npc : MonoBehaviour, IInteractable
    {
        private static readonly int IsTalking = Animator.StringToHash("IsTalking");

        [SerializeField] private SpeakerData speaker;
        [SerializeField] private Animator animator;
        [SerializeField] private DialogueData firstDialogue;
        [Tooltip("Said every time after the first dialogue.")]
        [SerializeField] private DialogueData laterDialogue;
        [SerializeField, Min(0f)] private float turnSpeed = 240f;

        private PlayerDialogue listener;
        private Quaternion startRotation;

        public string Prompt => listener.Current != null ? "Next" : $"Talk to {speaker.DisplayName}";

        private bool IsSpeaking => listener.Current != null && listener.Current.Speaker == speaker;

        private void Awake()
        {
            listener = FindAnyObjectByType<PlayerDialogue>();
            startRotation = transform.rotation;
        }

        private void Update()
        {
            animator.SetBool(IsTalking, IsSpeaking);

            Quaternion rotation = startRotation;
            if (IsSpeaking)
            {
                Vector3 direction = listener.transform.position - transform.position;
                direction.y = 0f;
                rotation = Quaternion.LookRotation(direction);
            }

            transform.rotation = Quaternion.RotateTowards(transform.rotation, rotation, turnSpeed * Time.deltaTime);
        }

        public void Interact(PlayerInventory player)
        {
            if (listener.Current != null)
            {
                listener.Next();
            }
            else if (GameManager.Instance.IsDialogueHeard(firstDialogue.name))
            {
                listener.Add(laterDialogue);
            }
            else
            {
                GameManager.Instance.MarkDialogueHeard(firstDialogue.name);
                listener.Add(firstDialogue);
            }
        }
    }
}
