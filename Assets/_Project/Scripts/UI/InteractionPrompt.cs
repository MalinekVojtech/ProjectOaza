using ProjectOaza.Player;
using TMPro;
using UnityEngine;

namespace ProjectOaza.UI
{
    /// <summary>Tells the player what the interact key does right now.</summary>
    public sealed class InteractionPrompt : HudElement
    {
        [SerializeField] private GameObject content;
        [SerializeField] private TMP_Text text;

        private PlayerInteractor interactor;

        private void Start()
        {
            interactor = Player.GetComponent<PlayerInteractor>();
        }

        private void Update()
        {
            IInteractable target = interactor.Current;
            content.SetActive(target != null);
            if (target != null)
            {
                text.text = target.Prompt;
            }
        }
    }
}
