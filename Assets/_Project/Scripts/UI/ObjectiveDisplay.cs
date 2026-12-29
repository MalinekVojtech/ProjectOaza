using ProjectOaza.AI;
using ProjectOaza.Systems;
using TMPro;
using UnityEngine;

namespace ProjectOaza.UI
{
    /// <summary>
    /// The current goal at the top of the screen, and a marker that points to it.
    /// The marker floats above the goal when it is on screen and waits at the screen edge when it is not.
    /// </summary>
    public sealed class ObjectiveDisplay : HudElement
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] private TMP_Text text;
        [SerializeField] private RectTransform marker;
        [Tooltip("Turns to point at the goal. The sprite must point up.")]
        [SerializeField] private RectTransform arrow;
        [SerializeField] private TMP_Text distanceText;

        [Header("Marker")]
        [SerializeField, Min(0f)] private float heightAboveTarget = 3f;
        [Tooltip("Distance of the marker from the screen edge, in canvas pixels.")]
        [SerializeField, Min(0f)] private float edgePadding = 70f;
        [Tooltip("Extra room at the top edge, where the goal text and the hints are.")]
        [SerializeField, Min(0f)] private float topPadding = 190f;
        [Tooltip("The marker hides when the player is this close to the goal.")]
        [SerializeField, Min(0f)] private float hideDistance = 4f;

        private ObjectiveTracker tracker;
        private RectTransform area;
        private Canvas canvas;

        private void Start()
        {
            tracker = FindAnyObjectByType<ObjectiveTracker>();
            area = (RectTransform)marker.parent;
            canvas = GetComponentInParent<Canvas>();
        }

        private void LateUpdate()
        {
            Objective objective = tracker != null ? tracker.Current : null;
            group.alpha = objective != null ? 1f : 0f;
            if (objective == null)
            {
                return;
            }

            text.text = objective.Text;
            // The boss health bar takes this place, and the goal is clear.
            text.enabled = !OffscreenSpawn.IsBossFighting();
            Transform target = objective.Target;
            Camera view = Camera.main;
            if (target == null || view == null)
            {
                marker.gameObject.SetActive(false);
                return;
            }

            Vector3 toTarget = target.position - Player.transform.position;
            toTarget.y = 0f;
            float distance = toTarget.magnitude;
            marker.gameObject.SetActive(distance > hideDistance);
            distanceText.text = $"{Mathf.RoundToInt(distance)} m";
            PlaceMarker(view, target.position + Vector3.up * heightAboveTarget);
        }

        private void PlaceMarker(Camera view, Vector3 worldPoint)
        {
            Vector3 screen = view.WorldToScreenPoint(worldPoint);

            // Behind the camera the screen point is mirrored.
            if (screen.z < 0f)
            {
                screen = -screen;
            }

            Camera canvasCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(area, screen, canvasCamera, out Vector2 local);

            Rect bounds = area.rect;
            Vector2 min = bounds.min + Vector2.one * edgePadding;
            Vector2 max = bounds.max - new Vector2(edgePadding, topPadding);
            bool isOnScreen = screen.z > 0f && local.x > min.x && local.x < max.x && local.y > min.y && local.y < max.y;

            if (isOnScreen)
            {
                marker.anchoredPosition = local;
                arrow.localRotation = Quaternion.Euler(0f, 0f, 180f);
                return;
            }

            // Walk from the screen center toward the goal until the edge.
            Vector2 center = (min + max) * 0.5f;
            Vector2 direction = (local - center).normalized;
            Vector2 halfSize = (max - min) * 0.5f;
            float scale = Mathf.Min(
                Mathf.Abs(direction.x) > 0.001f ? halfSize.x / Mathf.Abs(direction.x) : float.MaxValue,
                Mathf.Abs(direction.y) > 0.001f ? halfSize.y / Mathf.Abs(direction.y) : float.MaxValue);
            marker.anchoredPosition = center + direction * scale;
            arrow.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f);
        }
    }
}
