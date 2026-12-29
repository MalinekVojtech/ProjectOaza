using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.Combat
{
    [CreateAssetMenu(fileName = "RangedWeapon", menuName = "Project Oaza/Ranged Weapon")]
    public sealed class RangedWeaponData : WeaponData
    {
        [Header("Ammo")]
        [SerializeField, Min(1)] private int magazineSize = 12;
        [SerializeField, Min(0)] private int startingReserve = 60;
        [Tooltip("The most spare rounds the player can carry before any upgrade, not counting the magazine.")]
        [SerializeField, Min(1)] private int maxReserve = 120;
        [Tooltip("How many more spare rounds each capacity upgrade from the shop allows.")]
        [SerializeField, Min(0)] private int reservePerUpgrade = 40;
        [SerializeField, Min(0)] private int maxReserveUpgrades = 2;
        [Tooltip("Ammo from one ammo box.")]
        [SerializeField, Min(1)] private int ammoPerBox = 12;
        [SerializeField, Min(0f)] private float reloadTime = 1.2f;

        [Header("Shot")]
        [Tooltip("Projectiles per shot. Damage and knockback apply to each one.")]
        [SerializeField, Min(1)] private int pelletCount = 1;
        [Tooltip("Total width of the random spread in degrees.")]
        [SerializeField, Range(0f, 90f)] private float spreadAngle = 2f;
        [Tooltip("How much each shot shakes the camera, from 0 to 1.")]
        [SerializeField, Range(0f, 1f)] private float fireShake = 0.05f;
        [Tooltip("Enemies this close hear each shot and come to look. 0 = silent.")]
        [SerializeField, Min(0f)] private float noiseRadius = 20f;

        [Header("Gun sound")]
        [SerializeField] private SoundData reloadSound;
        [SerializeField] private SoundData reloadDoneSound;
        [Tooltip("Pulling the trigger with no ammo left at all.")]
        [SerializeField] private SoundData emptySound;

        public SoundData ReloadSound => reloadSound;
        public SoundData ReloadDoneSound => reloadDoneSound;
        public SoundData EmptySound => emptySound;
        public int MagazineSize => magazineSize;
        public int StartingReserve => startingReserve;
        public int MaxReserve => maxReserve;
        public int ReservePerUpgrade => reservePerUpgrade;
        public int MaxReserveUpgrades => maxReserveUpgrades;
        public int AmmoPerBox => ammoPerBox;
        public float ReloadTime => reloadTime;
        public int PelletCount => pelletCount;
        public float SpreadAngle => spreadAngle;
        public float FireShake => fireShake;
        public float NoiseRadius => noiseRadius;
    }
}
