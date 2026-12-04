using ProjectOaza.Player;
using UnityEngine;

namespace ProjectOaza.UI
{
    /// <summary>Base of everything inside <see cref="PlayerHud"/>.</summary>
    public abstract class HudElement : MonoBehaviour
    {
        protected PlayerInventory Player { get; private set; }

        protected virtual void Awake()
        {
            Player = GetComponentInParent<PlayerHud>().Player;
        }
    }
}
