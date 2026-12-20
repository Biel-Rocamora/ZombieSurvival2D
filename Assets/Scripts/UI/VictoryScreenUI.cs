using L = ZombieSurvival.UI.GameLanguage;
using System;
using UnityEngine;
using ZombieSurvival.Gameplay;
namespace ZombieSurvival.UI
{
    public static class VictoryScreenUI
    {
        private static Vector2 scroll;
        public static void DrawStandings(PlayerResult[] rows, MatchMode mode = MatchMode.Survival)
        {
            if (rows == null) return;
            using (NeonUI.Use())
            {
                var width = Mathf.Min(800, Screen.width - 24);
                GUILayout.BeginArea(new Rect((Screen.width - width) / 2, 120, width, Mathf.Min(300, Screen.height - 140)), GUI.skin.box);
                var goal = mode == MatchMode.PlayerVersusPlayer ? 10 : 30;
                GUILayout.Label(L.Text("CLASIFICACIÓN · OBJETIVO ") + goal + (mode == MatchMode.PlayerVersusPlayer ? L.Text(" BAJAS PvP") : L.Text(" BAJAS ZOMBI")), NeonUI.Subtitle);
                foreach (var row in rows) GUILayout.Label("J" + row.number + " " + row.name + " · " + row.kills + "/" + goal + L.Text(" bajas · ") + row.deaths + L.Text(" muertes · Daño ") + row.damage + " · $ " + row.coins);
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
                GUILayout.Label(L.Text("GANADOR: ") + result.winnerName, NeonUI.Title);
                GUILayout.Label(result.mode == MatchMode.PlayerVersusPlayer ? L.Text("PvP + ZOMBIS | 10 bajas de jugadores") : L.Text("SUPERVIVENCIA | 30 bajas de zombis"), NeonUI.Subtitle);
                GUILayout.Label(Maps.MapThemeLibrary.Name(result.theme) + L.Text(" · Ronda ") + result.round + " · " + TimeSpan.FromSeconds(Math.Max(0, result.elapsed)).ToString(@"mm\:ss"), NeonUI.Subtitle);
                foreach (var row in result.standings)
                {
                    GUILayout.Space(8); GUILayout.Label("J" + row.number + " · " + row.name + (row.id == result.winnerId ? L.Text("  /  VICTORIA") : ""), NeonUI.Subtitle);
                    GUILayout.Label(row.kills + L.Text(" bajas · ") + row.deaths + L.Text(" muertes · Daño ") + row.damage + " · " + row.shots + L.Text(" disparos · Precisión ") + row.accuracy.ToString("0.0") + "% · $ " + row.coins, NeonUI.Small);
                }
                GUILayout.Space(14); if (replay != null && NeonUI.Button(L.Text("VOLVER A JUGAR"))) replay();
                if (lobby != null && NeonUI.Button(L.Text("VOLVER A LA SALA"))) lobby();
                if (menu != null && NeonUI.Button(L.Text("MENÚ PRINCIPAL"))) menu();
                GUILayout.EndScrollView(); GUILayout.EndArea();
            }
        }
    }
}
