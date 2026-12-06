using System.Collections;
using System.Collections.Generic;
using ProjectOaza.Core;
using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.UI
{
    /// <summary>Pauses the game after a boss and lets the player pick one perk.</summary>
    public sealed class PerkScreen : HudElement
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private PerkCard[] cards;
        [Tooltip("Seconds to watch the boss fall before the choice shows.")]
        [SerializeField, Min(0f)] private float delay = 2.5f;

        [Header("Sound")]
        [SerializeField] private SoundData openSound;
        [SerializeField] private SoundData chooseSound;

        private PlayerPerks perks;
        private PlayerInputReader input;

        protected override void Awake()
        {
            base.Awake();
            perks = Player.GetComponent<PlayerPerks>();
            input = Player.GetComponent<PlayerInputReader>();
            panel.SetActive(false);
        }

        private void OnEnable()
        {
            perks.OfferRequested += OnOffer;
            foreach (PerkCard card in cards)
            {
                card.Chosen += Choose;
            }
        }

        private void OnDisable()
        {
            perks.OfferRequested -= OnOffer;
            foreach (PerkCard card in cards)
            {
                card.Chosen -= Choose;
            }
        }

        private void OnOffer(IReadOnlyList<PerkData> offer)
        {
            StartCoroutine(Show(offer));
        }

        private IEnumerator Show(IReadOnlyList<PerkData> offer)
        {
            yield return new WaitForSeconds(delay);
            // Another screen, like the shop, may be open: wait until the game runs again.
            while (Time.timeScale == 0f)
            {
                yield return null;
            }

            if (Player.Health.IsDead)
            {
                yield break;
            }

            for (int i = 0; i < cards.Length; i++)
            {
                bool isUsed = i < offer.Count;
                cards[i].gameObject.SetActive(isUsed);
                if (isUsed)
                {
                    cards[i].Show(offer[i], perks.CountOf(offer[i]));
                }
            }

            GameAudio.PlayUi(openSound);
            SetOpen(true);
        }

        private void Choose(PerkData perk)
        {
            GameAudio.PlayUi(chooseSound);
            perks.Choose(perk);
            SetOpen(false);
        }

        private void SetOpen(bool isOpen)
        {
            panel.SetActive(isOpen);
            Time.timeScale = isOpen ? 0f : 1f;
            input.enabled = !isOpen;
        }
    }
}
