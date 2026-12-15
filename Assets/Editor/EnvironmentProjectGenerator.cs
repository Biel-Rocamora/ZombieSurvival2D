using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;
using ZombieSurvival.Maps;
namespace ZombieSurvival.Editor
{
    public static class EnvironmentProjectGenerator
    {
        private const string Root = CompleteProjectGenerator.Root;
        public static void Generate()
        {
            Directory.CreateDirectory(Root + "/Environments"); Directory.CreateDirectory(Root + "/Resources"); AssetDatabase.Refresh();
            var path = Root + "/Resources/MapThemes.asset";
            if (AssetDatabase.LoadAssetAtPath<MapThemeLibrary>(path) == null)
            {
                var library = ScriptableObject.CreateInstance<MapThemeLibrary>(); library.themes = new MapThemeVisuals[3];
                for (var t = 0; t < 3; t++) library.themes[t] = CreateTheme((MapTheme)t);
                var collision = ScriptableObject.CreateInstance<Tile>(); collision.colliderType = Tile.ColliderType.Grid;
                AssetDatabase.CreateAsset(collision, Root + "/Environments/PropCollision.asset"); library.propCollider = collision;
                AssetDatabase.CreateAsset(library, path);
            }
            var existingLibrary = AssetDatabase.LoadAssetAtPath<MapThemeLibrary>(path);
            if (existingLibrary.propCollider is Tile colliderTile && colliderTile.sprite == null)
            {
                colliderTile.sprite = ((Tile)existingLibrary.themes[0].floors[0]).sprite; colliderTile.color = Color.clear; EditorUtility.SetDirty(colliderTile);
            }
            var preview = Root + "/Scenes/EnvironmentTest.unity";
            if (!File.Exists(preview))
            {
                var scene = EditorSceneManager.OpenScene(Root + "/Scenes/ProceduralTest.unity");
                var map = UnityEngine.Object.FindAnyObjectByType<ProceduralMapGenerator>();
                new GameObject("Environment preview controls").AddComponent<EnvironmentPreviewControls>().Configure(map);
                EditorSceneManager.SaveScene(scene, preview);
            }
            SurvivalProjectGenerator.Register("EnvironmentTest"); AssetDatabase.SaveAssets();
        }
        private static MapThemeVisuals CreateTheme(MapTheme theme)
        {
            var folder = Root + "/Environments/" + theme; Directory.CreateDirectory(folder); AssetDatabase.Refresh();
            var data = new MapThemeVisuals { theme = theme, displayName = MapThemeLibrary.Name(theme), floors = new TileBase[6], walls = new TileBase[4], props = new Sprite[6], propNames = Names(theme) };
            for (var i = 0; i < 10; i++)
            {
                var canvas = TileArt(theme, i); var sprite = SpriteAsset(folder + "/" + (i < 6 ? "Floor" + i : "Wall" + (i - 6)) + ".png", canvas);
                var tilePath = folder + "/" + (i < 6 ? "Floor" + i : "Wall" + (i - 6)) + ".asset";
                var tile = AssetDatabase.LoadAssetAtPath<Tile>(tilePath);
                if (tile == null) { tile = ScriptableObject.CreateInstance<Tile>(); tile.sprite = sprite; tile.colliderType = i < 6 ? Tile.ColliderType.None : Tile.ColliderType.Grid; AssetDatabase.CreateAsset(tile, tilePath); }
                if (i < 6) data.floors[i] = tile; else data.walls[i - 6] = tile;
            }
            for (var i = 0; i < 6; i++) data.props[i] = SpriteAsset(folder + "/Prop" + i + ".png", PropArt(theme, i));
            return data;
        }
        private static string[] Names(MapTheme theme) => theme == MapTheme.City ? new[] { "Coche abandonado", "Barricada", "Contenedor de residuos", "Vehículo quemado", "Contenedor de carga", "Farola" }
            : theme == MapTheme.Hospital ? new[] { "Camilla", "Armario médico", "Mesa de laboratorio", "Mesa de quirófano", "Silla de ruedas", "Carro de emergencias" }
            : new[] { "Contenedor militar", "Caja de suministros", "Valla", "Puesto de vigilancia", "Cajas de munición", "Puesto de radio" };
        private static Color Hex(string hex) { ColorUtility.TryParseHtmlString("#" + hex, out var value); return value; }
        private static Color Accent(MapTheme theme) => Hex(theme == MapTheme.City ? "00D9FF" : theme == MapTheme.Hospital ? "5CE5BE" : "E4C35B");
        private static Canvas TileArt(MapTheme theme, int kind)
        {
            var ground = Hex(theme == MapTheme.City ? "252D39" : theme == MapTheme.Hospital ? "29434A" : "3A4132");
            var interior = Hex(theme == MapTheme.City ? "3C4653" : theme == MapTheme.Hospital ? "627B79" : "596047");
            var wall = Hex(theme == MapTheme.City ? "515C72" : theme == MapTheme.Hospital ? "9BA6A1" : "656C53");
            var c = new Canvas(32, 32); c.Noise(kind >= 6 ? wall : kind >= 2 ? interior : ground, (int)theme * 17 + kind);
            var dark = Hex("161E27"); var accent = Accent(theme);
            if (kind >= 6)
            {
                c.Rect(0, 0, 32, 4, dark); c.Rect(0, 29, 32, 3, Color.Lerp(wall, Color.white, 0.18f));
                for (var y = 8; y < 28; y += 8) { c.Rect(0, y, 32, 1, Color.Lerp(wall, dark, 0.35f)); c.Rect(y % 16 == 0 ? 8 : 24, y, 1, 8, dark); }
                if (kind == 7) { c.Panel(5, 7, 22, 17, dark, Hex("253D50")); c.Rect(7, 20, 17, 2, accent); c.Rect(15, 8, 2, 14, dark); }
                if (kind == 8) { c.Panel(6, 8, 20, 15, dark, Color.Lerp(wall, dark, 0.3f)); for (var y = 11; y < 21; y += 3) c.Rect(8, y, 16, 1, dark); }
                if (kind == 9) { c.Rect(2, 26, 28, 2, accent); for (var x = 4; x < 30; x += 8) c.Rect(x, 6, 3, 5, dark); }
            }
            else if (kind == 1)
            {
                if (theme == MapTheme.City) { c.Rect(14, 4, 3, 19, Hex("A5A078")); c.Rect(2, 0, 1, 32, dark); }
                else if (theme == MapTheme.Hospital) { c.Rect(0, 2, 32, 2, accent); c.Rect(0, 29, 32, 1, dark); }
                else for (var y = 2; y < 32; y += 8) c.Rect(3, y, 26, 1, Color.Lerp(ground, Color.white, 0.13f));
            }
            else if (kind >= 2)
            {
                for (var y = 0; y < 32; y += 16) for (var x = 0; x < 32; x += 16)
                { if ((x + y) % 32 == 0) c.Rect(x + 1, y + 1, 14, 14, Color.Lerp(interior, ground, 0.2f)); c.Rect(x, y, 16, 1, dark); c.Rect(x, y, 1, 16, dark); }
                if (kind == 3) { c.Rect(0, 0, 32, 3, Color.Lerp(accent, interior, 0.6f)); c.Rect(0, 0, 3, 32, Color.Lerp(accent, interior, 0.6f)); }
                if (kind == 4) { c.Panel(6, 6, 20, 20, dark, Color.Lerp(interior, accent, 0.15f)); c.Rect(14, 7, 3, 18, Color.Lerp(interior, accent, 0.4f)); }
                if (kind == 5) { c.Rect(0, 0, 32, 6, Hex("D5B858")); for (var x = 0; x < 32; x += 8) c.Rect(x, 0, 4, 6, dark); }
            }
            if (kind < 6) { c.Rect(5, 11, 3, 1, dark); c.Rect(7, 10, 1, 2, dark); }
            return c;
        }
        private static Canvas PropArt(MapTheme theme, int kind)
        {
            var size = MapLayoutGenerator.PropSize(theme, kind); var c = new Canvas(size.x * 32, size.y * 32);
            var w = c.Width; var h = c.Height; var ink = Hex("111923"); var metal = Hex("7C909C"); var accent = Accent(theme);
            c.Rect(2, 1, w - 3, h - 4, new Color(0, 0, 0, 0.5f));
            if (theme == MapTheme.City)
            {
                if (kind == 0 || kind == 3)
                {
                    var paint = Hex(kind == 0 ? "7F3653" : "423A3B");
                    c.Rect(10, 2, 11, 4, ink); c.Rect(w - 23, 2, 11, 4, ink); c.Rect(10, h - 6, 11, 4, ink); c.Rect(w - 23, h - 6, 11, 4, ink);
                    c.Panel(4, 6, w - 8, h - 12, ink, paint); c.Panel(22, 9, 22, h - 18, ink, Hex(kind == 0 ? "345A6B" : "202631"));
                    c.Rect(5, 8, 3, 5, Hex("E2C37E")); c.Rect(5, h - 13, 3, 5, Hex("E2C37E")); c.Rect(w - 8, 9, 2, 4, Hex("C13B46")); c.Rect(w - 8, h - 13, 2, 4, Hex("C13B46")); c.Rect(25, 10, 2, h - 20, metal);
                    if (kind == 3) { c.Rect(9, 13, 13, 7, ink); c.Rect(31, 8, 9, 5, Hex("785045")); c.Rect(36, 15, 3, 3, ink); }
                }
                else if (kind == 1) { c.Panel(3, 8, w - 6, h - 16, ink, Hex("966249")); for (var x = 8; x < w - 6; x += 10) c.Rect(x, 10, 3, h - 20, Hex("D5AB72")); c.Rect(7, 5, 5, 5, ink); c.Rect(w - 13, 5, 5, 5, ink); }
                else if (kind == 5) { c.Panel(12, 4, 8, 8, ink, metal); c.Rect(14, 11, 4, 13, metal); c.Panel(5, 23, 21, 6, ink, accent); }
                else { var fill = Hex(kind == 2 ? "426A58" : "3D6975"); c.Panel(3, 5, w - 6, h - 10, ink, fill); for (var x = 7; x < w - 5; x += 6) c.Rect(x, 8, 1, h - 16, Color.Lerp(fill, Color.white, 0.2f)); c.Rect(5, h - 8, w - 10, 2, metal); }
            }
            else if (theme == MapTheme.Hospital)
            {
                if (kind == 0 || kind == 3)
                {
                    c.Rect(3, 5, 4, 7, ink); c.Rect(w - 7, 5, 4, 7, ink); c.Rect(3, h - 12, 4, 7, ink); c.Rect(w - 7, h - 12, 4, 7, ink);
                    c.Panel(6, 4, w - 12, h - 8, ink, metal); c.Panel(9, 10, w - 18, h - 20, ink, Hex(kind == 0 ? "B5C9C4" : "4B8E8B")); c.Rect(11, h - 21, w - 22, 9, Hex("D8DDD0")); c.Rect(9, 25, w - 18, 3, metal);
                    c.Rect(15, 17, 7, 3, Hex("882D3B")); c.Rect(18, 15, 3, 7, Hex("882D3B"));
                }
                else if (kind == 2) { c.Panel(2, 5, w - 4, h - 10, ink, metal); c.Rect(5, 8, w - 10, h - 16, Hex("CFD8CC")); for (var x = 8; x < w - 10; x += 15) { c.Panel(x, 11, 10, 10, ink, Hex("33515A")); c.Rect(x + 3, 14, 3, 4, accent); } }
                else { c.Panel(5, 5, w - 10, h - 10, ink, kind == 4 ? Hex("3F7280") : kind == 5 ? Hex("AA795A") : Hex("AABAB5")); c.Rect(8, h / 2, w - 16, 2, ink); if (kind != 4) { c.Rect(14, 10, 4, 13, Hex("B34450")); c.Rect(10, 14, 12, 4, Hex("B34450")); } else { c.Rect(2, 7, 3, 16, metal); c.Rect(w - 5, 7, 3, 16, metal); } if (kind == 5) { c.Rect(6, 2, 4, 4, ink); c.Rect(22, 2, 4, 4, ink); c.Rect(3, 26, 26, 2, metal); } }
            }
            else
            {
                var olive = Hex("68734B");
                if (kind == 3) { c.Panel(4, 4, w - 8, h - 8, ink, Hex("5B5B46")); c.Panel(10, 10, w - 20, h - 20, ink, Hex("2A4850")); c.Rect(6, h - 11, w - 12, 4, accent); c.Rect(w / 2 - 2, 12, 4, h - 24, metal); }
                else if (kind == 2) { c.Rect(2, 12, w - 4, 8, ink); for (var x = 5; x < w - 3; x += 6) c.Rect(x, 11, 2, 12, metal); c.Rect(2, 14, w - 4, 2, accent); }
                else if (kind == 5) { c.Panel(3, 5, w - 6, h - 10, ink, olive); c.Panel(8, 13, 14, 10, ink, Hex("244A42")); c.Rect(12, 16, 8, 2, accent); c.Rect(24, 6, 2, 22, metal); }
                else if (kind == 4) { c.Panel(3, 4, 18, 19, ink, olive); c.Panel(12, 13, 17, 15, ink, Hex("87905E")); c.Rect(6, 10, 11, 3, accent); c.Rect(16, 19, 9, 3, accent); }
                else { c.Panel(3, 4, w - 6, h - 8, ink, olive); for (var x = 7; x < w - 5; x += 8) c.Rect(x, 7, 2, h - 14, Color.Lerp(olive, ink, 0.3f)); c.Rect(6, h - 9, w - 12, 3, accent); c.Rect(w / 2 - 2, 9, 4, h - 18, metal); }
            }
            return c;
        }
        private static Sprite SpriteAsset(string path, Canvas canvas)
        {
            if (!File.Exists(path))
            {
                var texture = new Texture2D(canvas.Width, canvas.Height, TextureFormat.RGBA32, false); texture.SetPixels(canvas.Pixels); texture.Apply(); File.WriteAllBytes(path, texture.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(texture);
                AssetDatabase.ImportAsset(path); var importer = (TextureImporter)AssetImporter.GetAtPath(path); importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single; importer.spritePixelsPerUnit = 32; importer.filterMode = FilterMode.Point; importer.mipmapEnabled = false; importer.textureCompression = TextureImporterCompression.Uncompressed; importer.wrapMode = TextureWrapMode.Clamp; importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path) ?? throw new InvalidOperationException("Preserved invalid sprite: " + path);
        }
        private sealed class Canvas
        {
            public readonly int Width, Height; public readonly Color[] Pixels;
            public Canvas(int width, int height) { Width = width; Height = height; Pixels = new Color[width * height]; }
            public void Rect(int x, int y, int width, int height, Color color) { for (var py = Math.Max(0, y); py < Math.Min(Height, y + height); py++) for (var px = Math.Max(0, x); px < Math.Min(Width, x + width); px++) Pixels[py * Width + px] = color; }
            public void Panel(int x, int y, int width, int height, Color edge, Color fill) { Rect(x, y, width, height, edge); Rect(x + 2, y + 2, width - 4, height - 4, fill); Rect(x + 2, y + height - 3, width - 4, 1, Color.Lerp(fill, Color.white, 0.2f)); }
            public void Noise(Color basis, int seed) { for (var i = 0; i < Pixels.Length; i++) { var hash = unchecked((uint)(i * 1103515245 + seed * 12345)); Pixels[i] = Color.Lerp(basis, hash % 2 == 0 ? Color.white : Color.black, (hash % 13) / 400f); } }
        }
    }
}
