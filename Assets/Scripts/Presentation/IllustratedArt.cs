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
            for (var i = 0; i < 112 && healthy; i++)
            {
                var key = i < 96 ? FloorKey(theme, i / 16, i % 16) : 1000 + (int)theme * 100 + i - 96;
                healthy = tiles.TryGetValue(key, out var tile) && tile != null && tile.sprite != null && tileSprites.TryGetValue(key, out var sprite) && sprite != null;
            }
            if (healthy) return;
            // Rebuild source canvases together; a surviving packed atlas cannot be
            // used as the source texture of an individual tile when repacking.
            for (var i = 0; i < 112; i++)
            {
                var key = i < 96 ? FloorKey(theme, i / 16, i % 16) : 1000 + (int)theme * 100 + i - 96;
                tiles.Remove(key); tileSprites.Remove(key);
            }
            var bank = new Tile[112]; var sources = new Texture2D[112];
            for (var i = 0; i < bank.Length; i++) { bank[i] = i < 96 ? Floor(theme, i / 16, i % 4, i % 16 / 4) : Wall(theme, i - 96); sources[i] = bank[i].sprite.texture; }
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
                var key = i < 96 ? FloorKey(theme, i / 16, i % 16) : 1000 + (int)theme * 100 + i - 96;
                tileSprites[key] = bank[i].sprite;
                // Walls use Tile.ColliderType.Grid; sprites need no custom physics outline.
                if (Application.isPlaying) { Object.Destroy(previous); Object.Destroy(sources[i]); }
                else { Object.DestroyImmediate(previous); Object.DestroyImmediate(sources[i]); }
            }
            // TilemapCollider2D may inspect sprite pixels while cooking in a standalone
            // player, including the Null graphics device used by network fixtures.
            atlas.Apply(false, false); atlases[theme] = atlas;
        }

        private static int FloorKey(MapTheme theme, int surface, int phase) => (int)theme * 10000 + surface * 16 + phase;
        public static Tile Floor(MapTheme theme, int surface, int cellX = 0, int cellY = 0)
        {
            var phaseX = ((cellX % 4) + 4) % 4; var phaseY = ((cellY % 4) + 4) % 4;
            var key = FloorKey(theme, surface, phaseX + phaseY * 4);
            if (tiles.TryGetValue(key, out var cached) && cached != null && cached.sprite != null) return cached;
            var exterior = theme == MapTheme.City ? Hex(0x30393B) : theme == MapTheme.Hospital ? Hex(0xB4C0B7) : Hex(0x726952);
            var interior = theme == MapTheme.City ? surface == 2 ? Hex(0x816D54) : surface == 3 ? Hex(0x6B7772) : Hex(0x5F6260) : theme == MapTheme.Hospital ? surface == 2 ? Hex(0x93B5AA) : surface == 3 ? Hex(0x577F7C) : Hex(0xB1A791) : surface == 2 ? Hex(0x6C6250) : surface == 3 ? Hex(0x565D5A) : Hex(0x465657);
            var basis = surface >= 2 ? interior : surface == 1 ? theme == MapTheme.City ? Hex(0x8B8D7D) : theme == MapTheme.Military ? Hex(0x777A6A) : exterior : exterior;
            var c = new Canvas(64, 64);
            if (PaintedWorldArt.HasMaterials)
            {
                c.Fill((x, y) => PaintedWorldArt.Material(theme, Mathf.Min(surface, 4), (phaseX + (x + 0.5f) / 64f) / 4f, (phaseY + (y + 0.5f) / 64f) / 4f));
                var painted = Tile(c.Sprite("Painted " + theme + " material " + surface + " phase " + (phaseX + phaseY * 4), 64, true), false);
                tileSprites[key] = painted.sprite; return tiles[key] = painted;
            }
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
            var paintedWall = PaintedWorldArt.HasMaterials;
            c.Fill((x, y) => paintedWall ? PaintedWorldArt.Material(theme, 5, (x + 0.5f) / 64f, (y + 0.5f) / 64f) : Color.Lerp(fill, Ink, 0.035f));
            if (!paintedWall && theme == MapTheme.City) for (var y = 0; y < 64; y += 16) { c.Box(0, y, 64, 1, Color.Lerp(fill, Ink, 0.2f)); c.Box(y % 32 == 0 ? 17 : 47, y, 1, 16, Color.Lerp(fill, Ink, 0.2f)); }
            if ((mask & 1) != 0) { c.Box(0, 61, 64, 3, Ink); c.Box(0, 58, 64, 3, Color.Lerp(fill, Color.white, 0.35f)); }
            if ((mask & 2) != 0) { c.Box(61, 0, 3, 64, Ink); c.Box(58, 0, 3, 64, Color.Lerp(fill, Ink, 0.2f)); }
            if ((mask & 4) != 0) { c.Box(0, 0, 64, 10, Ink); c.Box(0, 3, 64, 7, Color.Lerp(fill, Ink, 0.5f)); }
            if ((mask & 8) != 0) { c.Box(0, 0, 3, 64, Ink); c.Box(3, 0, 2, 64, Color.Lerp(fill, Color.white, 0.25f)); }
            var wall = Tile(c.Sprite("Illustrated wall " + mask, 64, true), true); tileSprites[key] = wall.sprite; return tiles[key] = wall;
        }

        public static Sprite Prop(MapTheme theme, int kind)
        {
            // City slot 3 is placed inside rooms: a complete building is not interior furniture.
            if (theme == MapTheme.City && kind == 3) return InteriorDebris();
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
            var c = new Canvas(192, 192);
            var wood = Hex(0x866344); var brass = Hex(0xC4A466); var steel = Hex(0x81918B);
            // Only a short contact shadow under the object: no surrounding colored disc.
            c.Round(24, 24, 148, 129, 8, new Color(0.06f, 0.07f, 0.06f, 0.28f));
            if (shop)
            {
                // Salvaged trader's counter, striped canvas and displayed equipment.
                c.Panel(24, 32, 144, 126, 5, wood);
                for (var x = 35; x < 165; x += 22) c.Box(x, 38, 2, 112, Hex(0x543F30));
                c.Panel(33, 54, 126, 66, 3, Hex(0x3E4B43));
                c.Panel(34, 127, 124, 38, 4, Hex(0xC2B28D));
                for (var x = 37; x < 153; x += 30)
                {
                    c.Box(x, 131, 14, 29, Hex(0x9A5845));
                    c.Round(x, 123, 14, 10, 3, Hex(0x754536));
                }
                c.Box(39, 162, 114, 2, Hex(0xDED0AA));
                c.Panel(28, 42, 8, 90, 2, Hex(0x645A43)); c.Panel(156, 42, 8, 90, 2, Hex(0x645A43));
                // Rifle across the felt worktop, knife, medical pouch and spare magazine.
                c.Limb(49, 96, 123, 96, 5, Ink); c.Limb(78, 97, 135, 97, 2, steel);
                c.Panel(48, 89, 26, 12, 2, wood); c.Panel(82, 83, 9, 15, 2, Hex(0x53615D));
                c.Limb(48, 67, 74, 67, 3, brass); c.Limb(75, 67, 96, 67, 3, steel);
                c.Panel(118, 64, 28, 22, 4, Hex(0x78836A)); c.Box(130, 68, 4, 14, Hex(0xD1CCAF)); c.Box(125, 73, 14, 4, Hex(0xD1CCAF));
                c.Panel(24, 31, 144, 14, 3, Hex(0x5E4937));
                c.Ellipse(111, 44, 9, 9, Ink); c.Ellipse(111, 45, 7, 7, brass); c.Ellipse(111, 45, 4, 4, Hex(0xDCC58E));
            }
            else
            {
                // Open olive steel ammunition chest, hinged lid and cartridge trays.
                c.Panel(29, 120, 134, 43, 5, Hex(0x727A52));
                c.Panel(38, 128, 116, 26, 3, Hex(0x48523D));
                c.Panel(68, 160, 56, 11, 3, Hex(0x59634C)); c.Box(77, 162, 38, 5, Ink);
                c.Panel(24, 37, 144, 88, 6, Hex(0x68734D));
                c.Panel(33, 52, 126, 65, 3, Hex(0x303B32));
                foreach (var y in new[] { 57, 86 }) for (var x = 43; x <= 143; x += 20)
                {
                    c.Panel(x, y, 11, 23, 3, Hex(0x92753D));
                    c.Box(x + 2, y + 3, 3, 15, brass); c.Ellipse(x + 5.5f, y + 22, 4.5f, 6, Hex(0xB37A4B));
                    c.Box(x + 1, y + 1, 9, 3, Hex(0xD5BD83));
                }
                c.Panel(24, 32, 144, 21, 4, Hex(0x535F41));
                foreach (var x in new[] { 32, 151 }) c.Panel(x, 38, 8, 77, 2, steel);
                foreach (var x in new[] { 51, 132 }) c.Panel(x, 117, 10, 11, 2, Hex(0x9C9C7D));
                c.Panel(75, 34, 42, 12, 2, Ink); c.Box(80, 36, 32, 5, steel);
            }
            foreach (var x in new[] { 29, 163 }) foreach (var y in new[] { 39, 117 }) c.Ellipse(x, y, 2, 2, steel);
            c.Patina(shop ? 31u : 71u);
            return sprites[key] = c.Sprite(shop ? "Salvaged trader counter" : "Open ammunition chest", 120);
        }

        private static Sprite InteriorDebris()
        {
            const int key = 2303;
            if (sprites.TryGetValue(key, out var cached) && cached != null) return cached;
            var c = new Canvas(256, 256); var wood = Hex(0x796149); var cloth = Hex(0x606B5A);
            c.Round(12, 14, 233, 222, 8, new Color(0.04f, 0.05f, 0.04f, 0.24f));
            // Broken shelving and a battered sofa cover the existing four-cell obstacle.
            c.Panel(16, 136, 224, 102, 4, wood);
            foreach (var x in new[] { 24, 88, 158, 228 }) c.Box(x, 143, 4, 86, Hex(0x423D30));
            c.Box(23, 182, 208, 6, Hex(0xAA8A5E));
            for (var x = 29; x < 220; x += 18) c.Panel(x, 192, 11, 31 - x % 9, 1, x % 3 == 0 ? cloth : Hex(0xA17D53));
            c.Panel(20, 20, 213, 106, 12, Hex(0x424B40));
            c.Panel(32, 34, 78, 71, 8, cloth); c.Panel(118, 34, 78, 71, 8, Hex(0x70735B));
            c.Panel(22, 26, 17, 91, 5, Hex(0x838068)); c.Panel(202, 26, 20, 91, 5, Hex(0x77785E));
            c.Limb(126, 45, 161, 67, 3, Ink); c.Limb(156, 65, 174, 60, 2, Hex(0xA59670));
            c.Limb(38, 145, 146, 132, 7, Ink); c.Limb(38, 146, 146, 133, 4, Hex(0xA4885D));
            c.Panel(175, 143, 43, 28, 3, Hex(0x948D73));
            c.Patina(107);
            return sprites[key] = c.Sprite("Ruined interior furniture", 64);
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

        internal sealed class Canvas
        {
            private readonly int width, height; private readonly Color[] pixels;
            public Canvas(int w, int h) { width = w; height = h; pixels = new Color[w * h]; }
            public void Patina(uint seed)
            {
                for (var y = 0; y < height; y++) for (var x = 0; x < width; x++)
                {
                    var i = y * width + x; var color = pixels[i]; if (color.a < 0.95f) continue;
                    var hash = unchecked((uint)(x * 73856093 ^ y * 19349663) ^ seed);
                    var shade = 0.96f + hash % 11 * 0.006f + (Mathf.PerlinNoise(x * 0.06f, y * 0.06f) - 0.5f) * 0.12f;
                    color.r *= shade; color.g *= shade; color.b *= shade; pixels[i] = color;
                }
            }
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
            public void Polygon(Vector2[] outline, Color color)
            {
                var min=outline[0];var max=min;
                foreach(var p in outline){min=Vector2.Min(min,p);max=Vector2.Max(max,p);}
                Shape(min.x,min.y,max.x,max.y,color,(x,y)=>
                {
                    var point=new Vector2(x,y);var inside=false;var distance=float.MaxValue;
                    for(var i=0;i<outline.Length;i++)
                    {
                        var a=outline[i];var b=outline[(i+1)%outline.Length];var delta=b-a;
                        distance=Mathf.Min(distance,Vector2.Distance(point,a+delta*Mathf.Clamp01(Vector2.Dot(point-a,delta)/Mathf.Max(0.001f,delta.sqrMagnitude))));
                        if((a.y>y)!=(b.y>y)&&x<(b.x-a.x)*(y-a.y)/(b.y-a.y)+a.x)inside=!inside;
                    }
                    return inside?-distance:distance;
                });
            }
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
