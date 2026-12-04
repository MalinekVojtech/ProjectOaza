using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProjectOaza.Items
{
    /// <summary>What can fall out of a killed enemy. Every entry is rolled separately.</summary>
    [CreateAssetMenu(fileName = "LootTable", menuName = "Project Oaza/Loot Table")]
    public sealed class LootTable : ScriptableObject
    {
        [SerializeField] private Entry[] entries;

        public IReadOnlyList<Entry> Entries => entries;

        [Serializable]
        public sealed class Entry
        {
            [SerializeField] private Pickup pickup;
            [SerializeField, Range(0f, 1f)] private float chance = 1f;
            [SerializeField, Min(1)] private int minCount = 1;
            [SerializeField, Min(1)] private int maxCount = 1;

            public Pickup Pickup => pickup;
            public float Chance => chance;
            public int MinCount => minCount;
            public int MaxCount => maxCount;
        }
    }
}
