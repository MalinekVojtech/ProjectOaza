using UnityEngine;

namespace ProjectOaza.Core
{
    /// <summary>The best arena run of every map. Kept apart from the story save, so a new game does not erase it.</summary>
    public static class ArenaRecords
    {
        private const string BestWavePrefix = "Arena.BestWave.";
        private const string BestKillsPrefix = "Arena.BestKills.";

        /// <summary>The most waves survived in one run on this map.</summary>
        public static int GetBestWave(string map)
        {
            return PlayerPrefs.GetInt(BestWavePrefix + map, 0);
        }

        public static int GetBestKills(string map)
        {
            return PlayerPrefs.GetInt(BestKillsPrefix + map, 0);
        }

        /// <summary>Stores the run if it beat the record of the map. Returns true for a new record.</summary>
        public static bool Submit(string map, int waves, int kills)
        {
            int bestWave = GetBestWave(map);
            bool isRecord = waves > bestWave || (waves == bestWave && kills > GetBestKills(map));
            if (isRecord)
            {
                PlayerPrefs.SetInt(BestWavePrefix + map, waves);
                PlayerPrefs.SetInt(BestKillsPrefix + map, kills);
                PlayerPrefs.Save();
            }

            return isRecord;
        }
    }
}
