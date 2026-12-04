using System;
using System.Collections.Generic;
using ProjectOaza.Combat;
using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.Player
{
    /// <summary>Holds the player's weapons, switches between them and attacks with the current one.</summary>
    [RequireComponent(typeof(PlayerInputReader), typeof(PlayerAim))]
    public sealed class PlayerWeapons : MonoBehaviour
    {
        [SerializeField] private Transform weaponSocket;
        [Tooltip("Order matches the number keys 1, 2, 3...")]
        [SerializeField] private Weapon[] weaponPrefabs;
        [Tooltip("How many weapons from the list the player has at the start. The rest must be found.")]
        [SerializeField, Min(1)] private int startingWeapons = 2;

        private PlayerInputReader input;
        private PlayerAim aim;
        private Weapon[] weapons;
        private bool[] owned;
        private int currentIndex;

        public event Action<Weapon> WeaponChanged;

        public Weapon Current => weapons[currentIndex];

        /// <summary>All weapons in slot order, including those not found yet.</summary>
        public IReadOnlyList<Weapon> All => weapons;

        private void Awake()
        {
            input = GetComponent<PlayerInputReader>();
            aim = GetComponent<PlayerAim>();

            weapons = new Weapon[weaponPrefabs.Length];
            owned = new bool[weaponPrefabs.Length];
            for (int i = 0; i < weapons.Length; i++)
            {
                weapons[i] = Instantiate(weaponPrefabs[i], weaponSocket);
                weapons[i].gameObject.SetActive(i == currentIndex);
                owned[i] = i < startingWeapons;
            }
        }

        private void OnEnable()
        {
            input.ReloadPressed += Reload;
            input.WeaponSlotPressed += Equip;
            input.NextWeaponPressed += EquipNext;
        }

        private void OnDisable()
        {
            input.ReloadPressed -= Reload;
            input.WeaponSlotPressed -= Equip;
            input.NextWeaponPressed -= EquipNext;
        }

        private void Update()
        {
            bool wantsAttack = Current.Data.IsAutomatic ? input.IsAttackHeld : input.WasAttackPressed;
            if (wantsAttack)
            {
                Current.TryAttack(aim.AimOrigin, aim.AimDirection);
            }
        }

        public bool Owns(WeaponData data)
        {
            return owned[FindIndex(data.name)];
        }

        public void Unlock(WeaponData data)
        {
            int index = FindIndex(data.name);
            owned[index] = true;
            Equip(index);
        }

        /// <summary>Adds one ammo box to every owned gun.</summary>
        public void AddAmmo(float multiplier)
        {
            for (int i = 0; i < weapons.Length; i++)
            {
                if (owned[i] && weapons[i] is RangedWeapon gun)
                {
                    gun.AddAmmo(multiplier);
                }
            }
        }

        public List<WeaponSave> Capture()
        {
            List<WeaponSave> saves = new List<WeaponSave>();
            for (int i = 0; i < weapons.Length; i++)
            {
                if (owned[i])
                {
                    saves.Add(weapons[i].Capture());
                }
            }

            return saves;
        }

        public void Restore(List<WeaponSave> saves)
        {
            foreach (WeaponSave save in saves)
            {
                int index = FindIndex(save.weapon);
                owned[index] = true;
                weapons[index].Restore(save);
            }
        }

        public void EquipNext()
        {
            int next = currentIndex;
            do
            {
                next = (next + 1) % weapons.Length;
            }
            while (!owned[next]);

            Equip(next);
        }

        private int FindIndex(string weaponName)
        {
            return Array.FindIndex(weapons, weapon => weapon.Data.name == weaponName);
        }

        private void Reload()
        {
            if (Current is RangedWeapon gun)
            {
                gun.TryReload();
            }
        }

        private void Equip(int index)
        {
            if (index == currentIndex || index >= weapons.Length || !owned[index])
            {
                return;
            }

            Current.gameObject.SetActive(false);
            currentIndex = index;
            Current.gameObject.SetActive(true);
            WeaponChanged?.Invoke(Current);
        }
    }
}
