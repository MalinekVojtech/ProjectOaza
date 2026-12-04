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

        public float health;
        public int cells;
        public int grenades;
        public int medkits;
        public List<WeaponSave> weapons = new List<WeaponSave>();
        public List<string> defeatedBosses = new List<string>();
        public List<string> heardDialogues = new List<string>();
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
