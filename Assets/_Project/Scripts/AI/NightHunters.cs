using System.Collections.Generic;
using ProjectOaza.Core;
using ProjectOaza.Player;
using ProjectOaza.Systems;
using UnityEngine;
using UnityEngine.AI;

namespace ProjectOaza.AI
{
    /// <summary>
    /// At night, zombies keep coming out of the dark outside the view and go after the player.
    /// Nobody comes near a safehouse, and nobody comes while the player is not in control.
    /// </summary>
    public sealed class NightHunters : MonoBehaviour
    {
        private const string PlayerTag = "Player";
        private const int PlaceAttempts = 12;
        private const float SampleDistance = 3f;

        [SerializeField] private SpawnTable table;
        [Tooltip("Seconds between two hunters.")]
        [SerializeField, Min(1f)] private float interval = 14f;
        [Tooltip("Hunters alive at the same time. Scaled by the difficulty.")]
        [SerializeField, Min(1)] private int maxAlive = 5;
        [Tooltip("Hunters appear this far from the player, out of view.")]
        [SerializeField] private Vector2 distance = new Vector2(24f, 32f);
        [Tooltip("No hunters while the player is this close to a safehouse.")]
        [SerializeField, Min(0f)] private float safeRadius = 20f;

        private readonly List<Enemy> alive = new List<Enemy>();
        private readonly List<Transform> safehouses = new List<Transform>();
        private NavMeshPath path;
        private Transform player;
        private PlayerInputReader input;
        private float timer;

        private void Start()
        {
            path = new NavMeshPath();
            GameObject playerObject = GameObject.FindGameObjectWithTag(PlayerTag);
            player = playerObject.transform;
            input = playerObject.GetComponent<PlayerInputReader>();
            foreach (ShopTerminal shop in FindObjectsByType<ShopTerminal>(FindObjectsSortMode.None))
            {
                safehouses.Add(shop.transform);
            }

            timer = interval;
        }

        private void Update()
        {
            if (!WorldClock.IsNightHere)
            {
                timer = interval;
                return;
            }

            timer -= Time.deltaTime;
            if (timer > 0f)
            {
                return;
            }

            timer = interval;
            alive.RemoveAll(enemy => enemy == null || enemy.Health.IsDead);
            int limit = Mathf.Max(1, Mathf.RoundToInt(maxAlive * GameManager.Instance.Difficulty.EnemyCountMultiplier));
            if (alive.Count < limit && input.enabled && !IsNearSafehouse())
            {
                TrySpawn();
            }
        }

        private bool IsNearSafehouse()
        {
            foreach (Transform safehouse in safehouses)
            {
                if ((safehouse.position - player.position).sqrMagnitude < safeRadius * safeRadius)
                {
                    return true;
                }
            }

            return false;
        }

        private void TrySpawn()
        {
            for (int i = 0; i < PlaceAttempts; i++)
            {
                Vector2 direction = Random.insideUnitCircle.normalized;
                float range = Random.Range(distance.x, distance.y);
                Vector3 point = player.position + new Vector3(direction.x, 0f, direction.y) * range;

                // The hunter must be able to walk to the player, not stand behind a wall or in the sea.
                if (!NavMesh.SamplePosition(point, out NavMeshHit hit, SampleDistance, NavMesh.AllAreas)
                    || !NavMesh.CalculatePath(hit.position, player.position, NavMesh.AllAreas, path)
                    || path.status != NavMeshPathStatus.PathComplete)
                {
                    continue;
                }

                Quaternion rotation = Quaternion.LookRotation(player.position - hit.position);
                rotation = Quaternion.Euler(0f, rotation.eulerAngles.y, 0f);
                Enemy enemy = Instantiate(table.PickRandom(), hit.position, rotation, transform);
                enemy.HuntOnStart();
                // A hunter that lost the player would wander far away and block the next one from coming.
                enemy.IsRelentless = true;
                alive.Add(enemy);
                return;
            }
        }
    }
}
