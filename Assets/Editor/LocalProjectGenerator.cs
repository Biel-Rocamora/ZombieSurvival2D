using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using ZombieSurvival.Core;
using ZombieSurvival.Maps;
using ZombieSurvival.Player;
using ZombieSurvival.Weapons;
using ZombieSurvival.Zombies;
namespace ZombieSurvival.Editor
{
    public static class LocalProjectGenerator
    {
        public static void Generate(Sprite sprite, Material material, GameSettings settings)
        {
            var root = CompleteProjectGenerator.Root; var path = root + "/Scenes/LocalTest.unity";
            if (!File.Exists(path))
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var bootstrap = new GameObject("Bootstrap").AddComponent<GameBootstrap>(); bootstrap.settings = settings; bootstrap.loadTestScene = false;
                var builder = ((GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(root + "/Prefabs/ProceduralTilemap.prefab"))).GetComponent<TilemapBuilder>();
                var nav = new GameObject("Navigation").AddComponent<ZombieNavigation>(); nav.enabled = false;
                var spawner = new GameObject("Zombie Spawner").AddComponent<ZombieSpawner>();
                var world = new GameObject("Projectile World").AddComponent<ProjectileWorld>();
                world.Configure(AssetDatabase.LoadAssetAtPath<GameObject>(root + "/Prefabs/WeaponProjectile.prefab").GetComponent<WeaponProjectile>(), sprite, material);
                var cameraObject = new GameObject("Menu Camera", typeof(Camera), typeof(AudioListener));
                cameraObject.transform.position = new Vector3(0, 0, -10); cameraObject.tag = "MainCamera";
                var camera = cameraObject.GetComponent<Camera>(); camera.orthographic = true; camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = settings.backgroundColor;
                new GameObject("Local Multiplayer").AddComponent<LocalMultiplayerManager>().Configure(AssetDatabase.LoadAssetAtPath<MapSettings>(root + "/Data/MapSettings.asset"), builder, nav, spawner, world,
                    AssetDatabase.LoadAssetAtPath<GameObject>(root + "/Prefabs/SurvivalPlayer.prefab"), SurvivalProjectGenerator.CreateTypes(sprite, material), camera);
                EditorSceneManager.SaveScene(scene, path);
            }
            SurvivalProjectGenerator.Register("LocalTest");
        }
    }
}
