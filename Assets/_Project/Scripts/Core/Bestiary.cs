using UnityEngine;

namespace ProjectOaza.Core
{
    /// <summary>
    /// Which enemies the player has ever met and how many of each were killed. Kept in PlayerPrefs,
    /// so the journal stays full across all playthroughs.
    /// </summary>
    public static class Bestiary
    {
        private const string SeenPrefix = "Bestiary.Seen.";
        private const string KillsPrefix = "Bestiary.Kills.";

        public static bool IsSeen(string id)
        {
            return PlayerPrefs.GetInt(SeenPrefix + id, 0) == 1;
        }

        public static void MarkSeen(string id)
        {
            if (!IsSeen(id))
            {
                PlayerPrefs.SetInt(SeenPrefix + id, 1);
                PlayerPrefs.Save();
            }
        }

        public static int GetKills(string id)
        {
            return PlayerPrefs.GetInt(KillsPrefix + id, 0);
        }

        public static void AddKill(string id)
        {
            MarkSeen(id);
            PlayerPrefs.SetInt(KillsPrefix + id, GetKills(id) + 1);
        }
    }
}
