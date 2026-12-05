using UnityEngine;

namespace ProjectOaza.Core
{
    /// <summary>Which notes the player has ever read. Kept in PlayerPrefs, like the enemies in the journal.</summary>
    public static class NoteArchive
    {
        private const string ReadPrefix = "Notes.Read.";

        public static bool IsRead(string id)
        {
            return PlayerPrefs.GetInt(ReadPrefix + id, 0) == 1;
        }

        public static void MarkRead(string id)
        {
            if (!IsRead(id))
            {
                PlayerPrefs.SetInt(ReadPrefix + id, 1);
                PlayerPrefs.Save();
            }
        }
    }
}
