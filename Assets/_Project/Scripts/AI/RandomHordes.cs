using System.Collections;
using System.Collections.Generic;
using ProjectOaza.Core;
using ProjectOaza.Player;
using UnityEngine;
using UnityEngine.AI;

namespace ProjectOaza.AI
{
    /// <summary>
    /// Every few minutes a horde comes out of view, all from one side, and hunts the player.
    /// Never near a safehouse, never during a boss fight, and never while the last horde is still mostly alive.
    /// </summary>
    public sealed class RandomHordes : MonoBehaviour
    {
        private const string PlayerTag = "Player";
        private const float SampleDistance = 3f;
        private const float RetryDelay = 10f;

        [SerializeField] private SpawnTable table;
        [Tooltip("Seconds between two hordes, picked at random between the two values.")]
        [SerializeField] private Vector2 interval = new Vector2(150f, 240f);
        [Tooltip("Seconds before the first horde of a visit, picked at random between the two values.")]
        [SerializeField] private Vector2 firstDelay = new Vector2(90f, 150f);
        [Tooltip("Enemies in one horde, picked at random between the two values. Scaled by the difficulty.")]
        [SerializeField] private Vector2Int size = new Vector2Int(6, 9);
        [Tooltip("The horde gathers this far from the player, out of view.")]
        [SerializeField] private Vector2 distance = new Vector2(30f, 38f);
        [Tooltip("How far around the gathering point the enemies spread.")]
        [SerializeField, Min(0f)] private float spreadRadius = 4f;
        [Tooltip("Seconds between two enemies, so they come as a stream rather than a block.")]
        [SerializeField, Min(0f)] private float spawnInterval = 0.35f;
        [Tooltip("No horde while the player is this close to a safehouse.")]
        [SerializeField, Min(0f)] private float safeRadius = 25f;
        [Tooltip("A new horde waits until fewer than this part of the last one is alive. 0.5 = half.")]
        [SerializeField, Range(0f, 1f)] private float aliveShareToWait = 0.5f;
        [SerializeField] private string warning = "A horde is coming!";

        private readonly List<Enemy> lastHorde = new List<Enemy>();
        private List<Transform> safehouses;
        private NavMeshPath path;
        private Transform player;
        private PlayerInputReader input;
        private PlayerHints hints;
        private float timer;
        private bool isSpawning;

        private void Start()
        {
            path = new NavMeshPath();
            GameObject playerObject = GameObject.FindGameObjectWithTag(PlayerTag);
            player = playerObject.transform;
            input = playerObject.GetComponent<PlayerInputReader>();
            hints = playerObject.GetComponent<PlayerHints>();
            safehouses = OffscreenSpawn.FindSafehouses();
            timer = Random.Range(firstDelay.x, firstDelay.y);
        }

        private void Update()
        {
            if (isSpawning)
            {
                return;
            }

            timer -= Time.deltaTime;
            if (timer > 0f)
            {
                return;
            }

            if (!CanStart())
            {
                timer = RetryDelay;
                return;
            }

            if (!OffscreenSpawn.TryFindPoint(player.position, distance, path, out Vector3 center))
            {
                timer = RetryDelay;
                return;
            }

            timer = Random.Range(interval.x, interval.y);
            StartCoroutine(Spawn(center));
        }

        private bool CanStart()
        {
            if (!input.enabled || OffscreenSpawn.IsBossFighting()
                || OffscreenSpawn.IsNearAny(safehouses, player.position, safeRadius))
            {
                return false;
            }

            int startSize = lastHorde.Count;
            lastHorde.RemoveAll(enemy => enemy == null || enemy.Health.IsDead);
            return startSize == 0 || lastHorde.Count < startSize * aliveShareToWait;
        }

        private IEnumerator Spawn(Vector3 center)
        {
            isSpawning = true;
            lastHorde.Clear();
            if (hints != null)
            {
                hints.Show(warning);
            }

            int count = Mathf.Max(1, Mathf.RoundToInt(
                Random.Range(size.x, size.y + 1) * GameManager.Instance.Difficulty.EnemyCountMultiplier));
            Quaternion facing = OffscreenSpawn.Facing(center, player.position);
            for (int i = 0; i < count && !OffscreenSpawn.IsBossFighting(); i++)
            {
                Vector2 offset = Random.insideUnitCircle * spreadRadius;
                Vector3 position = center + new Vector3(offset.x, 0f, offset.y);
                if (NavMesh.SamplePosition(position, out NavMeshHit hit, SampleDistance, NavMesh.AllAreas))
                {
                    Enemy enemy = Instantiate(table.PickRandom(), hit.position, facing, transform);
                    enemy.HuntOnStart();
                    // A horde that lost the player would wander off and never arrive.
                    enemy.IsRelentless = true;
                    lastHorde.Add(enemy);
                }

                yield return new WaitForSeconds(spawnInterval);
            }

            isSpawning = false;
        }
    }
}
