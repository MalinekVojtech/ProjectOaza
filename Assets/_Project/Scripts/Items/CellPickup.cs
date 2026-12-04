using UnityEngine;

namespace ProjectOaza.Items
{
    /// <summary>Mutated Cells, the currency of the game.</summary>
    public sealed class CellPickup : Pickup
    {
        [SerializeField, Min(1)] private int cells = 5;

        protected override void Collect()
        {
            Player.AddCells(cells);
        }
    }
}
