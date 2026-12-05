using System;
using ProjectOaza.AI;
using ProjectOaza.Core;
using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>The way off the island. Ends the game. The ending cutscene flies it, this only spins the rotors.</summary>
    public sealed class EscapeHelicopter : MonoBehaviour, IInteractable
    {
        [SerializeField] private EnemyData requiredBoss;
        [SerializeField] private string prompt = "Escape the island";
        [SerializeField] private string lockedPrompt = "Defeat Project Alpha first";

        [Header("Rotors")]
        [SerializeField] private Transform mainRotor;
        [SerializeField] private Transform tailRotor;
        [SerializeField, Min(0f)] private float maxRotorSpeed = 1400f;
        [SerializeField, Min(0f)] private float rotorAcceleration = 500f;
        [Tooltip("Gets louder as the rotors speed up.")]
        [SerializeField] private LoopingSound rotorSound;

        private float rotorSpeed;
        private bool hasEscaped;

        public event Action Escaped;

        public string Prompt => IsLocked ? lockedPrompt : prompt;

        private bool IsLocked => !GameManager.Instance.IsBossDefeated(requiredBoss.name);

        private void Update()
        {
            if (!hasEscaped)
            {
                return;
            }

            rotorSpeed = Mathf.MoveTowards(rotorSpeed, maxRotorSpeed, rotorAcceleration * Time.deltaTime);
            mainRotor.Rotate(transform.up, rotorSpeed * Time.deltaTime, Space.World);
            tailRotor.Rotate(transform.right, rotorSpeed * Time.deltaTime, Space.World);
            if (rotorSound != null)
            {
                rotorSound.Volume = rotorSpeed / maxRotorSpeed;
            }
        }

        public void Interact(PlayerInventory player)
        {
            if (IsLocked || hasEscaped)
            {
                return;
            }

            hasEscaped = true;
            if (rotorSound != null)
            {
                rotorSound.Volume = 0f;
                rotorSound.enabled = true;
            }

            player.gameObject.SetActive(false);
            Escaped?.Invoke();
        }
    }
}
