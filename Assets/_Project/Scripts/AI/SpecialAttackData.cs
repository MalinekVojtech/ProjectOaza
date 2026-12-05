using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>Balance values of one special attack of a boss or a special enemy.</summary>
    [CreateAssetMenu(fileName = "SpecialAttack", menuName = "Project Oaza/Special Attack")]
    public sealed class SpecialAttackData : ScriptableObject
    {
        [Header("When it is used")]
        [SerializeField, Min(0f)] private float minRange;
        [SerializeField, Min(0f)] private float maxRange = 3.5f;
        [SerializeField, Min(0f)] private float cooldown;

        [Header("Hit")]
        [SerializeField, Min(0f)] private float damage = 30f;
        [SerializeField, Min(0f)] private float knockback = 8f;
        [SerializeField, Min(0.1f)] private float radius = 3f;

        [Header("Timing")]
        [Tooltip("Warning time before the attack lands. The player can dodge during it.")]
        [SerializeField, Min(0.05f)] private float windup = 1.1f;
        [Tooltip("Part of the warning during which the boss still turns to the player.")]
        [SerializeField, Range(0f, 1f)] private float aimPart = 0.5f;
        [Tooltip("Rest after the attack. The best time to hit the boss.")]
        [SerializeField, Min(0f)] private float rest = 1.2f;

        [Header("Enraged boss")]
        [Tooltip("The boss is enraged below this part of its health.")]
        [SerializeField, Range(0f, 1f)] private float enragedHealth = 0.5f;
        [Tooltip("Multiplies warning, rest and cooldown of an enraged boss. Lower = faster.")]
        [SerializeField, Range(0.1f, 1f)] private float enragedTime = 0.7f;

        [Header("Only charge")]
        [SerializeField, Min(0f)] private float chargeDistance = 12f;
        [SerializeField, Min(0.1f)] private float chargeSpeed = 13f;

        [Header("Only shooting, spitting and summoning")]
        [Tooltip("Number of bullets, puddles or living minions.")]
        [SerializeField, Min(1)] private int count = 3;
        [Tooltip("Time between bullets.")]
        [SerializeField, Min(0.01f)] private float interval = 0.12f;
        [Tooltip("Bullets: total angle. Puddles: distance from the player.")]
        [SerializeField, Min(0f)] private float spread = 4f;
        [SerializeField, Min(0f)] private float projectileSpeed = 14f;

        [Header("Sound")]
        [Tooltip("When the windup starts, such as a roar or a scream.")]
        [SerializeField] private SoundData windupSound;
        [Tooltip("When the attack lands. For bursts: every bullet.")]
        [SerializeField] private SoundData executeSound;

        public SoundData WindupSound => windupSound;
        public SoundData ExecuteSound => executeSound;
        public float MinRange => minRange;
        public float MaxRange => maxRange;
        public float Cooldown => cooldown;
        public float Damage => damage;
        public float Knockback => knockback;
        public float Radius => radius;
        public float Windup => windup;
        public float AimPart => aimPart;
        public float Rest => rest;
        public float EnragedHealth => enragedHealth;
        public float EnragedTime => enragedTime;
        public float ChargeDistance => chargeDistance;
        public float ChargeSpeed => chargeSpeed;
        public int Count => count;
        public float Interval => interval;
        public float Spread => spread;
        public float ProjectileSpeed => projectileSpeed;
    }
}
