using ProjectOaza.Combat;
using UnityEngine;

namespace ProjectOaza.UI
{
    /// <summary>Number of grenades or molotovs.</summary>
    public sealed class GrenadeDisplay : CountDisplay
    {
        [SerializeField] private GrenadeData type;

        private void Start()
        {
            Player.Grenades.CountChanged += OnCountChanged;
            Show(Player.Grenades.GetCount(type));
        }

        private void OnDestroy()
        {
            Player.Grenades.CountChanged -= OnCountChanged;
        }

        private void OnCountChanged(GrenadeData changed, int count)
        {
            if (changed == type)
            {
                Show(count);
            }
        }
    }
}
