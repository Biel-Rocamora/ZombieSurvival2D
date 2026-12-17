using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using ZombieSurvival.Gameplay;
using ZombieSurvival.Maps;
using ZombieSurvival.Player;
using ZombieSurvival.Zombies;
using Object = UnityEngine.Object;
using Debug = UnityEngine.Debug;
namespace ZombieSurvival.Editor
{
    [InitializeOnLoad] public static class PhaseTwelveValidation
    {
        [MenuItem("Tools/Zombie Survival/Validate Phase 12 Rules and Art")]
        public static void ValidateRules()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            CompleteProjectGenerator.Generate();
            var before = Identity(); CompleteProjectGenerator.Generate(); if (before != Identity()) throw new InvalidOperationException("Environment generation changed asset identities");
            SessionState.SetBool("ZombieSurvival.Phase12", true); EditorApplication.EnterPlaymode();
        }
        private static string Identity() => string.Join("|", AssetDatabase.FindAssets("", new[] { CompleteProjectGenerator.Root + "/Environments" }).OrderBy(g => g)) + AssetDatabase.AssetPathToGUID(CompleteProjectGenerator.Root + "/Resources/MapThemes.asset");
        static PhaseTwelveValidation()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("ZombieSurvival.Phase12", false)) return;
                SessionState.EraseBool("ZombieSurvival.Phase12"); EditorApplication.delayCall += async () => { try { await Rules(); } finally { EditorApplication.ExitPlaymode(); } };
            };
        }
        private static async Task Rules()
        {
            var report = new StringBuilder(); var errors = 0;
            Application.LogCallback capture = (message, stack, type) => { if (type == LogType.Error || type == LogType.Exception) { errors++; report.AppendLine(message); } }; Application.logMessageReceived += capture;
            try
            {
                var library = Resources.Load<MapThemeLibrary>("MapThemes"); Require(library != null && library.themes.Length == 3 && library.propCollider != null, "Missing theme library");
                var imageHashes = new HashSet<string>();
                foreach (var theme in library.themes)
                {
                    Require(theme.floors.Length == 6 && theme.walls.Length == 4 && theme.props.Length == 6 && theme.propNames.Distinct().Count() == 6, "Incomplete theme");
                    foreach (var tile in theme.floors.Concat(theme.walls)) Require(((Tile)tile).sprite.rect.size == new Vector2(32, 32), "Tile resolution");
                    for (var i = 0; i < 6; i++) Require(theme.props[i] != null && ZombieSurvival.Presentation.SceneryAtlas.Get(theme.theme, i) != null, "Missing legacy reference or active painted scenery");
                }
                foreach (var path in Directory.GetFiles(CompleteProjectGenerator.Root + "/Environments", "*.png", SearchOption.AllDirectories))
                {
                    var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                    Require(importer.filterMode == FilterMode.Point && importer.spritePixelsPerUnit == 32 && !importer.mipmapEnabled && importer.textureCompression == TextureImporterCompression.Uncompressed, "Pixel art import settings");
                    imageHashes.Add(Convert.ToBase64String(File.ReadAllBytes(path)));
                }
                Require(imageHashes.Count == 48, "Pixel art assets not distinct"); report.AppendLine("PASS: three theme sets; 48 distinct original PNGs, 32-pixel tiles, six props each, Point/32 PPU/uncompressed and idempotent GUIDs");
                var layouts = new HashSet<string>();
                foreach (MapTheme theme in Enum.GetValues(typeof(MapTheme))) for (var seed = 0; seed < 100; seed++)
                {
                    var map = MapLayoutGenerator.Generate(seed, 80, 80, theme); MapValidator.Validate(map);
                    Require(map.Checksum() == MapLayoutGenerator.Generate(seed, 80, 80, theme).Checksum(), "Non-deterministic theme");
                    Require(map.Checksum() == MapSeedManager.Reconstruct(seed, 80, 80, map.Checksum(), theme: theme).Checksum(), "Theme reconstruction");
                    Require(map.Checksum() == JsonUtility.FromJson<MapDescription>(map.ToJson()).Checksum(), "Theme JSON round trip");
                    Require(map.props.Length > 0, "Empty decoration"); layouts.Add(map.Checksum());
                    if (seed % 25 == 0) { File.WriteAllText("Temp/phase12-progress.txt", theme + " seed " + seed); await Task.Yield(); }
                }
                Require(layouts.Count == 300, "Theme identity missing from checksum");
                foreach (MapTheme theme in Enum.GetValues(typeof(MapTheme))) foreach (var size in new[] { 48, 128 }) foreach (var seed in new[] { int.MinValue, int.MaxValue }) MapValidator.Validate(MapLayoutGenerator.Generate(seed, size, size, theme));
                var corrected = MapLayoutGenerator.Generate(456, 80, 80, MapTheme.Hospital); corrected.seed = 123;
                Require(MapSeedManager.Reconstruct(123, 80, 80, corrected.Checksum(), corrected.ToJson(), MapTheme.Hospital).Checksum() == corrected.Checksum(), "Theme correction");
                var rejected = false; var broken = JsonUtility.FromJson<MapDescription>(corrected.ToJson()); broken.props[0].width++;
                try { MapValidator.Validate(broken); } catch (InvalidOperationException) { rejected = true; } Require(rejected, "Invalid prop accepted");
                report.AppendLine("PASS: 300 themed maps, deterministic geometry/props, connectivity, safe spawns/shops, JSON/checksum/correction, sizes 48/128 and corrupt footprint rejection");
                Require(EditorApplication.isPlaying, "Validation interrupted before preview scene; keep Play active until the report is written.");
                var operation = UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(CompleteProjectGenerator.Root + "/Scenes/EnvironmentTest.unity", new LoadSceneParameters(LoadSceneMode.Single));
                Require(operation != null, "Preview scene did not return a load operation");
                while (!operation.isDone) await Task.Yield(); await Wait(0.1f);
                var generator = Object.FindAnyObjectByType<ProceduralMapGenerator>(); var builder = Object.FindAnyObjectByType<TilemapBuilder>();
                var actor = Object.FindAnyObjectByType<PlayerHealth>(); actor.GetComponent<PlayerInputReader>().enabled = false;
                foreach (MapTheme theme in Enum.GetValues(typeof(MapTheme)))
                {
                    generator.Theme = theme; generator.Generate(12345); Object.FindAnyObjectByType<ZombieSpawner>().SetAuthority(false); await Wait(0.1f);
                    var map = generator.Current; Require(map.theme == theme && builder.CurrentTheme == theme && builder.PropCount == map.props.Length, "Theme rendering mismatch");
                    var collider = builder.Walls.GetComponent<CompositeCollider2D>();
                    var failures = new List<string>(); var badCells = 0; var pointSeams = 0; var hits = new List<Collider2D>();
                    var filter = new ContactFilter2D(); filter.SetLayerMask(Physics2D.DefaultRaycastLayers); filter.useTriggers = false;
                    for (var y = 0; y < map.height; y++) for (var x = 0; x < map.width; x++)
                    {
                        var point = map.World(new Vector2Int(x, y)); var expected = !map.Open(x, y);
                        builder.gameObject.scene.GetPhysicsScene2D().OverlapCircle(point, 0.035f, filter, hits);
                        var physical = hits.Any(h => h.GetComponent<Tilemap>() == builder.Walls);
                        if (physical != expected) { badCells++; if (failures.Count < 16) failures.Add(x + "," + y + " floor=" + map.Open(x, y)); }
                        if (collider.OverlapPoint(point) != expected)
                        {
                            var jitter = new[] { Vector2.up, Vector2.down, Vector2.left, Vector2.right }.Count(d => collider.OverlapPoint(point + d * 0.001f) == expected);
                            report.AppendLine("Point probe " + theme + " " + x + "," + y + " | matching offset probes=" + jitter + "/4 | body-radius probe=" + physical + " expected=" + expected);
                            Require(jitter == 4 && physical == expected, "Collision gap wider than a numerical point seam"); pointSeams++;
                        }
                    }
                    report.AppendLine(theme + ": all " + (map.width * map.height) + " cells checked with projectile-radius physics queries; exact-point seams=" + pointSeams);
                    Require(badCells == 0, "Collision mismatch " + theme + " count=" + badCells + " bounds=" + collider.bounds + " body=" + collider.attachedRigidbody.position + " paths=" + collider.pathCount + " cells: " + string.Join(";", failures));
                    Require(Object.FindObjectsByType<Tilemap>().Length == 2, "Duplicate tilemaps after theme switch");
                    await Preview(theme, actor.transform.position);
                }
                report.AppendLine("PASS: EnvironmentTest switches all three themes; each cell collider matches navigation; two tilemaps retained; real camera previews exported");
                Require(errors == 0, "Runtime errors logged"); report.AppendLine("PHASE 12 RULES PASSED");
            }
            catch (Exception exception) { report.AppendLine("PHASE 12 RULES FAILED: " + exception); Debug.LogException(exception); }
            finally { Application.logMessageReceived -= capture; File.WriteAllText("Temp/phase12-rules.txt", report.ToString()); }
        }
        private static async Task Preview(MapTheme theme, Vector3 position)
        {
            var camera = Camera.main; var follow = camera.GetComponent<PlayerCameraController>(); var oldPosition = camera.transform.position; var oldSize = camera.orthographicSize;
            var oldTarget = camera.targetTexture; var texture = new RenderTexture(640, 640, 24); texture.Create(); follow.enabled = false;
            try
            {
                camera.targetTexture = texture; camera.orthographicSize = 8; camera.transform.position = new Vector3(position.x + 2, position.y + 2, -10); await Wait(0.2f);
                RenderPipeline.SubmitRenderRequest(camera, new UniversalRenderPipeline.SingleCameraRequest { destination = texture });
                var oldActive = RenderTexture.active; RenderTexture.active = texture; var pixels = new Texture2D(640, 640, TextureFormat.RGB24, false);
                pixels.ReadPixels(new Rect(0, 0, 640, 640), 0, 0); pixels.Apply(); RenderTexture.active = oldActive;
                Require(pixels.GetPixels32().Select(p => ((int)p.r << 16) | ((int)p.g << 8) | p.b).Distinct().Take(32).Count() >= 32, "Preview render is blank or lacks scene detail");
                Directory.CreateDirectory("Documentation/EnvironmentPreviews"); File.WriteAllBytes("Documentation/EnvironmentPreviews/" + theme + ".png", pixels.EncodeToPNG()); Object.Destroy(pixels);
            }
            finally { camera.targetTexture = oldTarget; camera.transform.position = oldPosition; camera.orthographicSize = oldSize; follow.enabled = true; texture.Release(); Object.Destroy(texture); }
        }
        private static async Task Wait(float seconds) { var end = Time.realtimeSinceStartup + seconds; while (Time.realtimeSinceStartup < end) { Require(EditorApplication.isPlaying, "Validation interrupted during preview"); await Task.Yield(); } }
        [MenuItem("Tools/Zombie Survival/Validate Phase 12 Network (three themes)")]
        public static async void ValidateNetwork() => await RunNetwork();
        public static async Task RunNetwork()
        {
            var folder = Path.GetFullPath("Temp/ThemeValidation-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(folder); var processes = new List<Process>(); var report = new StringBuilder();
            try
            {
                PhaseSixValidation.Build(); var roles = new[] { "host", "client1", "client2", "client3" };
                foreach (var role in roles) { processes.Add(Launch(role, folder)); await Task.Delay(role == "host" ? 1200 : 700); }
                var deadline = DateTime.UtcNow.AddSeconds(115);
                while (roles.Any(role => !File.Exists(Path.Combine(folder, role + ".json"))) && DateTime.UtcNow < deadline) await Task.Delay(250);
                foreach (var role in roles) { var json = File.ReadAllText(Path.Combine(folder, role + ".json")); report.AppendLine(role + ": " + json); Require(JsonUtility.FromJson<Report>(json).success, "Theme bot failed: " + role); }
                var hashes = new HashSet<string>();
                for (var round = 1; round <= 3; round++)
                {
                    MatchResult canonical = null;
                    foreach (var role in roles)
                    {
                        var result = JsonUtility.FromJson<MatchResult>(File.ReadAllText(Path.Combine(folder, role + "-round" + round + ".json")));
                        Require(result.round == round && (int)result.theme == round - 1 && result.standings.Length == 4 && result.standings[0].kills == 30, "Wrong themed result");
                        Require(canonical == null || PhaseNineValidation.Equivalent(canonical, result), "Map/result differs across peers"); canonical = result;
                    }
                    Require(hashes.Add(canonical.mapChecksum), "Theme reused checksum"); report.AppendLine("ROUND " + round + " | " + canonical.theme + " | " + canonical.mapChecksum + " | same authoritative result on all four peers");
                }
                report.AppendLine("PHASE 12 NETWORK PASSED - three themes, four Windows processes, 90 projectile kills, same maps/results, lobby and replay");
            }
            catch (Exception exception) { report.AppendLine("PHASE 12 NETWORK FAILED: " + exception); Debug.LogException(exception); }
            finally { report.AppendLine("Evidence folder: " + folder); File.WriteAllText("Temp/phase12-network.txt", report.ToString()); foreach (var process in processes) { try { if (!process.HasExited) process.Kill(); } catch (InvalidOperationException) { } process.Dispose(); } }
        }
        private static Process Launch(string role, string folder) => Process.Start(new ProcessStartInfo { FileName = Path.GetFullPath("Builds/LAN/ZombieSurvival2D.exe"), WorkingDirectory = Path.GetFullPath("Builds/LAN"),
            Arguments = "-batchmode -nographics --zs-role " + role + " --zs-players 4 --zs-victory 1 --zs-theme-cycle 1 --zs-port 17780 --zs-results \"" + folder + "\" -logFile \"" + Path.Combine(folder, role + ".log") + "\"", UseShellExecute = false, CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden });
        private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
        [Serializable] private sealed class Report { public bool success = false; }
    }
}
