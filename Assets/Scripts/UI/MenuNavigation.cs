using L = ZombieSurvival.UI.GameLanguage;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
namespace ZombieSurvival.UI
{
    // One navigation scope per application menu; player shops keep their paired device.
    public static class MenuNavigation
    {
        private static int selected, count, cursor, horizontal, character;
        private static bool active, accept, erase, usingPad;
        private static float repeatAt;
        public static string Diagnostic => "selected=" + selected + ", count=" + count + ", pad=" + usingPad;
        private const string Alphabet = " ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789.-_:";
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void ResetRuntime() { Reset(); count = cursor = character = 0; active = usingPad = false; repeatAt = 0; }
        public static void Reset() { selected = 0; accept = erase = false; horizontal = 0; }
        public static void Sample()
        {
            accept = erase = false; horizontal = 0;
            if (SettingsUI.CapturingBinding) return;
            foreach (var pad in Gamepad.all)
            {
                var vertical = pad.dpad.up.isPressed || pad.leftStick.y.ReadValue() > 0.6f ? -1 : pad.dpad.down.isPressed || pad.leftStick.y.ReadValue() < -0.6f ? 1 : 0;
                var side = pad.dpad.left.isPressed || pad.leftStick.x.ReadValue() < -0.6f ? -1 : pad.dpad.right.isPressed || pad.leftStick.x.ReadValue() > 0.6f ? 1 : 0;
                if (vertical == 0 && side == 0 && !pad.buttonSouth.wasPressedThisFrame && !pad.buttonWest.wasPressedThisFrame) continue;
                usingPad = true;
                if (Time.unscaledTime >= repeatAt && (vertical != 0 || side != 0))
                {
                    if (vertical != 0) selected = (selected + vertical + Mathf.Max(1, count)) % Mathf.Max(1, count);
                    horizontal = side; repeatAt = Time.unscaledTime + 0.18f;
                }
                accept = pad.buttonSouth.wasPressedThisFrame; erase = pad.buttonWest.wasPressedThisFrame; break;
            }
        }
        public static IDisposable Begin()
        {
            if (Event.current.type == EventType.MouseDown || Event.current.type == EventType.MouseDrag || Event.current.type == EventType.ScrollWheel) usingPad = false;
            active = true; cursor = 0;
            return new Scope();
        }
        private sealed class Scope : IDisposable { public void Dispose() { count = cursor; if (selected >= count) selected = Mathf.Max(0, count - 1); active = false; } }
        private static int Next() => active && GUI.enabled ? cursor++ : -1;
        private static bool Focused(int index) => active && usingPad && index >= 0 && index == selected;
        public static bool NextFocused => Focused(cursor);
        private static bool Consume(ref bool value) { if (!value || Event.current.type != EventType.Repaint) return false; value = false; return true; }
        private static void Reveal(int index) { if (Focused(index) && Event.current.type == EventType.Repaint) GUI.ScrollTo(GUILayoutUtility.GetLastRect()); }
        public static bool Button(string label, params GUILayoutOption[] options)
        {
            var index = Next();
            var constraints = new GUILayoutOption[options.Length + 1]; constraints[0] = GUILayout.Height(GUI.skin.button.fixedHeight);
            Array.Copy(options, 0, constraints, 1, options.Length);
            var clicked = GUILayout.Button(Focused(index) ? "> " + label : label, NeonUI.RectButtonStyle ?? GUI.skin.button, constraints); Reveal(index);
            return clicked || Focused(index) && Consume(ref accept);
        }
        public static bool Button(Rect rect, string label, GUIStyle style = null)
        {
            var index = Next();
            var clicked = GUI.Button(rect, style == GUIStyle.none ? label : Focused(index) ? "> " + label : label, style ?? NeonUI.RectButtonStyle ?? GUI.skin.button);
            return clicked || Focused(index) && Consume(ref accept);
        }
        public static bool Toggle(bool value, string label)
        {
            var index = Next(); value = NeonUI.Toggle(value, Focused(index) ? "> " + label : label); Reveal(index);
            return Focused(index) && Consume(ref accept) ? !value : value;
        }
        public static float Slider(float value, float min, float max)
        {
            var index = Next(); if (Focused(index)) GUILayout.Label(L.Text("< Ajustar con izquierda/derecha >"), NeonUI.Small);
            value = GUILayout.HorizontalSlider(value, min, max); Reveal(index);
            if (Focused(index) && Event.current.type == EventType.Repaint) { value = Mathf.Clamp(value + horizontal * (max - min) / 20, min, max); horizontal = 0; }
            return value;
        }
        public static int Toolbar(int value, string[] labels)
        {
            var index = Next(); if (Focused(index)) GUILayout.Label(L.Text("< Seleccionar con izquierda/derecha >"), NeonUI.Small);
            value = GUILayout.Toolbar(value, labels); Reveal(index);
            if (Focused(index) && Event.current.type == EventType.Repaint) { value = (value + horizontal + labels.Length) % labels.Length; horizontal = 0; }
            return value;
        }
        public static string TextField(string value, int maxLength)
        {
            var index = Next(); value = GUILayout.TextField(value, maxLength); Reveal(index);
            if (Focused(index))
            {
                GUILayout.Label(L.Text("< letra ") + Alphabet[character] + L.Text(" >   A: anadir   X: borrar"), NeonUI.Small);
                if (Event.current.type == EventType.Repaint)
                {
                    character = (character + horizontal + Alphabet.Length) % Alphabet.Length; horizontal = 0;
                    if (Consume(ref accept) && value.Length < maxLength) value += Alphabet[character];
                    if (Consume(ref erase) && value.Length > 0) value = value.Substring(0, value.Length - 1);
                }
            }
            return value;
        }
    }
}
