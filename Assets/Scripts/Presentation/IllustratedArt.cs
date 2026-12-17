using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using ZombieSurvival.Maps;

namespace ZombieSurvival.Presentation
{
    // Original, resolution-independent shapes rasterized once, then shared by all actors/maps.
    // No colliders or gameplay dimensions are changed by the presentation layer.
    public static class IllustratedArt
    {
        private static readonly Dictionary<int, Tile> tiles = new Dictionary<int, Tile>();
        // Keep managed Sprite references as well as native Tile.sprite fields:
        // UnloadUnusedAssets must see even the currently unused wall variants.
        private static readonly Dictionary<int, Sprite> tileSprites = new Dictionary<int, Sprite>();
        private static readonly Dictionary<int, Sprite> sprites = new Dictionary<int, Sprite>();
        private static readonly Dictionary<MapTheme, Texture2D> atlases = new Dictionary<MapTheme, Texture2D>();
        private static readonly Color Ink = Hex(0x18272D), Skin = Hex(0xE2B18A);
        private const HideFlags RuntimeAssetFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;
        public const int FramesPerPose = 8;
        public static void WarmActors()
        {
            foreach (var zombie in new[] { false, true })
                foreach (ActorPose pose in System.Enum.GetValues(typeof(ActorPose)))
                    for (var frame = 0; frame < (pose == ActorPose.Walk || pose == ActorPose.Run ? FramesPerPose : 1); frame++) Actor(zombie, pose, frame);
        }
        public static Color Hex(uint rgb) => new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f);
        public static void PrepareTiles(MapTheme theme)
        {
            var healthy = atlases.TryGetValue(theme, out var cached) && cached != null;
            for (var i = 0; i < 22 && healthy; i++)
            {
                var key = i < 6 ? (int)theme * 100 + i : 1000 + (int)theme * 100 + i - 6;
                healthy = tiles.TryGetValue(key, out var tile) && tile != null && tile.sprite != null && tileSprites.TryGetValue(key, out var sprite) && sprite != null;
            }
            if (healthy) return;
            // Rebuild source canvases together; a surviving packed atlas cannot be
            // used as the source texture of an individual tile when repacking.
            for (var i = 0; i < 22; i++)
            {
                var key = i < 6 ? (int)theme * 100 + i : 1000 + (int)theme * 100 + i - 6;
                tiles.Remove(key); tileSprites.Remove(key);
            }
            var bank = new Tile[22]; var sources = new Texture2D[22];
            for (var i = 0; i < bank.Length; i++) { bank[i] = i < 6 ? Floor(theme, i) : Wall(theme, i - 6); sources[i] = bank[i].sprite.texture; }
            var atlas = new Texture2D(2, 2, TextureFormat.RGBA32, false) { name = "Illustrated " + theme + " tile atlas", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = RuntimeAssetFlags };
            var regions = atlas.PackTextures(sources, 2, 1024, false);
            // Extrude one texel into atlas padding to prevent dark grid seams
            // when bilinear filtering samples the edge of adjacent floor tiles.
            var original = atlas.GetPixels32(); var padded = (Color32[])original.Clone();
            foreach (var region in regions)
            {
                var left = Mathf.RoundToInt(region.x * atlas.width); var bottom = Mathf.RoundToInt(region.y * atlas.height);
                var width = Mathf.RoundToInt(region.width * atlas.width); var height = Mathf.RoundToInt(region.height * atlas.height);
                for (var y = bottom - 1; y <= bottom + height; y++) for (var x = left - 1; x <= left + width; x++)
                {
                    if (x < 0 || y < 0 || x >= atlas.width || y >= atlas.height) continue;
                    var sx = Mathf.Clamp(x, left, left + width - 1); var sy = Mathf.Clamp(y, bottom, bottom + height - 1);
                    padded[y * atlas.width + x] = original[sy * atlas.width + sx];
                }
            }
            atlas.SetPixels32(padded); atlas.Apply(false, false);
            for (var i = 0; i < bank.Length; i++)
            {
                var previous = bank[i].sprite; var uv = regions[i];
                bank[i].sprite = Sprite.Create(atlas, new Rect(uv.x * atlas.width, uv.y * atlas.height, uv.width * atlas.width, uv.height * atlas.height), Vector2.one * 0.5f, uv.width * atlas.width, 0, SpriteMeshType.FullRect);
                bank[i].sprite.name = previous.name; bank[i].sprite.hideFlags = RuntimeAssetFlags;
                var key = i < 6 ? (int)theme * 100 + i : 1000 + (int)theme * 100 + i - 6;
                tileSprites[key] = bank[i].sprite;
                bank[i].sprite.OverridePhysicsOutline(new List<Vector2[]> { new[] { new Vector2(-0.5f, -0.5f), new Vector2(-0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, -0.5f) } });
                if (Application.isPlaying) { Object.Destroy(previous); Object.Destroy(sources[i]); }
                else { Object.DestroyImmediate(previous); Object.DestroyImmediate(sources[i]); }
            }
            // TilemapCollider2D may inspect sprite pixels while cooking in a standalone
            // player, including the Null graphics device used by network fixtures.
            atlas.Apply(false, false); atlases[theme] = atlas;
        }

