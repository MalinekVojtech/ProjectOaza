using UnityEngine;

namespace ProjectOaza.Core
{
    /// <summary>
    /// Things the player has ever discovered, such as weapons or people, grouped by a category.
    /// Kept in PlayerPrefs, so the journal stays full across all playthroughs.
    /// </summary>
    public static class Codex
    {
        public const string Weapons = "Weapons";
        public const string People = "People";

        private const string Prefix = "Codex.";

        public static bool IsUnlocked(string category, string id)
        {
            return PlayerPrefs.GetInt(Key(category, id), 0) == 1;
        }

        public static void Unlock(string category, string id)
        {
            if (!IsUnlocked(category, id))
            {
                PlayerPrefs.SetInt(Key(category, id), 1);
                PlayerPrefs.Save();
            }
        }

        private static string Key(string category, string id)
        {
            return $"{Prefix}{category}.{id}";
        }
    }
}
