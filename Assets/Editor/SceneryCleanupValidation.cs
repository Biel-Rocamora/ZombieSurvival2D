using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using ZombieSurvival.Maps;
using ZombieSurvival.Presentation;
using Object = UnityEngine.Object;

namespace ZombieSurvival.Editor
{
    public static class SceneryCleanupValidation
    {
        [MenuItem("Tools/Zombie Survival/Build Clean Scenery Windows and ZIP")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new Exception("Exit Play Mode first");
            Validate();
            StreetVisualValidation.Validate();
            StreetReleaseBuild.BuildPackage("Builds/ZombieSurvival2D-Escenario-Limpio-LAN", "Documentation/SCENERY_CLEANUP_BUILD_RESULTS.txt");
        }

        [MenuItem("Tools/Zombie Survival/Validate Clean Scenery")]
        public static void Validate()
        {
            var output = "Documentation/SceneryCleanupPreviews";
            Directory.CreateDirectory(output);
            var report = new System.Text.StringBuilder();
            var root = new GameObject("Scenery cleanup validation");
            var cameraObject = new GameObject("Cleanup camera", typeof(Camera));
            var camera = cameraObject.GetComponent<Camera>();
            camera.orthographic = true; camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = IllustratedArt.Hex(0x444B45); camera.cullingMask = 1 << 30;
            var library = Resources.Load<PresentationLibrary>("PresentationLibrary");
            var errors = new System.Collections.Generic.List<string>();
            Application.LogCallback capture = (message, stack, type) =>
            { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) errors.Add(message); };
            Application.logMessageReceived += capture;
            try
            {
                var builder = root.AddComponent<TilemapBuilder>(); builder.Configure(null, null, library.material);
                foreach (MapTheme theme in Enum.GetValues(typeof(MapTheme)))
                {
                    for (var seed = 0; seed < 100; seed++) MapValidator.Validate(MapLayoutGenerator.Generate(seed, theme: theme));
                    var map = MapLayoutGenerator.Generate(7319, theme: theme); var checksum = map.Checksum();
                    builder.Build(map);
                    var dressing = root.GetComponentInChildren<RuinedSceneDressing>();
                    if (dressing.SignBounds.Count != 0 || root.GetComponentsInChildren<TextMesh>().Length != 0)
                        throw new Exception("World name signs remain in " + theme);
                    if (checksum != map.Checksum()) throw new Exception("Cosmetic changes mutated the map");
                    foreach (var renderer in root.GetComponentsInChildren<SpriteRenderer>())
                        if (theme == MapTheme.City && renderer.sprite == SceneryAtlas.Get(theme, 3))
                            throw new Exception("Complete building illustration inside a city room");
                    foreach (var child in root.GetComponentsInChildren<Transform>()) child.gameObject.layer = 30;
                    if (theme == MapTheme.City)
                    {
                        var centre = map.World(new Vector2Int(map.width / 3, map.height / 3));
                        camera.transform.position = new Vector3(centre.x, centre.y, -10); camera.orthographicSize = 9;
                        Capture(camera, output + "/City-Clean.png");
                    }
                    report.AppendLine("PASS: " + theme + ": 100 layouts, no world name signs, unchanged map/checksum.");
                }
                root.SetActive(false);
                foreach (var shop in new[] { false, true })
                {
                    var sprite = IllustratedArt.Station(shop);
                    var pixels = ReadTexture(sprite.texture);
                    try
                    {
                        // The previous colored halo occupied these side margins.
                        for (var y = 0; y < pixels.height; y++) for (var x = 0; x < pixels.width; x++)
                            if ((x < 20 || x > 176 || y < 20 || y > 176) && pixels.GetPixel(x, y).a > 0.01f)
                                throw new Exception("Station halo/margin is not transparent");
                    }
                    finally { Object.DestroyImmediate(pixels); }
                    var marker = new GameObject("Station preview", typeof(SpriteRenderer)); marker.layer = 30;
                    try
                    {
                        var renderer = marker.GetComponent<SpriteRenderer>(); renderer.sprite = sprite; renderer.sharedMaterial = library.material;
                        camera.transform.position = new Vector3(0, 0, -10); camera.orthographicSize = 1;
                        Capture(camera, output + (shop ? "/Shop.png" : "/Ammo.png"));
                    }
                    finally { Object.DestroyImmediate(marker); }
                }
                var debris = new GameObject("Interior furniture preview", typeof(SpriteRenderer)); debris.layer = 30;
                try
                {
                    var renderer = debris.GetComponent<SpriteRenderer>(); renderer.sprite = IllustratedArt.Prop(MapTheme.City, 3); renderer.sharedMaterial = library.material;
                    if (renderer.sprite == SceneryAtlas.Get(MapTheme.City, 3) || renderer.sprite.name != "Ruined interior furniture")
                        throw new Exception("Interior slot still uses building artwork");
                    camera.orthographicSize = 2.4f; Capture(camera, output + "/Interior.png");
                }
                finally { Object.DestroyImmediate(debris); }
                report.AppendLine("PASS: both stations have transparent outer margins; city interior uses furniture instead of the building atlas.");
                if (errors.Count != 0) throw new Exception(string.Join("\n", errors));
                report.AppendLine("SCENERY CLEANUP PASSED"); Debug.Log(report.ToString());
            }
            catch (Exception e) { report.AppendLine("SCENERY CLEANUP FAILED: " + e); throw; }
            finally
            {
                File.WriteAllText("Documentation/SCENERY_CLEANUP_RESULTS.txt", report.ToString());
                Object.DestroyImmediate(root); Object.DestroyImmediate(cameraObject);
                Application.logMessageReceived -= capture;
            }
        }

        private static Texture2D ReadTexture(Texture texture)
        {
            var rt = RenderTexture.GetTemporary(texture.width, texture.height, 0, RenderTextureFormat.ARGB32);
            var active = RenderTexture.active;
            try
            {
                Graphics.Blit(texture, rt); RenderTexture.active = rt;
                var image = new Texture2D(texture.width, texture.height, TextureFormat.RGBA32, false);
                image.ReadPixels(new Rect(0, 0, texture.width, texture.height), 0, 0); image.Apply(); return image;
            }
            finally { RenderTexture.active = active; RenderTexture.ReleaseTemporary(rt); }
        }

        private static void Capture(Camera camera, string path)
        {
            var rt = new RenderTexture(1000, 800, 24);
            var active = RenderTexture.active; var image = new Texture2D(1000, 800, TextureFormat.RGB24, false);
            try
            {
                camera.targetTexture = rt; camera.aspect = 1.25f; camera.Render(); RenderTexture.active = rt;
                image.ReadPixels(new Rect(0, 0, 1000, 800), 0, 0); image.Apply(); File.WriteAllBytes(path, image.EncodeToPNG());
            }
            finally { camera.targetTexture = null; RenderTexture.active = active; rt.Release(); Object.DestroyImmediate(rt); Object.DestroyImmediate(image); }
        }
    }
}