        public static Tile Floor(MapTheme theme, int surface)
        {
            var key = (int)theme * 100 + surface;
            if (tiles.TryGetValue(key, out var cached) && cached != null && cached.sprite != null) return cached;
            var exterior = theme == MapTheme.City ? Hex(0x30393B) : theme == MapTheme.Hospital ? Hex(0xB4C0B7) : Hex(0x726952);
            var interior = theme == MapTheme.City ? surface == 2 ? Hex(0x816D54) : surface == 3 ? Hex(0x6B7772) : Hex(0x5F6260) : theme == MapTheme.Hospital ? surface == 2 ? Hex(0x93B5AA) : surface == 3 ? Hex(0x577F7C) : Hex(0xB1A791) : surface == 2 ? Hex(0x6C6250) : surface == 3 ? Hex(0x565D5A) : Hex(0x465657);
            var basis = surface >= 2 ? interior : surface == 1 ? theme == MapTheme.City ? Hex(0x8B8D7D) : theme == MapTheme.Military ? Hex(0x777A6A) : exterior : exterior;
            var c = new Canvas(64, 64);
            c.Fill((x, y) => { var hash = unchecked((uint)((int)x * 73856093 ^ (int)y * 19349663)); return Color.Lerp(basis, hash % 2 == 0 ? Color.white : Color.black, (hash % 23) / 650f); });
            if (theme == MapTheme.Hospital || theme == MapTheme.City && surface == 1)
            {
                for (var n = 0; n < 64; n += 32) { c.Box(n, 0, 0.7f, 64, Color.Lerp(basis, Ink, 0.22f)); c.Box(0, n, 64, 0.7f, Color.Lerp(basis, Ink, 0.22f)); }
                if (theme == MapTheme.Hospital && surface == 3) c.Box(1, 1, 30, 30, Color.Lerp(basis, Ink, 0.09f));
            }
            if (theme == MapTheme.City && surface == 2 || theme == MapTheme.Military && surface == 2)
                for (var n = 0; n < 64; n += 16) { c.Box(0, n, 64, 0.8f, Color.Lerp(basis, Ink, 0.35f)); c.Box(n % 32 == 0 ? 20 : 49, n, 1, 16, Color.Lerp(basis, Ink, 0.25f)); }
            var floor = Tile(c.Sprite("Illustrated floor", 64, true), false); tileSprites[key] = floor.sprite; return tiles[key] = floor;
        }

