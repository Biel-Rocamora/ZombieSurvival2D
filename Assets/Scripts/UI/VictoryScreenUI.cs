using System;
using UnityEngine;
using ZombieSurvival.Gameplay;
namespace ZombieSurvival.UI
{
    public static class VictoryScreenUI
    {
        private static Vector2 scroll;
        public static void DrawStandings(PlayerResult[] rows)
        {
            if (rows == null) return;
            using (NeonUI.Use())
            {
                var width = Mathf.Min(800, Screen.width - 24);
                GUILayout.BeginArea(new Rect((Screen.width - width) / 2, 120, width, Mathf.Min(300, Screen.height - 140)), GUI.skin.box);
                GUILayout.Label("CLASIFICACIÓN · OBJETIVO 30 BAJAS", NeonUI.Subtitle);
                foreach (var row in rows) GUILayout.Label("J" + row.number + " " + row.name + " · " + row.kills + "/30 bajas · " + row.deaths + " muertes · Daño " + row.damage + " · $ " + row.coins);
                GUILayout.EndArea();
            }
        }
        public static void Draw(MatchResult result, Action lobby, Action replay, Action menu = null)
        {
            if (result == null) return;
            using (NeonUI.Use())
            {
                NeonUI.Background(Time.unscaledTime); var width = Mathf.Min(920, Screen.width - 24); var height = Mathf.Min(650, Screen.height - 36);
                GUILayout.BeginArea(new Rect((Screen.width - width) / 2, (Screen.height - height) / 2, width, height), GUI.skin.box);
                scroll = GUILayout.BeginScrollView(scroll);
                GUILayout.Label("GANADOR: " + result.winnerName, NeonUI.Title);
                GUILayout.Label(Maps.MapThemeLibrary.Name(result.theme) + " · Ronda " + result.round + " · " + TimeSpan.FromSeconds(Math.Max(0, result.elapsed)).ToString(@"mm\:ss"), NeonUI.Subtitle);
                foreach (var row in result.standings)
                {
                    GUILayout.Space(8); GUILayout.Label("J" + row.number + " · " + row.name + (row.id == result.winnerId ? "  /  VICTORIA" : ""), NeonUI.Subtitle);
                    GUILayout.Label(row.kills + " bajas · " + row.deaths + " muertes · Daño " + row.damage + " · " + row.shots + " disparos · Precisión " + row.accuracy.ToString("0.0") + "% · $ " + row.coins, NeonUI.Small);
                }
                GUILayout.Space(14); if (replay != null && GUILayout.Button("VOLVER A JUGAR")) replay();
                if (lobby != null && GUILayout.Button("VOLVER A LA SALA")) lobby();
                if (menu != null && GUILayout.Button("MENÚ PRINCIPAL")) menu();
                GUILayout.EndScrollView(); GUILayout.EndArea();
            }
        }
    }
}
