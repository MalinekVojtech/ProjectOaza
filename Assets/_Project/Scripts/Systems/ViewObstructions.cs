using UnityEngine;
using UnityEngine.Rendering;

namespace ProjectOaza.Systems
{
    /// <summary>Hides child objects (houses, trees) that stand between the camera and the player.</summary>
    public sealed class ViewObstructions : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [Tooltip("Smaller = the object must cover the player more before it disappears.")]
        [SerializeField, Range(0.1f, 1f)] private float widthFactor = 0.75f;

        private Transform view;
        private Obstruction[] obstructions;

        private void Start()
        {
            view = Camera.main.transform;
            obstructions = new Obstruction[transform.childCount];
            for (int i = 0; i < obstructions.Length; i++)
            {
                obstructions[i] = new Obstruction(transform.GetChild(i), widthFactor);
            }
        }

        private void LateUpdate()
        {
            Vector3 origin = target.position + Vector3.up;
            Ray ray = new Ray(origin, view.position - origin);
            foreach (Obstruction obstruction in obstructions)
            {
                obstruction.SetHidden(obstruction.Bounds.IntersectRay(ray));
            }
        }

        private sealed class Obstruction
        {
            private readonly Renderer[] renderers;
            private bool isHidden;

            public Obstruction(Transform root, float widthFactor)
            {
                renderers = root.GetComponentsInChildren<Renderer>();
                Bounds bounds = new Bounds(root.position, Vector3.zero);
                foreach (Renderer renderer in renderers)
                {
                    bounds.Encapsulate(renderer.bounds);
                }

                bounds.size = Vector3.Scale(bounds.size, new Vector3(widthFactor, 1f, widthFactor));
                Bounds = bounds;
            }

            public Bounds Bounds { get; }

            public void SetHidden(bool value)
            {
                if (isHidden == value)
                {
                    return;
                }

                // The shadow stays, so the player still knows that something is there.
                isHidden = value;
                foreach (Renderer renderer in renderers)
                {
                    renderer.shadowCastingMode = value ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
                }
            }
        }
    }
}