        // Mask: exposed north/east/south/west. Interior wall cells have no seams.
        public static Tile Wall(MapTheme theme, int mask)
        {
            var key = 1000 + (int)theme * 100 + mask;
            if (tiles.TryGetValue(key, out var cached) && cached != null && cached.sprite != null) return cached;
            var fill = theme == MapTheme.City ? Hex(0x645A4E) : theme == MapTheme.Hospital ? Hex(0x52726F) : Hex(0x595F49);
            var c = new Canvas(64, 64);
            c.Fill((x, y) => Color.Lerp(fill, Ink, 0.035f));
            if (theme == MapTheme.City) for (var y = 0; y < 64; y += 16) { c.Box(0, y, 64, 1, Color.Lerp(fill, Ink, 0.2f)); c.Box(y % 32 == 0 ? 17 : 47, y, 1, 16, Color.Lerp(fill, Ink, 0.2f)); }
            if ((mask & 1) != 0) { c.Box(0, 61, 64, 3, Ink); c.Box(0, 58, 64, 3, Color.Lerp(fill, Color.white, 0.35f)); }
            if ((mask & 2) != 0) { c.Box(61, 0, 3, 64, Ink); c.Box(58, 0, 3, 64, Color.Lerp(fill, Ink, 0.2f)); }
            if ((mask & 4) != 0) { c.Box(0, 0, 64, 10, Ink); c.Box(0, 3, 64, 7, Color.Lerp(fill, Ink, 0.5f)); }
            if ((mask & 8) != 0) { c.Box(0, 0, 3, 64, Ink); c.Box(3, 0, 2, 64, Color.Lerp(fill, Color.white, 0.25f)); }
            var wall = Tile(c.Sprite("Illustrated wall " + mask, 64, true), true); tileSprites[key] = wall.sprite; return tiles[key] = wall;
        }

        public static Sprite Prop(MapTheme theme, int kind)
        {
            var painted = SceneryAtlas.Get(theme, kind); if (painted != null) return painted;
            var key = 2000 + (int)theme * 100 + kind;
            if (sprites.TryGetValue(key, out var cached) && cached != null) return cached;
            var size = MapLayoutGenerator.PropSize(theme, kind); var w = size.x * 64; var h = size.y * 64;
            var c = new Canvas(w, h); var metal = Hex(0x687E80); var light = Hex(0xCED4BC);
            c.Round(5, 3, w - 9, h - 9, 8, new Color(0, 0, 0, 0.3f));
            if (theme == MapTheme.City && (kind == 0 || kind == 3))
            {
                var paint = kind == 0 ? Hex(0xAF655B) : Hex(0x695951);
                c.Round(18, 3, 23, h - 6, 5, Ink); c.Round(w - 41, 3, 23, h - 6, 5, Ink);
                c.Panel(6, 10, w - 12, h - 20, 12, paint);
                c.Panel(w * 0.35f, 16, w * 0.36f, h - 32, 7, Hex(0x385961));
                c.Box(w * 0.48f, 19, 3, h - 38, metal);
                c.Round(8, 15, 5, 11, 2, Hex(0xF5D99A)); c.Round(8, h - 26, 5, 11, 2, Hex(0xF5D99A));
                c.Round(w - 13, 16, 5, 10, 2, Hex(0xC05C53)); c.Round(w - 13, h - 26, 5, 10, 2, Hex(0xC05C53));
            }
            else if (theme == MapTheme.Hospital && (kind == 0 || kind == 3))
            {
                c.Panel(7, 8, w - 14, h - 16, 7, metal); c.Panel(12, 14, w - 24, h - 28, 8, light);
                c.Round(16, h - 34, w - 32, 17, 5, Hex(0xE1DDC7));
                c.Round(15, 18, w - 30, h - 54, 6, Hex(0x5D9690));
            }
            else
            {
                var basis = theme == MapTheme.City ? kind == 1 ? Hex(0xA67F56) : Hex(0x547F75) : theme == MapTheme.Hospital ? metal : Hex(0x7D8960);
                c.Panel(5, 8, w - 10, h - 16, 6, basis);
                for (var x = 14; x < w - 10; x += 22) c.Box(x, 14, 2, h - 28, Color.Lerp(basis, Ink, 0.3f));
                c.Box(10, h - 17, w - 20, 3, Color.Lerp(basis, light, 0.4f));
                if (theme == MapTheme.Hospital) { c.Box(w / 2f - 3, h / 2f - 12, 6, 24, Hex(0xB26559)); c.Box(w / 2f - 12, h / 2f - 3, 24, 6, Hex(0xB26559)); }
                else c.Panel(w / 2f - 6, h / 2f - 7, 12, 14, 2, light);
            }
            return sprites[key] = c.Sprite("Illustrated " + theme + " prop " + kind, 64);
        }

