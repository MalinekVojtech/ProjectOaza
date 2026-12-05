using System.Collections.Generic;
using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.Combat
{
    /// <summary>A pool of burning fuel left by a molotov. Hurts everyone standing in it, the player only a little.</summary>
    public sealed class FireArea : MonoBehaviour
    {
        private const string PlayerTag = "Player";

        [SerializeField] private ParticleSystem[] effects;
        [SerializeField] private Light glow;
        [Tooltip("Scaled to the radius of the fire.")]
        [SerializeField] private Transform scorch;
        [SerializeField] private LayerMask hitMask = ~0;
        [SerializeField, Min(0.5f)] private float lifetime = 7f;
        [Tooltip("The last seconds, in which the flames die down and stop hurting.")]
        [SerializeField, Min(0.1f)] private float fadeTime = 1.2f;
        [SerializeField, Min(0.05f)] private float tickInterval = 0.4f;
        [Tooltip("The player is hurt only by this part of the damage, so standing near your own fire is not deadly.")]
        [SerializeField, Range(0f, 1f)] private float playerDamageMultiplier = 0.25f;
        [Tooltip("Breaking glass is heard only nearby.")]
        [SerializeField, Min(0f)] private float noiseRadius = 10f;
        [SerializeField] private SoundData igniteSound;
        [Tooltip("The crackling fire. Fades out with the flames.")]
        [SerializeField] private LoopingSound crackle;

        private readonly HashSet<IDamageable> hitThisTick = new HashSet<IDamageable>();
        private float damage;
        private float radius;
        private float age;
        private float tickTimer;
        private float glowIntensity;

        public void Ignite(float damagePerTick, float size)
        {
            damage = damagePerTick;
            radius = size;
            glowIntensity = glow.intensity;
            scorch.localScale = new Vector3(size * 2f, scorch.localScale.y, size * 2f);

            foreach (ParticleSystem effect in effects)
            {
                ParticleSystem.ShapeModule shape = effect.shape;
                shape.radius = size;
                ParticleSystem.EmissionModule emission = effect.emission;
                emission.rateOverTimeMultiplier *= size * size;
                effect.Play();
            }

            GameNoise.Make(transform.position, noiseRadius);
            GameAudio.Play(igniteSound, transform.position);
        }

        private void Update()
        {
            age += Time.deltaTime;
            float burning = lifetime - fadeTime;
            if (age >= lifetime)
            {
                Destroy(gameObject);
                return;
            }

            if (age >= burning)
            {
                float fade = (age - burning) / fadeTime;
                glow.intensity = glowIntensity * (1f - fade);
                if (crackle != null)
                {
                    crackle.Volume = 1f - fade;
                }
                foreach (ParticleSystem effect in effects)
                {
                    if (effect.isEmitting)
                    {
                        effect.Stop(false, ParticleSystemStopBehavior.StopEmitting);
                    }
                }

                return;
            }

            tickTimer -= Time.deltaTime;
            if (tickTimer <= 0f)
            {
                tickTimer += tickInterval;
                BurnAll();
            }
        }

        private void BurnAll()
        {
            hitThisTick.Clear();
            foreach (Collider target in Physics.OverlapSphere(
                         transform.position, radius, hitMask, QueryTriggerInteraction.Ignore))
            {
                IDamageable damageable = target.GetComponentInParent<IDamageable>();
                if (damageable == null || !hitThisTick.Add(damageable))
                {
                    continue;
                }

                bool isPlayer = damageable is Component component && component.CompareTag(PlayerTag);
                float amount = isPlayer ? damage * playerDamageMultiplier : damage;
                damageable.TakeDamage(new DamageInfo(amount, Vector3.up, 0f));
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.5f, 0f);
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
