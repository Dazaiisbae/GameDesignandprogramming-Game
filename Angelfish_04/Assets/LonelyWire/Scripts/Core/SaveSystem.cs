using System.Collections.Generic;
using UnityEngine;

// Saves your progress (which night you're on) and which endings you've found.
namespace LonelyWire
{
    public static class SaveSystem
    {
        const string SaveKey = "lw_save";
        const string EndingsKey = "lw_endings";

        public static void SaveGame(GameState s)
        {
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(s));
            PlayerPrefs.Save();
        }

        public static GameState LoadGame()
        {
            string json = PlayerPrefs.GetString(SaveKey, "");
            if (json == "") return null;
            try { return JsonUtility.FromJson<GameState>(json); }
            catch { return null; }
        }

        public static bool HasSave()
        {
            var s = LoadGame();
            return s != null && s.night > 1;
        }

        public static void ClearGame()
        {
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.Save();
        }

        public static List<string> Endings()
        {
            var list = new List<string>();
            foreach (var e in PlayerPrefs.GetString(EndingsKey, "").Split(','))
                if (e.Length > 0) list.Add(e);
            return list;
        }

        public static int EndingCount() => Endings().Count;

        public static void AddEnding(string kind)
        {
            var list = Endings();
            if (list.Contains(kind)) return;
            list.Add(kind);
            PlayerPrefs.SetString(EndingsKey, string.Join(",", list));
            PlayerPrefs.Save();
        }
    }
}
