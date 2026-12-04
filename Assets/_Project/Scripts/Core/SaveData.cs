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
        public string scene;
        public Vector3 position;
        public float health;
        public int cells;
        public int grenades;
        public List<WeaponSave> weapons = new List<WeaponSave>();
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
