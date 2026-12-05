using System.Collections.Generic;
using ProjectOaza.AI;
using ProjectOaza.Combat;
using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>Leaves blood splats on the ground where enemies get hurt. Reuses a fixed number of splats.</summary>
    public sealed class BloodDecals : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Material material;
        [SerializeField] private Color color = new Color(0.35f, 0.02f, 0.02f, 0.9f);
        [SerializeField, Min(1)] private int maxSplats = 80;
        [SerializeField, Min(0f)] private float lifetime = 40f;
        [SerializeField, Min(0.1f)] private float fadeTime = 5f;

        [Header("Size")]
        [SerializeField, Min(0.1f)] private float minSize = 0.6f;
        [SerializeField, Min(0.1f)] private float maxSize = 1.6f;
        [Tooltip("Damage that makes the biggest splat.")]
        [SerializeField, Min(1f)] private float damageForMaxSize = 60f;
        [SerializeField, Min(0f)] private float deathSizeBonus = 0.8f;

        [Header("Placement")]
        [SerializeField] private LayerMask groundMask = 1;
        [Tooltip("How far behind the enemy, along the hit, the blood lands.")]
        [SerializeField, Min(0f)] private float throwDistance = 0.6f;

        private readonly Queue<Splat> splats = new Queue<Splat>();
        private MaterialPropertyBlock properties;
        private Transform root;
        private Mesh quad;

        private void Awake()
        {
            properties = new MaterialPropertyBlock();
            quad = CreateQuad();

            // Not under this object, so the splats stay where they fell.
            root = new GameObject("BloodDecals").transform;
        }

        private void OnEnable()
        {
            Enemy.AnyDamaged += OnEnemyDamaged;
        }

        private void OnDisable()
        {
            Enemy.AnyDamaged -= OnEnemyDamaged;
        }

        private void OnDestroy()
        {
            if (root != null)
            {
                Destroy(root.gameObject);
            }

            Destroy(quad);
        }

        private void Update()
        {
            foreach (Splat splat in splats)
            {
                float age = Time.time - splat.BornAt;
                float alpha = 1f - Mathf.Clamp01((age - lifetime) / fadeTime);
                splat.Renderer.enabled = alpha > 0f;
                if (splat.Alpha != alpha)
                {
                    splat.Alpha = alpha;
                    SetAlpha(splat);
                }
            }
        }

        private void OnEnemyDamaged(Enemy enemy, DamageInfo damage, float amount)
        {
            Vector3 point = enemy.transform.position + damage.Direction * Random.Range(0f, throwDistance);
            if (!Physics.Raycast(point + Vector3.up, Vector3.down, out RaycastHit hit, 3f, groundMask,
                    QueryTriggerInteraction.Ignore))
            {
                return;
            }

            float size = Mathf.Lerp(minSize, maxSize, amount / damageForMaxSize);
            if (enemy.Health.IsDead)
            {
                size += deathSizeBonus;
            }

            Splat splat = Take();
            Transform splatTransform = splat.Renderer.transform;
            splatTransform.SetPositionAndRotation(
                hit.point + hit.normal * 0.02f,
                Quaternion.LookRotation(hit.normal) * Quaternion.Euler(0f, 0f, Random.Range(0f, 360f)));
            splatTransform.localScale = Vector3.one * size;
            splat.BornAt = Time.time;
            splat.Alpha = 1f;
            splat.Renderer.enabled = true;
            SetAlpha(splat);
        }

        /// <summary>A new splat while there is room, otherwise the oldest one.</summary>
        private Splat Take()
        {
            if (splats.Count < maxSplats)
            {
                GameObject splatObject = new GameObject("Splat", typeof(MeshFilter), typeof(MeshRenderer));
                splatObject.transform.SetParent(root, false);
                splatObject.GetComponent<MeshFilter>().sharedMesh = quad;
                MeshRenderer splatRenderer = splatObject.GetComponent<MeshRenderer>();
                splatRenderer.sharedMaterial = material;
                splatRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                splatRenderer.receiveShadows = false;
                Splat created = new Splat(splatRenderer);
                splats.Enqueue(created);
                return created;
            }

            Splat oldest = splats.Dequeue();
            splats.Enqueue(oldest);
            return oldest;
        }

        private void SetAlpha(Splat splat)
        {
            Color faded = color;
            faded.a *= splat.Alpha;
            properties.SetColor(BaseColor, faded);
            splat.Renderer.SetPropertyBlock(properties);
        }

        /// <summary>A flat square facing along its local Z axis.</summary>
        private static Mesh CreateQuad()
        {
            Mesh mesh = new Mesh { name = "BloodSplat" };
            mesh.vertices = new[]
            {
                new Vector3(-0.5f, -0.5f, 0f), new Vector3(0.5f, -0.5f, 0f),
                new Vector3(-0.5f, 0.5f, 0f), new Vector3(0.5f, 0.5f, 0f)
            };
            mesh.uv = new[] { new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f) };

            // The front faces +Z, which LookRotation of the ground normal turns upward.
            mesh.triangles = new[] { 0, 1, 2, 2, 1, 3 };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private sealed class Splat
        {
            public Splat(MeshRenderer renderer)
            {
                Renderer = renderer;
            }

            public MeshRenderer Renderer { get; }
            public float BornAt { get; set; }
            public float Alpha { get; set; }
        }
    }
}
