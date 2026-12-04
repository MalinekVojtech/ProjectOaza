using System;
using ProjectOaza.AI;
using ProjectOaza.Core;
using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>The way off the island. Ends the game.</summary>
    public sealed class EscapeHelicopter : MonoBehaviour, IInteractable
    {
        [SerializeField] private EnemyData requiredBoss;
        [SerializeField] private string prompt = "Escape the island";
        [SerializeField] private string lockedPrompt = "Defeat Project Alpha first";

        [Header("Flight")]
        [SerializeField] private Transform mainRotor;
        [SerializeField] private Transform tailRotor;
        [SerializeField, Min(0f)] private float maxRotorSpeed = 1400f;
        [SerializeField, Min(0f)] private float rotorAcceleration = 500f;
        [SerializeField, Min(0f)] private float flightAcceleration = 2.5f;

        private float rotorSpeed;
        private float flightSpeed;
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

            if (rotorSpeed >= maxRotorSpeed)
            {
                flightSpeed += flightAcceleration * Time.deltaTime;
                transform.position += (Vector3.up + transform.forward * 0.6f) * (flightSpeed * Time.deltaTime);
            }
        }

        public void Interact(PlayerInventory player)
        {
            if (IsLocked)
            {
                return;
            }

            hasEscaped = true;
            player.gameObject.SetActive(false);
            Escaped?.Invoke();
        }
    }
}
