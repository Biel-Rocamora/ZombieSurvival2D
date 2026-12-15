using UnityEngine;
using UnityEngine.InputSystem;
namespace ZombieSurvival.Maps
{
    public sealed class EnvironmentPreviewControls : MonoBehaviour
    {
        [SerializeField] private ProceduralMapGenerator generator;
        public void Configure(ProceduralMapGenerator value) => generator = value;
        private void Update()
        {
            if (!Application.isFocused || Keyboard.current == null) return;
            if (Keyboard.current.f8Key.wasPressedThisFrame) Select(MapTheme.City);
            if (Keyboard.current.f9Key.wasPressedThisFrame) Select(MapTheme.Hospital);
            if (Keyboard.current.f10Key.wasPressedThisFrame) Select(MapTheme.Military);
        }
        private void Select(MapTheme theme) { generator.Theme = theme; generator.Generate(generator.Current?.seed ?? 12345); }
        private void OnGUI()
        {
            if (generator == null || generator.Current == null) return;
            GUILayout.BeginArea(new Rect(10, Screen.height - 42, 600, 36), GUI.skin.box); GUILayout.BeginHorizontal();
            if (GUILayout.Button("F8: Ciudad")) Select(MapTheme.City);
            if (GUILayout.Button("F9: Hospital")) Select(MapTheme.Hospital);
            if (GUILayout.Button("F10: Base militar")) Select(MapTheme.Military);
            GUILayout.EndHorizontal(); GUILayout.EndArea();
        }
    }
}
