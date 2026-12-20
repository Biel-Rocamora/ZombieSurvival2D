using System;
using UnityEngine;
namespace ZombieSurvival.Persistence
{
    [Serializable] public sealed class SettingsData
    {
        public int version = 3;
        public string language = "ca";
        public float interfaceScale = 1, aimSensitivity = 1;
        public bool highContrast, reducedEffects;
        public int synchronizationHz = 10;
        public string padDodge = "buttonSouth", padReload = "buttonWest", padMelee = "rightShoulder", padInteract = "buttonNorth", padSprint = "leftShoulder", padFire = "rightTrigger";
        public static readonly string[] PadButtons = { "buttonSouth", "buttonWest", "buttonNorth", "buttonEast", "leftShoulder", "rightShoulder", "leftTrigger", "rightTrigger", "leftStickPress", "rightStickPress" };
        public string fireKey = "MouseLeft", meleeKey = "MouseRight", primaryKey = "Digit1", secondaryKey = "Digit2", knifeKey = "Digit3", interactKey = "E", standingsKey = "Tab";
        public string upKey = "W", downKey = "S", leftKey = "A", rightKey = "D", sprintKey = "LeftShift", dodgeKey = "Space", reloadKey = "R";
        public float volume = 0.8f;
        public float musicVolume = 0.6f, effectsVolume = 0.8f;
        public bool fullscreen = true, indicators = true, distances = true;
        public string playerName = "Jugador", address = "127.0.0.1";
        public int port = 7777;
        private static float Safe(float value, float fallback, float min, float max) => float.IsNaN(value) || float.IsInfinity(value) ? fallback : Mathf.Clamp(value, min, max);
        private static string ValidKey(string value, string fallback) => Enum.TryParse<UnityEngine.InputSystem.Key>(value, true, out var key) && key != UnityEngine.InputSystem.Key.None && Enum.IsDefined(typeof(UnityEngine.InputSystem.Key), key) ? key.ToString() : fallback;
        private static string ValidButton(string value, string fallback) => value == "MouseLeft" || value == "MouseRight" || value == "MouseMiddle" ? value : ValidKey(value, fallback);
        private static string Pad(string value, string fallback) => Array.IndexOf(PadButtons, value) >= 0 ? value : fallback;
        public void Validate()
        {
            language = UI.GameLanguage.Normalize(language);
            if (version < 2) { musicVolume = 0.6f; effectsVolume = 0.8f; version = 2; }
            if (version < 3) version = 3;
            interfaceScale = Safe(interfaceScale, 1, 1, 1.5f);
            aimSensitivity = Safe(aimSensitivity, 1, 0.25f, 3);
            synchronizationHz = Mathf.Clamp(synchronizationHz, 10, 30);
            padDodge = Pad(padDodge, "buttonSouth"); padReload = Pad(padReload, "buttonWest"); padMelee = Pad(padMelee, "rightShoulder"); padInteract = Pad(padInteract, "buttonNorth"); padSprint = Pad(padSprint, "leftShoulder"); padFire = Pad(padFire, "rightTrigger");
            fireKey = ValidButton(fireKey, "MouseLeft"); meleeKey = ValidButton(meleeKey, "MouseRight");
            primaryKey = ValidKey(primaryKey, "Digit1"); secondaryKey = ValidKey(secondaryKey, "Digit2"); knifeKey = ValidKey(knifeKey, "Digit3"); interactKey = ValidKey(interactKey, "E"); standingsKey = ValidKey(standingsKey, "Tab");
            upKey = ValidKey(upKey, "W"); downKey = ValidKey(downKey, "S"); leftKey = ValidKey(leftKey, "A"); rightKey = ValidKey(rightKey, "D");
            sprintKey = ValidKey(sprintKey, "LeftShift"); dodgeKey = ValidKey(dodgeKey, "Space"); reloadKey = ValidKey(reloadKey, "R");
            musicVolume = float.IsNaN(musicVolume) || float.IsInfinity(musicVolume) ? 0.6f : Mathf.Clamp01(musicVolume);
            effectsVolume = float.IsNaN(effectsVolume) || float.IsInfinity(effectsVolume) ? 0.8f : Mathf.Clamp01(effectsVolume);
            if (float.IsNaN(volume) || float.IsInfinity(volume)) volume = 0.8f;
            volume = Mathf.Clamp01(volume); port = Mathf.Clamp(port, 1, 65535);
            playerName = string.IsNullOrWhiteSpace(playerName) ? "Jugador" : playerName.Trim().Substring(0, Mathf.Min(20, playerName.Trim().Length));
            address = string.IsNullOrWhiteSpace(address) ? "127.0.0.1" : address.Trim().Substring(0, Mathf.Min(64, address.Trim().Length));
        }
    }
}
