using System.Collections.Generic;
using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.Combat
{
    /// <summary>Damages everything around, including other enemies. The particle effect removes the object.</summary>
    public sealed class Explosion : MonoBehaviour
    {
        [SerializeField] private LayerMask hitMask = ~0;
        [SerializeField, Range(0f, 1f)] private float shakeStrength = 0.7f;
        [Tooltip("Enemies this close hear the blast and come to look.")]
        [SerializeField, Min(0f)] private float noiseRadius = 30f;
        [SerializeField] private SoundData sound;

        public void Detonate(float damage, float radius, float knockback)
        {
            ImpactFeedback.Shake(shakeStrength, transform.position);
            GameAudio.Play(sound, transform.position);
            GameNoise.Make(transform.position, noiseRadius);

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
