using System;
using ProjectOaza.Combat;
using UnityEngine;

namespace ProjectOaza.Player
{
    /// <summary>Holds Mutated Cells and gives pickups and shops access to everything the player has.</summary>
    [RequireComponent(typeof(HealthSystem), typeof(PlayerWeapons), typeof(PlayerGrenades))]
    [RequireComponent(typeof(PlayerMedkits))]
    public sealed class PlayerInventory : MonoBehaviour
    {
        public event Action<int> CellsChanged;

        public HealthSystem Health { get; private set; }
        public PlayerWeapons Weapons { get; private set; }
        public PlayerGrenades Grenades { get; private set; }
        public PlayerMedkits Medkits { get; private set; }
        public int Cells { get; private set; }

        /// <summary>Cells collected since the last save.</summary>
        public int UnbankedCells { get; private set; }

        private void Awake()
        {
            Health = GetComponent<HealthSystem>();
            Weapons = GetComponent<PlayerWeapons>();
            Grenades = GetComponent<PlayerGrenades>();
            Medkits = GetComponent<PlayerMedkits>();
        }

        public void AddCells(int amount)
        {
            UnbankedCells += amount;
            ChangeCells(Cells + amount);
        }

        public bool TrySpendCells(int amount)
        {
            if (Cells < amount)
            {
                return false;
            }

            ChangeCells(Cells - amount);
            return true;
        }

        /// <summary>Sets the amount stored in the save.</summary>
        public void SetBankedCells(int amount)
        {
            UnbankedCells = 0;
            ChangeCells(amount);
        }

        private void ChangeCells(int value)
        {
            Cells = value;
            CellsChanged?.Invoke(Cells);
        }
    }
}
