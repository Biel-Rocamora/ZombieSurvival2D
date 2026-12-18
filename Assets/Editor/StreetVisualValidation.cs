using System;
using System.IO;
using System.Diagnostics;
using UnityEditor;
using UnityEngine;
using ZombieSurvival.Maps;
using ZombieSurvival.Presentation;
using Object = UnityEngine.Object;

namespace ZombieSurvival.Editor
{
    public static class StreetVisualValidation
    {
        [MenuItem("Tools/Zombie Survival/Validate Street Design")]
        public static void Validate()
        {
            var report = new System.Text.StringBuilder();
            var root = new GameObject("Street validation");
            var cameraObject = new GameObject("Street camera", typeof(Camera));
            var camera = cameraObject.GetComponent<Camera>();
            camera.orthographic = true; camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            var output = "Documentation/StreetPreviews";
            Directory.CreateDirectory(output);
            try
            {
                var library = Resources.Load<PresentationLibrary>("PresentationLibrary");
                if (library == null || library.material == null) throw new Exception("Missing scenery material");
                var builder = root.AddComponent<TilemapBuilder>();
                builder.Configure(null, null, library.material);
                foreach (var size in new[] { 48, 80, 128 })
                {
                    var map = MapLayoutGenerator.Generate(7319, size, size, MapTheme.City);
                    var checksum = map.Checksum();
                    var timer = Stopwatch.StartNew(); builder.Build(map); timer.Stop();
                    if (map.Checksum() != checksum) throw new Exception("Presentation changed map data");
                    var surface = root.GetComponentInChildren<CityStreetSurface>();
                    if (surface == null) throw new Exception("Missing street surface");
                    var renderer = surface.GetComponent<SpriteRenderer>();
                    if (Mathf.Abs(renderer.bounds.size.x - size) > 0.01f || Mathf.Abs(renderer.bounds.size.y - size) > 0.01f)
                        throw new Exception("Street artwork dimensions differ from map");
                    var dressing = root.GetComponentInChildren<RuinedSceneDressing>();
                    if (dressing.CrossingBounds.Count != 16) throw new Exception("Crossing layout regression");
                    var collider = builder.Walls.GetComponent<CompositeCollider2D>();
                    if (!collider.OverlapPoint(map.World(Vector2Int.zero))) throw new Exception("Border collision missing");
                    foreach (var cell in map.playerSpawns)
                        if (collider.OverlapPoint(map.World(cell))) throw new Exception("Spawn obstructed");
                    report.AppendLine("PASS: " + size + "x" + size + ": matching artwork bounds, 16 crossings, unchanged checksum, border/spawn collision. Build " + timer.ElapsedMilliseconds + "ms.");
                    if (size == 80)
                    {
                        var junction = map.World(new Vector2Int(size / 3, size / 3));
                        camera.transform.position = new Vector3(junction.x, junction.y, -10);
                        camera.orthographicSize = 7;
                        Capture(camera, output + "/City-Junction.png", 1440, 900);
                        camera.transform.position = new Vector3(0, 0, -10); camera.orthographicSize = 42;
                        Capture(camera, output + "/City-Overview.png", 1200, 1200);
                        camera.transform.position = new Vector3(junction.x, junction.y, -10); camera.orthographicSize = 10;
                        Capture(camera, output + "/City-Gameplay-16x9.png", 1280, 720);
                        Capture(camera, output + "/City-Gameplay-4x3.png", 1024, 768);
                    }
                }
                foreach (var theme in new[] { MapTheme.Hospital, MapTheme.Military })
                {
                    builder.Build(MapLayoutGenerator.Generate(7319, 48, 48, theme));
                    if (root.GetComponentInChildren<CityStreetSurface>() != null) throw new Exception("City surface leaked into " + theme);
                }
                report.AppendLine("PASS: hospital and military have no city surface after rebuilding.");
                report.AppendLine("STREET DESIGN PASSED");
                UnityEngine.Debug.Log(report.ToString());
            }
            catch (Exception e) { report.AppendLine("STREET DESIGN FAILED: " + e); throw; }
            finally
            {
                File.WriteAllText("Documentation/STREET_DESIGN_RESULTS.txt", report.ToString());
                Object.DestroyImmediate(root); Object.DestroyImmediate(cameraObject);
            }
        }

        private static void Capture(Camera camera, string path, int width, int height)
        {
            var target = new RenderTexture(width, height, 24);
            var image = new Texture2D(width, height, TextureFormat.RGB24, false);
            var previous = RenderTexture.active;
            try
            {
                camera.targetTexture = target; camera.aspect = (float)width / height; camera.Render();
                RenderTexture.active = target; image.ReadPixels(new Rect(0, 0, width, height), 0, 0); image.Apply();
                File.WriteAllBytes(path, image.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture = null; RenderTexture.active = previous;
                target.Release(); Object.DestroyImmediate(target); Object.DestroyImmediate(image);
            }
        }
    }
}
