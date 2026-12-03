using UnityEngine;

namespace ProjectOaza.Combat
{
    /// <summary>Throws an empty casing out of the gun after each shot. Old casings are reused.</summary>
    [RequireComponent(typeof(RangedWeapon))]
    public sealed class CasingEjector : MonoBehaviour
    {
        [SerializeField] private Rigidbody casingPrefab;
        [SerializeField] private Transform ejectionPort;
        [SerializeField, Min(0f)] private float ejectSpeed = 3f;
        [SerializeField, Min(1)] private int maxCasings = 20;

        private RangedWeapon gun;
        private Rigidbody[] casings;
        private int nextIndex;

        private void Awake()
        {
            gun = GetComponent<RangedWeapon>();
            casings = new Rigidbody[maxCasings];
        }

        private void OnEnable()
        {
            gun.Fired += Eject;
        }

        private void OnDisable()
        {
            gun.Fired -= Eject;
        }

        private void Eject()
        {
            if (casings[nextIndex] == null)
            {
                casings[nextIndex] = Instantiate(casingPrefab);
            }

            Rigidbody casing = casings[nextIndex];
            nextIndex = (nextIndex + 1) % casings.Length;

            Vector3 direction = ejectionPort.right + Vector3.up * 0.8f + Random.insideUnitSphere * 0.3f;
            casing.transform.SetPositionAndRotation(ejectionPort.position, Random.rotation);
            casing.linearVelocity = direction * ejectSpeed;
            casing.angularVelocity = Random.insideUnitSphere * 20f;
        }
    }
}
