using System;
using ProjectOaza.AI;
using ProjectOaza.Combat;
using ProjectOaza.Core;
using ProjectOaza.Player;
using UnityEngine;
using UnityEngine.AI;

namespace ProjectOaza.Systems
{
    /// <summary>
    /// Runs the arena: endless waves that grow every round, a boss every few waves,
    /// a short break with supplies between them, and the record when the player falls.
    /// </summary>
    // Before the player's own Start, so the loadout is ready before anything looks at it.
    [DefaultExecutionOrder(-40)]
    public sealed class ArenaDirector : MonoBehaviour
    {
        private const string PlayerTag = "Player";
        private const int SpawnAttempts = 12;

        [SerializeField] private ArenaData data;

        private PlayerInventory player;
        private NavMeshPath path;
        private int toSpawn;
        private float spawnTimer;
        private bool isEnded;
        private float hourBeforeModifier = -1f;

        /// <summary>A wave has begun. Gives its number, the boss that came with it and its twist; both may be null.</summary>
        public event Action<int, Enemy, ArenaModifier> WaveStarted;

        /// <summary>A wave was cleared and a break begins.</summary>
        public event Action<int> WaveCleared;

        /// <summary>The player fell. Gives the waves survived, the kills and whether it is a new record.</summary>
        public event Action<int, int, bool> Ended;

        public int Wave { get; private set; }

        /// <summary>The twist of the current wave, or null.</summary>
        public ArenaModifier Modifier { get; private set; }
        public int WavesSurvived { get; private set; }
        public int Alive { get; private set; }
        public int Remaining => Alive + toSpawn;
        public bool IsBreak => BreakTimeLeft > 0f;
        public float BreakTimeLeft { get; private set; }
        public int Kills => GameManager.Instance.Stats.kills;

        private void Awake()
        {
            GameManager.Instance.EnterArena();
        }

        private void Start()
        {
            player = GameObject.FindGameObjectWithTag(PlayerTag).GetComponent<PlayerInventory>();
            path = new NavMeshPath();
            GiveLoadout();
            player.Health.Died += OnPlayerDied;
            BreakTimeLeft = data.FirstBreak;
        }

        private void OnDestroy()
        {
            if (player != null)
            {
                player.Health.Died -= OnPlayerDied;
            }
        }

        private void Update()
        {
            if (isEnded)
            {
                return;
            }

            if (IsBreak)
            {
                BreakTimeLeft -= Time.deltaTime;
                if (BreakTimeLeft <= 0f)
                {
                    StartWave();
                }

                return;
            }

            spawnTimer -= Time.deltaTime;
            if (toSpawn > 0 && Alive < data.MaxAlive && spawnTimer <= 0f)
            {
                spawnTimer = data.SpawnInterval;
                Enemy special = Modifier != null ? Modifier.PickEnemy() : null;
                float eliteChance = Modifier != null && Modifier.EliteChance >= 0f
                    ? Modifier.EliteChance
                    : data.GetEliteChance(Wave);
                if (Spawn(special != null ? special : data.PickEnemy(Wave), eliteChance) != null)
                {
                    toSpawn--;
                }
            }

            if (toSpawn == 0 && Alive == 0)
            {
                EndWave();
            }
        }

        private void GiveLoadout()
        {
            for (int i = data.Weapons.Length - 1; i >= 0; i--)
            {
                // Backwards, so the first weapon of the list ends up in the hands.
                player.Weapons.Unlock(data.Weapons[i]);
            }

            if (data.Grenade != null)
            {
                player.Grenades.SetCount(data.Grenade, data.StartGrenades);
            }

            player.Medkits.SetCount(data.StartMedkits);
        }

        private void StartWave()
        {
            Wave++;
            BreakTimeLeft = 0f;
            Modifier = data.PickModifier(Wave, Modifier);
            float countMultiplier = Modifier != null ? Modifier.CountMultiplier : 1f;
            if (Modifier != null && Modifier.SetHour >= 0f)
            {
                hourBeforeModifier = WorldClock.Hours;
                WorldClock.Hours = Modifier.SetHour;
            }

            toSpawn = Mathf.Max(1, Mathf.RoundToInt(
                data.GetCount(Wave) * GameManager.Instance.Difficulty.EnemyCountMultiplier * countMultiplier));

            Enemy bossPrefab = data.GetBoss(Wave);
            Enemy boss = bossPrefab != null ? Spawn(bossPrefab, 0f) : null;
            if (boss != null)
            {
                // The arena boss is not the story boss: beating it must not count in the story.
                Destroy(boss.GetComponent<BossProgress>());
            }

            WaveStarted?.Invoke(Wave, boss, Modifier);
        }

        private void EndWave()
        {
            WavesSurvived = Wave;
            BreakTimeLeft = data.BreakTime;
            if (hourBeforeModifier >= 0f)
            {
                // A blackout lasts one wave only.
                WorldClock.Hours = hourBeforeModifier;
                hourBeforeModifier = -1f;
            }

            player.Weapons.AddAmmo(data.RewardAmmoBoxes);
            player.Medkits.SetCount(player.Medkits.Count + data.RewardMedkits);
            if (data.Grenade != null)
            {
                player.Grenades.SetCount(data.Grenade, player.Grenades.GetCount(data.Grenade) + data.RewardGrenades);
            }

            player.Health.Heal(data.RewardHealing);
            WaveCleared?.Invoke(Wave);
            if (data.GetBoss(Wave) != null)
            {
                player.GetComponent<PlayerPerks>().Earn();
            }
        }

        /// <summary>Puts an enemy somewhere around the player, out of reach of the first swing.</summary>
        private Enemy Spawn(Enemy prefab, float eliteChance)
        {
            if (!TryFindSpawnPoint(out Vector3 point))
            {
                return null;
            }

            Vector3 toPlayer = player.transform.position - point;
            toPlayer.y = 0f;
            Enemy enemy = Instantiate(prefab, point, Quaternion.LookRotation(toPlayer), transform);
            enemy.HuntOnStart();
            // Far spawns or a running player must never leave an enemy lost and the wave unfinished.
            enemy.IsRelentless = true;
            if (UnityEngine.Random.value < eliteChance && enemy.TryGetComponent(out EliteEnemy elite))
            {
                elite.ForceElite();
            }

            Alive++;
            enemy.Health.Died += () => Alive--;
            return enemy;
        }

        private bool TryFindSpawnPoint(out Vector3 point)
        {
            Vector3 center = player.transform.position;
            for (int i = 0; i < SpawnAttempts; i++)
            {
                float angle = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                float distance = UnityEngine.Random.Range(data.MinSpawnDistance, data.MaxSpawnDistance);
                Vector3 guess = center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * distance;
                if (!NavMesh.SamplePosition(guess, out NavMeshHit hit, 3f, NavMesh.AllAreas))
                {
                    continue;
                }

                // Skip closed yards and roofs the enemy could never leave.
                if (NavMesh.CalculatePath(hit.position, center, NavMesh.AllAreas, path)
                    && path.status == NavMeshPathStatus.PathComplete)
                {
                    point = hit.position;
                    return true;
                }
            }

            point = default;
            return false;
        }

        private void OnPlayerDied()
        {
            isEnded = true;
            bool isRecord = ArenaRecords.Submit(gameObject.scene.name, WavesSurvived, Kills);
            Ended?.Invoke(WavesSurvived, Kills, isRecord);
        }
    }
}
