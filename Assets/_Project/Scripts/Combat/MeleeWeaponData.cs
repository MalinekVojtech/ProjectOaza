using UnityEngine;

namespace ProjectOaza.Combat
{
    [CreateAssetMenu(fileName = "MeleeWeapon", menuName = "Project Oaza/Melee Weapon")]
    public sealed class MeleeWeaponData : WeaponData
    {
        [Tooltip("Width of the swing in degrees.")]
        [SerializeField, Range(10f, 360f)] private float arcAngle = 120f;

        public float ArcAngle => arcAngle;
    }
}
