using UnityEngine;
using ZombieSurvival.Maps;

namespace ZombieSurvival.Presentation
{
    // A continuous world-space painting avoids a repeating square asphalt tile.
    // Presentation only: the existing tilemap remains the source of all collision.
    public sealed class CityStreetSurface : MonoBehaviour
    {
        private Texture2D texture;
        private Sprite sprite;
        public const int PixelsPerCell = 32;

        public void Build(MapDescription map, Material material)
        {
            var width = map.width * PixelsPerCell;
            var height = map.height * PixelsPerCell;
            var pixels = new Color32[width * height];
            var asphalt = IllustratedArt.Hex(0x424B4D);
            var stone = IllustratedArt.Hex(0xA69C86);
            var dark = IllustratedArt.Hex(0x283335);
            var light = IllustratedArt.Hex(0xC5BDA5);
            var halfX = MapPlacementRules.RoadHalf(map.width) + 0.5f;
            var halfY = MapPlacementRules.RoadHalf(map.height) + 0.5f;
            // Classify once per cell, never search rooms inside the pixel loop.
            var exterior = new bool[map.width * map.height];
            var occupied = new bool[exterior.Length];
            foreach (var prop in map.props)
                for (var y = prop.y; y < prop.y + prop.height; y++) for (var x = prop.x; x < prop.x + prop.width; x++)
                    occupied[y * map.width + x] = true;
            for (var y = 0; y < map.height; y++) for (var x = 0; x < map.width; x++)
            {
                var inside = false;
                foreach (var room in map.rooms) if (room.Contains(x, y)) { inside = true; break; }
                exterior[y * map.width + x] = !inside && (map.Open(x, y) || occupied[y * map.width + x]);
            }
            for (var py = 0; py < height; py++) for (var px = 0; px < width; px++)
            {
                if (!exterior[py / PixelsPerCell * map.width + px / PixelsPerCell]) continue;
                var x = (px + 0.5f) / PixelsPerCell;
                var y = (py + 0.5f) / PixelsPerCell;
                var dx = Mathf.Min(Mathf.Abs(x - (map.width / 3 + 0.5f)), Mathf.Abs(x - (map.width * 2 / 3 + 0.5f))) - halfX;
                var dy = Mathf.Min(Mathf.Abs(y - (map.height / 3 + 0.5f)), Mathf.Abs(y - (map.height * 2 / 3 + 0.5f))) - halfY;
                var edge = Mathf.Min(dx, dy);
                var grain = Hash(px, py, map.seed) - 0.5f;
                var wash = Mathf.PerlinNoise(x * 0.21f + 91, y * 0.21f + 17) - 0.5f;
                var brush = Mathf.PerlinNoise(x * 1.7f + 4, y * 1.7f + 31) - 0.5f;
                Color color;
                if (edge < 0)
                {
                    color = asphalt * (1 + wash * 0.27f + brush * 0.075f + grain * 0.09f);
                    // Soft grime in the gutter, with a narrow joint at the kerb.
                    color = Color.Lerp(color, dark, Mathf.Clamp01((edge + 0.38f) / 0.38f) * 0.65f);
                    // Aggregate catches light without becoming a high contrast noise field.
                    if (grain > 0.47f) color = Color.Lerp(color, light, 0.12f);
                }
                else
                {
                    var row = Mathf.FloorToInt(y / 0.9f);
                    var sx = x + (row % 2 == 0 ? 0 : 0.7f);
                    var column = Mathf.FloorToInt(sx / 1.4f);
                    var ux = Mathf.Repeat(sx, 1.4f); var uy = Mathf.Repeat(y, 0.9f);
                    var joint = Mathf.Min(ux, 1.4f - ux, uy, 0.9f - uy);
                    var slab = Hash(column, row, map.seed) - 0.5f;
                    color = stone * (1 + slab * 0.13f + wash * 0.12f + brush * 0.055f + grain * 0.045f);
                    color = Color.Lerp(dark, color, Mathf.SmoothStep(0.35f, 1, joint / 0.045f));
                    if (joint > 0.03f && (ux < 0.07f || uy > 0.84f)) color = Color.Lerp(color, light, 0.32f);
                    if (edge < 0.22f)
                    {
                        var along = dx < dy ? y : x;
                        var seam = Mathf.Repeat(along, 1.25f) < 0.035f;
                        color = seam ? Color.Lerp(dark, stone, 0.4f) : Color.Lerp(stone, light, 0.58f + brush * 0.18f);
                        if (edge < 0.065f) color = Color.Lerp(color, dark, 0.60f);
                    }
                    else if (edge < 0.28f) color = Color.Lerp(color, dark, 0.26f);
                }
                color.a = 1;
                pixels[py * width + px] = color;
            }
            texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            { name = "Continuous city asphalt and stone", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
            texture.SetPixels32(pixels); texture.Apply(false, true);
            sprite = Sprite.Create(texture, new Rect(0, 0, width, height), Vector2.zero, PixelsPerCell, 0, SpriteMeshType.FullRect);
            sprite.name = "Painted streets, gutters and kerbstones"; sprite.hideFlags = HideFlags.DontSave;
            var renderer = gameObject.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite; renderer.sharedMaterial = material; renderer.sortingOrder = -9;
        }

        private static float Hash(int x, int y, int seed)
        {
            var h = unchecked((uint)(x * 374761393 + y * 668265263 + seed));
            h = (h ^ (h >> 13)) * 1274126177u;
            return (h ^ (h >> 16)) / (float)uint.MaxValue;
        }
        private void OnDestroy()
        {
            if (sprite != null) { if (Application.isPlaying) Destroy(sprite); else DestroyImmediate(sprite); }
            if (texture != null) { if (Application.isPlaying) Destroy(texture); else DestroyImmediate(texture); }
        }
    }
}
