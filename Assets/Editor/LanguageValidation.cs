using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using ZombieSurvival.Gameplay;
using ZombieSurvival.Maps;
using ZombieSurvival.Persistence;
using ZombieSurvival.UI;

namespace ZombieSurvival.Editor
{
    public static class LanguageValidation
    {
        private static void Check(bool condition, string detail)
        {
            if (!condition) throw new InvalidOperationException(detail);
        }
        [MenuItem("Tools/Zombie Survival/Validate Catalan and Spanish")]
        public static void Run()
        {
            var previousRoot = SaveManager.ValidationRoot;
            SaveManager.ValidationRoot = Path.GetFullPath("Temp/LanguageValidation-" + Guid.NewGuid().ToString("N"));
            var report = new StringBuilder();
            try
            {
                SettingsUI.Load();
                Check(GameLanguage.Current == "ca", "Fresh profile must default to Catalan");
                Check(GameLanguage.Text("OPCIONES") == "OPCIONS", "Catalan menu");
                Check(MapThemeLibrary.Name(MapTheme.City) == "Ciutat abandonada", "Catalan map name");
                var wave = new WaveSnapshot { running = true, number = 2, total = 12, spawned = 3, active = 4 };
                Check(wave.Label == "Onada 2 | Pendents 9 | Vius 4", "Catalan dynamic wave HUD: " + wave.Label);
                Check(GameLanguage.Message("Se necesitan 3 mandos diferentes conectados.") == "Calen 3 comandaments diferents connectats.", "Dynamic connection template");
                Check(GameLanguage.Message("Desconectado: OPCIONES") == "Desconnectat: OPCIONES", "Inserted data must not be translated");
                Check(GameLanguage.Message("Generados 5/10. Maximo 25 vivos; se respetan paredes y distancia segura.").StartsWith("Generats 5/10."), "Multiple placeholders");
                Check(GameLanguage.Message("Monedas insuficientes") == "Monedes insuficients", "Canonical host purchase response localized by receiver");
                Check(GameLanguage.KnownText("Ciudad abandonada") == "Ciutat abandonada", "Historical map localization");
                report.AppendLine("PASS: Catalan default, menus, maps, waves, training, server responses and protected inserted values.");

                var entries = GameLanguage.Entries;
                Check(entries.Count >= 300, "Incomplete catalog");
                foreach (var entry in entries)
                {
                    Check(!string.IsNullOrWhiteSpace(entry.spanish) && !string.IsNullOrWhiteSpace(entry.catalan), "Empty translation");
                    var source = Regex.Matches(entry.spanish, @"\{\d+\}").Select(m => m.Value).OrderBy(v => v).ToArray();
                    var translated = Regex.Matches(entry.catalan, @"\{\d+\}").Select(m => m.Value).OrderBy(v => v).ToArray();
                    Check(source.SequenceEqual(translated), "Placeholder mismatch: " + entry.spanish);
                }
                report.AppendLine("PASS: " + entries.Count + " catalog entries with matching format placeholders.");

                Check(GameLanguage.Select("es"), "Persist Spanish selection");
                Check(GameLanguage.Text("OPCIONES") == "OPCIONES", "Spanish menu");
                Check(MapThemeLibrary.Name(MapTheme.City) == "Ciudad abandonada", "Spanish map name");
                Check(wave.Label == "Oleada 2 | Pendientes 9 | Vivos 4", "Immediate HUD refresh");
                Check(GameLanguage.KnownText("Ciutat abandonada") == "Ciudad abandonada", "History stored in Catalan can be read in Spanish");
                SettingsUI.Load();
                Check(GameLanguage.Current == "es", "Selection survives settings reload");
                Check(GameLanguage.Select("ca"), "Switch back to Catalan");
                SettingsUI.Load();
                Check(GameLanguage.Current == "ca", "Catalan survives settings reload");
                Check(GameLanguage.Message("Monedas insuficientes") == "Monedes insuficients", "Old notice refresh after switching");
                report.AppendLine("PASS: immediate switching both ways and saved preference after reload.");

                var legacy = JsonUtility.FromJson<SettingsData>("{\"version\":2,\"volume\":0.37,\"playerName\":\"OPCIONES\",\"upKey\":\"UpArrow\"}");
                legacy.Validate();
                Check(legacy.language == "ca" && legacy.version == 3, "Legacy migration");
                Check(legacy.playerName == "OPCIONES" && Mathf.Abs(legacy.volume - .37f) < .001f, "Migration preserves names and options");
                legacy.language = null; legacy.Validate(); Check(legacy.language == "ca", "Null language");
                legacy.language = "fr"; legacy.Validate(); Check(legacy.language == "ca", "Unsupported language");
                report.AppendLine("PASS: old profiles migrate to Catalan without altering player names or existing settings; invalid language falls back safely.");
                report.AppendLine("LANGUAGE VALIDATION PASSED");
                File.WriteAllText("Documentation/LANGUAGE_TEST_RESULTS.txt", report.ToString());
                Debug.Log(report.ToString());
            }
            catch (Exception e)
            {
                File.WriteAllText("Documentation/LANGUAGE_TEST_RESULTS.txt", report + "\nFAILED: " + e);
                throw;
            }
            finally { SaveManager.ValidationRoot = previousRoot; SettingsUI.Load(); }
        }
        public static void BuildWindows()
        {
            Run();
            OnlineRelease.BuildWindows();
        }
        public static void BuildWeb()
        {
            Run();
            OnlineRelease.BuildWeb();
        }
    }
}
