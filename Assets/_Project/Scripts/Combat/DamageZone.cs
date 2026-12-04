using UnityEngine;

namespace ProjectOaza.Combat
{
    /// <summary>Repeatedly hurts everyone inside a box, for example in toxic water.</summary>
    public sealed class DamageZone : MonoBehaviour
    {
        [SerializeField] private Vector3 size = new Vector3(4f, 1f, 4f);
        [SerializeField, Min(0f)] private float damage = 4f;
        [SerializeField, Min(0.1f)] private float interval = 0.5f;
        [SerializeField] private LayerMask hitMask;

        private float timer;

        private void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f)
            {
                return;
            }

            timer = interval;
            foreach (Collider other in Physics.OverlapBox(
                         transform.position, size * 0.5f, transform.rotation, hitMask, QueryTriggerInteraction.Ignore))
            {
                other.GetComponentInParent<IDamageable>()?.TakeDamage(new DamageInfo(damage, Vector3.up, 0f));
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(Vector3.zero, size);
        }
    }
}
