using ProjectOaza.Combat;
using ProjectOaza.Core;
using UnityEngine;

namespace ProjectOaza.Player
{
    /// <summary>Shakes the camera when the player gets hurt. Harder hits shake more.</summary>
    [RequireComponent(typeof(HealthSystem))]
    public sealed class PlayerHurtShake : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] private float minShake = 0.2f;
        [SerializeField, Range(0f, 1f)] private float maxShake = 0.6f;
        [Tooltip("Damage that gives the biggest shake.")]
        [SerializeField, Min(1f)] private float damageForMaxShake = 40f;

        private HealthSystem health;

        private void Awake()
        {
            health = GetComponent<HealthSystem>();
        }

        private void OnEnable()
        {
            health.Damaged += OnDamaged;
        }

        private void OnDisable()
        {
            health.Damaged -= OnDamaged;
        }

        private void OnDamaged(DamageInfo damage)
        {
            ImpactFeedback.Shake(Mathf.Lerp(minShake, maxShake, health.LastDamageAmount / damageForMaxShake));
        }
    }
}
