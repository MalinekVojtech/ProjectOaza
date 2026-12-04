using ProjectOaza.Combat;
using UnityEngine;

namespace ProjectOaza.Items
{
    /// <summary>Drops loot when its owner dies.</summary>
    [RequireComponent(typeof(HealthSystem))]
    public sealed class LootDropper : MonoBehaviour
    {
        private const float ScatterRadius = 0.8f;

        [SerializeField] private LootTable lootTable;

        private HealthSystem health;

        private void Awake()
        {
            health = GetComponent<HealthSystem>();
        }

        private void OnEnable()
        {
            health.Died += Drop;
        }

        private void OnDisable()
        {
            health.Died -= Drop;
        }

        private void Drop()
        {
            foreach (LootTable.Entry entry in lootTable.Entries)
            {
                if (Random.value > entry.Chance)
                {
                    continue;
                }

                int count = Random.Range(entry.MinCount, entry.MaxCount + 1);
                for (int i = 0; i < count; i++)
                {
                    Vector2 offset = Random.insideUnitCircle * ScatterRadius;
                    Instantiate(
                        entry.Pickup,
                        transform.position + new Vector3(offset.x, 0f, offset.y),
                        Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
                }
            }
        }
    }
}
