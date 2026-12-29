using System.Collections;
using ProjectOaza.Core;
using ProjectOaza.Player;
using UnityEngine;
using UnityEngine.AI;

namespace ProjectOaza.AI
{
    /// <summary>
    /// When the player walks in, a wave of enemies comes from the spawn points and hunts the player.
    /// Happens once per playthrough.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class HordeTrigger : MonoBehaviour
    {
        private const float SampleDistance = 3f;

        [SerializeField] private SpawnTable table;
        [SerializeField, Min(1)] private int count = 10;
        [Tooltip("Where the enemies come from. Best out of sight of the trigger.")]
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField, Min(0f)] private float spawnRadius = 3f;
        [Tooltip("Seconds between two enemies, so they come as a stream rather than a block.")]
        [SerializeField, Min(0f)] private float spawnInterval = 0.4f;
        [SerializeField] private string warning = "A horde is coming!";

        private string id;
        private bool hasStarted;

        private void Start()
        {
            id = $"Horde.{gameObject.scene.name}.{name}";
            if (GameManager.Instance.IsEventTriggered(id))
            {
                gameObject.SetActive(false);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (hasStarted || !other.TryGetComponent(out PlayerHints hints))
            {
                return;
            }

            hasStarted = true;
            GameManager.Instance.MarkEventTriggered(id);
            hints.Show(warning);
            StartCoroutine(Spawn());
        }

        private IEnumerator Spawn()
        {
            int finalCount = Mathf.RoundToInt(count * GameManager.Instance.Difficulty.EnemyCountMultiplier);
            for (int i = 0; i < finalCount && !OffscreenSpawn.IsBossFighting(); i++)
            {
                Transform point = spawnPoints[i % spawnPoints.Length];
                Vector2 offset = Random.insideUnitCircle * spawnRadius;
                Vector3 position = point.position + new Vector3(offset.x, 0f, offset.y);
                if (NavMesh.SamplePosition(position, out NavMeshHit hit, SampleDistance, NavMesh.AllAreas))
                {
                    Enemy enemy = Instantiate(table.PickRandom(), hit.position, point.rotation, transform.parent);
                    enemy.HuntOnStart();
                }

                yield return new WaitForSeconds(spawnInterval);
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.4f, 0f);
            foreach (Transform point in spawnPoints)
            {
                if (point != null)
                {
                    Gizmos.DrawWireSphere(point.position, spawnRadius);
                    Gizmos.DrawLine(transform.position, point.position);
                }
            }
        }
    }
}
