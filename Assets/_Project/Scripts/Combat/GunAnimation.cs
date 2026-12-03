using UnityEngine;

namespace ProjectOaza.Combat
{
    /// <summary>Recoil after a shot and tilting the gun while reloading. The hands follow through IK.</summary>
    [RequireComponent(typeof(RangedWeapon))]
    public sealed class GunAnimation : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float recoilDistance = 0.12f;
        [SerializeField, Min(0f)] private float recoilRecovery = 14f;
        [SerializeField] private float reloadAngle = 45f;
        [SerializeField, Min(0f)] private float reloadTiltSpeed = 300f;

        private RangedWeapon gun;
        private float recoil;
        private float tilt;

        private void Awake()
        {
            gun = GetComponent<RangedWeapon>();
        }

        private void OnEnable()
        {
            gun.Fired += OnFired;
        }

        private void OnDisable()
        {
            gun.Fired -= OnFired;
            recoil = 0f;
            tilt = 0f;
        }

        private void Update()
        {
            recoil *= Mathf.Exp(-recoilRecovery * Time.deltaTime);
            tilt = Mathf.MoveTowards(tilt, gun.IsReloading ? reloadAngle : 0f, reloadTiltSpeed * Time.deltaTime);
            transform.localPosition = Vector3.back * recoil;
            transform.localRotation = Quaternion.Euler(tilt, 0f, 0f);
        }

        private void OnFired()
        {
            recoil = recoilDistance;
        }
    }
}
