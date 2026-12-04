namespace ProjectOaza.Items
{
    /// <summary>One grenade. Stays on the ground while the player cannot carry more.</summary>
    public sealed class GrenadePickup : Pickup
    {
        protected override bool CanCollect()
        {
            return Player.Grenades.Count < Player.Grenades.MaxCount;
        }

        protected override void Collect()
        {
            Player.Grenades.SetCount(Player.Grenades.Count + 1);
        }
    }
}
