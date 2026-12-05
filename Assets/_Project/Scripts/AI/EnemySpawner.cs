using ProjectOaza.Core;
using UnityEngine;
using UnityEngine.AI;

namespace ProjectOaza.AI
{
    /// <summary>Places a random group of enemies around itself when the scene starts.</summary>
    public sealed class EnemySpawner : MonoBehaviour
    {
        private const float SampleDistance = 2f;

        [SerializeField] private SpawnTable table;
        [SerializeField, Min(0)] private int count = 3;
        [SerializeField, Min(0f)] private float radius = 5f;

        private void Start()
        {
            GameManager game = GameManager.Instance;
            int finalCount = Mathf.RoundToInt(count * game.Difficulty.EnemyCountMultiplier);
            for (int i = 0; i < finalCount; i++)
            {
                string id = GetEnemyId(i);
                if (game.IsEnemyKilled(id))
                {
                    continue;
                }

                Vector2 offset = Random.insideUnitCircle * radius;
                Vector3 point = transform.position + new Vector3(offset.x, 0f, offset.y);
                if (NavMesh.SamplePosition(point, out NavMeshHit hit, SampleDistance, NavMesh.AllAreas))
                {
                    Quaternion rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
                    Enemy enemy = Instantiate(table.PickRandom(), hit.position, rotation, transform);
                    enemy.Health.Died += () => game.MarkEnemyKilled(id);
                }
            }
        }

        /// <summary>The same for each enemy every time the scene loads, as long as the spawner stays in place.</summary>
        private string GetEnemyId(int index)
        {
            Vector3 position = transform.position;
            return $"{gameObject.scene.name}/{name}@{position.x:0},{position.z:0}#{index}";
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
