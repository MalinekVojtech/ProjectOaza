using System;
using System.Collections.Generic;
using ProjectOaza.Combat;
using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.Player
{
    /// <summary>
    /// The perks Jack has picked after beating bosses, and what they do to him.
    /// Others ask for a choice with <see cref="Offer"/>, the perk screen answers with <see cref="Choose"/>.
    /// </summary>
    [RequireComponent(typeof(PlayerDash), typeof(HealthSystem), typeof(PlayerWeapons))]
    public sealed class PlayerPerks : MonoBehaviour
    {
        [SerializeField] private PerkData[] allPerks;
        [SerializeField, Min(1)] private int choices = 3;

        private readonly List<PerkData> taken = new List<PerkData>();
        private PlayerDash dash;
        private HealthSystem health;
        private PlayerWeapons weapons;
        private PlayerHints hints;
        private float baseMaxHealth;
        private int pending;

        /// <summary>The player should pick one of these.</summary>
        public event Action<IReadOnlyList<PerkData>> OfferRequested;

        public IReadOnlyList<PerkData> Taken => taken;

        /// <summary>Perks earned but not picked yet.</summary>
        public int Pending => pending;

        /// <summary>Ammo boxes on the ground give this much more.</summary>
        public float AmmoFindMultiplier { get; private set; } = 1f;

        private void Awake()
        {
            dash = GetComponent<PlayerDash>();
            health = GetComponent<HealthSystem>();
            weapons = GetComponent<PlayerWeapons>();
            hints = GetComponent<PlayerHints>();
            baseMaxHealth = health.Max;
        }

        /// <summary>
        /// A boss fell: the player has a perk to pick. It is kept in the save until picked,
        /// so dying or quitting before the choice shows never loses it.
        /// </summary>
        public void Earn()
        {
            pending++;
            GameManager.Instance.RecordPerks(Capture(), pending);
            Offer();
        }

        private void Offer()
        {
            List<PerkData> offer = PickOffer();
            if (offer.Count > 0)
            {
                OfferRequested?.Invoke(offer);
            }
            else
            {
                // Everything is taken already: nothing left to give.
                pending = 0;
                GameManager.Instance.RecordPerks(Capture(), pending);
            }
        }

        public void Choose(PerkData perk)
        {
            taken.Add(perk);
            pending = Mathf.Max(0, pending - 1);
            Apply();
            if (hints != null && !string.IsNullOrEmpty(perk.Hint))
            {
                hints.ShowOnce($"Perk.{perk.name}", perk.Hint);
            }

            // Kept right away, so quitting after a boss does not lose the pick.
            GameManager.Instance.RecordPerks(Capture(), pending);
            if (pending > 0)
            {
                Offer();
            }
        }

        public List<string> Capture()
        {
            List<string> names = new List<string>();
            foreach (PerkData perk in taken)
            {
                names.Add(perk.name);
            }

            return names;
        }

        /// <summary>Takes back the perks of a save. Call before the health is restored.</summary>
        public void Restore(List<string> names, int pendingPicks)
        {
            taken.Clear();
            foreach (string perkName in names)
            {
                PerkData perk = Array.Find(allPerks, p => p.name == perkName);
                if (perk != null)
                {
                    taken.Add(perk);
                }
            }

            Apply();
            pending = pendingPicks;
            if (pending > 0)
            {
                // The perk screen starts listening in its own OnEnable: ask one frame later.
                StartCoroutine(OfferNextFrame());
            }
        }

        private System.Collections.IEnumerator OfferNextFrame()
        {
            yield return null;
            Offer();
        }

        public int CountOf(PerkData perk)
        {
            int count = 0;
            foreach (PerkData owned in taken)
            {
                if (owned == perk)
                {
                    count++;
                }
            }

            return count;
        }

        private List<PerkData> PickOffer()
        {
            List<PerkData> available = new List<PerkData>();
            List<PerkData> offer = new List<PerkData>();
            foreach (PerkData perk in allPerks)
            {
                bool isAllowed = CountOf(perk) < perk.MaxStacks
                                 && (perk.Requires == null || CountOf(perk.Requires) > 0);
                if (!isAllowed)
                {
                    continue;
                }

                if (perk.IsOfferedFirst && offer.Count < choices)
                {
                    offer.Add(perk);
                }
                else
                {
                    available.Add(perk);
                }
            }

            while (offer.Count < choices && available.Count > 0)
            {
                int index = UnityEngine.Random.Range(0, available.Count);
                offer.Add(available[index]);
                available.RemoveAt(index);
            }

            return offer;
        }

        /// <summary>Sets every stat from scratch, so applying twice never stacks by mistake.</summary>
        private void Apply()
        {
            bool hasDash = false;
            int extraCharges = 0;
            float reload = 1f;
            float extraHealth = 0f;
            float ammo = 1f;
            float melee = 1f;

            foreach (PerkData perk in taken)
            {
                switch (perk.Effect)
                {
                    case PerkEffect.UnlockDash:
                        hasDash = true;
                        break;
                    case PerkEffect.ExtraDashCharge:
                        extraCharges++;
                        break;
                    case PerkEffect.ReloadSpeed:
                        reload += perk.Value;
                        break;
                    case PerkEffect.MaxHealth:
                        extraHealth += perk.Value;
                        break;
                    case PerkEffect.AmmoFind:
                        ammo += perk.Value;
                        break;
                    case PerkEffect.MeleeDamage:
                        melee += perk.Value;
                        break;
                }
            }

            dash.SetUnlocked(hasDash || dash.IsUnlockedByDefault, extraCharges);
            AmmoFindMultiplier = ammo;
            weapons.SetPerkMultipliers(reload, melee);
            float current = health.Current;
            float gained = Mathf.Max(0f, baseMaxHealth + extraHealth - health.Max);
            health.SetMax(baseMaxHealth + extraHealth);
            // New maximum health comes filled, the rest stays as it was.
            health.SetCurrent(Mathf.Min(current + gained, health.Max));
        }
    }
}
