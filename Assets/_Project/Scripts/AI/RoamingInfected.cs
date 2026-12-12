using System.Collections.Generic;
using ProjectOaza.Core;
using ProjectOaza.Player;
using UnityEngine;
using UnityEngine.AI;

namespace ProjectOaza.AI
{
    /// <summary>
    /// Keeps the open map alive: infected keep wandering in out of view around the player, day and night.
    /// They start calm and have to notice the player. Calm ones left far behind fade away, so the crowd
    /// moves with the player instead of piling up where they once were.
    /// </summary>
    public sealed class RoamingInfected : MonoBehaviour
    {
        private const string PlayerTag = "Player";

        [SerializeField] private SpawnTable table;
        [Tooltip("Roamers alive around the player at the same time. Scaled by the difficulty.")]
        [SerializeField, Min(1)] private int maxAlive = 10;
        [Tooltip("Seconds between two roamers while there are fewer than the maximum.")]
        [SerializeField, Min(0.5f)] private float interval = 4f;
        [Tooltip("Roamers appear this far from the player, out of view.")]
        [SerializeField] private Vector2 distance = new Vector2(30f, 42f);
        [Tooltip("Calm roamers farther than this disappear and come back somewhere ahead.")]
        [SerializeField, Min(1f)] private float despawnDistance = 60f;
        [Tooltip("Most roamers the player can kill in one visit of the scene, so they cannot be farmed forever. " +
                 "Scaled by the difficulty.")]
        [SerializeField, Min(0)] private int killBudget = 40;
        [Tooltip("No roamers while the player is this close to a safehouse.")]
        [SerializeField, Min(0f)] private float safeRadius = 20f;

        private readonly List<Enemy> alive = new List<Enemy>();
        private List<Transform> safehouses;
        private NavMeshPath path;
        private Transform player;
        private PlayerInputReader input;
        private float timer;
        private int kills;

        private void Start()
        {
            path = new NavMeshPath();
            GameObject playerObject = GameObject.FindGameObjectWithTag(PlayerTag);
            player = playerObject.transform;
            input = playerObject.GetComponent<PlayerInputReader>();
            safehouses = OffscreenSpawn.FindSafehouses();
            timer = interval;
        }

        private void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f)
            {
                return;
            }

            timer = interval;
            alive.RemoveAll(enemy => enemy == null || enemy.Health.IsDead);
            DespawnLeftBehind();

            float multiplier = GameManager.Instance.Difficulty.EnemyCountMultiplier;
            int limit = Mathf.Max(1, Mathf.RoundToInt(maxAlive * multiplier));
            int budget = Mathf.RoundToInt(killBudget * multiplier);
            if (alive.Count < limit && kills < budget && input.enabled && !IsBossFighting()
                && !OffscreenSpawn.IsNearAny(safehouses, player.position, safeRadius))
            {
                TrySpawn();
            }
        }

        private void DespawnLeftBehind()
        {
            float limitSqr = despawnDistance * despawnDistance;
            for (int i = alive.Count - 1; i >= 0; i--)
            {
                Enemy enemy = alive[i];
                if (enemy.IsCalm && (enemy.transform.position - player.position).sqrMagnitude > limitSqr)
                {
                    alive.RemoveAt(i);
                    Destroy(enemy.gameObject);
                }
            }
        }

        /// <summary>A boss fight is its own encounter: nobody wanders in to join it.</summary>
        private static bool IsBossFighting()
        {
            foreach (Enemy enemy in Enemy.Active)
            {
                if (enemy.Data.IsBoss && enemy.IsFighting)
                {
                    return true;
                }
            }

            return false;
        }

        private void TrySpawn()
        {
            if (!OffscreenSpawn.TryFindPoint(player.position, distance, path, out Vector3 point))
            {
                return;
            }

            // Facing a random way: they wander, they have not seen the player yet.
            Quaternion rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            Enemy enemy = Instantiate(table.PickRandom(), point, rotation, transform);
            enemy.Health.Died += () => kills++;
            alive.Add(enemy);
        }
    }
}
