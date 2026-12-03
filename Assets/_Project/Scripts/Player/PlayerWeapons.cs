using System;
using ProjectOaza.Combat;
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

        private PlayerInputReader input;
        private PlayerAim aim;
        private Weapon[] weapons;
        private int currentIndex;

        public event Action<Weapon> WeaponChanged;

        public Weapon Current => weapons[currentIndex];

        private void Awake()
        {
            input = GetComponent<PlayerInputReader>();
            aim = GetComponent<PlayerAim>();

            weapons = new Weapon[weaponPrefabs.Length];
            for (int i = 0; i < weapons.Length; i++)
            {
                weapons[i] = Instantiate(weaponPrefabs[i], weaponSocket);
                weapons[i].gameObject.SetActive(i == currentIndex);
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

        private void Reload()
        {
            if (Current is RangedWeapon gun)
            {
                gun.TryReload();
            }
        }

        private void EquipNext()
        {
            Equip((currentIndex + 1) % weapons.Length);
        }

        private void Equip(int index)
        {
            if (index == currentIndex || index >= weapons.Length)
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
