using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using ZombieSurvival.Maps;
using ZombieSurvival.Player;
using ZombieSurvival.Zombies;
using Object = UnityEngine.Object;
namespace ZombieSurvival.Editor
{
    [InitializeOnLoad]
    public static class PhaseFiveValidation
    {
        [MenuItem("Tools/Zombie Survival/Validate Phase 5")]
        public static async void Validate()
        {
            if (EditorApplication.isPlaying) { await Run(); return; }
            SessionState.SetBool("ZombieSurvival.Phase5", true); EditorApplication.EnterPlaymode();
        }
        static PhaseFiveValidation()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("ZombieSurvival.Phase5", false)) return;
                SessionState.EraseBool("ZombieSurvival.Phase5");
                EditorApplication.delayCall += async () => { try { await Run(); } finally { EditorApplication.ExitPlaymode(); } };
            };
        }
        private static async Task Run()
        {
            var report = new StringBuilder(); var errors = 0;
            Application.LogCallback capture = (message, stack, type) => { report.AppendLine(type + ": " + message); if (type == LogType.Error || type == LogType.Exception) errors++; };
            Application.logMessageReceived += capture;
            try
            {
                var layouts = new HashSet<string>();
                for (var seed = 0; seed < 100; seed++)
                {
                    var map = MapLayoutGenerator.Generate(seed); MapValidator.Validate(map);
                    var copy = MapLayoutGenerator.Generate(seed);
                    Require(map.Checksum() == copy.Checksum() && map.floors.SequenceEqual(copy.floors), "Non-deterministic seed " + seed);
                    layouts.Add(string.Concat(map.floors.Select(v => v ? "1" : "0")));
                    if (seed < 10)
                    {
                        var grid = new NavigationGrid(map.width, map.height, new Vector2(-map.width / 2f, -map.height / 2f));
                        for (var y = 0; y < map.height; y++) for (var x = 0; x < map.width; x++) grid.Set(x, y, map.Open(x, y));
                        foreach (var target in map.playerSpawns.Skip(1).Concat(map.shopCells).Concat(map.zombieSpawns))
                            Require(grid.FindPath(map.World(map.playerSpawns[0]), map.World(target)).Count > 0, "Unreachable map point");
                    }
                }
                Require(layouts.Count >= 95, "Insufficient geometry variation");
                Pass("100 seeds: deterministic layout, connected floors, four safe spawns and accessible reserved points");
                Pass("A* paths to every reserved point across ten maps and at least 95 distinct geometries");
                foreach (var size in new[] { 48, 80, 128 }) foreach (var seed in new[] { int.MinValue, -1, 0, int.MaxValue })
                    MapValidator.Validate(MapLayoutGenerator.Generate(seed, size, size));
                Pass("supported size limits and signed seed extremes");
                var sample = MapLayoutGenerator.Generate(12345);
                var points = new SpawnPointManager(sample);
                Require(points.PlayerPosition(3) == sample.World(sample.playerSpawns[3]) && points.ShopPositions().Length > 0 && points.ZombiePositions().Length > 0, "Spawn point mapping");
                var restored = JsonUtility.FromJson<MapDescription>(sample.ToJson()); MapValidator.Validate(restored);
                Require(sample.Checksum() == restored.Checksum(), "JSON round trip");
                Require(MapSeedManager.Reconstruct(12345, 80, 80, sample.Checksum()).Checksum() == sample.Checksum(), "Seed reconstruction");
                var correction = MapLayoutGenerator.Generate(4321); correction.seed = 12345;
                Require(MapSeedManager.Reconstruct(12345, 80, 80, correction.Checksum(), correction.ToJson()).Checksum() == correction.Checksum(), "Correction fallback");
                var rejected = false; try { MapSeedManager.Reconstruct(12345, 80, 80, "bad hash"); } catch (InvalidOperationException) { rejected = true; }
                Require(rejected, "Mismatch accepted");
                restored.floors[0] = true; rejected = false;
                try { MapValidator.Validate(restored); } catch (InvalidOperationException) { rejected = true; }
                Require(rejected, "Corrupt border accepted");
                Pass("JSON, checksum reconstruction, authoritative correction and invalid payload rejection");
                var operation = SceneManager.LoadSceneAsync(CompleteProjectGenerator.Root + "/Scenes/ProceduralTest.unity");
                while (!operation.isDone) await Task.Yield();
                await Wait(0.2f);
                var generator = Object.FindAnyObjectByType<ProceduralMapGenerator>();
                Require(generator != null && generator.Current != null && generator.Current.width == 80, "Runtime map generation");
                var player = Object.FindAnyObjectByType<PlayerHealth>();
                var input = player.GetComponent<PlayerInputReader>(); input.enabled = false;
                var combat = player.GetComponent<PlayerCombat>(); combat.enabled = false;
                var motor = player.GetComponent<PlayerController2D>(); motor.enabled = false;
                var builder = Object.FindAnyObjectByType<TilemapBuilder>();
                var current = generator.Current;
                Require(Vector2.Distance(player.GetComponent<Rigidbody2D>().position, current.World(current.playerSpawns[0])) < 0.1f, "Unsafe player spawn");
                var solid = builder.Walls.GetComponent<CompositeCollider2D>();
                Require(solid != null && solid.pathCount > 0 && builder.Walls.GetComponent<TilemapCollider2D>() != null, "Missing tilemap geometry");
                Require(!solid.OverlapPoint(current.World(current.playerSpawns[0])) && solid.OverlapPoint(current.World(Vector2Int.zero)), "Tilemap floor/wall collision mismatch");
                Pass("live Tilemaps, composite collision geometry and safe physical spawn");
                generator.HasAuthority = false; rejected = false;
                try { generator.Generate(1); } catch (InvalidOperationException) { rejected = true; }
                Require(rejected, "Non-authority map generation"); generator.HasAuthority = true;
                generator.Generate(101); var first = generator.Current.Checksum();
                generator.Generate(202); Require(first != generator.Current.Checksum(), "Regeneration unchanged");
                Require(Object.FindObjectsByType<Tilemap>().Length == 2, "Regeneration duplicated tilemaps");
                var spawner = Object.FindAnyObjectByType<ZombieSpawner>();
                var spawnDeadline = Time.realtimeSinceStartup + 15;
                while (spawner.ActiveCount == 0 && Time.realtimeSinceStartup < spawnDeadline) await Wait(0.1f);
                Require(spawner.ActiveCount > 0, "Zombie spawn on generated map");
                var nav = Object.FindAnyObjectByType<ZombieNavigation>(); Require(nav.Grid.Walkable(player.transform.position), "Navigation disagrees with player spawn");
                Pass("authority gate, two regenerations without duplicates and zombie integration");
                Require(errors == 0, "Runtime errors logged"); report.AppendLine("PHASE 5 VERIFICATION PASSED");
            }
            catch (Exception exception) { report.AppendLine("PHASE 5 VERIFICATION FAILED: " + exception); Debug.LogException(exception); }
            finally { Application.logMessageReceived -= capture; Directory.CreateDirectory("Temp"); File.WriteAllText("Temp/phase5-results.txt", report.ToString()); }
        }
        private static async Task Wait(float seconds)
        {
            var end = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < end) { Require(EditorApplication.isPlaying, "Validation interrupted"); await Task.Yield(); }
        }
        private static void Pass(string name) => Debug.Log("PASS: " + name);
        private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
    }
}
