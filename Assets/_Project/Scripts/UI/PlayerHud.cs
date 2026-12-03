using ProjectOaza.Combat;
using ProjectOaza.Player;
using TMPro;
using UnityEngine;

namespace ProjectOaza.UI
{
    /// <summary>Shows the player's health, current weapon and ammo.</summary>
    public sealed class PlayerHud : MonoBehaviour
    {
        [SerializeField] private HealthSystem health;
        [SerializeField] private PlayerWeapons weapons;
        [SerializeField] private TMP_Text healthText;
        [SerializeField] private TMP_Text weaponText;
        [SerializeField] private TMP_Text ammoText;

        [SerializeField] private GameObject deathMessage;

        private RangedWeapon shownGun;

        private void Start()
        {
            health.HealthChanged += ShowHealth;
            health.Died += ShowDeath;
            weapons.WeaponChanged += ShowWeapon;
            ShowHealth(health.Current, health.Max);
            ShowWeapon(weapons.Current);
        }

        private void OnDestroy()
        {
            health.HealthChanged -= ShowHealth;
            health.Died -= ShowDeath;
            weapons.WeaponChanged -= ShowWeapon;
            TrackGun(null);
        }

        private void ShowHealth(float current, float max)
        {
            healthText.text = $"HP {Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
        }

        private void ShowDeath()
        {
            deathMessage.SetActive(true);
        }

        private void ShowWeapon(Weapon weapon)
        {
            weaponText.text = weapon.Data.DisplayName;
            TrackGun(weapon as RangedWeapon);
            ShowAmmo();
        }

        private void TrackGun(RangedWeapon gun)
        {
            if (shownGun != null)
            {
                shownGun.AmmoChanged -= ShowAmmo;
            }

            shownGun = gun;

            if (shownGun != null)
            {
                shownGun.AmmoChanged += ShowAmmo;
            }
        }

        private void ShowAmmo()
        {
            if (shownGun == null)
            {
                ammoText.text = string.Empty;
                return;
            }

            ammoText.text = shownGun.IsReloading
                ? "Reloading..."
                : $"{shownGun.Magazine} / {shownGun.Reserve}";
        }
    }
}
