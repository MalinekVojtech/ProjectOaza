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
            for (int i = 0; i < count; i++)
            {
                Vector2 offset = Random.insideUnitCircle * radius;
                Vector3 point = transform.position + new Vector3(offset.x, 0f, offset.y);
                if (NavMesh.SamplePosition(point, out NavMeshHit hit, SampleDistance, NavMesh.AllAreas))
                {
                    Quaternion rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
                    Instantiate(table.PickRandom(), hit.position, rotation, transform);
                }
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
