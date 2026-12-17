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
                WorldArtImport.GenerateBounds(); SceneryAtlas.ResetCache();
                var carSprite = SceneryAtlas.Get(MapTheme.City, 0);
                Require(carSprite.rect.width / carSprite.rect.height < 0.8f, "Car still uses square padded atlas cell instead of trimmed artwork");
                SaveManager.ValidationRoot = Path.GetFullPath("Temp/ThemeProfile-" + Guid.NewGuid().ToString("N")); SettingsUI.Load();
                Time.timeScale = 1; Application.runInBackground = true; Application.logMessageReceived += capture;
                foreach (MapTheme theme in Enum.GetValues(typeof(MapTheme)))
                {
                    var minimum = 100; var maximum = 0;
                    for (var seed = 0; seed < 100; seed++)
                    {
                        var map = MapLayoutGenerator.Generate(seed, 80, 80, theme); MapValidator.Validate(map);
                        minimum = Mathf.Min(minimum, map.props.Length); maximum = Mathf.Max(maximum, map.props.Length);
                        Require(map.rooms.Length == (theme == MapTheme.City ? 9 : theme == MapTheme.Hospital ? 12 : 6), "Theme has wrong physical structure");
                        Require(map.Checksum() == MapLayoutGenerator.Generate(seed, 80, 80, theme).Checksum(), "Map is not deterministic");
                        Require(map.Checksum() == JsonUtility.FromJson<MapDescription>(map.ToJson()).Checksum(), "JSON round trip");
                        Require(map.props.Length >= (theme == MapTheme.City ? 10 : 12), "Curated map has too few contextual objects");
                        foreach (var prop in map.props)
                        {
                            if (theme == MapTheme.City && prop.kind == 4)
                                for (var y = prop.y; y < prop.y + prop.height; y++) for (var x = prop.x; x < prop.x + prop.width; x++)
                                    Require(Mathf.Min(Mathf.Abs(x - map.width / 3), Mathf.Abs(x - map.width * 2 / 3)) > MapPlacementRules.RoadHalf(map.width) && Mathf.Min(Mathf.Abs(y - map.height / 3), Mathf.Abs(y - map.height * 2 / 3)) > MapPlacementRules.RoadHalf(map.height), "Bus shelter overlaps carriageway");
                            if (theme == MapTheme.Hospital && prop.kind == 4) Require(prop.y + prop.height <= 9, "Ambulance outside entrance bay");
                            if (theme == MapTheme.Military && prop.kind != 5)
                                foreach (var room in map.rooms) Require(prop.x >= room.x + room.width + 1 || prop.x + prop.width <= room.x - 1 || prop.y >= room.y + room.height + 1 || prop.y + prop.height <= room.y - 1, "Outdoor military equipment inside building");
                        }
                        for (var a = 0; a < map.props.Length; a++) for (var b = a + 1; b < map.props.Length; b++) Require(MapPlacementRules.Separated(theme, map.props[a], map.props[b]), "Props packed together or repeated too closely");
                        if (theme == MapTheme.City) Require(map.props.Count(p => p.kind == 4) >= 1 && map.props.Count(p => p.kind == 4) <= 2 && map.props.Count(p => p.kind == 1) <= 2, "City shelter/bus distribution regression");
                        if (theme == MapTheme.Military) for (var y = 33; y < 47; y++) for (var x = 33; x < 47; x++) Require(map.Open(x, y), "Landing pad blocked");
                        if (seed % 10 == 0) { File.WriteAllText("Temp/theme-progress.txt", theme + " seed " + seed); await Task.Yield(); }
                    }
                    report.AppendLine("PASS: " + theme + ": 100 seeds, contextual prop range " + minimum + "-" + maximum + "; caps, orientation, spacing and safe access checked");
                    foreach (var size in new[] { 48, 128 }) foreach (var seed in new[] { int.MinValue, int.MaxValue }) MapValidator.Validate(MapLayoutGenerator.Generate(seed, size, size, theme));
                    for (var kind = 0; kind < 6; kind++) Require(SceneryAtlas.Get(theme, kind) != null, "Missing painted atlas object");
                }
                report.AppendLine("PASS: 300 deterministic maps; contextual props, per-kind caps, separation, shelters only on pavements, ambulance entrance bay, military equipment outdoors; connectivity, safe points, JSON, 48/128 sizes and 18 painted scenery sprites");
                for (var i = 0; i < 4; i++) devices.Add(InputSystem.AddDevice<Gamepad>());
                var load = SceneManager.LoadSceneAsync(CompleteProjectGenerator.Root + "/Scenes/LocalTest.unity"); while (!load.isDone) await Task.Yield(); await Wait(0.1f);
                var local = Object.FindAnyObjectByType<LocalMultiplayerManager>(); local.UseKeyboardForFirst = false;
                Directory.CreateDirectory("Documentation/SignagePreviews");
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
                        var centre = new Vector3(prop.x + prop.width / 2f - local.Map.width / 2f, prop.y + prop.height / 2f - local.Map.height / 2f, 0);
                        var art = builder.GetComponentsInChildren<SpriteRenderer>().FirstOrDefault(r => r.sortingOrder == 1 && Vector2.Distance(r.transform.position, centre) < 0.01f);
                        Require(art != null && art.bounds.size.x <= prop.width + 0.05f && art.bounds.size.y <= prop.height + 0.05f && Mathf.Max(art.bounds.size.x / prop.width, art.bounds.size.y / prop.height) > 0.99f && Mathf.Abs(art.transform.localScale.x - art.transform.localScale.y) < 0.0001f, "Illustration stretched or does not fit its reserved footprint");
                    }
                    var dressing = builder.GetComponentInChildren<RuinedSceneDressing>(); Require(dressing != null && dressing.MarkCount > 100, "Themed street/ward/compound dressing missing");
                    Require(dressing.SignBounds.Count >= (theme == MapTheme.Hospital ? 12 : 4), "Missing contextual signs");
                    foreach (var sign in dressing.SignBounds)
                    {
                        Require(sign.xMin >= 1 && sign.yMin >= 1 && sign.xMax <= local.Map.width - 1 && sign.yMax <= local.Map.height - 1, "Sign outside map");
                        foreach (var prop in local.Map.props) Require(!sign.Overlaps(new Rect(prop.x, prop.y, prop.width, prop.height)), "Sign covers scenery object");
                        foreach (var cell in local.Map.shopCells) Require(!sign.Contains(new Vector2(cell.x + 0.5f, cell.y + 0.5f)), "Sign covers shop");
                    }
                    if (theme == MapTheme.City)
                    {
                        Require(dressing.CrossingBounds.Count == 16, "Missing crossing approaches");
                        foreach (var crossing in dressing.CrossingBounds)
                            for (var y = Mathf.FloorToInt(crossing.yMin); y <= Mathf.FloorToInt(crossing.yMax); y++)
                                for (var x = Mathf.FloorToInt(crossing.xMin); x <= Mathf.FloorToInt(crossing.xMax); x++)
                                    Require(local.Map.Open(x, y) && MapPlacementRules.CitySurface(local.Map, x, y) == 0, "Crosswalk extends onto pavement or building");
                    }
                    Require(typeof(AmmoSupplyWorld).GetMethod("OnGUI", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance) == null, "Ammo still draws floating labels");
                    report.AppendLine("PASS: " + theme + ": signs stay inside map, clear of objects/shops; " + dressing.CrossingBounds.Count + " crossings on carriageway; pictorial supply stations");
                    var camera = local.Cameras[0]; camera.GetComponent<PlayerCameraController>().enabled = false;
                    var originalViewport = camera.rect;
                    foreach (var count in new[] { 1, 2, 3, 4 }) foreach (var viewport in SplitScreenLayout.ForCount(count))
                    {
                        camera.rect = viewport; camera.GetComponent<PlayerCameraController>().RefreshViewport(); AssertProjection(camera, count + " players");
                    }
                    camera.rect = originalViewport; camera.GetComponent<PlayerCameraController>().RefreshViewport();
                    var p = local.Players[0].transform.position; camera.transform.position = new Vector3(p.x, p.y, -10); camera.orthographicSize = 8.5f;
                    camera.ResetCullingMatrix(); await Wait(0.1f);
                    SaveCamera(camera, "Documentation/SignagePreviews/" + theme + "-Gameplay.png", 1600, 1000);
                    camera.transform.position = new Vector3(0, 0, -10); camera.orthographicSize = local.Map.height / 2f + 1;
                    camera.ResetCullingMatrix(); await Wait(0.1f);
                    SaveCamera(camera, "Documentation/SignagePreviews/" + theme + "-Overview.png", 1200, 1200);
                    var featured = local.Map.props.FirstOrDefault(prop => prop.kind == (theme == MapTheme.City ? 0 : theme == MapTheme.Hospital ? 4 : 0));
                    Require(featured != null, "Missing representative contextual prop: " + theme);
                    camera.transform.position = new Vector3(featured.x + featured.width / 2f - local.Map.width / 2f, featured.y + featured.height / 2f - local.Map.height / 2f, -10); camera.orthographicSize = 7;
                    camera.ResetCullingMatrix(); await Wait(0.1f);
                    SaveCamera(camera, "Documentation/SignagePreviews/" + theme + "-Placement.png", 1600, 1000);
                    if (theme == MapTheme.City)
                    {
                        var position = camera.transform.position;
                        camera.transform.position = new Vector3(local.Map.width / 3 + 0.5f - local.Map.width / 2f, local.Map.height / 3 + 0.5f - local.Map.height / 2f, -10);
                        SaveCamera(camera, "Documentation/SignagePreviews/City-Junction.png", 1600, 1000);
                        camera.transform.position = position;
                    }
                    foreach (var size in new[] { new Vector2Int(1280, 720), new Vector2Int(1024, 768), new Vector2Int(1920, 810) })
                        SaveCamera(camera, "Documentation/SignagePreviews/" + theme + "-" + size.x + "x" + size.y + ".png", size.x, size.y);
                    var marks = dressing.MarkCount;
                    for (var kill = 0; kill < 10; kill++) actor.GetComponent<PlayerRewards>().RecordPlayerKill(300);
                    Require(local.Result != null, "Match did not finish");
                    var unload = Resources.UnloadUnusedAssets(); while (!unload.isDone) await Task.Yield();
                    Require(local.Replay() && local.Result == null, "Replay after resource cleanup failed"); await Wait(0.3f);
                    camera = local.Cameras[0]; camera.GetComponent<PlayerCameraController>().enabled = false;
                    p = local.Players[0].transform.position; camera.transform.position = new Vector3(p.x, p.y, -10); camera.orthographicSize = 8.5f;
                    camera.ResetCullingMatrix(); await Wait(0.1f);
                    SaveCamera(camera, "Documentation/SignagePreviews/" + theme + "-Replay.png", 1600, 1000);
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
                File.WriteAllText("Documentation/SIGNAGE_RESULTS.txt", report.ToString());
            }
        }
        private static void SaveCamera(Camera camera, string path, int width, int height)
        {
            var previous = camera.targetTexture; var active = RenderTexture.active; var rect = camera.rect;
            var rt = new RenderTexture(width, height, 24); var image = new Texture2D(width, height, TextureFormat.RGB24, false);
            try
            {
                camera.rect = new Rect(0, 0, 1, 1); camera.targetTexture = rt;
                camera.GetComponent<PlayerCameraController>().RefreshViewport();
                AssertProjection(camera, width + "x" + height);
                camera.Render(); RenderTexture.active = rt;
                image.ReadPixels(new Rect(0, 0, width, height), 0, 0); image.Apply(); var pixels = image.GetPixels32();
                Require(pixels.Count(p => p.r + p.g + p.b > 130) > pixels.Length / 4, "Rendered map missing"); File.WriteAllBytes(path, image.EncodeToPNG());
            }
            finally { camera.targetTexture = previous; camera.rect = rect; camera.GetComponent<PlayerCameraController>().RefreshViewport(); RenderTexture.active = active; rt.Release(); Object.Destroy(rt); Object.Destroy(image); }
        }
        private static void AssertProjection(Camera camera, string context)
        {
            var origin = camera.transform.position + Vector3.forward * 10;
            var a = camera.WorldToScreenPoint(origin); var right = camera.WorldToScreenPoint(origin + Vector3.right); var up = camera.WorldToScreenPoint(origin + Vector3.up);
            var ratio = Vector2.Distance(a, right) / Vector2.Distance(a, up);
            Require(Mathf.Abs(ratio - 1) < 0.005f, "Camera distorts world proportions at " + context + ": " + ratio);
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
