using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;

namespace ZombieSurvival.UI
{
    /// <summary>Local presentation preference. Never sent to or imposed on other players.</summary>
    public static class GameLanguage
    {
        [Serializable] public sealed class Entry { public string spanish, catalan; }
        [Serializable] private sealed class Catalog { public Entry[] entries; }
        private static readonly Dictionary<string, Entry> lookup = new Dictionary<string, Entry>(StringComparer.Ordinal);
        private sealed class MessageTemplate { public Entry entry; public Regex expression; }
        private static readonly List<MessageTemplate> messages = new List<MessageTemplate>();
        private static bool loaded;
        public const string Catalan = "ca", Spanish = "es";
        public static string Current => Normalize(SettingsUI.Data?.language);
        public static string Normalize(string language) => language == Spanish ? Spanish : Catalan;
        public static IReadOnlyCollection<Entry> Entries { get { Load(); return lookup.Values; } }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() { loaded = false; lookup.Clear(); messages.Clear(); }
        private static void Load()
        {
            if (loaded) return;
            var asset = Resources.Load<TextAsset>("GameLanguages");
            if (asset == null) throw new InvalidOperationException("Missing GameLanguages localization catalog");
            foreach (var entry in JsonUtility.FromJson<Catalog>(asset.text).entries)
            {
                lookup.Add(entry.spanish, entry);
                if (entry.spanish.Contains("{0}"))
                {
                    var pattern = Regex.Escape(entry.spanish);
                    foreach (Match placeholder in Regex.Matches(entry.spanish, @"\{(\d+)\}"))
                        pattern = pattern.Replace(Regex.Escape(placeholder.Value), "(?<a" + placeholder.Groups[1].Value + ">.*?)");
                    messages.Add(new MessageTemplate { entry = entry,
                        expression = new Regex("^" + pattern + "$", RegexOptions.Singleline, TimeSpan.FromMilliseconds(20)) });
                }
            }
            messages.Sort((a, b) => b.entry.spanish.Length.CompareTo(a.entry.spanish.Length));
            loaded = true;
        }
        // Call on authored strings, never on a player name, join code, ID or network payload.
        public static string Text(string spanish)
        {
            if (string.IsNullOrEmpty(spanish)) return spanish ?? "";
            Load();
            return Current == Catalan && lookup.TryGetValue(spanish, out var entry) ? entry.catalan : spanish;
        }
        public static string Format(string spanish, params object[] arguments) => string.Format(CultureInfo.CurrentCulture, Text(spanish), arguments);
        // Historical map names may have been saved in either language, but are never player input.
        public static string KnownText(string source)
        {
            if (string.IsNullOrEmpty(source)) return "";
            Load();
            if (lookup.ContainsKey(source)) return Text(source);
            foreach (var entry in lookup.Values) if (entry.catalan == source) return Text(entry.spanish);
            return source;
        }

        // Messages remain canonical Spanish in transport/storage; localize only for display.
        // Anchored templates preserve inserted values, rather than replacing words in arbitrary text.
        public static string Message(string source)
        {
            if (string.IsNullOrEmpty(source)) return "";
            Load();
            if (lookup.ContainsKey(source)) return Text(source);
            foreach (var template in messages)
            {
                var match = template.expression.Match(source);
                if (match.Success)
                    return Regex.Replace(Text(template.entry.spanish), @"\{(\d+)\}", m =>
                    {
                        var value = match.Groups["a" + m.Groups[1].Value].Value;
                        // This argument is a catalog-owned upgrade name, not user-authored text.
                        return template.entry.spanish == "Mejora aplicada: {0}" ? Text(value) : value;
                    });
            }
            return source;
        }
        public static bool Select(string language)
        {
            if (SettingsUI.Data == null) SettingsUI.Load();
            var previous = SettingsUI.Data.language;
            SettingsUI.CancelCapture();
            SettingsUI.Data.language = Normalize(language);
            if (Persistence.SaveManager.Write("settings.json", SettingsUI.Data)) return true;
            SettingsUI.Data.language = previous;
            return false;
        }
    }
}
