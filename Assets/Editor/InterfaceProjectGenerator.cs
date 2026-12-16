using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using ZombieSurvival.UI;
namespace ZombieSurvival.Editor
{
    public static class InterfaceProjectGenerator
    {
        public static void Generate()
        {
            var path = CompleteProjectGenerator.Root + "/Scenes/MainMenu.unity";
            if (!File.Exists(path))
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                new GameObject("Main Menu", typeof(MainMenuUI));
                var camera = new GameObject("Menu Camera", typeof(Camera), typeof(AudioListener)); camera.tag = "MainCamera";
                camera.GetComponent<Camera>().clearFlags = CameraClearFlags.SolidColor; camera.GetComponent<Camera>().backgroundColor = NeonUI.Ink;
                camera.transform.position = new Vector3(0, 0, -10); EditorSceneManager.SaveScene(scene, path);
            }
            var scenes = EditorBuildSettings.scenes.Where(s => s.path != path).ToList(); scenes.Insert(0, new EditorBuildSettingsScene(path, true)); EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
