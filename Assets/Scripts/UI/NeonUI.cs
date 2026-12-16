using System;
using UnityEngine;
namespace ZombieSurvival.UI
{
    public static class NeonUI
    {
        public static readonly Color Ink = new Color(0.035f, 0.047f, 0.075f), Cyan = new Color(0.12f, 0.92f, 0.91f), Pink = new Color(1, 0.19f, 0.48f);
        private static GUISkin skin;
        public static GUIStyle Title { get; private set; }
        public static GUIStyle Subtitle { get; private set; }
        public static GUIStyle Muted { get; private set; }
        public static GUIStyle Small { get; private set; }
        private static Texture2D Texture(Color color) { var t = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave }; t.SetPixel(0, 0, color); t.Apply(); return t; }
        public static IDisposable Use()
        {
            var old = GUI.skin;
            if (skin == null)
            {
                skin = UnityEngine.Object.Instantiate(old); skin.hideFlags = HideFlags.HideAndDontSave;
                skin.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                foreach (var style in new[] { skin.label, skin.button, skin.textField, skin.toggle, skin.box }) { style.fontSize = 17; style.normal.textColor = Color.white; style.wordWrap = true; }
                skin.label.padding = new RectOffset(4, 4, 4, 4); skin.label.richText = false;
                skin.button.normal.background = Texture(new Color(0.09f, 0.17f, 0.23f)); skin.button.hover.background = Texture(new Color(0.12f, 0.32f, 0.39f)); skin.button.active.background = Texture(new Color(0.54f, 0.12f, 0.3f));
                skin.button.normal.textColor = Cyan; skin.button.hover.textColor = Color.white; skin.button.fixedHeight = 38; skin.button.margin = new RectOffset(4, 4, 4, 4);
                skin.button.onNormal.background = Texture(new Color(0.08f, 0.39f, 0.4f)); skin.button.onNormal.textColor = Color.white;
                skin.button.onHover.background = skin.button.hover.background; skin.button.onActive.background = skin.button.active.background;
                skin.verticalScrollbar.normal.background = Texture(new Color(0.055f, 0.10f, 0.15f)); skin.verticalScrollbar.fixedWidth = 12;
                skin.verticalScrollbarThumb.normal.background = Texture(new Color(0.15f, 0.47f, 0.49f)); skin.verticalScrollbarThumb.hover.background = Texture(Cyan); skin.verticalScrollbarThumb.active.background = Texture(Pink);
                skin.box.normal.background = Texture(new Color(0.035f, 0.055f, 0.09f, 0.97f)); skin.box.padding = new RectOffset(20, 20, 16, 16);
                skin.textField.normal.background = Texture(new Color(0.10f, 0.13f, 0.2f)); skin.textField.padding = new RectOffset(10, 10, 8, 8); skin.textField.fixedHeight = 36;
                skin.toggle.fixedHeight = 32;
                Title = new GUIStyle(skin.label) { fontSize = 38, fontStyle = FontStyle.Bold }; Title.normal.textColor = Cyan;
                Subtitle = new GUIStyle(skin.label) { fontSize = 21, fontStyle = FontStyle.Bold }; Subtitle.normal.textColor = Pink;
                Muted = new GUIStyle(skin.label) { fontSize = 14 }; Muted.normal.textColor = new Color(0.63f, 0.73f, 0.81f);
                Small = new GUIStyle(skin.label) { fontSize = 13 };
            }
            var compact = Screen.height < 600;
            skin.button.fixedHeight = compact ? 26 : 38; skin.button.margin.top = skin.button.margin.bottom = compact ? 2 : 4;
            skin.button.fontSize = skin.label.fontSize = skin.textField.fontSize = skin.toggle.fontSize = compact ? 14 : 17;
            Title.fontSize = compact ? 26 : 38; Subtitle.fontSize = compact ? 16 : 21;
            var scale = SettingsUI.Data?.interfaceScale ?? 1;
            skin.button.fontSize = skin.label.fontSize = skin.textField.fontSize = skin.toggle.fontSize = Mathf.RoundToInt((compact ? 14 : 17) * scale);
            skin.button.fixedHeight *= scale; skin.toggle.fixedHeight = 32 * scale; skin.textField.fixedHeight = 36 * scale;
            Small.padding.top = Small.padding.bottom = 0; Small.fontSize = Mathf.RoundToInt(13 * scale); Muted.fontSize = Mathf.RoundToInt(14 * scale);
            Muted.normal.textColor = SettingsUI.Data?.highContrast == true ? Color.white : new Color(0.63f, 0.73f, 0.81f);
            Subtitle.normal.textColor = SettingsUI.Data?.highContrast == true ? Color.white : Pink;
            GUI.skin = skin; return new Restore(() => GUI.skin = old);
        }
        private sealed class Restore : IDisposable { private readonly Action action; public Restore(Action value) => action = value; public void Dispose() => action(); }
        public static bool Button(string label, params GUILayoutOption[] options) { var clicked = MenuNavigation.Button(label, options); if (clicked) ClickSound(); return clicked; }
        public static bool Button(Rect rect, string label) { var clicked = GUI.Button(rect, label); if (clicked) ClickSound(); return clicked; }
        private static void ClickSound() { var system = Presentation.PresentationSystem.For(UnityEngine.SceneManagement.SceneManager.GetActiveScene()); if (system != null) system.Play(new Presentation.VisualEvent { cue = Presentation.Cue.Button }); }
        public static void Fill(Rect area, Color color) { var old = GUI.color; GUI.color = color; GUI.DrawTexture(area, Texture2D.whiteTexture); GUI.color = old; }
        public static void Background(float time)
        {
            Fill(new Rect(0, 0, Screen.width, Screen.height), Ink);
            if (SettingsUI.Data?.reducedEffects == true) time = 0;
            for (var i = 0; i < 16; i++)
            {
                var w = Screen.width / 12f; var x = i * w - time * 3 % w; var h = 100 + (i * 73 % 250);
                Fill(new Rect(x, Screen.height * 0.65f - h, w - 5, h + Screen.height), new Color(0.06f, 0.085f, 0.13f));
                for (var y = 0; y < 5; y++) Fill(new Rect(x + 10, Screen.height * 0.65f - h + y * 42 + 14, w * 0.5f, 3), i % 2 == 0 ? new Color(0.08f, 0.36f, 0.39f) : new Color(0.35f, 0.09f, 0.23f));
            }
            for (var i = 0; i < 9; i++)
            {
                var x = Mathf.Repeat(time * (7 + i) + i * 139, Screen.width + 80) - 40; var y = Screen.height * 0.78f + i % 3 * 24;
                Fill(new Rect(x, y, 13, 17), new Color(0.16f, 0.27f, 0.25f)); Fill(new Rect(x + 2, y - 8, 9, 8), new Color(0.28f, 0.39f, 0.31f));
                Fill(new Rect(x, y + 17, 4, 10 + Mathf.Sin(time * 4 + i) * 3), Color.black); Fill(new Rect(x + 9, y + 17, 4, 10 - Mathf.Sin(time * 4 + i) * 3), Color.black);
            }
            for (var i = 0; i < 5; i++) Fill(new Rect(Mathf.Repeat(i * 337 + time * 12, Screen.width + 400) - 400, Screen.height * 0.75f + i * 28, 430, 50), new Color(0.18f, 0.36f, 0.4f, 0.07f));
            Fill(new Rect(0, 0, Screen.width, 4), Pink); Fill(new Rect(0, Screen.height - 4, Screen.width, 4), Cyan);
        }
    }
}