        public static Sprite Station(bool shop)
        {
            var key = shop ? 3000 : 3001;
            if (sprites.TryGetValue(key, out var cached) && cached != null) return cached;
            var c = new Canvas(128, 128); var accent = shop ? Hex(0xE6AE66) : Hex(0x81C4BD);
            c.Ellipse(64, 59, 57, 48, new Color(accent.r, accent.g, accent.b, 0.14f));
            c.Panel(22, 24, 84, 72, 10, accent); c.Panel(28, 30, 72, 57, 7, Hex(0x40585B));
            if (shop)
            {
                // Striped market canopy, counter and goods: identifiable without a word label.
                c.Panel(29, 68, 70, 27, 4, Hex(0xF1D9AB));
                for (var x = 30; x < 95; x += 22) c.Box(x, 70, 11, 23, Hex(0xCC7755));
                c.Box(30, 36, 5, 33, accent); c.Box(93, 36, 5, 33, accent);
                c.Panel(37, 39, 52, 16, 3, Hex(0x9C704A));
                c.Box(42, 56, 23, 5, Hex(0xDCE2CA)); c.Box(46, 49, 5, 10, Hex(0xDCE2CA));
                c.Box(74, 56, 6, 14, Hex(0xA6C2A3)); c.Box(70, 60, 14, 6, Hex(0xA6C2A3));
                c.Ellipse(84, 36, 8, 8, Hex(0xF1CC72)); c.Ellipse(84, 36, 4, 4, Hex(0xA7773C));
            }
            else
            {
                c.Box(30, 32, 5, 49, accent); c.Box(93, 32, 5, 49, accent);
                c.Panel(47, 91, 34, 9, 3, Hex(0x40585B));
                for (var x = 40; x < 90; x += 20) { c.Panel(x, 40, 13, 32, 3, Hex(0xD6B67E)); c.Ellipse(x + 6.5f, 74, 6, 9, Hex(0xE8D4A0)); c.Box(x + 1, 41, 11, 3, Hex(0x9D7849)); }
            }
            return sprites[key] = c.Sprite(shop ? "Illustrated shop" : "Illustrated ammo", 80);
        }

