using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using ZombieSurvival.Core;
using ZombieSurvival.Player;
using ZombieSurvival.Weapons;
using ZombieSurvival.Zombies;
namespace ZombieSurvival.Editor
{
    public static class SurvivalProjectGenerator
    {
        public const string Root = CompleteProjectGenerator.Root;
        public static void Generate(GameObject wall, Sprite sprite, Material material, GameSettings settings)
        {
            Directory.CreateDirectory(Root + "/Data/Zombies"); AssetDatabase.Refresh();
            var types = CreateTypes(sprite, material);
            var player = CreatePlayer();
            var path = Root + "/Scenes/ZombiesTest.unity";
            if (!File.Exists(path))
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var bootstrap = new GameObject("Bootstrap").AddComponent<GameBootstrap>(); bootstrap.settings = settings; bootstrap.loadTestScene = false;
                var nav = new GameObject("Zombie Navigation").AddComponent<ZombieNavigation>();
                var actor = (GameObject)PrefabUtility.InstantiatePrefab(player); actor.transform.position = new Vector3(0.5f, -6.5f);
                var world = new GameObject("Projectile World").AddComponent<ProjectileWorld>();
                world.Configure(AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/WeaponProjectile.prefab").GetComponent<WeaponProjectile>(), sprite, material);
                actor.GetComponent<WeaponController>().BindWorld(world);
                var camera = CreateCamera(actor, new Rect(-16, -12, 32, 24), settings);
                actor.GetComponent<PlayerInputReader>().Configure(camera);
                var floor = new GameObject("Floor", typeof(SpriteRenderer)); floor.transform.localScale = new Vector3(32, 24, 1);
                var renderer = floor.GetComponent<SpriteRenderer>(); renderer.sprite = sprite; renderer.sharedMaterial = material;
                renderer.color = new Color(0.18f, 0.2f, 0.25f); renderer.sortingOrder = -10;
                Wall(wall, new Vector2(0, 12.5f), new Vector2(34, 1)); Wall(wall, new Vector2(0, -12.5f), new Vector2(34, 1));
                Wall(wall, new Vector2(-16.5f, 0), new Vector2(1, 24)); Wall(wall, new Vector2(16.5f, 0), new Vector2(1, 24));
                Wall(wall, new Vector2(2, 0), new Vector2(1, 9)); Wall(wall, new Vector2(-5, 3), new Vector2(4, 2));
                var spawn = new GameObject("Zombie Spawner").AddComponent<ZombieSpawner>();
                spawn.Configure(types, nav, new[] { new Vector2(-12.5f, 8.5f), new Vector2(12.5f, 8.5f), new Vector2(12.5f, -8.5f), new Vector2(-12.5f, -8.5f) });
                new GameObject("Survival diagnostics").AddComponent<SurvivalDiagnostics>().Configure(actor.GetComponent<PlayerHealth>(), spawn);
                EditorSceneManager.SaveScene(scene, path);
            }
            Register("ZombiesTest");
        }
        public static GameObject[] CreateTypes(Sprite sprite, Material material)
        {
            var names = new[] { "Normal", "Runner", "Tank", "Toxic", "Explosive", "Boss" };
            var hp = new[] { 100, 70, 400, 120, 80, 1500 }; var speed = new[] { 2.5f, 4.5f, 1.5f, 2.2f, 3f, 2f };
            var damage = new[] { 10, 8, 25, 8, 35, 35 }; var reward = new[] { 100, 125, 300, 175, 200, 1000 };
            var prefabs = new GameObject[6];
            for (var i = 0; i < 6; i++)
            {
                var path = Root + "/Data/Zombies/" + names[i] + ".asset";
                var data = AssetDatabase.LoadAssetAtPath<ZombieData>(path);
                if (data == null)
                {
                    if (File.Exists(path)) throw new InvalidOperationException("Preserved incompatible asset: " + path);
                    data = ScriptableObject.CreateInstance<ZombieData>(); data.kind = (ZombieKind)i;
                    data.health = hp[i]; data.speed = speed[i]; data.damage = damage[i]; data.reward = reward[i];
                    data.color = Color.HSVToRGB(0.2f + i * 0.12f, 0.65f, 0.85f);
                    AssetDatabase.CreateAsset(data, path);
                }
                var captured = data;
                prefabs[i] = WeaponProjectGenerator.CreatePrefab("Zombie" + names[i], obj =>
                {
                    var body = obj.AddComponent<Rigidbody2D>(); body.gravityScale = 0; body.constraints = RigidbodyConstraints2D.FreezeRotation;
                    body.collisionDetectionMode = CollisionDetectionMode2D.Continuous; body.interpolation = RigidbodyInterpolation2D.Interpolate;
                    obj.AddComponent<CircleCollider2D>().radius = 0.35f;
                    obj.AddComponent<ZombieHealth>().Configure(captured); obj.AddComponent<ZombieAI>();
                    var visual = new GameObject("Zombie visual", typeof(SpriteRenderer)); visual.transform.SetParent(obj.transform, false);
                    visual.transform.localScale = new Vector3(0.6f, 0.7f, 1);
                    var renderer = visual.GetComponent<SpriteRenderer>(); renderer.sprite = sprite; renderer.sharedMaterial = material;
                    renderer.color = captured.color; renderer.sortingOrder = 2;
                });
                if (prefabs[i].GetComponent<ZombieAI>() == null || prefabs[i].GetComponent<ZombieHealth>()?.Data == null)
                    throw new InvalidOperationException("Invalid zombie prefab: " + names[i]);
            }
            return prefabs;
        }
        public static GameObject CreatePlayer()
        {
            var path = Root + "/Prefabs/SurvivalPlayer.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path); if (existing != null) return existing;
            if (File.Exists(path)) throw new InvalidOperationException("Preserved incompatible asset: " + path);
            var preview = EditorSceneManager.NewPreviewScene();
            try
            {
                var obj = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/CombatPlayer.prefab"), preview);
                obj.name = "SurvivalPlayer"; obj.AddComponent<PlayerHealth>(); obj.AddComponent<PlayerRewards>();
                return PrefabUtility.SaveAsPrefabAsset(obj, path);
            }
            finally { EditorSceneManager.ClosePreviewScene(preview); }
        }
        public static Camera CreateCamera(GameObject actor, Rect bounds, GameSettings settings)
        {
            var obj = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)); obj.tag = "MainCamera";
            obj.transform.position = new Vector3(actor.transform.position.x, actor.transform.position.y, -10);
            var view = obj.GetComponent<Camera>(); view.orthographic = true; view.orthographicSize = 7;
            view.clearFlags = CameraClearFlags.SolidColor; view.backgroundColor = settings.backgroundColor;
            obj.AddComponent<PlayerCameraController>().Configure(actor.transform, bounds); return view;
        }
        private static void Wall(GameObject prefab, Vector2 position, Vector2 size)
        {
            var obj = (GameObject)PrefabUtility.InstantiatePrefab(prefab); obj.transform.position = position; obj.transform.localScale = size;
        }
        public static void Register(string name)
        {
            var path = Root + "/Scenes/" + name + ".unity"; var scenes = EditorBuildSettings.scenes.ToList();
            if (scenes.All(s => s.path != path)) scenes.Add(new EditorBuildSettingsScene(path, true)); EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
