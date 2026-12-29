using System;
using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.Combat
{
    /// <summary>Base of all weapons. Handles the attack rate, subclasses handle the attack itself.</summary>
    public abstract class Weapon : MonoBehaviour
    {
        [Tooltip("Everything the attack can hit, including walls.")]
        [SerializeField] private LayerMask hitMask = ~0;

        [Header("Hands")]
        [SerializeField] private Transform rightHandGrip;
        [SerializeField] private Transform leftHandGrip;

        private readonly int[] upgradeLevels = new int[Enum.GetValues(typeof(WeaponStat)).Length];
        private float nextAttackTime;

        public abstract WeaponData Data { get; }
        public Transform RightHandGrip => rightHandGrip;
        public Transform LeftHandGrip => leftHandGrip;
        protected LayerMask HitMask => hitMask;
        protected float Damage => Data.Damage * GetMultiplier(WeaponStat.Damage) * PerkDamageMultiplier;

        /// <summary>Set by the player's perks, on top of the shop upgrades.</summary>
        public float PerkDamageMultiplier { get; set; } = 1f;

        public void TryAttack(Vector3 origin, Vector3 direction)
        {
            if (Time.time < nextAttackTime || !PrepareAttack())
            {
                return;
            }

            nextAttackTime = Time.time + Data.AttackInterval;
            Attack(origin, direction);
        }

        public int GetLevel(WeaponStat stat)
        {
            return upgradeLevels[(int)stat];
        }

        public bool CanUpgrade(WeaponStat stat)
        {
            return HasStat(stat) && GetLevel(stat) < GetMaxLevel(stat);
        }

        public virtual int GetMaxLevel(WeaponStat stat)
        {
            return Data.MaxUpgradeLevel;
        }

        public void Upgrade(WeaponStat stat)
        {
            upgradeLevels[(int)stat]++;
        }

        public virtual WeaponSave Capture()
        {
            return new WeaponSave { weapon = Data.name, upgradeLevels = (int[])upgradeLevels.Clone() };
        }

        public virtual void Restore(WeaponSave save)
        {
            if (save.upgradeLevels != null)
            {
                Array.Copy(save.upgradeLevels, upgradeLevels, Mathf.Min(save.upgradeLevels.Length, upgradeLevels.Length));
            }
        }

        protected float GetMultiplier(WeaponStat stat)
        {
            return GetMultiplierAt(GetLevel(stat));
        }

        /// <summary>How much an upgraded value is multiplied at the given level.</summary>
        public float GetMultiplierAt(int level)
        {
            return 1f + level * Data.UpgradeBonus;
        }

        protected virtual bool HasStat(WeaponStat stat)
        {
            return stat == WeaponStat.Damage;
        }

        /// <summary>Returns false when the weapon cannot attack right now (for example, no ammo).</summary>
        protected virtual bool PrepareAttack()
        {
            return true;
        }

        protected abstract void Attack(Vector3 origin, Vector3 direction);
    }
}
