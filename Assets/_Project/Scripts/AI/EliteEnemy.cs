using System.Collections.Generic;
using ProjectOaza.Core;
using ProjectOaza.Items;
using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>
    /// Sometimes turns a common enemy into a bigger, glowing elite: tougher, stronger and with better loot.
    /// Runs after <see cref="Enemy"/>, which sets the normal health and speed first.
    /// </summary>
    [DefaultExecutionOrder(10)]
    [RequireComponent(typeof(Enemy))]
    public sealed class EliteEnemy : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
        private const string EmissionKeyword = "_EMISSION";

        [SerializeField] private EliteData data;

        private readonly List<Material> tintedMaterials = new List<Material>();
        private bool isForced;

        public bool IsElite { get; private set; }

        private void Start()
        {
            float chance = data.Chance;
            if (WorldClock.IsNightHere)
            {
                chance *= data.NightChanceMultiplier;
            }

            if (isForced || Random.value < chance)
            {
                Apply();
            }
        }

        /// <summary>This enemy will be an elite for sure. Call before Start.</summary>
        public void ForceElite()
        {
            isForced = true;
        }

        private void Apply()
        {
            IsElite = true;
            Enemy enemy = GetComponent<Enemy>();
            enemy.Health.SetMax(enemy.Health.Max * data.HealthMultiplier);
            enemy.Agent.speed *= data.SpeedMultiplier;
            enemy.DamageMultiplier *= data.DamageMultiplier;
            transform.localScale *= data.SizeMultiplier;

            if (data.AuraPrefab != null)
            {
                Instantiate(data.AuraPrefab, transform);
            }

            if (data.BonusLoot != null && TryGetComponent(out LootDropper loot))
            {
                loot.AddBonus(data.BonusLoot);
            }

            Tint();
        }

        /// <summary>Changes copies of the materials, so other enemies of the same kind keep their look.</summary>
        private void Tint()
        {
            foreach (Renderer target in GetComponentsInChildren<Renderer>())
            {
                if (target is ParticleSystemRenderer)
                {
                    continue;
                }

                foreach (Material material in target.materials)
                {
                    tintedMaterials.Add(material);
                    if (material.HasProperty(BaseColor))
                    {
                        material.SetColor(BaseColor, material.GetColor(BaseColor) * data.Tint);
                    }

                    if (material.HasProperty(EmissionColor))
                    {
                        material.EnableKeyword(EmissionKeyword);
                        material.SetColor(EmissionColor, data.Glow);
                    }
                }
            }
        }

        private void OnDestroy()
        {
            foreach (Material material in tintedMaterials)
            {
                Destroy(material);
            }
        }
    }
}
