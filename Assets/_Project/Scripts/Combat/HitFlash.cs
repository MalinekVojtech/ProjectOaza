using UnityEngine;

namespace ProjectOaza.Combat
{
    /// <summary>Briefly changes the color of the whole model when it takes damage.</summary>
    [RequireComponent(typeof(HealthSystem))]
    public sealed class HitFlash : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [ColorUsage(false, true)]
        [SerializeField] private Color flashColor = new Color(5f, 5f, 5f);
        [SerializeField, Min(0.01f)] private float duration = 0.08f;

        private HealthSystem health;
        private Renderer[] renderers;
        private MaterialPropertyBlock flashBlock;
        private float timer;

        private void Awake()
        {
            health = GetComponent<HealthSystem>();
            renderers = GetComponentsInChildren<Renderer>();
            flashBlock = new MaterialPropertyBlock();
            flashBlock.SetColor(BaseColor, flashColor);
        }

        private void OnEnable()
        {
            health.Damaged += OnDamaged;
        }

        private void OnDisable()
        {
            health.Damaged -= OnDamaged;
            timer = 0f;
            Apply(null);
        }

        private void Update()
        {
            if (timer <= 0f)
            {
                return;
            }

            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                Apply(null);
            }
        }

        private void OnDamaged(DamageInfo damage)
        {
            timer = duration;
            Apply(flashBlock);
        }

        private void Apply(MaterialPropertyBlock block)
        {
            foreach (Renderer target in renderers)
            {
                target.SetPropertyBlock(block);
            }
        }
    }
}