        public static Sprite Weapon(Weapons.WeaponData weapon)
        {
            var kind = weapon.IsMelee ? 0 : weapon.name == "M1911" ? 1 : weapon.name == "DesertEagle" ? 2 : weapon.name == "MP5" ? 3 : weapon.name == "Shotgun" ? 4 : weapon.name == "AK47" ? 5 : weapon.name == "Sniper" ? 6 : 7;
            var key = 4000 + kind; if (sprites.TryGetValue(key, out var cached) && cached != null) return cached;
            var c = new Canvas(64, 128); var steel = Hex(0x768B8C); var wood = Hex(0xAB8056);
            if (kind == 0)
            {
                c.Panel(25, 16, 14, 40, 4, wood); c.Panel(20, 54, 24, 6, 2, steel);
                c.Limb(32, 63, 32, 108, 8, Ink); c.Limb(32, 63, 32, 106, 5, Hex(0xDCE0CC)); c.Box(32, 63, 3, 43, steel);
            }
            else
            {
                var pistol = kind <= 2; var top = pistol ? 92 : 115;
                c.Panel(24, 19, 16, 37, 4, kind == 5 || kind == 4 ? wood : Hex(0x3B4D50));
                c.Panel(25, 50, 14, top - 50, 3, steel); c.Panel(20, 47, 24, pistol ? 40 : 47, 4, Hex(0x3B4D50));
                c.Box(23, 55, 3, pistol ? 28 : 35, Hex(0x96AAA6));
                if (!pistol) { c.Panel(22, 24, 20, 23, 2, wood); c.Box(28, 94, 8, 15, Hex(0xB4C0B4)); }
                if (kind == 6) c.Panel(28, 58, 8, 34, 3, Hex(0x233E41));
            }
            return sprites[key] = c.Sprite("Illustrated weapon " + weapon.name, 128);
        }

        public static Sprite Actor(bool zombie, ActorPose pose, int frame)
        {
            var key = 10000 + (zombie ? 1000 : 0) + (int)pose * FramesPerPose + frame;
            if (sprites.TryGetValue(key, out var cached) && cached != null) return cached;
            var c = new Canvas(128, 128); var skin = zombie ? Hex(0xA6B58A) : Skin;
            var stride = pose == ActorPose.Walk || pose == ActorPose.Run ? Mathf.Sin(frame * Mathf.PI / 4) * 8 : 0;
            if (pose == ActorPose.Dead)
            {
                c.Limb(28, 50, 93, 59, 18, Hex(0x65777C)); c.Ellipse(29, 59, 15, 13, Ink); c.Ellipse(29, 60, 12, 10, skin);
            }
            else
            {
                c.Limb(46, 35, 44, 21 + stride, 10, Ink); c.Limb(82, 35, 84, 21 - stride, 10, Ink);
                c.Limb(46, 35, 44, 23 + stride, 6, Hex(0x43535C)); c.Limb(82, 35, 84, 23 - stride, 6, Hex(0x43535C));
                c.Ellipse(64, 56, 32, 27, Ink); c.Ellipse(64, 58, 29, 25, zombie ? Hex(0xA7B39C) : Hex(0xE4E6DD));
                c.Round(47, 39, 34, 33, 6, Hex(0x53676B)); c.Box(51, 45, 26, 2, Hex(0x98A6A1));
                var reach = zombie ? 17 : pose == ActorPose.Reload ? 2 : 11;
                c.Limb(36, 57, 32 + stride * 0.2f, 67 + reach, 9, Ink); c.Limb(92, 57, 94, 67 + reach, 9, Ink);
                c.Limb(36, 58, 32 + stride * 0.2f, 67 + reach, 6, skin); c.Limb(92, 58, 94, 67 + reach, 6, skin);
                c.Ellipse(64, 84, 22, 23, Ink); c.Ellipse(64, 85, 19, 20, skin);
                c.Ellipse(64, 91, 20, 15, zombie ? Hex(0x526653) : Hex(0x39464A));
                c.Ellipse(61, 96, 13, 7, zombie ? Hex(0x6B7D60) : Hex(0x526266));
                if (zombie) { c.Ellipse(51, 79, 3, 2, Hex(0xF2A477)); c.Ellipse(77, 79, 3, 2, Hex(0xF2A477)); }
            }
            return sprites[key] = c.Sprite("Illustrated " + (zombie ? "zombie " : "player ") + pose + frame, 128);
        }

        private static Tile Tile(Sprite sprite, bool solid)
        {
            var tile = ScriptableObject.CreateInstance<Tile>(); tile.name = sprite.name; tile.hideFlags = RuntimeAssetFlags;
            tile.sprite = sprite; tile.color = Color.white; tile.transform = Matrix4x4.identity;
            tile.colliderType = solid ? UnityEngine.Tilemaps.Tile.ColliderType.Grid : UnityEngine.Tilemaps.Tile.ColliderType.None; return tile;
        }

