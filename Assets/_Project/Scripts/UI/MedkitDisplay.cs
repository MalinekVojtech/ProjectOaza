namespace ProjectOaza.UI
{
    /// <summary>Number of medkits.</summary>
    public sealed class MedkitDisplay : CountDisplay
    {
        private void Start()
        {
            Player.Medkits.CountChanged += Show;
            Show(Player.Medkits.Count);
        }

        private void OnDestroy()
        {
            Player.Medkits.CountChanged -= Show;
        }
    }
}
