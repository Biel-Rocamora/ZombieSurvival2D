using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ZombieSurvival.Player;
namespace ZombieSurvival.UI
{
    [RequireComponent(typeof(Camera))]
    public sealed class PlayerDirectionIndicator : MonoBehaviour
    {
        private Camera view;
        private IPlayerViewTarget self;
        private Func<IEnumerable<IPlayerViewTarget>> sources;
        private static Texture2D arrow;
        public bool ShowIndicators = true, ShowDistances = true;
        private void Awake()
        {
            view = GetComponent<Camera>();
            if (SettingsUI.Data != null) { ShowIndicators = SettingsUI.Data.indicators; ShowDistances = SettingsUI.Data.distances; }
        }
        public void Configure(IPlayerViewTarget owner, Func<IEnumerable<IPlayerViewTarget>> players) { self = owner; sources = players; }
        public static Vector2 EdgePoint(Rect area, Vector2 direction)
        {
            if (direction.sqrMagnitude < 0.0001f) direction = Vector2.up;
            var safe = new Rect(area.x + 45, area.y + 125, Mathf.Max(1, area.width - 90), Mathf.Max(1, area.height - 165));
            var ratio = Mathf.Min(safe.width * 0.5f / Mathf.Max(0.001f, Mathf.Abs(direction.x)), safe.height * 0.5f / Mathf.Max(0.001f, Mathf.Abs(direction.y)));
            return safe.center + direction * ratio;
        }
        private void OnGUI()
        {
            if ((self as MonoBehaviour) == null || self.ViewTransform == null || sources == null || !view.enabled) return;
            var pixels = view.pixelRect; var area = new Rect(pixels.x, Screen.height - pixels.yMax, pixels.width, pixels.height);
            if (MainMenuUI.Instance != null && (!MainMenuUI.Instance.InGame || MainMenuUI.InputBlocked)) return;
            GameplayHUD.Draw(area, self);
            var old = GUI.color;
            if (self.ViewHealth <= 0) GUI.Box(new Rect(area.center.x - 110, area.center.y - 20, 220, 40), "Reaparicion: " + Mathf.CeilToInt(self.RespawnRemaining) + "s");
            if (!ShowIndicators) return;
            var targets = sources().Where(t => (t as MonoBehaviour) != null && t != self).OrderBy(t => t.Number).ToArray();
            var index = 0;
            foreach (var target in targets)
            {
                var point = view.WorldToViewportPoint(target.ViewTransform.position + Vector3.up * 0.8f);
                var inside = point.z > 0 && point.x >= 0 && point.x <= 1 && point.y >= 0 && point.y <= 1;
                var label = "J" + target.Number + " " + target.DisplayName;
                if (!inside && ShowDistances) label += " " + Mathf.RoundToInt(Vector2.Distance(self.ViewTransform.position, target.ViewTransform.position)) + "m";
                GUI.color = PlayerPalette.ForNumber(target.Number);
                if (inside)
                {
                    var position = new Vector2(area.x + point.x * area.width, area.y + (1 - point.y) * area.height);
                    DrawLabel(area, position, label);
                }
                else
                {
                    var direction = new Vector2((point.x - 0.5f) * area.width, -(point.y - 0.5f) * area.height);
                    if (point.z < 0) direction = -direction;
                    var edge = EdgePoint(area, direction);
                    var offset = (index - (targets.Length - 1) * 0.5f) * 24;
                    edge += Mathf.Abs(direction.x) > Mathf.Abs(direction.y) ? new Vector2(0, offset) : new Vector2(offset, 0);
                    edge.x = Mathf.Clamp(edge.x, area.xMin + 25, area.xMax - 25); edge.y = Mathf.Clamp(edge.y, area.yMin + 125, area.yMax - 32);
                    EnsureArrow(); var matrix = GUI.matrix;
                    GUIUtility.RotateAroundPivot(Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 90, edge);
                    GUI.DrawTexture(new Rect(edge.x - 8, edge.y - 8, 16, 16), arrow); GUI.matrix = matrix;
                    var arrowColor = GUI.color; GUI.color = Color.white;
                    GUI.Label(new Rect(edge.x + 8, edge.y - 8, 24, 18), "J" + target.Number, NeonUI.Small);
                    var row = new Rect(area.x + 8, area.yMax - 8 - (targets.Length - index++) * 20, Mathf.Min(230, area.width - 16), 20);
                    NeonUI.Fill(row, new Color(0.015f, 0.025f, 0.04f, 0.96f));
                    NeonUI.Fill(new Rect(row.x, row.y, 3, row.height), arrowColor);
                    GUI.color = SettingsUI.Data?.highContrast == true ? Color.white : arrowColor;
                    GUI.Label(new Rect(row.x + 6, row.y, row.width - 8, row.height), label, NeonUI.Small);
                }
            }
            GUI.color = old;
        }
        private static void DrawLabel(Rect area, Vector2 position, string label)
        {
            var width = Mathf.Min(170, area.width - 12);
            GUI.Label(new Rect(Mathf.Clamp(position.x - width * 0.5f, area.xMin + 6, area.xMax - width - 6),
                Mathf.Clamp(position.y, area.yMin + 118, area.yMax - 24), width, 24), label);
        }
        private static void EnsureArrow()
        {
            if (arrow != null) return;
            arrow = new Texture2D(8, 8) { filterMode = FilterMode.Point };
            var pixels = new Color[64];
            for (var y = 0; y < 8; y++) for (var x = 0; x < 8; x++) pixels[y * 8 + x] = Mathf.Abs(x - 3.5f) <= (7 - y) * 0.5f ? Color.white : Color.clear;
            arrow.SetPixels(pixels); arrow.Apply();
        }
    }
}
