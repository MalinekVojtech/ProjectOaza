using UnityEngine;

namespace ProjectOaza.Combat
{
    /// <summary>Flies straight and damages the first thing it hits.</summary>
    public sealed class Projectile : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float radius = 0.15f;
        [SerializeField, Min(0.1f)] private float lifetime = 4f;
        [SerializeField] private LayerMask hitMask = ~0;

        private DamageInfo damage;
        private float speed;

        public void Launch(DamageInfo damageInfo, float launchSpeed)
        {
            damage = damageInfo;
            speed = launchSpeed;
            Destroy(gameObject, lifetime);
        }

        private void Update()
        {
            float distance = speed * Time.deltaTime;
            if (Physics.SphereCast(
                    transform.position, radius, transform.forward, out RaycastHit hit, distance, hitMask,
                    QueryTriggerInteraction.Ignore))
            {
                hit.collider.GetComponentInParent<IDamageable>()?.TakeDamage(damage);
                Destroy(gameObject);
                return;
            }

            transform.position += transform.forward * distance;
        }
    }
}
