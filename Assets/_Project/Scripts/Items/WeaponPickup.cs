using ProjectOaza.Combat;
using UnityEngine;

namespace ProjectOaza.Items
{
    /// <summary>Unlocks a weapon. Disappears when the loaded save already has it.</summary>
    public sealed class WeaponPickup : Pickup
    {
        [SerializeField] private WeaponData weapon;

        protected override void Start()
        {
            base.Start();
            if (Player.Weapons.Owns(weapon))
            {
                Destroy(gameObject);
            }
        }

        protected override void Collect()
        {
            Player.Weapons.Unlock(weapon);
        }
    }
}
