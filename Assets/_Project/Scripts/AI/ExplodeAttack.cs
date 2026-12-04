using ProjectOaza.Combat;
using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>Swells up and blows itself up. Also explodes when killed. Staggering it stops the countdown.</summary>
    public sealed class ExplodeAttack : EnemyAttack
    {
        private const float SwellScale = 1.35f;

        [SerializeField] private Transform body;
        [SerializeField] private Explosion explosionPrefab;

        private HealthSystem health;
        private Vector3 normalScale;
        private float windupTimer;
        private bool isSwelling;

        protected override void Awake()
        {
            base.Awake();
            health = GetComponent<HealthSystem>();
            normalScale = body.localScale;
        }

        private void OnEnable()
        {
            health.Died += Explode;
        }

        private void OnDisable()
        {
            health.Died -= Explode;
        }

        private void Update()
        {
            if (!isSwelling)
            {
                return;
            }

            windupTimer += Time.deltaTime;
            float progress = Mathf.Clamp01(windupTimer / Enemy.Data.AttackWindup);
            body.localScale = normalScale * Mathf.Lerp(1f, SwellScale, progress);
        }

        public override void BeginWindup()
        {
            base.BeginWindup();
            windupTimer = 0f;
            isSwelling = true;
        }

        public override void EndWindup()
        {
            isSwelling = false;
            body.localScale = normalScale;
        }

        public override void Execute()
        {
            // Death triggers the explosion, so both ways of exploding behave the same.
            health.TakeDamage(new DamageInfo(health.Max, Vector3.up, 0f));
        }

        private void Explode()
        {
            Explosion explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            explosion.Detonate(Enemy.AttackDamage, Enemy.Data.ExplosionRadius, Enemy.Data.AttackKnockback);
        }
    }
}
