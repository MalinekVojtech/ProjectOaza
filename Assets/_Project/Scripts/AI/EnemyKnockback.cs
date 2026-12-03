using ProjectOaza.Combat;
using UnityEngine;

namespace ProjectOaza.AI
{
    /// <summary>Pushes the enemy when it is hit, without leaving the NavMesh.</summary>
    [RequireComponent(typeof(Enemy))]
    public sealed class EnemyKnockback : MonoBehaviour
    {
        private const float Friction = 8f;

        private Enemy enemy;
        private HealthSystem health;
        private Vector3 velocity;

        private void Awake()
        {
            enemy = GetComponent<Enemy>();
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

        private void Update()
        {
            if (velocity.sqrMagnitude < 0.01f || !enemy.Agent.enabled)
            {
                return;
            }

            enemy.Agent.Move(velocity * Time.deltaTime);
            velocity *= Mathf.Exp(-Friction * Time.deltaTime);
        }

        private void OnDamaged(DamageInfo damage)
        {
            velocity += damage.Direction * (damage.Knockback * enemy.Data.PushMultiplier);
        }
    }
}
