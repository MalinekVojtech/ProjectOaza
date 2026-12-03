using System.Collections;
using UnityEngine;

namespace ProjectOaza.Combat
{
    /// <summary>Practice target for the sandbox. Disappears when killed and comes back after a while.</summary>
    [RequireComponent(typeof(HealthSystem), typeof(Rigidbody))]
    public sealed class TrainingDummy : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float respawnDelay = 3f;

        private HealthSystem health;
        private Rigidbody body;
        private Collider bodyCollider;
        private Renderer bodyRenderer;
        private Vector3 spawnPosition;

        private void Awake()
        {
            health = GetComponent<HealthSystem>();
            body = GetComponent<Rigidbody>();
            bodyCollider = GetComponent<Collider>();
            bodyRenderer = GetComponent<Renderer>();
            spawnPosition = transform.position;
        }

        private void OnEnable()
        {
            health.Died += OnDied;
        }

        private void OnDisable()
        {
            health.Died -= OnDied;
        }

        private void OnDied()
        {
            StartCoroutine(Respawn());
        }

        private IEnumerator Respawn()
        {
            SetPresent(false);
            yield return new WaitForSeconds(respawnDelay);
            transform.position = spawnPosition;
            SetPresent(true);
            health.RestoreFull();
        }

        private void SetPresent(bool isPresent)
        {
            body.isKinematic = !isPresent;
            bodyCollider.enabled = isPresent;
            bodyRenderer.enabled = isPresent;
        }
    }
}
