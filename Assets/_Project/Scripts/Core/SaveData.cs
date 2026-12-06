using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProjectOaza.Core
{
    /// <summary>Everything written to the save file. Public fields are required by JsonUtility.</summary>
    [Serializable]
    public sealed class SaveData
    {
        public string difficulty;

        /// <summary>UTC time in ticks. Zero in saves from older versions.</summary>
        public long savedAt;

        public string scene;
        public Vector3 position;

        /// <summary>Set after walking here from another area. The player then starts at the door back.</summary>
        public string previousScene;

        /// <summary>Hour of the day on the island, see <see cref="WorldClock"/>.</summary>
        public float timeOfDay = WorldClock.NewGameHour;

        public float health;
        public int cells;
        public int grenades;
        public int molotovs;
        public int medkits;

        /// <summary>Extra medkit and grenade slots bought in the shop.</summary>
        public int medkitBonus;
        public int grenadeBonus;
        public List<WeaponSave> weapons = new List<WeaponSave>();

        /// <summary>Names of the perks picked after bosses, in order.</summary>
        public List<string> perks = new List<string>();
        /// <summary>Perks earned from bosses but not picked yet, for example after dying right after the fight.</summary>
        public int pendingPerks;
        public List<string> defeatedBosses = new List<string>();
        public List<string> heardDialogues = new List<string>();
        public List<string> killedEnemies = new List<string>();
        public List<string> triggeredEvents = new List<string>();
        public GameStats stats = new GameStats();
    }

    /// <summary>State of one weapon the player owns.</summary>
    [Serializable]
    public sealed class WeaponSave
    {
        public string weapon;
        public int magazine;
        public int reserve;
        public int[] upgradeLevels;
    }
}
