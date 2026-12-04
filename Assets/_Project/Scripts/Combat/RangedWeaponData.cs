using UnityEngine;

namespace ProjectOaza.Combat
{
    [CreateAssetMenu(fileName = "RangedWeapon", menuName = "Project Oaza/Ranged Weapon")]
    public sealed class RangedWeaponData : WeaponData
    {
        [Header("Ammo")]
        [SerializeField, Min(1)] private int magazineSize = 12;
        [SerializeField, Min(0)] private int startingReserve = 60;
        [Tooltip("Ammo from one ammo box.")]
        [SerializeField, Min(1)] private int ammoPerBox = 12;
        [SerializeField, Min(0f)] private float reloadTime = 1.2f;

        [Header("Shot")]
        [Tooltip("Projectiles per shot. Damage and knockback apply to each one.")]
        [SerializeField, Min(1)] private int pelletCount = 1;
        [Tooltip("Total width of the random spread in degrees.")]
        [SerializeField, Range(0f, 90f)] private float spreadAngle = 2f;

        public int MagazineSize => magazineSize;
        public int StartingReserve => startingReserve;
        public int AmmoPerBox => ammoPerBox;
        public float ReloadTime => reloadTime;
        public int PelletCount => pelletCount;
        public float SpreadAngle => spreadAngle;
    }
}
