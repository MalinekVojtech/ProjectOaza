using System.Collections.Generic;
using ProjectOaza.Core;
using ProjectOaza.Player;
using UnityEngine;
using UnityEngine.AI;

namespace ProjectOaza.AI
{
    /// <summary>
    /// At night, zombies keep coming out of the dark outside the view and go after the player.
    /// Nobody comes near a safehouse, during a boss fight, or while the player is not in control.
    /// </summary>
    public sealed class NightHunters : MonoBehaviour
    {
        private const string PlayerTag = "Player";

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
        private List<Transform> safehouses;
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
            safehouses = OffscreenSpawn.FindSafehouses();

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
            if (alive.Count < limit && input.enabled && !OffscreenSpawn.IsBossFighting() && !IsNearSafehouse())
            {
                TrySpawn();
            }
        }

        private bool IsNearSafehouse()
        {
            return OffscreenSpawn.IsNearAny(safehouses, player.position, safeRadius);
        }

        private void TrySpawn()
        {
            if (!OffscreenSpawn.TryFindPoint(player.position, distance, path, out Vector3 point))
            {
                return;
            }

            Enemy enemy = Instantiate(table.PickRandom(), point, OffscreenSpawn.Facing(point, player.position), transform);
            enemy.HuntOnStart();
            // A hunter that lost the player would wander far away and block the next one from coming.
            enemy.IsRelentless = true;
            alive.Add(enemy);
        }
    }
}
