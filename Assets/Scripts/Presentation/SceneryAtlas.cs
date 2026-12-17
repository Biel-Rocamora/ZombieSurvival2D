using UnityEngine;
using ZombieSurvival.Maps;
namespace ZombieSurvival.Presentation
{
    public static class SceneryAtlas
    {
        private static readonly Sprite[] sprites = new Sprite[18];
        private static Texture2D atlas;
        public static Sprite Get(MapTheme theme, int kind)
        {
            if (kind < 0 || kind > 5) return null;
            var index = (int)theme * 6 + kind;
            if (sprites[index] != null) return sprites[index];
            if (atlas == null) atlas = Resources.Load<Texture2D>("WorldSceneryAtlas");
            if (atlas == null) return null;
            var w = atlas.width / 6f; var h = atlas.height / 3f;
            var sprite = Sprite.Create(atlas, new Rect(kind * w, (2 - (int)theme) * h, w, h), Vector2.one * 0.5f, w, 0, SpriteMeshType.FullRect);
            sprite.name = theme + " painted scenery " + kind; sprite.hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;
            return sprites[index] = sprite;
        }
        public static string Name(MapTheme theme, int kind)
        {
            var names = theme == MapTheme.City ? new[] { "Coche calcinado", "Autobus abandonado", "Camion accidentado", "Edificio derrumbado", "Marquesina destrozada", "Barricada urbana" }
                : theme == MapTheme.Hospital ? new[] { "Cama y monitor", "Mesa de quirofano", "Escaner medico", "Recepcion", "Ambulancia", "Armario de farmacia" }
                : new[] { "Tanque abandonado", "Torre de guardia", "Puesto de sacos", "Tienda de suministros", "Vehiculo blindado", "Cajas de municion" };
            return names[kind];
        }
    }
}