        private sealed class Canvas
        {
            private readonly int width, height; private readonly Color[] pixels;
            public Canvas(int w, int h) { width = w; height = h; pixels = new Color[w * h]; }
            public void Fill(System.Func<float, float, Color> color) { for (var y = 0; y < height; y++) for (var x = 0; x < width; x++) pixels[y * width + x] = color(x, y); }
            private void Shape(float x0, float y0, float x1, float y1, Color color, System.Func<float, float, float> distance)
            {
                for (var y = Mathf.Max(0, Mathf.FloorToInt(y0 - 1)); y < Mathf.Min(height, Mathf.CeilToInt(y1 + 1)); y++)
                    for (var x = Mathf.Max(0, Mathf.FloorToInt(x0 - 1)); x < Mathf.Min(width, Mathf.CeilToInt(x1 + 1)); x++)
                    {
                        var alpha = Mathf.Clamp01(0.5f - distance(x + 0.5f, y + 0.5f)) * color.a; if (alpha <= 0) continue;
                        var old = pixels[y * width + x]; var a = alpha + old.a * (1 - alpha);
                        pixels[y * width + x] = new Color((color.r * alpha + old.r * old.a * (1 - alpha)) / a, (color.g * alpha + old.g * old.a * (1 - alpha)) / a, (color.b * alpha + old.b * old.a * (1 - alpha)) / a, a);
                    }
            }
            public void Box(float x, float y, float w, float h, Color color) => Round(x, y, w, h, 0, color);
            public void Round(float x, float y, float w, float h, float radius, Color color)
            {
                if (w <= 0 || h <= 0) return; var r = Mathf.Min(radius, Mathf.Min(w, h) / 2);
                Shape(x, y, x + w, y + h, color, (px, py) => { var q = new Vector2(Mathf.Abs(px - x - w / 2) - w / 2 + r, Mathf.Abs(py - y - h / 2) - h / 2 + r); return Vector2.Max(q, Vector2.zero).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0) - r; });
            }
            public void Panel(float x, float y, float w, float h, float r, Color color) { Round(x, y, w, h, r, Ink); Round(x + 2, y + 2, w - 4, h - 4, Mathf.Max(0, r - 2), color); }
            public void Ellipse(float x, float y, float rx, float ry, Color color) => Shape(x - rx, y - ry, x + rx, y + ry, color, (px, py) => (new Vector2((px - x) / rx, (py - y) / ry).magnitude - 1) * Mathf.Min(rx, ry));
            public void Limb(float ax, float ay, float bx, float by, float radius, Color color)
            {
                var a = new Vector2(ax, ay); var b = new Vector2(bx, by); var delta = b - a;
                Shape(Mathf.Min(ax, bx) - radius, Mathf.Min(ay, by) - radius, Mathf.Max(ax, bx) + radius, Mathf.Max(ay, by) + radius, color,
                    (x, y) => Vector2.Distance(new Vector2(x, y), a + delta * Mathf.Clamp01(Vector2.Dot(new Vector2(x, y) - a, delta) / Mathf.Max(0.001f, delta.sqrMagnitude))) - radius);
            }
            public Sprite Sprite(string name, float ppu, bool readable = false)
            {
                var texture = new Texture2D(width, height, TextureFormat.RGBA32, false) { name = name, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = RuntimeAssetFlags };
                texture.SetPixels(pixels); texture.Apply(false, !readable);
                var sprite = UnityEngine.Sprite.Create(texture, new Rect(0, 0, width, height), Vector2.one * 0.5f, ppu, 0, SpriteMeshType.FullRect);
                sprite.name = name; sprite.hideFlags = RuntimeAssetFlags; return sprite;
            }
        }
    }
}
