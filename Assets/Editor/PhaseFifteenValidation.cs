using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using ZombieSurvival.Persistence;
using ZombieSurvival.Player;
using ZombieSurvival.UI;
namespace ZombieSurvival.Editor
{
    public static class PhaseFifteenValidation
    {
        [MenuItem("Tools/Zombie Survival/Validate Phase 15 Settings and Input")]
        public static void Validate()
        {
            var report = new StringBuilder(); var originalKeyboard = Keyboard.current; Keyboard test = null; Gamepad testPad = null;
            var previousRoot = SaveManager.ValidationRoot; var previousVolume = AudioListener.volume;
            try
            {
                SaveManager.ValidationRoot = Path.GetFullPath("Temp/AccessibilityProfile-" + Guid.NewGuid().ToString("N"));
                SettingsUI.Load();
                var settings = SettingsUI.Data;
                settings.interfaceScale = float.NaN; settings.aimSensitivity = float.PositiveInfinity; settings.synchronizationHz = int.MaxValue;
                settings.upKey = "999"; settings.downKey = "None"; settings.Validate();
                Require(settings.interfaceScale == 1 && settings.aimSensitivity == 1 && settings.synchronizationHz == 30 && settings.upKey == "W" && settings.downKey == "S", "Invalid values were not repaired");
                report.AppendLine("PASS: invalid/non-finite values and unknown keys repaired; synchronization bounded");
                settings.upKey = "UpArrow"; settings.leftKey = "LeftArrow"; settings.interfaceScale = 1.5f; settings.aimSensitivity = 2;
                settings.highContrast = settings.reducedEffects = true;
                Require(SettingsUI.Save(), "Save failed"); SettingsUI.Load(); settings = SettingsUI.Data;
                Require(settings.upKey == "UpArrow" && settings.interfaceScale == 1.5f && settings.aimSensitivity == 2 && settings.highContrast && settings.reducedEffects, "Settings did not persist");
                test = InputSystem.AddDevice<Keyboard>(); test.MakeCurrent();
                InputState.Change(test, new KeyboardState(UnityEngine.InputSystem.Key.UpArrow, UnityEngine.InputSystem.Key.LeftArrow));
                Require(AccessibleInput.Move == new Vector2(-1, 1), "Remapped diagonal input missing");
                InputState.Change(test, new KeyboardState(UnityEngine.InputSystem.Key.W, UnityEngine.InputSystem.Key.A));
                Require(AccessibleInput.Move == Vector2.zero, "Old bindings still move the player");
                InputState.Change(test, new KeyboardState());
                Require(AccessibleInput.Move == Vector2.zero, "Released input remains active");
                settings.fireKey = "F"; settings.meleeKey = "V"; settings.interactKey = "I"; settings.standingsKey = "Backquote";
                settings.Validate();
                InputState.Change(test, new KeyboardState(UnityEngine.InputSystem.Key.F, UnityEngine.InputSystem.Key.Backquote));
                Require(AccessibleInput.Fire(true) && AccessibleInput.Standings, "Remapped combat/standings held controls missing");
                InputState.Change(test, new KeyboardState()); Require(!AccessibleInput.Fire(true) && !AccessibleInput.Standings, "Remapped combat controls did not release");
                Require(SettingsUI.Save(), "Combat bindings save failed"); SettingsUI.Load(); settings = SettingsUI.Data; Require(settings.fireKey == "F" && settings.interactKey == "I", "Combat bindings lost on reload");
                report.AppendLine("PASS: remapped combat/standings controls, release, shop/combat binding persistence");
                testPad = InputSystem.AddDevice<Gamepad>(); settings.padDodge = "buttonEast";
                InputState.Change(testPad, new GamepadState().WithButton(GamepadButton.East));
                Require(AccessibleInput.Pad(testPad, settings.padDodge, "buttonSouth").isPressed && !testPad.buttonSouth.isPressed, "Gamepad override did not select the configured control");
                Require(SettingsUI.Save(), "Gamepad controls save failed"); SettingsUI.Load(); settings = SettingsUI.Data; Require(settings.padDodge == "buttonEast", "Gamepad override not persisted");
                report.AppendLine("PASS: virtual gamepad remapping and persistence");
                var slow = AccessibleInput.Aim(Vector2.up, Vector2.right, 0.02f); settings.aimSensitivity = 0.25f;
                var slower = AccessibleInput.Aim(Vector2.up, Vector2.right, 0.02f);
                Require(slow.x > slower.x && Mathf.Abs(slow.magnitude - 1) < 0.001f, "Aim sensitivity has no effect");
                report.AppendLine("PASS: save/reload; virtual keyboard remapped diagonal, old-key rejection and release; adjustable normalized aiming");
                report.AppendLine("PHASE 15 SETTINGS AND INPUT PASSED (partial phase validation)");
            }
            catch (Exception e) { report.AppendLine("PHASE 15 SETTINGS AND INPUT FAILED: " + e); Debug.LogException(e); }
            finally
            {
                if (testPad != null) InputSystem.RemoveDevice(testPad); if (test != null) InputSystem.RemoveDevice(test); if (originalKeyboard != null) originalKeyboard.MakeCurrent();
                SaveManager.ValidationRoot = previousRoot; SettingsUI.Load(); AudioListener.volume = previousVolume;
                Directory.CreateDirectory("Temp"); File.WriteAllText("Temp/phase15-settings-results.txt", report.ToString());
            }
        }
        private static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
    }
}
