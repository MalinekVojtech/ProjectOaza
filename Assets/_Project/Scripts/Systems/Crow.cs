using UnityEngine;

namespace ProjectOaza.Systems
{
    /// <summary>Sits on the ground until its flock is scared, then flies away.</summary>
    public sealed class Crow : MonoBehaviour
    {
        private const float FlapAngle = 55f;

        [SerializeField] private Transform leftWing;
        [SerializeField] private Transform rightWing;
        [SerializeField, Min(0f)] private float speed = 9f;
        [SerializeField, Min(0f)] private float climb = 5f;
        [SerializeField, Min(0f)] private float flapSpeed = 22f;
        [SerializeField, Min(0f)] private float flightTime = 7f;

        private float takeOffTime;

        private void Awake()
        {
            enabled = false;
        }

        public void FlyAway(Vector3 direction, float delay)
        {
            transform.rotation = Quaternion.LookRotation(direction);
            takeOffTime = Time.time + delay;
            enabled = true;
        }

        private void Update()
        {
            float time = Time.time - takeOffTime;
            if (time < 0f)
            {
                return;
            }

            if (time > flightTime)
            {
                gameObject.SetActive(false);
                return;
            }

            float angle = Mathf.Sin(time * flapSpeed) * FlapAngle;
            leftWing.localRotation = Quaternion.Euler(0f, 0f, -angle);
            rightWing.localRotation = Quaternion.Euler(0f, 0f, angle);
            transform.position += (transform.forward * speed + Vector3.up * climb) * Time.deltaTime;
        }
    }
}
