using UnityEngine;
using ZombieSurvival.Persistence;
namespace ZombieSurvival.UI
{
    public static class SettingsUI
    {
        public static SettingsData Data { get; private set; }
        public static string Feedback { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Reset() { Data = null; Feedback = null; }
        public static void Load() { Data = SaveManager.Read<SettingsData>("settings.json"); Feedback = SaveManager.LastError; Data.Validate(); Apply(false); }
        public static void Apply(bool display)
        {
            if (Data == null) Load(); Data.Validate(); AudioListener.volume = Data.volume;
            if (display && !Application.isBatchMode && !SaveManager.IsValidation) Screen.fullScreen = Data.fullscreen;
            foreach (var marker in Object.FindObjectsByType<PlayerDirectionIndicator>()) { marker.ShowIndicators = Data.indicators; marker.ShowDistances = Data.distances; }
        }
        public static bool Save() { Apply(true); var ok = SaveManager.Write("settings.json", Data); Feedback = ok ? "Opciones guardadas" : SaveManager.LastError; return ok; }
        public static void Draw()
        {
            if (Data == null) Load();
            GUILayout.Label("AUDIO Y PANTALLA", NeonUI.Subtitle);
            GUILayout.Label("Volumen general: " + Mathf.RoundToInt(Data.volume * 100) + "%"); Data.volume = GUILayout.HorizontalSlider(Data.volume, 0, 1); AudioListener.volume = Data.volume;
            GUILayout.Label("Música: " + Mathf.RoundToInt(Data.musicVolume * 100) + "%"); Data.musicVolume = GUILayout.HorizontalSlider(Data.musicVolume, 0, 1);
            GUILayout.Label("Efectos: " + Mathf.RoundToInt(Data.effectsVolume * 100) + "%"); Data.effectsVolume = GUILayout.HorizontalSlider(Data.effectsVolume, 0, 1);
            Data.fullscreen = GUILayout.Toggle(Data.fullscreen, "Pantalla completa");
            GUILayout.Space(12); GUILayout.Label("INDICADORES", NeonUI.Subtitle);
            Data.indicators = GUILayout.Toggle(Data.indicators, "Mostrar indicadores de jugadores"); Data.distances = GUILayout.Toggle(Data.distances, "Mostrar distancias");
            GUILayout.Space(12); GUILayout.Label("PERFIL", NeonUI.Subtitle); GUILayout.Label("Nombre de jugador"); Data.playerName = GUILayout.TextField(Data.playerName, 20);
            GUILayout.Label("Los cambios se aplican al guardar. El volumen se previsualiza al mover el control.", NeonUI.Muted);
            if (NeonUI.Button("GUARDAR OPCIONES")) Save();
            GUILayout.Label(Feedback ?? "", NeonUI.Muted);
        }
    }
}
