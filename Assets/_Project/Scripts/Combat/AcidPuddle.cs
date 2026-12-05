using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.Combat
{
    /// <summary>A blob of acid flies in and leaves a puddle that hurts the player standing in it.</summary>
    public sealed class AcidPuddle : MonoBehaviour
    {
        private const float ArcHeight = 4f;

        [SerializeField] private Transform blob;
        [Tooltip("Shows where the blob will land.")]
        [SerializeField] private GameObject warning;
        [SerializeField] private GameObject puddle;
        [SerializeField] private SoundData landSound;
        [SerializeField, Min(0.1f)] private float flightTime = 1f;
        [SerializeField, Min(0.1f)] private float lifetime = 6f;
        [SerializeField, Min(0.1f)] private float damageInterval = 0.5f;
        [SerializeField] private LayerMask hitMask;

        private Vector3 start;
        private float damage;
        private float radius;
        private float flightTimer;
        private float damageTimer;

        private void Update()
        {
            if (flightTimer < flightTime)
            {
                UpdateFlight();
                return;
            }

            damageTimer -= Time.deltaTime;
            if (damageTimer <= 0f)
            {
                damageTimer += damageInterval;
                HurtAll();
            }
        }

        /// <param name="from">Where the blob starts.</param>
        /// <param name="damagePerHit">Damage dealt repeatedly to everyone in the puddle.</param>
        /// <param name="size">Radius of the puddle.</param>
        public void Launch(Vector3 from, float damagePerHit, float size)
        {
            start = from;
            damage = damagePerHit;
            radius = size;
            blob.position = from;
            warning.transform.localScale = puddle.transform.localScale = Vector3.one * (size * 2f);
            puddle.SetActive(false);
            Destroy(gameObject, flightTime + lifetime);
        }

        private void UpdateFlight()
        {
            flightTimer += Time.deltaTime;
            float progress = Mathf.Clamp01(flightTimer / flightTime);
            blob.position = Vector3.Lerp(start, transform.position, progress)
                            + Vector3.up * (ArcHeight * 4f * progress * (1f - progress));

            if (progress >= 1f)
            {
                blob.gameObject.SetActive(false);
                warning.SetActive(false);
                puddle.SetActive(true);
                GameAudio.Play(landSound, transform.position);
            }
        }

        private void HurtAll()
        {
            foreach (Collider other in Physics.OverlapSphere(
                         transform.position, radius, hitMask, QueryTriggerInteraction.Ignore))
            {
                other.GetComponentInParent<IDamageable>()?.TakeDamage(new DamageInfo(damage, Vector3.up, 0f));
            }
        }
    }
}
