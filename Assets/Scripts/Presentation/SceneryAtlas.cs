using UnityEngine;
using ZombieSurvival.Maps;
namespace ZombieSurvival.Presentation
{
    public static class SceneryAtlas
    {
        private static readonly Sprite[] sprites = new Sprite[18];
        private static Texture2D atlas;
        [System.Serializable] public sealed class Region { public int x, y, width, height; }
        [System.Serializable] public sealed class RegionSet { public int width, height; public Region[] regions; }
        private static RegionSet regions;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetCache() { System.Array.Clear(sprites, 0, sprites.Length); atlas = null; regions = null; }
        public static Rect Cell(int width, int height, int index)
        {
            var x = Mathf.FloorToInt(index % 6 * width / 6f); var right = Mathf.FloorToInt((index % 6 + 1) * width / 6f);
            var y = Mathf.FloorToInt((2 - index / 6) * height / 3f); var top = Mathf.FloorToInt((3 - index / 6) * height / 3f);
            return new Rect(x, y, right - x, top - y);
        }
        public static Sprite Get(MapTheme theme, int kind)
        {
            if (kind < 0 || kind > 5) return null;
            var index = (int)theme * 6 + kind;
            if (sprites[index] != null) return sprites[index];
            if (atlas == null) atlas = Resources.Load<Texture2D>("WorldSceneryAtlas");
            if (atlas == null) return null;
            var w = atlas.width / 6f; var h = atlas.height / 3f;
            if (regions == null)
            {
                var metadata = Resources.Load<TextAsset>("WorldSceneryBounds");
                if (metadata != null) regions = JsonUtility.FromJson<RegionSet>(metadata.text.TrimStart('\uFEFF'));
            }
            var rect = Cell(atlas.width, atlas.height, index);
            if (regions?.regions?.Length == 18 && regions.width == atlas.width && regions.height == atlas.height)
            {
                var region = regions.regions[index];
                if (region != null && region.width > 0 && region.height > 0 && region.x >= rect.x && region.y >= rect.y && region.x + region.width <= rect.xMax && region.y + region.height <= rect.yMax)
                    rect = new Rect(region.x, region.y, region.width, region.height);
            }
            var sprite = Sprite.Create(atlas, rect, Vector2.one * 0.5f, w, 0, SpriteMeshType.FullRect);
            sprite.name = theme + " painted scenery " + kind; sprite.hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;
            return sprites[index] = sprite;
        }
        public static string Name(MapTheme theme, int kind)
        {
            var names = theme == MapTheme.City ? new[] { "Coche calcinado", "Autobus abandonado", "Camion accidentado", "Mobiliario y escombros interiores", "Marquesina destrozada", "Barricada urbana" }
                : theme == MapTheme.Hospital ? new[] { "Cama y monitor", "Mesa de quirofano", "Escaner medico", "Recepcion", "Ambulancia", "Armario de farmacia" }
                : new[] { "Tanque abandonado", "Torre de guardia", "Puesto de sacos", "Tienda de suministros", "Vehiculo blindado", "Cajas de municion" };
            return names[kind];
        }
    }
}
