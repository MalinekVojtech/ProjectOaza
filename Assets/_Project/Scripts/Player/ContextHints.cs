using ProjectOaza.AI;
using ProjectOaza.Combat;
using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.Player
{
    /// <summary>Explains a control the first time the player needs it.</summary>
    [RequireComponent(typeof(PlayerInventory), typeof(PlayerHints), typeof(PlayerGrenades))]
    public sealed class ContextHints : MonoBehaviour
    {
        private const float CheckInterval = 0.5f;

        [SerializeField, Range(0f, 1f)] private float lowHealth = 0.4f;
        [Tooltip("Cells the player must carry before the shop is explained.")]
        [SerializeField, Min(0)] private int cellsForShopHint = 40;

        private PlayerInventory inventory;
        private PlayerHints hints;
        private PlayerGrenades grenades;
        private float timer;

        private void Awake()
        {
            inventory = GetComponent<PlayerInventory>();
            hints = GetComponent<PlayerHints>();
            grenades = GetComponent<PlayerGrenades>();
        }

        private void OnEnable()
        {
            GameNoise.Made += OnNoise;
            WorldClock.NightChanged += OnNightChanged;
            Enemy.AnyDamaged += OnEnemyDamaged;
            grenades.CountChanged += OnThrowableCountChanged;
        }

        private void OnDisable()
        {
            GameNoise.Made -= OnNoise;
            WorldClock.NightChanged -= OnNightChanged;
            Enemy.AnyDamaged -= OnEnemyDamaged;
            grenades.CountChanged -= OnThrowableCountChanged;
        }

        private void OnNoise(Vector3 position, float radius)
        {
            hints.ShowOnce("Hint.Noise", "Gunshots are loud and bring zombies running. Melee weapons are quiet.");
        }

        private void OnNightChanged(bool isNight)
        {
            if (!isNight || !WorldClock.HasSky)
            {
                return;
            }

            hints.Show("Night falls.");
            hints.ShowOnce("Hint.Night",
                "At night more zombies hunt you and elites are common - but everything drops more loot. F turns on the flashlight.");
        }

        private void OnEnemyDamaged(Enemy enemy, DamageInfo damage, float amount)
        {
            if (enemy.TryGetComponent(out EliteEnemy elite) && elite.IsElite)
            {
                hints.ShowOnce("Hint.Elite", "A glowing elite! It is much tougher than usual, but drops extra loot.");
            }
        }

        private void OnThrowableCountChanged(GrenadeData type, int count)
        {
            if (count > 0 && type == grenades.GetData(1))
            {
                hints.ShowOnce("Hint.Molotov",
                    "You have a molotov. Press T to aim, click to throw. The fire burns everything in it - even armor.");
            }
        }

        private void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f)
            {
                return;
            }

            timer = CheckInterval;
            CheckWeapon();
            CheckHealth();
            CheckWeaponCount();

            if (inventory.Cells >= cellsForShopHint)
            {
                hints.ShowOnce("Hint.Shop",
                    "Mutated Cells are money. Spend them at the shop in a safehouse - and save there too.");
            }
        }

        private void CheckWeapon()
        {
            if (!(inventory.Weapons.Current is RangedWeapon gun) || gun.IsReloading || gun.Magazine > 0)
            {
                return;
            }

            if (gun.Reserve > 0)
            {
                hints.ShowOnce("Hint.Reload", "Empty magazine! Press R to reload.");
            }
            else
            {
                hints.ShowOnce("Hint.NoAmmo",
                    "Out of ammo. Melee weapons (1) never run out - and the shop sells more bullets.");
            }
        }

        private void CheckHealth()
        {
            HealthSystem health = inventory.Health;
            if (!health.IsDead && health.Current < health.Max * lowHealth && inventory.Medkits.Count > 0)
            {
                hints.ShowOnce("Hint.Heal", "You are badly hurt. Press H to use a medkit.");
            }
        }

        private void CheckWeaponCount()
        {
            int owned = 0;
            foreach (Weapon weapon in inventory.Weapons.All)
            {
                if (inventory.Weapons.Owns(weapon.Data))
                {
                    owned++;
                }
            }

            if (owned >= 3)
            {
                hints.ShowOnce("Hint.Switch", "Switch weapons with Q or the number keys 1 - 4. Press 1 again to swap melee weapons.");
            }
        }
    }
}
