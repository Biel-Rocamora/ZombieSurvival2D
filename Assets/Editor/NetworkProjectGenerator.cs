using System.IO;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using ZombieSurvival.Core;
using ZombieSurvival.Maps;
using ZombieSurvival.Networking;
using ZombieSurvival.Player;
using ZombieSurvival.Weapons;
using ZombieSurvival.Zombies;
namespace ZombieSurvival.Editor
{
    public static class NetworkProjectGenerator
    {
        private const string Root = CompleteProjectGenerator.Root;
        public static void Generate(Sprite sprite, Material material, GameSettings settings)
        {
            var path = Root + "/Scenes/NetworkTest.unity";
            if (!File.Exists(path))
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var bootstrap = new GameObject("Bootstrap").AddComponent<GameBootstrap>(); bootstrap.settings = settings; bootstrap.loadTestScene = false;
                var tilemaps = ((GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/ProceduralTilemap.prefab"))).GetComponent<TilemapBuilder>();
                var navigation = new GameObject("Navigation").AddComponent<ZombieNavigation>(); navigation.enabled = false;
                var spawner = new GameObject("Zombie Spawner").AddComponent<ZombieSpawner>();
                var world = new GameObject("Projectile World").AddComponent<ProjectileWorld>();
                world.Configure(AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/WeaponProjectile.prefab").GetComponent<WeaponProjectile>(), sprite, material);
                var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(PlayerCameraController)); cameraObject.tag = "MainCamera";
                cameraObject.transform.position = new Vector3(0, 0, -10);
                var camera = cameraObject.GetComponent<Camera>(); camera.orthographic = true; camera.orthographicSize = 7; camera.backgroundColor = settings.backgroundColor; camera.clearFlags = CameraClearFlags.SolidColor;
                var root = new GameObject("LAN Session", typeof(UnityTransport), typeof(NetworkManager));
                var manager = root.GetComponent<NetworkManager>(); manager.NetworkConfig.EnableSceneManagement = false; manager.NetworkConfig.ConnectionApproval = true;
                manager.NetworkConfig.NetworkTransport = root.GetComponent<UnityTransport>();
                var session = root.AddComponent<NetworkSessionManager>(); var game = root.AddComponent<NetworkGameManager>();
                game.Configure(session, AssetDatabase.LoadAssetAtPath<MapSettings>(Root + "/Data/MapSettings.asset"), tilemaps, navigation, spawner, world,
                    AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/SurvivalPlayer.prefab"), SurvivalProjectGenerator.CreateTypes(sprite, material), camera);
                root.AddComponent<NetworkValidationBot>().Bind(game);
                EditorSceneManager.SaveScene(scene, path);
            }
            SurvivalProjectGenerator.Register("NetworkTest");
        }
    }
}
