namespace ProjectOaza.Items
{
    /// <summary>One medkit. Stays on the ground while the player cannot carry more.</summary>
    public sealed class MedkitPickup : Pickup
    {
        protected override bool CanCollect()
        {
            return Player.Medkits.Count < Player.Medkits.MaxCount;
        }

        protected override void Collect()
        {
            Player.Medkits.SetCount(Player.Medkits.Count + 1);
        }
    }
}
