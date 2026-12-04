using System;
using System.IO;
using UnityEngine;

namespace ProjectOaza.Core
{
    /// <summary>Reads and writes the JSON save file.</summary>
    public static class SaveFile
    {
        private static string FilePath => Path.Combine(Application.persistentDataPath, "save.json");

        /// <summary>Returns null when there is no usable save.</summary>
        public static SaveData Load()
        {
            if (!File.Exists(FilePath))
            {
                return null;
            }

            try
            {
                return JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
            }
            catch (Exception exception) when (exception is ArgumentException || exception is IOException)
            {
                Debug.LogWarning($"The save file cannot be read: {exception.Message}");
                return null;
            }
        }

        public static void Write(SaveData data)
        {
            File.WriteAllText(FilePath, JsonUtility.ToJson(data, true));
        }
    }
}
