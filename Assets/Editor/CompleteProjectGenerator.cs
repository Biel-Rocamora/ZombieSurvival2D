using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using ZombieSurvival.Core;
namespace ZombieSurvival.Editor
{
    public static class CompleteProjectGenerator
    {
        public const string Root = "Assets/Generated";
        [MenuItem("Tools/Zombie Survival/Generate Complete Project")]
        public static void Generate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new System.InvalidOperationException("Exit Play mode before generation.");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var setup = EditorSceneManager.GetSceneManagerSetup();
            try
            {
                foreach (var folder in new[] { "Scenes", "Prefabs", "Materials", "Sprites", "Data" })
                    Directory.CreateDirectory(Root + "/" + folder);
                AssetDatabase.Refresh();
                ConfigurePipeline();
                var settings = LoadOrCreate<GameSettings>(Root + "/Data/GameSettings.asset");
                var sprite = CreateSprite();
                var material = CreateMaterial();
                var wall = CreateWall(sprite, material);
                CreateBootstrap(settings);
                CreateTestScene(settings, wall);
                RegisterScenes();
                AssetDatabase.SaveAssets();
                Debug.Log("Generated current phase foundation. Existing assets preserved.");
            }
            finally
            {
                if (setup.Length > 0) EditorSceneManager.RestoreSceneManagerSetup(setup);
            }
        }
        private static void ConfigurePipeline()
        {
            var pipeline = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/UniversalRP.asset");
            if (pipeline == null) throw new System.InvalidOperationException("URP 2D asset missing.");
            if (GraphicsSettings.defaultRenderPipeline == null) GraphicsSettings.defaultRenderPipeline = pipeline;
        }
        public static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }
        private static Sprite CreateSprite()
        {
            var path = Root + "/Sprites/BaseSquare.png";
            if (!File.Exists(path))
            {
                var texture = new Texture2D(32, 32);
                texture.SetPixels(Enumerable.Repeat(Color.white, 32 * 32).ToArray());
                texture.Apply();
                File.WriteAllBytes(path, texture.EncodeToPNG());
                Object.DestroyImmediate(texture);
                AssetDatabase.ImportAsset(path);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = 32;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
        private static Material CreateMaterial()
        {
            var path = Root + "/Materials/BaseSprite.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader == null) throw new System.InvalidOperationException("URP sprite shader missing.");
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }
        private static GameObject CreateWall(Sprite sprite, Material material)
        {
            var path = Root + "/Prefabs/Wall.prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab != null) return prefab;
            var obj = new GameObject("Wall");
            var renderer = obj.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sharedMaterial = material;
            renderer.color = new Color(0.314f, 0.337f, 0.388f);
            obj.AddComponent<BoxCollider2D>();
            prefab = PrefabUtility.SaveAsPrefabAsset(obj, path);
            Object.DestroyImmediate(obj);
            return prefab;
        }
        private static void CreateBootstrap(GameSettings settings)
        {
            var path = Root + "/Scenes/Bootstrap.unity";
            if (File.Exists(path)) return;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("Bootstrap").AddComponent<GameBootstrap>().settings = settings;
            EditorSceneManager.SaveScene(scene, path);
        }
        private static void CreateTestScene(GameSettings settings, GameObject wall)
        {
            var path = Root + "/Scenes/MovementTest.unity";
            if (File.Exists(path)) return;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var bootstrap = new GameObject("Bootstrap").AddComponent<GameBootstrap>();
            bootstrap.settings = settings;
            bootstrap.loadTestScene = false;
            var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camera.tag = "MainCamera";
            camera.transform.position = new Vector3(0, 0, -10);
            var view = camera.GetComponent<Camera>();
            view.orthographic = true;
            view.orthographicSize = 7;
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = settings.backgroundColor;
            PlaceWall(wall, new Vector2(0, 12.5f), new Vector2(34, 1));
            PlaceWall(wall, new Vector2(0, -12.5f), new Vector2(34, 1));
            PlaceWall(wall, new Vector2(-16.5f, 0), new Vector2(1, 24));
            PlaceWall(wall, new Vector2(16.5f, 0), new Vector2(1, 24));
            PlaceWall(wall, new Vector2(4, 0), new Vector2(0.2f, 6));
            PlaceWall(wall, new Vector2(-4, 3), new Vector2(3, 2));
            EditorSceneManager.SaveScene(scene, path);
        }
        private static void PlaceWall(GameObject prefab, Vector2 position, Vector2 scale)
        {
            var obj = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            obj.transform.position = position;
            obj.transform.localScale = scale;
        }
        private static void RegisterScenes()
        {
            var scenes = EditorBuildSettings.scenes.ToList();
            foreach (var name in new[] { "Bootstrap", "MovementTest" })
            {
                var path = Root + "/Scenes/" + name + ".unity";
                if (scenes.All(s => s.path != path)) scenes.Add(new EditorBuildSettingsScene(path, true));
            }
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}