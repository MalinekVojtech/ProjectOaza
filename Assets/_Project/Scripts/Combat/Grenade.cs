using ProjectOaza.Core;
using UnityEngine;
using UnityEngine.AI;

namespace ProjectOaza.Combat
{
    /// <summary>
    /// Thrown grenade or molotov. Goes off shortly after it hits something solid: a grenade explodes,
    /// a molotov sets the ground on fire.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class Grenade : MonoBehaviour
    {
        private const float MaxFlightTime = 5f;
        private const float ImpactSlowdown = 0.05f;
        private const float SpinSpeed = 12f;

        private const float GroundSearchDistance = 3f;

        [Tooltip("Leave empty for a throwable that only burns.")]
        [SerializeField] private Explosion explosionPrefab;
        [Tooltip("Leave empty for a throwable that only explodes.")]
        [SerializeField] private FireArea firePrefab;
        [Tooltip("When it first hits something, such as a grenade bouncing or a bottle breaking.")]
        [SerializeField] private SoundData impactSound;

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
            GameAudio.Play(impactSound, transform.position);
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
            if (explosionPrefab != null)
            {
                Explosion explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
                explosion.Detonate(data.Damage, data.Radius, data.Knockback);
            }

            if (firePrefab != null)
            {
                // A bottle that broke on a wall still spills the fire on the ground below.
                Vector3 position = transform.position;
                if (NavMesh.SamplePosition(position, out NavMeshHit hit, GroundSearchDistance, NavMesh.AllAreas))
                {
                    position = hit.position;
                }

                Instantiate(firePrefab, position, Quaternion.identity).Ignite(data.Damage, data.Radius);
            }

            Destroy(gameObject);
        }
    }
}
