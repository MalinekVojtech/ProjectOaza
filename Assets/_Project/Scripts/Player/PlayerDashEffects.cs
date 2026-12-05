using UnityEngine;

namespace ProjectOaza.Player
{
    /// <summary>
    /// Makes the dash readable: the body leans and ducks into the dash, the legs run faster,
    /// a puff of dust stays behind and fading afterimages trace the path.
    /// </summary>
    [RequireComponent(typeof(PlayerDash))]
    public sealed class PlayerDashEffects : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [Header("Body")]
        [Tooltip("The visual root that leans. Must not be the player itself.")]
        [SerializeField] private Transform body;
        [SerializeField] private Animator animator;
        [SerializeField, Range(0f, 40f)] private float leanAngle = 16f;
        [SerializeField, Min(0f)] private float duckDepth = 0.12f;
        [Tooltip("Seconds the body needs to stand up straight after the dash.")]
        [SerializeField, Min(0.01f)] private float recoverTime = 0.18f;
        [SerializeField, Min(1f)] private float legSpeed = 1.8f;

        [Header("Dust")]
        [SerializeField] private ParticleSystem dustPrefab;

        [Header("Afterimages")]
        [SerializeField] private SkinnedMeshRenderer source;
        [SerializeField] private Material ghostMaterial;
        [SerializeField] private Color ghostColor = new Color(0.72f, 0.72f, 0.68f, 0.2f);
        [SerializeField, Min(1)] private int ghostCount = 5;
        [Tooltip("Meters between two afterimages, so the trail looks the same at any frame rate.")]
        [SerializeField, Min(0.05f)] private float ghostSpacing = 0.75f;
        [SerializeField, Min(0.01f)] private float ghostLifetime = 0.22f;

        private PlayerDash dash;
        private Ghost[] ghosts;
        private MaterialPropertyBlock block;
        private Vector3 bodyStart;
        private float lean;
        private Vector3 lastGhostPosition;
        private int nextGhost;

        private void Awake()
        {
            dash = GetComponent<PlayerDash>();
            bodyStart = body.localPosition;
            block = new MaterialPropertyBlock();
            ghosts = new Ghost[ghostCount];
            for (int i = 0; i < ghostCount; i++)
            {
                ghosts[i] = new Ghost(ghostMaterial);
            }
        }

        private void OnEnable()
        {
            dash.Dashed += OnDashed;
        }

        private void OnDisable()
        {
            dash.Dashed -= OnDashed;
            lean = 0f;
            ApplyLean();
            animator.speed = 1f;
            foreach (Ghost ghost in ghosts)
            {
                ghost.Hide();
            }
        }

        private void OnDestroy()
        {
            foreach (Ghost ghost in ghosts)
            {
                ghost.Destroy();
            }
        }

        private void LateUpdate()
        {
            if (dash.IsDashing)
            {
                // Leans in almost at once, then eases off as the dash slows down.
                lean = Mathf.MoveTowards(lean, 1f - dash.Progress * 0.4f, Time.deltaTime * 12f);
                if ((transform.position - lastGhostPosition).sqrMagnitude >= ghostSpacing * ghostSpacing)
                {
                    SpawnGhost();
                }
            }
            else
            {
                lean = Mathf.MoveTowards(lean, 0f, Time.deltaTime / recoverTime);
            }

            animator.speed = dash.IsDashing ? legSpeed : 1f;
            ApplyLean();
            FadeGhosts();
        }

        private void OnDashed(Vector3 direction)
        {
            SpawnGhost();
            if (dustPrefab != null)
            {
                Quaternion behind = Quaternion.LookRotation(-direction);
                ParticleSystem dust = Instantiate(dustPrefab, transform.position + Vector3.up * 0.1f, behind);
                Destroy(dust.gameObject, dust.main.duration + dust.main.startLifetime.constantMax);
            }
        }

        private void ApplyLean()
        {
            float eased = lean * lean * (3f - 2f * lean);
            Vector3 axis = Vector3.Cross(Vector3.up, dash.Direction);
            body.rotation = Quaternion.AngleAxis(leanAngle * eased, axis) * transform.rotation;
            body.localPosition = bodyStart + Vector3.down * (duckDepth * eased);
        }

        private void SpawnGhost()
        {
            lastGhostPosition = transform.position;
            Ghost ghost = ghosts[nextGhost];
            nextGhost = (nextGhost + 1) % ghosts.Length;
            // Baked without the model's import scale: the pose already comes out in world size.
            source.BakeMesh(ghost.Mesh, false);
            Transform model = source.transform;
            ghost.Show(model.position, model.rotation, ghostLifetime);
        }

        private void FadeGhosts()
        {
            foreach (Ghost ghost in ghosts)
            {
                if (!ghost.IsVisible)
                {
                    continue;
                }

                float life = ghost.Tick(Time.deltaTime);
                if (life <= 0f)
                {
                    ghost.Hide();
                    continue;
                }

                Color color = ghostColor;
                color.a *= life;
                block.SetColor(BaseColor, color);
                ghost.Renderer.SetPropertyBlock(block);
            }
        }

        /// <summary>A frozen copy of the player's pose that fades out.</summary>
        private sealed class Ghost
        {
            private readonly GameObject gameObject;
            private float lifetime;
            private float timer;

            public Ghost(Material material)
            {
                gameObject = new GameObject("DashGhost");
                Mesh = new Mesh();
                gameObject.AddComponent<MeshFilter>().sharedMesh = Mesh;
                Renderer = gameObject.AddComponent<MeshRenderer>();
                Renderer.sharedMaterial = material;
                Renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                Renderer.receiveShadows = false;
                gameObject.SetActive(false);
            }

            public Mesh Mesh { get; }
            public MeshRenderer Renderer { get; }
            public bool IsVisible => gameObject.activeSelf;

            public void Show(Vector3 position, Quaternion rotation, float seconds)
            {
                gameObject.transform.SetPositionAndRotation(position, rotation);
                lifetime = seconds;
                timer = seconds;
                gameObject.SetActive(true);
            }

            /// <summary>Returns how much life is left, from 1 to 0.</summary>
            public float Tick(float deltaTime)
            {
                timer -= deltaTime;
                return Mathf.Clamp01(timer / lifetime);
            }

            public void Hide()
            {
                if (gameObject != null)
                {
                    gameObject.SetActive(false);
                }
            }

            public void Destroy()
            {
                Object.Destroy(gameObject);
                Object.Destroy(Mesh);
            }
        }
    }
}
