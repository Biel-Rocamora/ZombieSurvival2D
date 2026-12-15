using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;
using ZombieSurvival.Core;
using ZombieSurvival.Maps;
using ZombieSurvival.Player;
using ZombieSurvival.Weapons;
using ZombieSurvival.Zombies;
namespace ZombieSurvival.Editor
{
    public static class ProceduralProjectGenerator
    {
        private const string Root = CompleteProjectGenerator.Root;
        public static void Generate(Sprite sprite, Material material, GameSettings settings)
        {
            Directory.CreateDirectory(Root + "/Tiles"); AssetDatabase.Refresh();
            var mapSettings = CompleteProjectGenerator.LoadOrCreate<MapSettings>(Root + "/Data/MapSettings.asset");
            var floor = CreateTile("Floor", sprite, new Color(0.188f, 0.204f, 0.247f), false);
            var wall = CreateTile("Wall", sprite, new Color(0.314f, 0.337f, 0.388f), true);
            var tilemaps = WeaponProjectGenerator.CreatePrefab("ProceduralTilemap", obj => obj.AddComponent<TilemapBuilder>().Configure(floor, wall, material));
            var path = Root + "/Scenes/ProceduralTest.unity";
            if (!File.Exists(path))
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var bootstrap = new GameObject("Bootstrap").AddComponent<GameBootstrap>(); bootstrap.settings = settings; bootstrap.loadTestScene = false;
                var builder = ((GameObject)PrefabUtility.InstantiatePrefab(tilemaps)).GetComponent<TilemapBuilder>();
                var nav = new GameObject("Navigation").AddComponent<ZombieNavigation>();
                var actor = (GameObject)PrefabUtility.InstantiatePrefab(SurvivalProjectGenerator.CreatePlayer());
                var world = new GameObject("Projectile World").AddComponent<ProjectileWorld>();
                world.Configure(AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/WeaponProjectile.prefab").GetComponent<WeaponProjectile>(), sprite, material);
                actor.GetComponent<WeaponController>().BindWorld(world);
                var camera = SurvivalProjectGenerator.CreateCamera(actor, new Rect(-40, -40, 80, 80), settings);
                actor.GetComponent<PlayerInputReader>().Configure(camera);
                var spawner = new GameObject("Zombie Spawner").AddComponent<ZombieSpawner>();
                var diagnostics = new GameObject("Diagnostics").AddComponent<SurvivalDiagnostics>(); diagnostics.Configure(actor.GetComponent<PlayerHealth>(), spawner);
                var types = SurvivalProjectGenerator.CreateTypes(sprite, material);
                new GameObject("Procedural Map").AddComponent<ProceduralMapGenerator>().Configure(mapSettings, builder, nav, spawner, types, actor.GetComponent<PlayerHealth>(), camera, diagnostics);
                EditorSceneManager.SaveScene(scene, path);
            }
            SurvivalProjectGenerator.Register("ProceduralTest");
            if (tilemaps.GetComponent<TilemapBuilder>() == null || floor.sprite == null || wall.sprite == null)
                throw new InvalidOperationException("Invalid preserved procedural resources.");
        }
        private static Tile CreateTile(string id, Sprite sprite, Color color, bool solid)
        {
            var path = Root + "/Tiles/" + id + ".asset"; var tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
            if (tile != null) return tile;
            if (File.Exists(path)) throw new InvalidOperationException("Preserved incompatible tile: " + path);
            tile = ScriptableObject.CreateInstance<Tile>(); tile.sprite = sprite; tile.color = color;
            tile.colliderType = solid ? Tile.ColliderType.Grid : Tile.ColliderType.None;
            AssetDatabase.CreateAsset(tile, path); return tile;
        }
    }
}
