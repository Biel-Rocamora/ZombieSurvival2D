using System;
using UnityEngine;
using ZombieSurvival.Gameplay;
namespace ZombieSurvival.UI
{
    public static class VictoryScreenUI
    {
        public static void DrawStandings(PlayerResult[] rows)
        {
            if (rows == null) return;
            var width = Mathf.Min(650, Screen.width - 24);
            GUILayout.BeginArea(new Rect((Screen.width - width) / 2, 100, width, 180), GUI.skin.box);
            GUILayout.Label("CLASIFICACION - Objetivo 30 bajas");
            foreach (var row in rows) GUILayout.Label("J" + row.number + " " + row.name + " | " + row.kills + "/30 | Daño " + row.damage + " | Monedas " + row.coins);
            GUILayout.EndArea();
        }
        public static void Draw(MatchResult result, Action lobby, Action replay)
        {
            if (result == null) return;
            var width = Mathf.Min(650, Screen.width - 24);
            GUILayout.BeginArea(new Rect((Screen.width - width) / 2, 70, width, 330), GUI.skin.box);
            GUILayout.Label("GANADOR: " + result.winnerName + " | Ronda " + result.round + " | " + result.elapsed.ToString("0.0") + "s");
            GUILayout.Label("Jugador | Bajas/30 | Daño | Disparos | Precisión | Monedas");
            foreach (var row in result.standings) GUILayout.Label("J" + row.number + " " + row.name + " | " + row.kills + "/30 | " + row.damage + " | " + row.shots + " | " + row.accuracy.ToString("0") + "% | " + row.coins);
            if (replay != null && GUILayout.Button("VOLVER A JUGAR")) replay();
            if (GUILayout.Button("VOLVER A LA SALA / MENÚ LOCAL")) lobby();
            GUILayout.EndArea();
        }
    }
}
