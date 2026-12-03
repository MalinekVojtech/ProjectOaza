using UnityEngine;

namespace ProjectOaza.Combat
{
    /// <summary>Short line showing where a bullet flew. Reused by its weapon for every shot.</summary>
    [RequireComponent(typeof(LineRenderer))]
    public sealed class BulletTracer : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float duration = 0.06f;

        private LineRenderer line;
        private float startWidth;
        private float timer;

        private void Awake()
        {
            line = GetComponent<LineRenderer>();
            startWidth = line.widthMultiplier;
            line.enabled = false;
        }

        private void OnDisable()
        {
            line.enabled = false;
        }

        private void Update()
        {
            if (!line.enabled)
            {
                return;
            }

            timer -= Time.deltaTime;
            line.widthMultiplier = startWidth * Mathf.Clamp01(timer / duration);
            line.enabled = timer > 0f;
        }

        public void Show(Vector3 from, Vector3 to)
        {
            timer = duration;
            line.widthMultiplier = startWidth;
            line.SetPosition(0, from);
            line.SetPosition(1, to);
            line.enabled = true;
        }
    }
}
