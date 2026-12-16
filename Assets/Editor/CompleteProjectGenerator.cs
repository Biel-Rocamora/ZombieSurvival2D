using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using ZombieSurvival.Core;
using ZombieSurvival.Player;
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
                var player = CreatePlayer(sprite, material);
                CreateTestScene(settings, wall, player);
                RegisterScenes();
                ValidateReferences(sprite, material, wall, player);
                WeaponProjectGenerator.Generate(player, wall, sprite, material, settings);
                EconomyProjectGenerator.Generate(sprite);
                SurvivalProjectGenerator.Generate(wall, sprite, material, settings);
                ProceduralProjectGenerator.Generate(sprite, material, settings);
                EnvironmentProjectGenerator.Generate();
                NetworkProjectGenerator.Generate(sprite, material, settings);
                LocalProjectGenerator.Generate(sprite, material, settings);
                InterfaceProjectGenerator.Generate();
                PresentationProjectGenerator.Generate();
                AssetDatabase.SaveAssets();
                Debug.Log("Generated current phase foundation. Existing assets preserved.");
            }
            finally
            {
                if (setup.Length > 0) EditorSceneManager.RestoreSceneManagerSetup(setup);
            }
        }
        private static void ValidateReferences(Sprite sprite, Material material, GameObject wall, GameObject player)
        {
            if (sprite == null || material == null || wall == null || player == null)
                throw new System.InvalidOperationException("A generated asset is missing or has an incompatible type.");
            if (wall.GetComponent<Collider2D>() == null || player.GetComponent<Rigidbody2D>() == null ||
                player.GetComponent<Collider2D>() == null || player.GetComponent<PlayerController2D>() == null ||
                player.GetComponent<PlayerInputReader>() == null)
                throw new System.InvalidOperationException("A preserved prefab is missing required phase 2 components. Review it manually.");
            var controller = new SerializedObject(player.GetComponent<PlayerController2D>());
            if (controller.FindProperty("settings").objectReferenceValue == null)
                throw new System.InvalidOperationException("Player movement settings are not assigned.");
            foreach (var renderer in player.GetComponentsInChildren<SpriteRenderer>())
                if (renderer.sprite == null || renderer.sharedMaterial == null)
                    throw new System.InvalidOperationException("Player sprite/material reference is missing.");
        }
        private static void EnsureNewPath(string path)
        {
            if (File.Exists(path))
                throw new System.InvalidOperationException("Existing incompatible asset preserved; review manually: " + path);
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
            EnsureNewPath(path);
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
            EnsureNewPath(path);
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
            EnsureNewPath(path);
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
        private static GameObject CreatePlayer(Sprite sprite, Material material)
        {
            var movement = LoadOrCreate<PlayerMovementSettings>(Root + "/Data/PlayerMovementSettings.asset");
            var path = Root + "/Prefabs/Player.prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab != null) return prefab;
            EnsureNewPath(path);
            var obj = new GameObject("Player");
            var body = obj.AddComponent<Rigidbody2D>();
            body.gravityScale = 0;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            var collider = obj.AddComponent<CircleCollider2D>();
            collider.radius = 0.35f;
            var physicsPath = Root + "/Materials/PlayerFriction.physicsMaterial2D";
            var physicsMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(physicsPath);
            if (physicsMaterial == null)
            {
                EnsureNewPath(physicsPath);
                physicsMaterial = new PhysicsMaterial2D("PlayerFriction") { friction = 0, bounciness = 0 };
                AssetDatabase.CreateAsset(physicsMaterial, physicsPath);
            }
            collider.sharedMaterial = physicsMaterial;
            obj.AddComponent<PlayerController2D>().Configure(movement);
            obj.AddComponent<PlayerInputReader>();
            AddVisual(obj.transform, "Body J1", sprite, material, Vector2.zero, new Vector2(0.55f, 0.65f), new Color(0, 0.85f, 1));
            AddVisual(obj.transform, "Head", sprite, material, new Vector2(0, 0.2f), new Vector2(0.3f, 0.3f), new Color(0.9f, 0.72f, 0.52f));
            AddVisual(obj.transform, "Aim marker", sprite, material, new Vector2(0, 0.55f), new Vector2(0.1f, 0.25f), Color.white);
            prefab = PrefabUtility.SaveAsPrefabAsset(obj, path);
            Object.DestroyImmediate(obj);
            return prefab;
        }
        private static void AddVisual(Transform parent, string name, Sprite sprite, Material material,
            Vector2 position, Vector2 scale, Color color)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = position;
            obj.transform.localScale = scale;
            var renderer = obj.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sharedMaterial = material;
            renderer.color = color;
            renderer.sortingOrder = 2;
        }
        private static void CreateBootstrap(GameSettings settings)
        {
            var path = Root + "/Scenes/Bootstrap.unity";
            if (File.Exists(path)) { Debug.Log("Preserved existing scene: " + path); return; }
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("Bootstrap").AddComponent<GameBootstrap>().settings = settings;
            EditorSceneManager.SaveScene(scene, path);
        }
        private static void CreateTestScene(GameSettings settings, GameObject wall, GameObject playerPrefab)
        {
            var path = Root + "/Scenes/MovementTest.unity";
            if (File.Exists(path)) { Debug.Log("Preserved existing scene: " + path); return; }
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
            var player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            player.GetComponent<PlayerInputReader>().Configure(view);
            camera.AddComponent<PlayerCameraController>().Configure(player.transform, new Rect(-16, -12, 32, 24));
            var floor = new GameObject("Test Floor");
            var floorRenderer = floor.AddComponent<SpriteRenderer>();
            floorRenderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Sprites/BaseSquare.png");
            floorRenderer.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(Root + "/Materials/BaseSprite.mat");
            floorRenderer.color = new Color(0.188f, 0.204f, 0.247f);
            floorRenderer.sortingOrder = -10;
            floor.transform.localScale = new Vector3(32, 24, 1);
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
                if (scenes.All(s => s.path != path))
                {
                    if (name == "Bootstrap") scenes.Insert(0, new EditorBuildSettingsScene(path, true));
                    else scenes.Add(new EditorBuildSettingsScene(path, true));
                }
            }
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
