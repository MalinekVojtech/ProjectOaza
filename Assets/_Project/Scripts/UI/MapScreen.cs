using System;
using System.Collections.Generic;
using ProjectOaza.AI;
using ProjectOaza.Core;
using ProjectOaza.Items;
using ProjectOaza.Player;
using ProjectOaza.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectOaza.UI
{
    /// <summary>
    /// A map of the current area, drawn from the walkable ground. Shows the player, the goal, the safehouse,
    /// the exits and living bosses. Turned like the game camera, so up on the map is up on the screen.
    /// </summary>
    public sealed class MapScreen : HudElement
    {
        private const float Padding = 6f;
        private const int RoughResolution = 256;
        private const float InterestMargin = 18f;

        /// <summary>How close two markers may be, in canvas pixels, before their labels would overlap.</summary>
        private static readonly Vector2 LabelClearance = new Vector2(260f, 70f);

        [SerializeField] private GameObject panel;
        [SerializeField] private RawImage mapImage;
        [Tooltip("The area the map must fit in. Holds the map image and the markers.")]
        [SerializeField] private RectTransform mapFrame;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text objectiveText;
        [SerializeField] private AreaName[] areaNames;

        [Header("Markers")]
        [SerializeField] private RectTransform playerMarker;
        [SerializeField] private RectTransform markerPrefab;
        [SerializeField] private Color objectiveColor = new Color(0.98f, 0.85f, 0.3f);
        [SerializeField] private Color safehouseColor = new Color(0.6f, 0.9f, 0.4f);
        [SerializeField] private Color exitColor = new Color(0.9f, 0.88f, 0.81f);
        [SerializeField] private Color bossColor = new Color(0.85f, 0.27f, 0.17f);

        [Header("Drawing")]
        [SerializeField, Min(64)] private int resolution = 1024;
        [SerializeField] private Color backgroundColor = new Color(0.07f, 0.08f, 0.07f, 0.95f);
        [SerializeField] private Color groundColor = new Color(0.33f, 0.36f, 0.27f);
        [SerializeField] private Color edgeColor = new Color(0.78f, 0.74f, 0.55f);

        private readonly List<Marker> markers = new List<Marker>();
        private GameInputActions actions;
        private PlayerInputReader input;
        private Canvas hudCanvas;
        private Texture2D texture;
        private Rect worldBounds;
        private ObjectiveTracker tracker;

        protected override void Awake()
        {
            base.Awake();
            actions = new GameInputActions();
            input = Player.GetComponent<PlayerInputReader>();
            hudCanvas = GetComponentInParent<PlayerHud>().GetComponent<Canvas>();
            panel.SetActive(false);
        }

        private void OnEnable()
        {
            actions.Player.Map.performed += OnMapPressed;
            actions.UI.Cancel.performed += OnCancel;
            actions.Player.Map.Enable();
        }

        private void OnDisable()
        {
            actions.Player.Map.performed -= OnMapPressed;
            actions.UI.Cancel.performed -= OnCancel;
            actions.Player.Map.Disable();
            actions.UI.Cancel.Disable();
        }

        private void OnDestroy()
        {
            actions.Dispose();
            if (texture != null)
            {
                Destroy(texture);
            }
        }

        private void OnMapPressed(InputAction.CallbackContext context)
        {
            if (panel.activeSelf)
            {
                SetOpen(false);
            }
            else if (CanOpen())
            {
                SetOpen(true);
            }
        }

        private void OnCancel(InputAction.CallbackContext context)
        {
            SetOpen(false);
        }

        /// <summary>Not over the pause menu, a cutscene or a dead player.</summary>
        private bool CanOpen()
        {
            return Mathf.Approximately(Time.timeScale, 1f) && hudCanvas.enabled && input.enabled
                   && !Player.Health.IsDead;
        }

        private void SetOpen(bool isOpen)
        {
            if (isOpen)
            {
                Build();
                Refresh();
            }

            panel.SetActive(isOpen);
            Time.timeScale = isOpen ? 0f : 1f;
            input.enabled = !isOpen;
            if (isOpen)
            {
                actions.UI.Cancel.Enable();
            }
            else
            {
                actions.UI.Cancel.Disable();
            }
        }

        /// <summary>Draws the map the first time it is opened in this scene.</summary>
        private void Build()
        {
            if (texture != null)
            {
                return;
            }

            CreateMarkers();
            NavMeshTriangulation mesh = NavMesh.CalculateTriangulation();

            // The walkable ground often goes on past the fences at the edge of the area.
            // A rough first pass finds the part the player can reach, and the map shows only that.
            worldBounds = MeasureBounds(mesh.vertices);
            Vector2Int rough = FitResolution(RoughResolution);
            bool[] reachable = Rasterize(mesh, rough.x, rough.y);
            KeepReachable(reachable, rough.x, rough.y);
            worldBounds = Intersect(MeasureReachableBounds(reachable, rough.x, rough.y), MeasureInterestBounds());

            Vector2Int size = FitResolution(resolution);
            int width = size.x;
            int height = size.y;
            bool[] walkable = Rasterize(mesh, width, height);
            KeepReachable(walkable, width, height);
            Color32[] pixels = Paint(walkable, width, height);
            texture = new Texture2D(width, height, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            texture.SetPixels32(pixels);
            texture.Apply();

            mapImage.texture = texture;
            // The map is turned like the camera, so it must fit the frame while turned.
            float yaw = (Camera.main != null ? Camera.main.transform.eulerAngles.y : 0f) * Mathf.Deg2Rad;
            float cos = Mathf.Abs(Mathf.Cos(yaw));
            float sin = Mathf.Abs(Mathf.Sin(yaw));
            Vector2 frameSize = mapFrame.rect.size;
            float scale = Mathf.Min(
                frameSize.x / (width * cos + height * sin), frameSize.y / (width * sin + height * cos));
            mapImage.rectTransform.sizeDelta = new Vector2(width, height) * scale;

        }

        private void Refresh()
        {
            string scene = SceneManager.GetActiveScene().name;
            titleText.text = FindAreaName(scene);
            tracker = FindAnyObjectByType<ObjectiveTracker>();
            Objective objective = tracker != null ? tracker.Current : null;
            objectiveText.text = objective != null ? objective.Text : string.Empty;

            // Up on the map is where the camera looks.
            Transform view = Camera.main != null ? Camera.main.transform : null;
            float yaw = view != null ? view.eulerAngles.y : 0f;
            mapImage.rectTransform.localRotation = Quaternion.Euler(0f, 0f, yaw);

            playerMarker.anchoredPosition = ToMap(Player.transform.position, yaw);
            playerMarker.localRotation = Quaternion.Euler(0f, 0f, yaw - Player.transform.eulerAngles.y);

            foreach (Marker marker in markers)
            {
                bool isVisible = marker.Target != null && marker.Target.gameObject.activeInHierarchy;
                if (marker.IsObjective)
                {
                    isVisible = objective != null && objective.Target != null;
                    marker.Target = isVisible ? objective.Target : null;
                }

                marker.View.gameObject.SetActive(isVisible);
                if (isVisible)
                {
                    marker.View.anchoredPosition = ToMap(marker.Target.position, yaw);
                }
            }

            PlaceLabels();
        }

        private void CreateMarkers()
        {
            AddMarker(null, "Goal", objectiveColor, true);
            foreach (ShopTerminal shop in FindObjectsByType<ShopTerminal>(FindObjectsSortMode.None))
            {
                AddMarker(shop.transform, "Safehouse", safehouseColor, false);
            }

            foreach (AreaDoor door in FindObjectsByType<AreaDoor>(FindObjectsSortMode.None))
            {
                AddMarker(door.transform, $"To {FindAreaName(door.Scene)}", exitColor, false);
            }

            foreach (BossProgress boss in FindObjectsByType<BossProgress>(FindObjectsSortMode.None))
            {
                AddMarker(boss.transform, boss.GetComponent<Enemy>().Data.DisplayName, bossColor, false);
            }

            // The player is drawn over everything else.
            playerMarker.SetAsLastSibling();
        }

        /// <summary>
        /// Labels sit under their dot. When two dots are close, the upper one gets its label above it,
        /// so the two labels do not cover each other.
        /// </summary>
        private void PlaceLabels()
        {
            for (int i = 0; i < markers.Count; i++)
            {
                Marker marker = markers[i];
                if (!marker.View.gameObject.activeSelf)
                {
                    continue;
                }

                bool isAbove = false;
                Vector2 position = marker.View.anchoredPosition;
                for (int j = 0; j < markers.Count; j++)
                {
                    Marker other = markers[j];
                    if (j == i || !other.View.gameObject.activeSelf)
                    {
                        continue;
                    }

                    // Two markers on the same spot (the goal is a boss): the earlier one goes up.
                    Vector2 offset = position - other.View.anchoredPosition;
                    bool isHigher = offset.y > 0f || (Mathf.Approximately(offset.y, 0f) && i < j);
                    if (isHigher && offset.y < LabelClearance.y && Mathf.Abs(offset.x) < LabelClearance.x)
                    {
                        isAbove = true;
                        break;
                    }
                }

                Vector2 labelPosition = marker.Label.anchoredPosition;
                labelPosition.y = Mathf.Abs(labelPosition.y) * (isAbove ? 1f : -1f);
                marker.Label.anchoredPosition = labelPosition;
            }
        }

        private void AddMarker(Transform target, string label, Color color, bool isObjective)
        {
            RectTransform view = Instantiate(markerPrefab, playerMarker.parent);
            view.GetComponentInChildren<Image>().color = color;
            TMP_Text text = view.GetComponentInChildren<TMP_Text>();
            text.text = label;
            text.color = color;

            markers.Add(new Marker { View = view, Label = text.rectTransform, Target = target, IsObjective = isObjective });
        }

        /// <summary>A world position on the turned map, in the coordinates of the marker layer.</summary>
        private Vector2 ToMap(Vector3 world, float yaw)
        {
            Vector2 size = mapImage.rectTransform.sizeDelta;
            Vector2 local = new Vector2(
                (Mathf.InverseLerp(worldBounds.xMin, worldBounds.xMax, world.x) - 0.5f) * size.x,
                (Mathf.InverseLerp(worldBounds.yMin, worldBounds.yMax, world.z) - 0.5f) * size.y);
            return Quaternion.Euler(0f, 0f, yaw) * local;
        }

        private string FindAreaName(string scene)
        {
            foreach (AreaName area in areaNames)
            {
                if (area.Scene == scene)
                {
                    return area.DisplayName;
                }
            }

            return scene;
        }

        private Vector2Int FitResolution(int longSide)
        {
            float aspect = worldBounds.width / worldBounds.height;
            return aspect >= 1f
                ? new Vector2Int(longSide, Mathf.Max(1, Mathf.RoundToInt(longSide / aspect)))
                : new Vector2Int(Mathf.Max(1, Mathf.RoundToInt(longSide * aspect)), longSide);
        }

        /// <summary>Clears every walkable pixel the player cannot walk to.</summary>
        private void KeepReachable(bool[] walkable, int width, int height)
        {
            Vector3 position = Player.transform.position;
            int startX = Mathf.Clamp(
                Mathf.FloorToInt((position.x - worldBounds.xMin) / worldBounds.width * width), 0, width - 1);
            int startY = Mathf.Clamp(
                Mathf.FloorToInt((position.z - worldBounds.yMin) / worldBounds.height * height), 0, height - 1);
            int start = FindNearestWalkable(walkable, width, height, startX, startY);
            if (start < 0)
            {
                return;
            }

            bool[] reached = new bool[walkable.Length];
            Stack<int> open = new Stack<int>();
            open.Push(start);
            reached[start] = true;
            while (open.Count > 0)
            {
                int index = open.Pop();
                int x = index % width;
                int y = index / width;
                TryReach(x - 1, y);
                TryReach(x + 1, y);
                TryReach(x, y - 1);
                TryReach(x, y + 1);
            }

            for (int i = 0; i < walkable.Length; i++)
            {
                walkable[i] = reached[i];
            }

            void TryReach(int x, int y)
            {
                if (x < 0 || y < 0 || x >= width || y >= height)
                {
                    return;
                }

                int index = y * width + x;
                if (walkable[index] && !reached[index])
                {
                    reached[index] = true;
                    open.Push(index);
                }
            }
        }

        private static int FindNearestWalkable(bool[] walkable, int width, int height, int x, int y)
        {
            const int searchRadius = 12;
            for (int radius = 0; radius <= searchRadius; radius++)
            {
                for (int dy = -radius; dy <= radius; dy++)
                {
                    for (int dx = -radius; dx <= radius; dx++)
                    {
                        int px = x + dx;
                        int py = y + dy;
                        if (px >= 0 && py >= 0 && px < width && py < height && walkable[py * width + px])
                        {
                            return py * width + px;
                        }
                    }
                }
            }

            return -1;
        }

        /// <summary>The world rectangle around the reachable pixels, with a margin.</summary>
        private Rect MeasureReachableBounds(bool[] reachable, int width, int height)
        {
            int minX = width;
            int minY = height;
            int maxX = -1;
            int maxY = -1;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (reachable[y * width + x])
                    {
                        minX = Mathf.Min(minX, x);
                        maxX = Mathf.Max(maxX, x);
                        minY = Mathf.Min(minY, y);
                        maxY = Mathf.Max(maxY, y);
                    }
                }
            }

            if (maxX < 0)
            {
                return worldBounds;
            }

            float cellX = worldBounds.width / width;
            float cellY = worldBounds.height / height;
            return Rect.MinMaxRect(
                worldBounds.xMin + minX * cellX - Padding, worldBounds.yMin + minY * cellY - Padding,
                worldBounds.xMin + (maxX + 1) * cellX + Padding, worldBounds.yMin + (maxY + 1) * cellY + Padding);
        }

        /// <summary>
        /// The part of the area where something happens: the player, the markers, the enemies and the loot.
        /// The walkable ground around it (forests behind the fences) is left out.
        /// </summary>
        private Rect MeasureInterestBounds()
        {
            Vector3 start = Player.transform.position;
            Vector2 min = new Vector2(start.x, start.z);
            Vector2 max = min;

            void Add(Vector3 point)
            {
                min = Vector2.Min(min, new Vector2(point.x, point.z));
                max = Vector2.Max(max, new Vector2(point.x, point.z));
            }

            foreach (Marker marker in markers)
            {
                if (marker.Target != null)
                {
                    Add(marker.Target.position);
                }
            }

            foreach (EnemySpawner spawner in FindObjectsByType<EnemySpawner>(FindObjectsSortMode.None))
            {
                foreach (Transform point in spawner.GetComponentsInChildren<Transform>())
                {
                    Add(point.position);
                }
            }

            foreach (Enemy enemy in FindObjectsByType<Enemy>(FindObjectsSortMode.None))
            {
                Add(enemy.transform.position);
            }

            foreach (Pickup pickup in FindObjectsByType<Pickup>(FindObjectsSortMode.None))
            {
                Add(pickup.transform.position);
            }

            min -= Vector2.one * InterestMargin;
            max += Vector2.one * InterestMargin;
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        private static Rect Intersect(Rect a, Rect b)
        {
            Rect result = Rect.MinMaxRect(
                Mathf.Max(a.xMin, b.xMin), Mathf.Max(a.yMin, b.yMin), Mathf.Min(a.xMax, b.xMax), Mathf.Min(a.yMax, b.yMax));
            return result.width > 1f && result.height > 1f ? result : a;
        }

        private static Rect MeasureBounds(Vector3[] vertices)
        {
            if (vertices.Length == 0)
            {
                return new Rect(-50f, -50f, 100f, 100f);
            }

            Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
            Vector2 max = new Vector2(float.MinValue, float.MinValue);
            foreach (Vector3 vertex in vertices)
            {
                min = Vector2.Min(min, new Vector2(vertex.x, vertex.z));
                max = Vector2.Max(max, new Vector2(vertex.x, vertex.z));
            }

            min -= Vector2.one * Padding;
            max += Vector2.one * Padding;
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        /// <summary>Marks every pixel that lies on a walkable triangle.</summary>
        private bool[] Rasterize(NavMeshTriangulation mesh, int width, int height)
        {
            bool[] walkable = new bool[width * height];
            Vector2[] points = new Vector2[mesh.vertices.Length];
            for (int i = 0; i < points.Length; i++)
            {
                points[i] = new Vector2(
                    (mesh.vertices[i].x - worldBounds.xMin) / worldBounds.width * width,
                    (mesh.vertices[i].z - worldBounds.yMin) / worldBounds.height * height);
            }

            for (int t = 0; t < mesh.indices.Length; t += 3)
            {
                Vector2 a = points[mesh.indices[t]];
                Vector2 b = points[mesh.indices[t + 1]];
                Vector2 c = points[mesh.indices[t + 2]];
                int minX = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x))));
                int maxX = Mathf.Min(width - 1, Mathf.CeilToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x))));
                int minY = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, Mathf.Min(b.y, c.y))));
                int maxY = Mathf.Min(height - 1, Mathf.CeilToInt(Mathf.Max(a.y, Mathf.Max(b.y, c.y))));
                float area = Cross(a, b, c);
                if (Mathf.Abs(area) < 0.0001f)
                {
                    continue;
                }

                for (int y = minY; y <= maxY; y++)
                {
                    for (int x = minX; x <= maxX; x++)
                    {
                        Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                        float w0 = Cross(b, c, p) / area;
                        float w1 = Cross(c, a, p) / area;
                        float w2 = 1f - w0 - w1;
                        if (w0 >= -0.01f && w1 >= -0.01f && w2 >= -0.01f)
                        {
                            walkable[y * width + x] = true;
                        }
                    }
                }
            }

            return walkable;
        }

        /// <summary>Ground inside, a bright line along every edge of it, dark everywhere else.</summary>
        private Color32[] Paint(bool[] walkable, int width, int height)
        {
            Color32[] pixels = new Color32[walkable.Length];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int index = y * width + x;
                    if (!walkable[index])
                    {
                        pixels[index] = backgroundColor;
                        continue;
                    }

                    bool isEdge = x == 0 || y == 0 || x == width - 1 || y == height - 1
                                  || !walkable[index - 1] || !walkable[index + 1]
                                  || !walkable[index - width] || !walkable[index + width];
                    pixels[index] = isEdge ? edgeColor : groundColor;
                }
            }

            return pixels;
        }

        private static float Cross(Vector2 a, Vector2 b, Vector2 c)
        {
            return (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
        }

        [Serializable]
        private sealed class AreaName
        {
            [SerializeField] private string scene;
            [SerializeField] private string displayName;

            public string Scene => scene;
            public string DisplayName => displayName;
        }

        private sealed class Marker
        {
            public RectTransform View { get; set; }
            public RectTransform Label { get; set; }
            public Transform Target { get; set; }
            public bool IsObjective { get; set; }
        }
    }
}
