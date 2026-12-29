using System.Collections.Generic;
using ProjectOaza.Core;
using ProjectOaza.Systems;
using UnityEngine;

namespace ProjectOaza.Combat
{
    /// <summary>A pool of burning fuel left by a molotov. Hurts everyone standing in it, the player only a little.</summary>
    public sealed class FireArea : MonoBehaviour
    {
        private const string PlayerTag = "Player";
        // The burned ground reaches 0.8 of its quad, see BurningGround.shader.
        private const float GroundQuadScale = 2f / 0.8f;
        private static readonly int SpreadId = Shader.PropertyToID("_Spread");
        private static readonly int HeatId = Shader.PropertyToID("_Heat");
        private static readonly int OpacityId = Shader.PropertyToID("_Opacity");

        [SerializeField] private ParticleSystem[] effects;
        [SerializeField] private FlickeringLight glow;
        [Tooltip("Burned ground, scaled to the radius of the fire.")]
        [SerializeField] private Renderer ground;
        [SerializeField] private LayerMask hitMask = ~0;
        [SerializeField, Min(0.5f)] private float lifetime = 7f;
        [Tooltip("The last seconds, in which the flames die down and stop hurting.")]
        [SerializeField, Min(0.1f)] private float fadeTime = 1.2f;
        [Tooltip("Seconds in which the burning fuel runs out from the broken bottle.")]
        [SerializeField, Min(0.01f)] private float spreadTime = 0.35f;
        [Tooltip("Seconds the burned ground stays after the fire is gone.")]
        [SerializeField, Min(0.1f)] private float charTime = 5f;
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
        private bool isOut;
        private MaterialPropertyBlock groundLook;

        public void Ignite(float damagePerTick, float size)
        {
            damage = damagePerTick;
            radius = size;
            ground.transform.localScale = Vector3.one * (size * GroundQuadScale);
            ground.transform.localRotation = Quaternion.Euler(90f, Random.Range(0f, 360f), 0f);
            groundLook = new MaterialPropertyBlock();
            UpdateLook();

            foreach (ParticleSystem effect in effects)
            {
                ParticleSystem.EmissionModule emission = effect.emission;
                emission.rateOverTimeMultiplier *= size * size;
                // Fuel flares up as it catches fire.
                effect.Emit(Mathf.RoundToInt(emission.rateOverTimeMultiplier * spreadTime));
                effect.Play();
            }

            GameNoise.Make(transform.position, noiseRadius);
            GameAudio.Play(igniteSound, transform.position);
        }

        private void Update()
        {
            age += Time.deltaTime;
            if (age >= lifetime + charTime)
            {
                Destroy(gameObject);
                return;
            }

            UpdateLook();
            if (age >= lifetime - fadeTime)
            {
                PutOut();
                return;
            }

            tickTimer -= Time.deltaTime;
            if (tickTimer <= 0f)
            {
                tickTimer += tickInterval;
                BurnAll();
            }
        }

        /// <summary>The fuel runs out from the middle, burns, dies down and leaves cooling charred ground.</summary>
        private void UpdateLook()
        {
            float spread = 1f - Mathf.Pow(1f - Mathf.Clamp01(age / spreadTime), 2f);
            float flames = Mathf.Clamp01((lifetime - age) / fadeTime);
            float afterFire = Mathf.Clamp01((age - lifetime) / charTime);

            foreach (ParticleSystem effect in effects)
            {
                ParticleSystem.ShapeModule shape = effect.shape;
                shape.radius = Mathf.Max(0.1f, radius * spread);
            }

            glow.Strength = spread * flames;
            if (crackle != null)
            {
                crackle.Volume = flames;
            }

            // The cracks keep glowing for a moment after the last flame.
            float heat = Mathf.Lerp(0.5f, 1f, flames) * (1f - Mathf.Clamp01(afterFire * 2f));
            groundLook.SetFloat(SpreadId, spread);
            groundLook.SetFloat(HeatId, heat);
            groundLook.SetFloat(OpacityId, 1f - Mathf.SmoothStep(0f, 1f, afterFire));
            ground.SetPropertyBlock(groundLook);
        }

        private void PutOut()
        {
            if (isOut)
            {
                return;
            }

            isOut = true;
            foreach (ParticleSystem effect in effects)
            {
                effect.Stop(false, ParticleSystemStopBehavior.StopEmitting);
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
