using System;
using ProjectOaza.AI;
using ProjectOaza.Combat;
using ProjectOaza.Core;
using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>
    /// The goals of this scene in order. The current goal is the first one that is not done yet.
    /// A goal with no condition is never done, so it fits as the last one.
    /// </summary>
    public sealed class ObjectiveTracker : MonoBehaviour
    {
        [SerializeField] private Objective[] objectives;

        private PlayerInventory player;

        /// <summary>Null when every goal is done.</summary>
        public Objective Current
        {
            get
            {
                foreach (Objective objective in objectives)
                {
                    if (!objective.IsDone(player))
                    {
                        return objective;
                    }
                }

                return null;
            }
        }

        private void Awake()
        {
            player = FindAnyObjectByType<PlayerInventory>(FindObjectsInactive.Include);
        }
    }

    [Serializable]
    public sealed class Objective
    {
        [SerializeField] private string text;
        [Tooltip("Where the arrow points. Optional.")]
        [SerializeField] private Transform target;

        [Header("Done when (all that are set)")]
        [SerializeField] private EnemyData bossDefeated;
        [SerializeField] private WeaponData weaponOwned;
        [SerializeField] private DialogueData dialogueHeard;

        public string Text => text;
        public Transform Target => target;

        public bool IsDone(PlayerInventory player)
        {
            if (bossDefeated == null && weaponOwned == null && dialogueHeard == null)
            {
                return false;
            }

            GameManager game = GameManager.Instance;
            return (bossDefeated == null || game.IsBossDefeated(bossDefeated.name))
                   && (weaponOwned == null || (player != null && player.Weapons.Owns(weaponOwned)))
                   && (dialogueHeard == null || game.IsDialogueHeard(dialogueHeard.name));
        }
    }
}
