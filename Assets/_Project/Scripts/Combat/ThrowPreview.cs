using UnityEngine;

namespace ProjectOaza.Combat
{
    /// <summary>Draws the path of a throw and a circle around everything the explosion will hit.</summary>
    public sealed class ThrowPreview : MonoBehaviour
    {
        private const int MaxPoints = 120;
        private const int CirclePoints = 48;
        private const float GroundOffset = 0.08f;

        [SerializeField] private LineRenderer path;
        [SerializeField] private LineRenderer circle;
        [SerializeField] private LayerMask obstacleMask = 1;
        [SerializeField, Min(0f)] private float grenadeRadius = 0.12f;
        [SerializeField] private Color safeColor = Color.yellow;
        [Tooltip("Used when the player would hurt themselves.")]
        [SerializeField] private Color dangerColor = Color.red;

        private readonly Vector3[] points = new Vector3[MaxPoints];

        private void Awake()
        {
            circle.positionCount = CirclePoints;
            Hide();
        }

        public void Show(Vector3 start, Vector3 velocity, float radius, Vector3 thrower)
        {
            int count = Simulate(start, velocity, out Vector3 landing);
            path.positionCount = count;
            path.SetPositions(points);

            for (int i = 0; i < CirclePoints; i++)
            {
                float angle = i * Mathf.PI * 2f / CirclePoints;
                Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
                circle.SetPosition(i, landing + offset + Vector3.up * GroundOffset);
            }

            SetColor(Vector3.Distance(landing, thrower) < radius ? dangerColor : safeColor);
            SetVisible(true);
        }

        public void Hide()
        {
            SetVisible(false);
        }

        /// <summary>Moves in the same steps as the physics, so the grenade follows the drawn path.</summary>
        private int Simulate(Vector3 position, Vector3 velocity, out Vector3 landing)
        {
            points[0] = position;
            for (int i = 1; i < MaxPoints; i++)
            {
                velocity += Physics.gravity * Time.fixedDeltaTime;
                Vector3 step = velocity * Time.fixedDeltaTime;

                if (Physics.SphereCast(
                        position, grenadeRadius, step.normalized, out RaycastHit hit, step.magnitude, obstacleMask,
                        QueryTriggerInteraction.Ignore))
                {
                    points[i] = hit.point;
                    landing = FindGround(hit);
                    return i + 1;
                }

                position += step;
                points[i] = position;
            }

            landing = position;
            return MaxPoints;
        }

        /// <summary>A grenade that hits a wall falls down to the ground below.</summary>
        private Vector3 FindGround(RaycastHit hit)
        {
            Vector3 origin = hit.point + hit.normal * grenadeRadius;
            return Physics.Raycast(
                origin, Vector3.down, out RaycastHit ground, 20f, obstacleMask, QueryTriggerInteraction.Ignore)
                ? ground.point
                : hit.point;
        }

        private void SetColor(Color color)
        {
            path.startColor = path.endColor = color;
            circle.startColor = circle.endColor = color;
        }

        private void SetVisible(bool isVisible)
        {
            path.enabled = isVisible;
            circle.enabled = isVisible;
        }
    }
}
