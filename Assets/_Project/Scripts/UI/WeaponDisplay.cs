using ProjectOaza.Combat;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectOaza.UI
{
    /// <summary>Current weapon, its ammo and the row of weapon slots.</summary>
    public sealed class WeaponDisplay : HudElement
    {
        private const float LowAmmo = 0.25f;

        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text magazineText;
        [SerializeField] private TMP_Text reserveText;
        [SerializeField] private Image reloadBar;
        [SerializeField] private Color normalAmmoColor = Color.white;
        [SerializeField] private Color lowAmmoColor = Color.red;

        [Header("Slots")]
        [SerializeField] private Transform slotList;
        [SerializeField] private WeaponSlot slotPrefab;

        private WeaponSlot[] slots;
        private RangedWeapon gun;

        private void Start()
        {
            slots = new WeaponSlot[Player.Weapons.SlotCount];
            for (int i = 0; i < slots.Length; i++)
            {
                slots[i] = Instantiate(slotPrefab, slotList);
            }

            Player.Weapons.WeaponChanged += ShowWeapon;
            ShowWeapon(Player.Weapons.Current);
        }

        private void OnDestroy()
        {
            Player.Weapons.WeaponChanged -= ShowWeapon;
            TrackGun(null);
        }

        private void Update()
        {
            reloadBar.fillAmount = gun != null && gun.IsReloading ? gun.ReloadProgress : 0f;
        }

        private void ShowWeapon(Weapon weapon)
        {
            icon.sprite = weapon.Data.Icon;
            nameText.text = weapon.Data.DisplayName;

            // Weapons that share a number key share a slot, which shows the one the key would pick.
            for (int i = 0; i < slots.Length; i++)
            {
                int key = i + 1;
                Weapon slotWeapon = Player.Weapons.GetSlotWeapon(key);
                slots[i].SetWeapon(slotWeapon != null ? slotWeapon.Data.Icon : null, key);
                slots[i].Show(Player.Weapons.OwnsAnyInSlot(key), weapon.Data.Slot == key);
            }

            TrackGun(weapon as RangedWeapon);
            ShowAmmo();
        }

        private void TrackGun(RangedWeapon newGun)
        {
            if (gun != null)
            {
                gun.AmmoChanged -= ShowAmmo;
            }

            gun = newGun;

            if (gun != null)
            {
                gun.AmmoChanged += ShowAmmo;
            }
        }

        private void ShowAmmo()
        {
            magazineText.text = gun != null ? gun.Magazine.ToString() : string.Empty;
            reserveText.text = gun != null ? $"/ {gun.Reserve}" : string.Empty;

            if (gun != null)
            {
                bool isLow = gun.Magazine <= gun.MagazineSize * LowAmmo;
                magazineText.color = isLow ? lowAmmoColor : normalAmmoColor;
            }
        }
    }
}
