using System.Collections.Generic;
using UnityEngine;

namespace ProjectOaza.Combat
{
    /// <summary>Damages everything around, including other enemies. The particle effect removes the object.</summary>
    public sealed class Explosion : MonoBehaviour
    {
        [SerializeField] private LayerMask hitMask = ~0;

        public void Detonate(float damage, float radius, float knockback)
        {
            HashSet<IDamageable> alreadyHit = new HashSet<IDamageable>();
            foreach (Collider target in Physics.OverlapSphere(
                         transform.position, radius, hitMask, QueryTriggerInteraction.Ignore))
            {
                IDamageable damageable = target.GetComponentInParent<IDamageable>();
                if (damageable == null || !alreadyHit.Add(damageable))
                {
                    continue;
                }

                Vector3 direction = target.bounds.center - transform.position;
                direction.y = 0f;
                damageable.TakeDamage(new DamageInfo(damage, direction.normalized, knockback));
            }
        }
    }
}
