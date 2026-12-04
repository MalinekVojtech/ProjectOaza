using UnityEngine;

namespace ProjectOaza.Combat
{
    /// <summary>Thrown grenade. Explodes shortly after it hits something solid.</summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class Grenade : MonoBehaviour
    {
        private const float MaxFlightTime = 5f;
        private const float ImpactSlowdown = 0.05f;
        private const float SpinSpeed = 12f;

        [SerializeField] private Explosion explosionPrefab;

        private Rigidbody body;
        private GrenadeData data;
        private float timer;
        private bool hasLanded;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        private void Update()
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                Explode();
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (hasLanded)
            {
                return;
            }

            // Slowing down keeps the grenade inside the circle the player aimed at.
            hasLanded = true;
            timer = data.FuseTime;
            body.linearVelocity *= ImpactSlowdown;
            body.angularVelocity *= ImpactSlowdown;
        }

        public void Launch(GrenadeData grenadeData, Vector3 velocity)
        {
            data = grenadeData;
            timer = MaxFlightTime;
            body.linearVelocity = velocity;
            body.angularVelocity = Random.insideUnitSphere * SpinSpeed;
        }

        private void Explode()
        {
            Explosion explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            explosion.Detonate(data.Damage, data.Radius, data.Knockback);
            Destroy(gameObject);
        }
    }
}
