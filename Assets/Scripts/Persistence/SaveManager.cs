using System;
using System.IO;
using System.Linq;
using UnityEngine;
using ZombieSurvival.Gameplay;
namespace ZombieSurvival.Persistence
{
    [Serializable] public sealed class SavedMatch
    {
        public string id, date, theme, winner;
        public int number, kills, deaths, damage, shots, coins;
        public float accuracy;
        public double seconds;
        public bool won;
    }
    [Serializable] public sealed class MatchHistory { public SavedMatch[] matches = Array.Empty<SavedMatch>(); }
    public static class SaveManager
    {
#if UNITY_EDITOR
        public static string ValidationRoot;
        public static bool IsValidation => ValidationRoot != null;
        public static string Root => ValidationRoot ?? Path.Combine(Application.persistentDataPath, "Profile");
#else
        public static bool IsValidation => false;
        public static string Root => Path.Combine(Application.persistentDataPath, "Profile");
#endif
        public static string LastError { get; private set; }
        public static T Read<T>(string file) where T : new()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            try { LastError=null;return JsonUtility.FromJson<T>(PlayerPrefs.GetString("ZS.Profile."+file,"{}"))??new T(); }
            catch(Exception e){LastError="No se pudo leer el perfil: "+e.Message;return new T();}
#else
            try { LastError = null; var path = Path.Combine(Root, file); return File.Exists(path) ? JsonUtility.FromJson<T>(File.ReadAllText(path)) ?? new T() : new T(); }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is ArgumentException) { LastError = "No se pudo leer " + file + ": " + e.Message; return new T(); }
#endif
        }
        public static bool Write<T>(string file, T value)
        {
            try
            {
#if UNITY_WEBGL && !UNITY_EDITOR
                PlayerPrefs.SetString("ZS.Profile."+file,JsonUtility.ToJson(value));PlayerPrefs.Save();
#else
                Directory.CreateDirectory(Root); var path = Path.Combine(Root, file); var temp = path + ".tmp";
                File.WriteAllText(temp, JsonUtility.ToJson(value, true));
                if (File.Exists(path)) File.Replace(temp, path, path + ".bak"); else File.Move(temp, path);
#endif
                LastError = null; return true;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException) { LastError = "No se pudo guardar: " + e.Message; return false; }
        }
        public static bool Record(MatchResult result, int playerNumber)
        {
            if (result == null || string.IsNullOrEmpty(result.id)) return false;
            var history = Read<MatchHistory>("history.json"); var entries = history.matches ?? Array.Empty<SavedMatch>();
            if (entries.Any(m => m.id == result.id && m.number == playerNumber)) return false;
            var row = result.standings?.FirstOrDefault(p => p.number == playerNumber); if (row == null) return false;
            var saved = new SavedMatch { id = result.id, number = playerNumber, date = DateTime.UtcNow.ToString("o"), theme = Maps.MapThemeLibrary.Name(result.theme), winner = result.winnerName,
                kills = row.kills, deaths = row.deaths, damage = row.damage, shots = row.shots, coins = row.coins, accuracy = row.accuracy, seconds = result.elapsed, won = row.id == result.winnerId };
            history.matches = new[] { saved }.Concat(entries).Take(100).ToArray(); return Write("history.json", history);
        }
    }
}
