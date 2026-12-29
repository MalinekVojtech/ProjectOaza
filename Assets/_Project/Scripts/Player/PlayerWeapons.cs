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
        [Tooltip("Q goes through them in this order. Each weapon's data says which number key selects it.")]
        [SerializeField] private Weapon[] weaponPrefabs;
        [Tooltip("Weapons the player has at the start. The rest must be found or bought. The first one is held.")]
        [SerializeField] private WeaponData[] startingWeapons;

        private PlayerInputReader input;
        private PlayerAim aim;
        private Weapon[] weapons;
        private bool[] owned;
        private int currentIndex;

        /// <summary>For each number key, the weapon that was used with it last.</summary>
        private readonly Dictionary<int, int> lastInSlot = new Dictionary<int, int>();

        public event Action<Weapon> WeaponChanged;

        public Weapon Current => weapons[currentIndex];

        /// <summary>All weapons in slot order, including those not found yet.</summary>
        public IReadOnlyList<Weapon> All => weapons;

        /// <summary>The highest number key any weapon uses.</summary>
        public int SlotCount
        {
            get
            {
                int count = 0;
                foreach (Weapon weapon in weapons)
                {
                    count = Mathf.Max(count, weapon.Data.Slot);
                }

                return count;
            }
        }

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
                owned[i] = Array.IndexOf(startingWeapons, weapons[i].Data) >= 0;
                if (owned[i])
                {
                    Codex.Unlock(Codex.Weapons, weapons[i].Data.name);
                }
            }
        }

        private void OnEnable()
        {
            input.ReloadPressed += Reload;
            input.WeaponSlotPressed += EquipSlot;
            input.NextWeaponPressed += EquipNext;
        }

        private void OnDisable()
        {
            input.ReloadPressed -= Reload;
            input.WeaponSlotPressed -= EquipSlot;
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

        public bool OwnsAnyInSlot(int slot)
        {
            for (int i = 0; i < weapons.Length; i++)
            {
                if (owned[i] && weapons[i].Data.Slot == slot)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The weapon the number key would pick now, for the HUD. Not necessarily owned.</summary>
        public Weapon GetSlotWeapon(int slot)
        {
            if (Current.Data.Slot == slot)
            {
                return Current;
            }

            if (lastInSlot.TryGetValue(slot, out int last) && owned[last])
            {
                return weapons[last];
            }

            Weapon firstInSlot = null;
            for (int i = 0; i < weapons.Length; i++)
            {
                if (weapons[i].Data.Slot != slot)
                {
                    continue;
                }

                if (owned[i])
                {
                    return weapons[i];
                }

                firstInSlot ??= weapons[i];
            }

            return firstInSlot;
        }

        public void Unlock(WeaponData data)
        {
            int index = FindIndex(data.name);
            owned[index] = true;
            Codex.Unlock(Codex.Weapons, data.name);
            Equip(index);
        }

        /// <summary>The weapon made from the data, owned or not.</summary>
        public Weapon Find(WeaponData data)
        {
            return weapons[FindIndex(data.name)];
        }

        /// <summary>Takes an owned weapon into the hands.</summary>
        public void Equip(WeaponData data)
        {
            Equip(FindIndex(data.name));
        }

        /// <summary>Selects the weapon of a number key, or the next one with that key when one is already held.</summary>
        public void EquipSlot(int slotIndex)
        {
            int slot = slotIndex + 1;
            if (Current.Data.Slot == slot)
            {
                for (int step = 1; step < weapons.Length; step++)
                {
                    int next = (currentIndex + step) % weapons.Length;
                    if (owned[next] && weapons[next].Data.Slot == slot)
                    {
                        Equip(next);
                        return;
                    }
                }

                return;
            }

            Weapon weapon = GetSlotWeapon(slot);
            if (weapon != null && owned[System.Array.IndexOf(weapons, weapon)])
            {
                Equip(System.Array.IndexOf(weapons, weapon));
            }
        }

        /// <summary>Applies the perks: faster reloading for guns, harder hits for melee weapons.</summary>
        public void SetPerkMultipliers(float reloadSpeed, float meleeDamage)
        {
            foreach (Weapon weapon in weapons)
            {
                if (weapon is RangedWeapon gun)
                {
                    gun.PerkReloadSpeed = reloadSpeed;
                }
                else
                {
                    weapon.PerkDamageMultiplier = meleeDamage;
                }
            }
        }

        /// <summary>At least one owned gun has room for more spare rounds.</summary>
        public bool CanTakeAmmo()
        {
            for (int i = 0; i < weapons.Length; i++)
            {
                if (owned[i] && weapons[i] is RangedWeapon gun && !gun.IsAmmoFull)
                {
                    return true;
                }
            }

            return false;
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
                if (index < 0)
                {
                    // A weapon that no longer exists in the game.
                    continue;
                }

                owned[index] = true;
                Codex.Unlock(Codex.Weapons, save.weapon);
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
            if (index == currentIndex || index < 0 || index >= weapons.Length || !owned[index])
            {
                return;
            }

            Current.gameObject.SetActive(false);
            currentIndex = index;
            lastInSlot[Current.Data.Slot] = index;
            Current.gameObject.SetActive(true);
            WeaponChanged?.Invoke(Current);
        }
    }
}
