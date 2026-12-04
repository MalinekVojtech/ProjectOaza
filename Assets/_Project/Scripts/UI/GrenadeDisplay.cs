namespace ProjectOaza.UI
{
    /// <summary>Number of grenades.</summary>
    public sealed class GrenadeDisplay : CountDisplay
    {
        private void Start()
        {
            Player.Grenades.CountChanged += Show;
            Show(Player.Grenades.Count);
        }

        private void OnDestroy()
        {
            Player.Grenades.CountChanged -= Show;
        }
    }
}
