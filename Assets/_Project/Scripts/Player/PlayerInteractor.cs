using UnityEngine;

namespace ProjectOaza.Player
{
    /// <summary>Finds the closest usable object and uses it when the interact key is pressed.</summary>
    [RequireComponent(typeof(PlayerInputReader), typeof(PlayerInventory))]
    public sealed class PlayerInteractor : MonoBehaviour
    {
        private const int MaxColliders = 32;

        [SerializeField, Min(0.1f)] private float radius = 1.8f;
        [SerializeField] private LayerMask mask = 1;

        private readonly Collider[] overlaps = new Collider[MaxColliders];
        private PlayerInputReader input;
        private PlayerInventory inventory;

        /// <summary>Null when nothing is in reach.</summary>
        public IInteractable Current { get; private set; }

        private void Awake()
        {
            input = GetComponent<PlayerInputReader>();
            inventory = GetComponent<PlayerInventory>();
        }

        private void OnEnable()
        {
            input.InteractPressed += Interact;
        }

        private void OnDisable()
        {
            input.InteractPressed -= Interact;
            Current = null;
        }

        private void Update()
        {
            Current = FindClosest();
        }

        private void Interact()
        {
            Current?.Interact(inventory);
        }

        private IInteractable FindClosest()
        {
            IInteractable closest = null;
            float closestDistance = float.MaxValue;
            int count = Physics.OverlapSphereNonAlloc(transform.position + Vector3.up, radius, overlaps, mask);

            for (int i = 0; i < count; i++)
            {
                IInteractable candidate = overlaps[i].GetComponentInParent<IInteractable>();
                float distance = (overlaps[i].bounds.center - transform.position).sqrMagnitude;
                if (candidate != null && distance < closestDistance)
                {
                    closest = candidate;
                    closestDistance = distance;
                }
            }

            return closest;
        }
    }
}
