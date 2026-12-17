using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using ZombieSurvival.Gameplay;
using ZombieSurvival.Maps;
using ZombieSurvival.Persistence;
using ZombieSurvival.Player;
using ZombieSurvival.Presentation;
using ZombieSurvival.UI;
using ZombieSurvival.Weapons;
using Object = UnityEngine.Object;
namespace ZombieSurvival.Editor
{
    [InitializeOnLoad] public static class ThemeIdentityValidation
    {
        private const string Pending = "ZS.ThemeIdentity";
        static ThemeIdentityValidation()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Pending, false)) return;
                SessionState.EraseBool(Pending); EditorApplication.delayCall += async () => { try { await Run(); } finally { EditorApplication.ExitPlaymode(); } };
            };
        }
        [MenuItem("Tools/Zombie Survival/Validate Themed Worlds and Ammo")]
        public static void Validate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            EditorApplication.isPaused = false; SessionState.SetBool(Pending, true); EditorApplication.EnterPlaymode();
        }
        private static void Require(bool value, string reason) { if (!value) throw new InvalidOperationException(reason); }
        private static async Task Wait(float seconds)
        {
            var until = Time.realtimeSinceStartup + seconds; var frame = Time.frameCount; var deadline = DateTime.UtcNow.AddSeconds(seconds + 15);
            while (Time.realtimeSinceStartup < until || Time.frameCount < frame + 3) { Require(EditorApplication.isPlaying && DateTime.UtcNow < deadline, "Play Mode interrupted or frames stopped"); await Task.Yield(); }
        }
        private static async Task Run()
        {
            var report = new StringBuilder(DateTime.Now.ToString("O") + "\n"); var devices = new List<Gamepad>(); var errors = new List<string>();
            var profile = SaveManager.ValidationRoot; var scale = Time.timeScale; var volume = AudioListener.volume; var background = Application.runInBackground;
            Application.LogCallback capture = (message, stack, type) => { if (type == LogType.Exception || type == LogType.Error) errors.Add(message + "\n" + stack); };
            try
            {
                SaveManager.ValidationRoot = Path.GetFullPath("Temp/ThemeProfile-" + Guid.NewGuid().ToString("N")); SettingsUI.Load();
                Time.timeScale = 1; Application.runInBackground = true; Application.logMessageReceived += capture;
                foreach (MapTheme theme in Enum.GetValues(typeof(MapTheme)))
                {
                    for (var seed = 0; seed < 100; seed++)
                    {
                        var map = MapLayoutGenerator.Generate(seed, 80, 80, theme); MapValidator.Validate(map);
                        Require(map.rooms.Length == (theme == MapTheme.City ? 9 : theme == MapTheme.Hospital ? 12 : 6), "Theme has wrong physical structure");
                        Require(map.Checksum() == MapLayoutGenerator.Generate(seed, 80, 80, theme).Checksum(), "Map is not deterministic");
                        Require(map.Checksum() == JsonUtility.FromJson<MapDescription>(map.ToJson()).Checksum(), "JSON round trip");
                        Require(map.props.Length >= 20, "Insufficient identifiable scenery");
                        if (theme == MapTheme.Military) for (var y = 33; y < 47; y++) for (var x = 33; x < 47; x++) Require(map.Open(x, y), "Landing pad blocked");
                        if (seed % 10 == 0) { File.WriteAllText("Temp/theme-progress.txt", theme + " seed " + seed); await Task.Yield(); }
                    }
                    foreach (var size in new[] { 48, 128 }) foreach (var seed in new[] { int.MinValue, int.MaxValue }) MapValidator.Validate(MapLayoutGenerator.Generate(seed, size, size, theme));
                    for (var kind = 0; kind < 6; kind++) Require(SceneryAtlas.Get(theme, kind) != null, "Missing painted atlas object");
                }
                report.AppendLine("PASS: 300 deterministic maps; distinct 9-block city/12-ward hospital/6-building compound; connectivity, safe points, JSON, 48/128 sizes and 18 painted scenery sprites");
                for (var i = 0; i < 4; i++) devices.Add(InputSystem.AddDevice<Gamepad>());
                var load = SceneManager.LoadSceneAsync(CompleteProjectGenerator.Root + "/Scenes/LocalTest.unity"); while (!load.isDone) await Task.Yield(); await Wait(0.1f);
                var local = Object.FindAnyObjectByType<LocalMultiplayerManager>(); local.UseKeyboardForFirst = false;
                Directory.CreateDirectory("Documentation/ThemeIdentityPreviews");
                foreach (MapTheme theme in Enum.GetValues(typeof(MapTheme)))
                {
                    local.SelectedTheme = theme; local.SelectedMode = MatchMode.PlayerVersusPlayer; Require(local.StartLocal(4, devices.ToArray(), false), "Local theme start");
                    var actor = local.Players[0].gameObject; var weapon = actor.GetComponent<WeaponInventory>().Current; weapon.ApplyReplica(weapon.Magazine, 0, 0);
                    var supplies = AmmoSupplyWorld.For(actor.scene); var now = Time.time;
                    Require(supplies.TryCollect(actor, now + 30) > 0 && supplies.TryCollect(actor, now + 30) == 0, "Ammo refill or cooldown regression");
                    weapon.ApplyReplica(0, weapon.Reserve, 0); Require(weapon.BeginReload(), "Cannot reload supplied reserve"); weapon.Tick(10); Require(weapon.Magazine > 0, "Refill did not provide usable bullets");
                    Require(supplies.TryCollect(actor, now + 51) > 0, "Ammo station did not become available after cooldown");
                    await Wait(0.3f);
                    var builder = Object.FindAnyObjectByType<TilemapBuilder>(); var collider = builder.Walls.GetComponent<CompositeCollider2D>();
                    Require(collider.OverlapPoint(local.Map.World(Vector2Int.zero)), "Missing border collision");
                    foreach (var prop in local.Map.props)
                    {
                        var point = local.Map.World(new Vector2Int(prop.x, prop.y));
                        Require(collider.OverlapPoint(point + new Vector2(0.03f, 0.03f)), "Scenery collider mismatch");
                    }
                    var dressing = builder.GetComponentInChildren<RuinedSceneDressing>(); Require(dressing != null && dressing.MarkCount > 300, "Themed street/ward/compound dressing missing");
                    var camera = local.Cameras[0]; camera.GetComponent<PlayerCameraController>().enabled = false;
                    var p = local.Players[0].transform.position; camera.transform.position = new Vector3(p.x, p.y, -10); camera.orthographicSize = 8.5f;
                    camera.ResetCullingMatrix(); await Wait(0.1f);
                    SaveCamera(camera, "Documentation/ThemeIdentityPreviews/" + theme + "-Gameplay.png", 1600, 1000);
                    camera.transform.position = new Vector3(0, 0, -10); camera.orthographicSize = local.Map.height / 2f + 1;
                    camera.ResetCullingMatrix(); await Wait(0.1f);
                    SaveCamera(camera, "Documentation/ThemeIdentityPreviews/" + theme + "-Overview.png", 1200, 1200);
                    var marks = dressing.MarkCount;
                    for (var kill = 0; kill < 10; kill++) actor.GetComponent<PlayerRewards>().RecordPlayerKill(300);
                    Require(local.Result != null, "Match did not finish");
                    var unload = Resources.UnloadUnusedAssets(); while (!unload.isDone) await Task.Yield();
                    Require(local.Replay() && local.Result == null, "Replay after resource cleanup failed"); await Wait(0.3f);
                    camera = local.Cameras[0]; camera.GetComponent<PlayerCameraController>().enabled = false;
                    p = local.Players[0].transform.position; camera.transform.position = new Vector3(p.x, p.y, -10); camera.orthographicSize = 8.5f;
                    camera.ResetCullingMatrix(); await Wait(0.1f);
                    SaveCamera(camera, "Documentation/ThemeIdentityPreviews/" + theme + "-Replay.png", 1600, 1000);
                    report.AppendLine("PASS: " + theme + ": real terrain/props collisions, " + marks + " scenery marks, automatic reserve refill, reload and cooldown expiry; gameplay, overview and post-victory replay rendered");
                    local.StopLocal(); await Wait(0.1f);
                }
                Require(errors.Count == 0, string.Join("\n", errors)); report.AppendLine("THEME IDENTITY PASSED");
            }
            catch (Exception e) { report.AppendLine("THEME IDENTITY FAILED: " + e); Debug.LogException(e); }
            finally
            {
                Application.logMessageReceived -= capture; SaveManager.ValidationRoot = profile; SettingsUI.Load(); AudioListener.volume = volume; Time.timeScale = scale; Application.runInBackground = background;
                foreach (var device in devices) if (device.added) InputSystem.RemoveDevice(device);
                File.WriteAllText("Documentation/THEME_IDENTITY_RESULTS.txt", report.ToString());
            }
        }
        private static void SaveCamera(Camera camera, string path, int width, int height)
        {
            var previous = camera.targetTexture; var active = RenderTexture.active; var rect = camera.rect;
            var rt = new RenderTexture(width, height, 24); var image = new Texture2D(width, height, TextureFormat.RGB24, false);
            try
            {
                camera.rect = new Rect(0, 0, 1, 1); camera.targetTexture = rt; camera.Render(); RenderTexture.active = rt;
                image.ReadPixels(new Rect(0, 0, width, height), 0, 0); image.Apply(); var pixels = image.GetPixels32();
                Require(pixels.Count(p => p.r + p.g + p.b > 130) > pixels.Length / 4, "Rendered map missing"); File.WriteAllBytes(path, image.EncodeToPNG());
            }
            finally { camera.targetTexture = previous; camera.rect = rect; RenderTexture.active = active; rt.Release(); Object.Destroy(rt); Object.Destroy(image); }
        }
        [MenuItem("Tools/Zombie Survival/Validate Themed Worlds Network (three themes)")]
        public static async void ValidateNetworkAllThemes()
        {
            var report = new StringBuilder(DateTime.Now.ToString("O") + "\n");
            var current = "Documentation/QUALITY_NETWORK_RESULTS.txt";
            try
            {
                foreach (MapTheme theme in Enum.GetValues(typeof(MapTheme)))
                {
                    var stamp = File.Exists(current) ? File.GetLastWriteTimeUtc(current) : DateTime.MinValue;
                    QualityUpgradeValidation.NetworkThemeForValidation = theme; QualityUpgradeValidation.ValidateNetwork();
                    var deadline = DateTime.UtcNow.AddSeconds(110);
                    while ((!File.Exists(current) || File.GetLastWriteTimeUtc(current) == stamp) && DateTime.UtcNow < deadline) await Task.Delay(200);
                    Require(File.Exists(current) && File.GetLastWriteTimeUtc(current) != stamp, "Network report missing: " + theme);
                    var detail = File.ReadAllText(current); File.WriteAllText("Documentation/THEME_NETWORK_" + theme.ToString().ToUpperInvariant() + "_RESULTS.txt", detail);
                    Require(detail.Contains("QUALITY NETWORK PASSED"), theme + " network failed: " + detail);
                    var root = detail.Split(new[] { "Evidence: " }, StringSplitOptions.None).Last().Trim();
                    var destination = "Documentation/ThemeNetworkEvidence/" + theme; Directory.CreateDirectory(destination);
                    foreach (var file in Directory.GetFiles(root)) File.Copy(file, Path.Combine(destination, Path.GetFileName(file)), true);
                    report.AppendLine("PASS: " + theme + ": four independent peers, map checksum, mode, purchases, ammo snapshots, real respawn and identical result");
                }
                report.AppendLine("THEME NETWORK PASSED");
            }
            catch (Exception e) { report.AppendLine("THEME NETWORK FAILED: " + e); Debug.LogException(e); }
            finally { QualityUpgradeValidation.NetworkThemeForValidation = MapTheme.City; File.WriteAllText("Documentation/THEME_NETWORK_RESULTS.txt", report.ToString()); }
        }
    }
}
