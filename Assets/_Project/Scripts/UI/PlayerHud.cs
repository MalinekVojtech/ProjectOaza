using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.UI
{
    /// <summary>Root of the HUD. Tells all its elements which player to show.</summary>
    public sealed class PlayerHud : MonoBehaviour
    {
        [SerializeField] private PlayerInventory inventory;

        public PlayerInventory Player => inventory;
    }
}
