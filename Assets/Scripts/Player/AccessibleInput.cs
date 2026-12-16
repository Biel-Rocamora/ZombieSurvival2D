using UnityEngine;
using UnityEngine.InputSystem;
using ZombieSurvival.UI;
namespace ZombieSurvival.Player
{
    public static class AccessibleInput
    {
        private static readonly System.Collections.Generic.Dictionary<string, UnityEngine.InputSystem.Key> parsed = new System.Collections.Generic.Dictionary<string, UnityEngine.InputSystem.Key>();
        public static UnityEngine.InputSystem.Controls.KeyControl Key(string name, UnityEngine.InputSystem.Key fallback)
        {
            var keyboard = Keyboard.current; if (keyboard == null) return null;
            if (string.IsNullOrEmpty(name)) return keyboard[fallback];
            if (!parsed.TryGetValue(name, out var value))
            {
                value = System.Enum.TryParse<UnityEngine.InputSystem.Key>(name, true, out var candidate) && candidate != UnityEngine.InputSystem.Key.None && System.Enum.IsDefined(typeof(UnityEngine.InputSystem.Key), candidate) ? candidate : fallback;
                if (parsed.Count < 256) parsed[name] = value;
            }
            return keyboard[value];
        }
        public static UnityEngine.InputSystem.Controls.ButtonControl Button(string name, bool fire)
        {
            if (name == null || name == "MouseLeft") return Mouse.current?.leftButton;
            if (name == "MouseRight") return Mouse.current?.rightButton;
            if (name == "MouseMiddle") return Mouse.current?.middleButton;
            return Key(name, fire ? UnityEngine.InputSystem.Key.F : UnityEngine.InputSystem.Key.V);
        }
        public static UnityEngine.InputSystem.Controls.ButtonControl Pad(Gamepad pad, string binding, string fallback)
        {
            if (pad == null || !pad.added) return null;
            var name = System.Array.IndexOf(ZombieSurvival.Persistence.SettingsData.PadButtons, binding) >= 0 ? binding : fallback;
            // Stick press aliases are explicit to avoid depending on device layout names.
            if (name == "leftStickPress") return pad.leftStickButton; if (name == "rightStickPress") return pad.rightStickButton;
            return pad[name] as UnityEngine.InputSystem.Controls.ButtonControl;
        }
        public static bool Fire(bool automatic) { var button = Button(SettingsUI.Data?.fireKey ?? "MouseLeft", true); return button != null && (button.wasPressedThisFrame || automatic && button.isPressed); }
        public static bool Melee => Button(SettingsUI.Data?.meleeKey ?? "MouseRight", false)?.wasPressedThisFrame == true;
        public static bool Primary => Key(SettingsUI.Data?.primaryKey, UnityEngine.InputSystem.Key.Digit1)?.wasPressedThisFrame == true;
        public static bool Secondary => Key(SettingsUI.Data?.secondaryKey, UnityEngine.InputSystem.Key.Digit2)?.wasPressedThisFrame == true;
        public static bool Knife => Key(SettingsUI.Data?.knifeKey, UnityEngine.InputSystem.Key.Digit3)?.wasPressedThisFrame == true;
        public static bool Interact => Key(SettingsUI.Data?.interactKey, UnityEngine.InputSystem.Key.E)?.wasPressedThisFrame == true;
        public static bool Standings => Key(SettingsUI.Data?.standingsKey, UnityEngine.InputSystem.Key.Tab)?.isPressed == true;
        public static Vector2 Move => new Vector2((Key(SettingsUI.Data?.rightKey, UnityEngine.InputSystem.Key.D)?.isPressed == true ? 1 : 0) - (Key(SettingsUI.Data?.leftKey, UnityEngine.InputSystem.Key.A)?.isPressed == true ? 1 : 0), (Key(SettingsUI.Data?.upKey, UnityEngine.InputSystem.Key.W)?.isPressed == true ? 1 : 0) - (Key(SettingsUI.Data?.downKey, UnityEngine.InputSystem.Key.S)?.isPressed == true ? 1 : 0));
        public static bool Sprint => Key(SettingsUI.Data?.sprintKey, UnityEngine.InputSystem.Key.LeftShift)?.isPressed == true;
        public static bool Dodge => Key(SettingsUI.Data?.dodgeKey, UnityEngine.InputSystem.Key.Space)?.wasPressedThisFrame == true;
        public static bool Reload => Key(SettingsUI.Data?.reloadKey, UnityEngine.InputSystem.Key.R)?.wasPressedThisFrame == true;
        public static Vector2 Aim(Vector2 current, Vector2 target, float seconds)
        {
            if (target.sqrMagnitude < 0.0001f) return current;
            var angle = Mathf.LerpAngle(Mathf.Atan2(current.y, current.x) * Mathf.Rad2Deg, Mathf.Atan2(target.y, target.x) * Mathf.Rad2Deg, 1 - Mathf.Exp(-20 * (SettingsUI.Data?.aimSensitivity ?? 1) * seconds));
            return new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
        }
    }
}
