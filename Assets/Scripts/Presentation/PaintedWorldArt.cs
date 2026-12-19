using UnityEngine;
using ZombieSurvival.Maps;
using ZombieSurvival.Zombies;
namespace ZombieSurvival.Presentation
{
    // Imported original paintings; visual resources never decide collision or network state.
    public static class PaintedWorldArt
    {
        private static Texture2D actors, terrain;
        private static Color32[] materialPixels;
        private static readonly Sprite[] frames = new Sprite[16];
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() { actors = null; terrain = null; materialPixels = null; System.Array.Clear(frames, 0, frames.Length); }
        public static Sprite Actor(bool infected, ActorPose pose, int frame, ZombieKind kind = ZombieKind.Normal)
        {
            if (actors == null) actors = Resources.Load<Texture2D>("PaintedActors");
            if (actors == null) return null;
            var row = !infected ? 0 : kind == ZombieKind.Tank || kind == ZombieKind.Boss ? 3 : kind == ZombieKind.Explosive || kind == ZombieKind.Toxic ? 2 : 1;
            var moving = pose == ActorPose.Walk || pose == ActorPose.Run;
            var column = moving ? frame / 2 % 4 : 1;
            var index = row * 4 + column;
            if (frames[index] != null) return frames[index];
            var left = Mathf.FloorToInt(column * actors.width / 4f); var right = Mathf.FloorToInt((column + 1) * actors.width / 4f);
            var bottom = Mathf.FloorToInt((3 - row) * actors.height / 4f); var top = Mathf.FloorToInt((4 - row) * actors.height / 4f);
            var sprite = Sprite.Create(actors, new Rect(left, bottom, right - left, top - bottom), Vector2.one * 0.5f, (right - left) / 1.35f, 0, SpriteMeshType.FullRect);
            sprite.name = "Painted " + (infected ? kind.ToString() : "survivor") + " stride " + column;
            sprite.hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;
            return frames[index] = sprite;
        }
        public static bool HasMaterials
        {
            get
            {
                if (terrain == null) terrain = Resources.Load<Texture2D>("PaintedTerrain");
                if (terrain == null) return false;
                if (materialPixels == null) materialPixels = terrain.GetPixels32();
                return true;
            }
        }
        public static Color Material(MapTheme theme, int surface, float u, float v)
        {
            var left = Mathf.FloorToInt(surface * terrain.width / 6f); var right = Mathf.FloorToInt((surface + 1) * terrain.width / 6f);
            var bottom = Mathf.FloorToInt((2 - (int)theme) * terrain.height / 3f); var top = Mathf.FloorToInt((3 - (int)theme) * terrain.height / 3f);
            var width = right - left; var height = top - bottom;
            // Periodic edge blending keeps four-cell material patches free of hard seams.
            var x = Mathf.Clamp(Mathf.FloorToInt(u * width), 0, width - 1); var y = Mathf.Clamp(Mathf.FloorToInt(v * height), 0, height - 1);
            var mx = width - 1 - x; var my = height - 1 - y;
            var blendX = Mathf.Clamp01(1 - Mathf.Min(u, 1 - u) / 0.12f) * 0.5f;
            var blendY = Mathf.Clamp01(1 - Mathf.Min(v, 1 - v) / 0.12f) * 0.5f;
            Color a = materialPixels[(bottom + y) * terrain.width + left + x];
            Color b = materialPixels[(bottom + y) * terrain.width + left + mx];
            Color c = materialPixels[(bottom + my) * terrain.width + left + x];
            Color d = materialPixels[(bottom + my) * terrain.width + left + mx];
            return Color.Lerp(Color.Lerp(a, b, blendX), Color.Lerp(c, d, blendX), blendY);
        }
    }
}
