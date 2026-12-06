using System;
using ProjectOaza.AI;
using ProjectOaza.Combat;
using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>Balance of the arena mode: who comes in which wave, how many, and what the player gets.</summary>
    [CreateAssetMenu(fileName = "Arena", menuName = "Project Oaza/Arena")]
    public sealed class ArenaData : ScriptableObject
    {
        [Header("Waves")]
        [SerializeField] private ArenaEnemy[] enemies;
        [SerializeField, Min(1)] private int firstWaveCount = 6;
        [Tooltip("Enemies added with every wave.")]
        [SerializeField, Min(0f)] private float extraPerWave = 3f;
        [Tooltip("Never more enemies alive at once, the rest wait for a free place.")]
        [SerializeField, Min(1)] private int maxAlive = 14;
        [Tooltip("Seconds between two spawned enemies.")]
        [SerializeField, Min(0f)] private float spawnInterval = 0.5f;
        [Tooltip("Chance of an elite enemy added with every wave.")]
        [SerializeField, Range(0f, 1f)] private float eliteChancePerWave = 0.025f;
        [SerializeField, Range(0f, 1f)] private float maxEliteChance = 0.35f;

        [Header("Bosses")]
        [Tooltip("Every this many waves a boss comes along with the horde.")]
        [SerializeField, Min(1)] private int bossEvery = 5;
        [Tooltip("Taken in order, then from the start again.")]
        [SerializeField] private Enemy[] bosses;

        [Header("Special waves")]
        [SerializeField] private ArenaModifier[] modifiers;
        [Tooltip("No special waves before this one.")]
        [SerializeField, Min(1)] private int modifiersFromWave = 3;
        [SerializeField, Range(0f, 1f)] private float modifierChance = 0.35f;

        [Header("Breaks")]
        [SerializeField, Min(0f)] private float firstBreak = 6f;
        [SerializeField, Min(0f)] private float breakTime = 12f;

        [Header("Spawning")]
        [SerializeField, Min(1f)] private float minSpawnDistance = 16f;
        [SerializeField, Min(1f)] private float maxSpawnDistance = 28f;

        [Header("Start")]
        [Tooltip("The first one is held at the start.")]
        [SerializeField] private WeaponData[] weapons;
        [SerializeField] private GrenadeData grenade;
        [SerializeField, Min(0)] private int startGrenades = 1;
        [SerializeField, Min(0)] private int startMedkits = 1;

        [Header("Reward for every wave")]
        [SerializeField, Min(0)] private int rewardAmmoBoxes = 2;
        [SerializeField, Min(0)] private int rewardMedkits = 1;
        [SerializeField, Min(0)] private int rewardGrenades = 1;
        [SerializeField, Min(0f)] private float rewardHealing = 25f;

        public int MaxAlive => maxAlive;
        public float SpawnInterval => spawnInterval;
        public float FirstBreak => firstBreak;
        public float BreakTime => breakTime;
        public float MinSpawnDistance => minSpawnDistance;
        public float MaxSpawnDistance => maxSpawnDistance;
        public WeaponData[] Weapons => weapons;
        public GrenadeData Grenade => grenade;
        public int StartGrenades => startGrenades;
        public int StartMedkits => startMedkits;
        public int RewardAmmoBoxes => rewardAmmoBoxes;
        public int RewardMedkits => rewardMedkits;
        public int RewardGrenades => rewardGrenades;
        public float RewardHealing => rewardHealing;

        public int GetCount(int wave)
        {
            return firstWaveCount + Mathf.RoundToInt(extraPerWave * (wave - 1));
        }

        public float GetEliteChance(int wave)
        {
            return Mathf.Min(maxEliteChance, eliteChancePerWave * (wave - 1));
        }

        /// <summary>The boss of this wave, or null.</summary>
        public Enemy GetBoss(int wave)
        {
            if (bosses.Length == 0 || wave % bossEvery != 0)
            {
                return null;
            }

            return bosses[(wave / bossEvery - 1) % bosses.Length];
        }

        /// <summary>A special twist for this wave, or null. Never on boss waves and never twice in a row.</summary>
        public ArenaModifier PickModifier(int wave, ArenaModifier previous)
        {
            if (modifiers.Length == 0 || wave < modifiersFromWave || GetBoss(wave) != null
                || UnityEngine.Random.value > modifierChance)
            {
                return null;
            }

            ArenaModifier pick = modifiers[UnityEngine.Random.Range(0, modifiers.Length)];
            return pick == previous && modifiers.Length > 1 ? PickModifier(wave, previous) : pick;
        }

        /// <summary>A random enemy allowed in this wave. Rarer ones have a smaller weight.</summary>
        public Enemy PickEnemy(int wave)
        {
            float total = 0f;
            foreach (ArenaEnemy enemy in enemies)
            {
                total += enemy.GetWeight(wave);
            }

            float roll = UnityEngine.Random.value * total;
            foreach (ArenaEnemy enemy in enemies)
            {
                roll -= enemy.GetWeight(wave);
                if (roll <= 0f && enemy.GetWeight(wave) > 0f)
                {
                    return enemy.Prefab;
                }
            }

            return enemies[0].Prefab;
        }

        [Serializable]
        private sealed class ArenaEnemy
        {
            [SerializeField] private Enemy prefab;
            [SerializeField, Min(1)] private int fromWave = 1;
            [SerializeField, Min(0f)] private float weight = 1f;

            public Enemy Prefab => prefab;

            public float GetWeight(int wave)
            {
                return wave >= fromWave ? weight : 0f;
            }
        }
    }
}
