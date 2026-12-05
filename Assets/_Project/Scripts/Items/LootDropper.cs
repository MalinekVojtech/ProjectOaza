using System.Collections.Generic;
using ProjectOaza.Combat;
using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.Items
{
    /// <summary>Drops loot when its owner dies. Enemies killed at night drop more.</summary>
    [RequireComponent(typeof(HealthSystem))]
    public sealed class LootDropper : MonoBehaviour
    {
        private const float ScatterRadius = 0.8f;

        [SerializeField] private LootTable lootTable;
        [Tooltip("Every count is multiplied by this at night. 1.5 = half as much again.")]
        [SerializeField, Min(1f)] private float nightMultiplier = 1.5f;

        private readonly List<LootTable> bonusTables = new List<LootTable>();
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

        /// <summary>Another table dropped together with the normal one, for example by elites.</summary>
        public void AddBonus(LootTable table)
        {
            bonusTables.Add(table);
        }

        private void Drop()
        {
            float multiplier = WorldClock.IsNightHere ? nightMultiplier : 1f;
            DropTable(lootTable, multiplier);
            foreach (LootTable table in bonusTables)
            {
                DropTable(table, multiplier);
            }
        }

        private void DropTable(LootTable table, float multiplier)
        {
            foreach (LootTable.Entry entry in table.Entries)
            {
                if (Random.value > entry.Chance)
                {
                    continue;
                }

                // The fraction left over becomes a chance for one more, so 1.5 x 1 gives 1 or 2.
                float scaled = Random.Range(entry.MinCount, entry.MaxCount + 1) * multiplier;
                int count = Mathf.FloorToInt(scaled) + (Random.value < scaled % 1f ? 1 : 0);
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
