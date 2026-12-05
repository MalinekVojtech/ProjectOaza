using ProjectOaza.Combat;
using UnityEngine;

namespace ProjectOaza.Items
{
    /// <summary>One grenade or molotov. Stays on the ground while the player cannot carry more.</summary>
    public sealed class GrenadePickup : Pickup
    {
        [SerializeField] private GrenadeData type;

        protected override bool CanCollect()
        {
            return Player.Grenades.CanAdd(type);
        }

        protected override void Collect()
        {
            Player.Grenades.SetCount(type, Player.Grenades.GetCount(type) + 1);
        }
    }
}
