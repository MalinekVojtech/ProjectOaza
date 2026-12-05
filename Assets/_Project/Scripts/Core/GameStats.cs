using System;

namespace ProjectOaza.Core
{
    /// <summary>How the whole playthrough went. Shown at the end of the game.</summary>
    [Serializable]
    public sealed class GameStats
    {
        public float playSeconds;
        public int kills;
        public int deaths;
    }
}
