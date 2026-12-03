using UnityEngine;

namespace ProjectOaza.Combat
{
    /// <summary>Pushes a physics object away when it is hit.</summary>
    [RequireComponent(typeof(HealthSystem), typeof(Rigidbody))]
    public sealed class RigidbodyKnockback : MonoBehaviour
    {
        private HealthSystem health;
        private Rigidbody body;

        private void Awake()
        {
            health = GetComponent<HealthSystem>();
            body = GetComponent<Rigidbody>();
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
            body.AddForce(damage.Direction * damage.Knockback, ForceMode.VelocityChange);
        }
    }
}
