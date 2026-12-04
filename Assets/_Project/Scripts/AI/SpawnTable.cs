using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace ProjectOaza.AI
{
    /// <summary>Which enemies appear in an area and how often.</summary>
    [CreateAssetMenu(fileName = "SpawnTable", menuName = "Project Oaza/Spawn Table")]
    public sealed class SpawnTable : ScriptableObject
    {
        [SerializeField] private List<Entry> entries = new List<Entry>();

        public Enemy PickRandom()
        {
            float total = 0f;
            foreach (Entry entry in entries)
            {
                total += entry.Weight;
            }

            float value = Random.value * total;
            foreach (Entry entry in entries)
            {
                value -= entry.Weight;
                if (value <= 0f)
                {
                    return entry.Enemy;
                }
            }

            return entries[entries.Count - 1].Enemy;
        }

        [Serializable]
        private sealed class Entry
        {
            [SerializeField] private Enemy enemy;
            [Tooltip("Higher = more common. Compared with the other enemies in the table.")]
            [SerializeField, Min(0f)] private float weight = 10f;

            public Enemy Enemy => enemy;
            public float Weight => weight;
        }
    }
}
