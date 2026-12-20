using L = ZombieSurvival.UI.GameLanguage;
using UnityEngine;
using ZombieSurvival.Persistence;
namespace ZombieSurvival.UI
{
    public static class SettingsUI
    {
        public static SettingsData Data { get; private set; }
        public static string Feedback { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Reset() { Data = null; Feedback = null; capture = null; }
        public static void Load() { Data = SaveManager.Read<SettingsData>("settings.json"); Feedback = SaveManager.LastError; Data.Validate(); Apply(false); }
        public static void Apply(bool display)
        {
            if (Data == null) Load(); Data.Validate(); AudioListener.volume = Data.volume;
            if (display && !Application.isBatchMode && !SaveManager.IsValidation && Application.platform!=RuntimePlatform.WebGLPlayer) Screen.fullScreen = Data.fullscreen;
            foreach (var marker in Object.FindObjectsByType<PlayerDirectionIndicator>()) { marker.ShowIndicators = Data.indicators; marker.ShowDistances = Data.distances; }
        }
        public static bool Save() { Apply(true); var ok = SaveManager.Write("settings.json", Data); Feedback = ok ? "Opciones guardadas" : SaveManager.LastError; return ok; }
        private static string capture;
        public static bool CapturingBinding => capture != null;
        public static void CancelCapture() => capture = null;
        private static void Binding(string label, ref string value, bool mouse = false)
        {
            if (NeonUI.Button(label + ": " + value + (capture == label ? L.Text(" [PULSA CONTROL]") : ""))) { capture = label; return; }
            if (capture != label) return;
            var evt = Event.current;
            if (evt.type == EventType.KeyDown && evt.keyCode == KeyCode.Escape) { CancelCapture(); evt.Use(); return; }
            string next = null;
            if (mouse && evt.type == EventType.MouseDown && evt.button <= 2) next = evt.button == 0 ? "MouseLeft" : evt.button == 1 ? "MouseRight" : "MouseMiddle";
            if (evt.type == EventType.KeyDown && UnityEngine.InputSystem.Keyboard.current != null)
                foreach (var key in UnityEngine.InputSystem.Keyboard.current.allKeys) if (key.isPressed && key.keyCode != UnityEngine.InputSystem.Key.Escape) { next = key.keyCode.ToString(); break; }
            if (next == null) return;
            var previous = value;
            if (previous.StartsWith("Mouse") && next != "MouseLeft" && next != "MouseRight" && next != "MouseMiddle")
            {
                var used = new[] { Data.upKey, Data.downKey, Data.leftKey, Data.rightKey, Data.sprintKey, Data.dodgeKey, Data.reloadKey, Data.primaryKey, Data.secondaryKey, Data.knifeKey, Data.interactKey, Data.standingsKey };
                if (System.Array.IndexOf(used, next) >= 0) { Feedback = "Esa tecla ya pertenece a otra accion. Elige una tecla libre."; capture = null; evt.Use(); return; }
            }
            if (Data.upKey == next) Data.upKey = previous; if (Data.downKey == next) Data.downKey = previous;
            if (Data.leftKey == next) Data.leftKey = previous; if (Data.rightKey == next) Data.rightKey = previous;
            if (Data.sprintKey == next) Data.sprintKey = previous; if (Data.dodgeKey == next) Data.dodgeKey = previous; if (Data.reloadKey == next) Data.reloadKey = previous;
            if (Data.fireKey == next) Data.fireKey = previous; if (Data.meleeKey == next) Data.meleeKey = previous;
            if (Data.primaryKey == next) Data.primaryKey = previous; if (Data.secondaryKey == next) Data.secondaryKey = previous; if (Data.knifeKey == next) Data.knifeKey = previous;
            if (Data.interactKey == next) Data.interactKey = previous; if (Data.standingsKey == next) Data.standingsKey = previous;
            value = next; capture = null; evt.Use();
        }
        public static string PadLabel(string value)
        {
            switch (value)
            {
                case "buttonSouth": return L.Text("A (inferior)"); case "buttonWest": return L.Text("X (izquierda)"); case "buttonNorth": return L.Text("Y (superior)"); case "buttonEast": return L.Text("B (derecha)");
                case "leftShoulder": return "LB"; case "rightShoulder": return "RB"; case "leftTrigger": return "LT"; case "rightTrigger": return "RT";
                case "leftStickPress": return L.Text("Pulsar stick izquierdo"); case "rightStickPress": return L.Text("Pulsar stick derecho"); default: return value;
            }
        }
        private static void PadBinding(string label, ref string value)
        {
            if (!NeonUI.Button(label + ": " + PadLabel(value))) return;
            var buttons = SettingsData.PadButtons; var previous = value; var next = buttons[(System.Array.IndexOf(buttons, value) + 1) % buttons.Length];
            if (Data.padFire == next) Data.padFire = previous; if (Data.padMelee == next) Data.padMelee = previous; if (Data.padDodge == next) Data.padDodge = previous;
            if (Data.padReload == next) Data.padReload = previous; if (Data.padSprint == next) Data.padSprint = previous; if (Data.padInteract == next) Data.padInteract = previous;
            value = next;
        }
        public static void Draw()
        {
            if (Data == null) Load();
            GUILayout.Label(GameLanguage.Text("IDIOMA"), NeonUI.Subtitle);
            GUILayout.BeginHorizontal();
            if (NeonUI.Button((GameLanguage.Current == GameLanguage.Catalan ? "> " : "") + "Català")) SelectLanguage(GameLanguage.Catalan);
            if (NeonUI.Button((GameLanguage.Current == GameLanguage.Spanish ? "> " : "") + "Castellano")) SelectLanguage(GameLanguage.Spanish);
            GUILayout.EndHorizontal();
            GUILayout.Label(GameLanguage.Text("El idioma cambia al instante y se guarda automaticamente."), NeonUI.Muted);
            GUILayout.Space(12);
            GUILayout.Label(L.Text("AUDIO Y PANTALLA"), NeonUI.Subtitle);
            GUILayout.Label(L.Text("Volumen general: ") + Mathf.RoundToInt(Data.volume * 100) + "%"); Data.volume = MenuNavigation.Slider(Data.volume, 0, 1); AudioListener.volume = Data.volume;
            GUILayout.Label(L.Text("Música: ") + Mathf.RoundToInt(Data.musicVolume * 100) + "%"); Data.musicVolume = MenuNavigation.Slider(Data.musicVolume, 0, 1);
            GUILayout.Label(L.Text("Efectos: ") + Mathf.RoundToInt(Data.effectsVolume * 100) + "%"); Data.effectsVolume = MenuNavigation.Slider(Data.effectsVolume, 0, 1);
            GUILayout.Space(12); GUILayout.Label(L.Text("ACCESIBILIDAD"), NeonUI.Subtitle);
            GUILayout.Label(L.Text("Escala del texto: ") + Mathf.RoundToInt(Data.interfaceScale * 100) + "%"); Data.interfaceScale = MenuNavigation.Slider(Data.interfaceScale, 1, 1.5f);
            GUILayout.Label(L.Text("Sensibilidad de apuntado con mando: ") + Data.aimSensitivity.ToString("0.00")); Data.aimSensitivity = MenuNavigation.Slider(Data.aimSensitivity, 0.25f, 3);
            Data.highContrast = MenuNavigation.Toggle(Data.highContrast, L.Text("Texto de alto contraste"));
            Data.reducedEffects = MenuNavigation.Toggle(Data.reducedEffects, L.Text("Reducir efectos y fondo animado"));
            GUILayout.Label(L.Text("El juego no aplica sacudidas de camara. Avisos de oleada, recarga y resultados siempre visibles."), NeonUI.Muted);
            GUILayout.Label(L.Text("Sincronizacion del anfitrion (Hz): ") + Data.synchronizationHz); Data.synchronizationHz = Mathf.RoundToInt(MenuNavigation.Slider(Data.synchronizationHz, 10, 30));
            GUILayout.Label(L.Text("CONTROLES DE TECLADO"), NeonUI.Subtitle);
            Binding(L.Text("Arriba"), ref Data.upKey); Binding(L.Text("Abajo"), ref Data.downKey); Binding(L.Text("Izquierda"), ref Data.leftKey); Binding(L.Text("Derecha"), ref Data.rightKey);
            Binding(L.Text("Disparar"), ref Data.fireKey, true); Binding(L.Text("Cuerpo a cuerpo"), ref Data.meleeKey, true);
            Binding(L.Text("Arma principal"), ref Data.primaryKey); Binding(L.Text("Arma secundaria"), ref Data.secondaryKey); Binding(L.Text("Cuchillo"), ref Data.knifeKey); Binding(L.Text("Tienda"), ref Data.interactKey); Binding(L.Text("Clasificacion"), ref Data.standingsKey);
            Binding(L.Text("Correr"), ref Data.sprintKey); Binding(L.Text("Esquivar"), ref Data.dodgeKey); Binding(L.Text("Recargar"), ref Data.reloadKey);
            GUILayout.Label(L.Text("Selecciona una accion y pulsa una tecla. Escape cancela. Se intercambian teclas repetidas."), NeonUI.Muted);
            GUILayout.Label(L.Text("CONTROLES DE MANDO (JUEGO)"), NeonUI.Subtitle);
            GUILayout.Label(L.Text("Pulsa para recorrer los botones disponibles. Los menus conservan A: aceptar, B: volver y Start: pausa."), NeonUI.Muted);
            PadBinding(L.Text("Disparar"), ref Data.padFire); PadBinding(L.Text("Cuerpo a cuerpo"), ref Data.padMelee); PadBinding(L.Text("Esquivar"), ref Data.padDodge); PadBinding(L.Text("Recargar"), ref Data.padReload); PadBinding(L.Text("Correr"), ref Data.padSprint); PadBinding(L.Text("Tienda"), ref Data.padInteract);
            Data.fullscreen = MenuNavigation.Toggle(Data.fullscreen, L.Text("Pantalla completa"));
            GUILayout.Space(12); GUILayout.Label(L.Text("INDICADORES"), NeonUI.Subtitle);
            Data.indicators = MenuNavigation.Toggle(Data.indicators, L.Text("Mostrar indicadores de jugadores")); Data.distances = MenuNavigation.Toggle(Data.distances, L.Text("Mostrar distancias"));
            GUILayout.Space(12); GUILayout.Label(L.Text("PERFIL"), NeonUI.Subtitle); GUILayout.Label(L.Text("Nombre de jugador")); Data.playerName = MenuNavigation.TextField(Data.playerName, 20);
            GUILayout.Label(L.Text("Los cambios se aplican al guardar. El volumen se previsualiza al mover el control."), NeonUI.Muted);
            if (NeonUI.Button(L.Text("GUARDAR OPCIONES"))) Save();
            GUILayout.Label(GameLanguage.Message(Feedback), NeonUI.Muted);
        }
        private static void SelectLanguage(string language)
        {
            Feedback = GameLanguage.Select(language) ? "Idioma guardado" : SaveManager.LastError ?? "No se pudo guardar el idioma.";
        }
    }
}
