using UnityEngine;
using ZombieSurvival.Zombies;

namespace ZombieSurvival.Presentation
{
    // Original overhead paintings. One atlas is shared by every deformed actor mesh.
    public static class ModernActorArt
    {
        private static Texture2D texture;
        private static readonly Sprite[] sprites = new Sprite[8];
        private static bool scanned;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() { texture = null; scanned = false; System.Array.Clear(sprites, 0, sprites.Length); }

        public static Sprite Get(bool infected, ZombieKind kind = ZombieKind.Normal, int playerNumber = 1)
        {
            if (texture == null) texture = Resources.Load<Texture2D>("ModernActors");
            if (texture == null) return null;
            if (!scanned) Slice();
            var index = !infected ? (playerNumber > 0 && playerNumber % 2 == 0 ? 1 : 0)
                : kind == ZombieKind.Runner ? 3 : kind == ZombieKind.Tank ? 4 : kind == ZombieKind.Toxic ? 5
                : kind == ZombieKind.Explosive ? 6 : kind == ZombieKind.Boss ? 7 : 2;
            return sprites[index];
        }

        private static void Slice()
        {
            var pixels = texture.GetPixels32();
            for (var index = 0; index < sprites.Length; index++)
            {
                var left = index % 4 * texture.width / 4; var right = (index % 4 + 1) * texture.width / 4;
                var bottom = (1 - index / 4) * texture.height / 2; var top = (2 - index / 4) * texture.height / 2;
                var minX = right; var maxX = left; var minY = top; var maxY = bottom;
                for (var y = bottom; y < top; y++) for (var x = left; x < right; x++)
                {
                    if (pixels[y * texture.width + x].a < 48) continue;
                    minX = Mathf.Min(minX, x); maxX = Mathf.Max(maxX, x); minY = Mathf.Min(minY, y); maxY = Mathf.Max(maxY, y);
                }
                if (maxX <= minX || maxY <= minY) throw new System.InvalidOperationException("Empty actor painting " + index);
                minX = Mathf.Max(left, minX - 2); minY = Mathf.Max(bottom, minY - 2);
                maxX = Mathf.Min(right - 1, maxX + 2); maxY = Mathf.Min(top - 1, maxY + 2);
                var rect = new Rect(minX, minY, maxX - minX + 1, maxY - minY + 1);
                sprites[index] = Sprite.Create(texture, rect, Vector2.one * 0.5f, rect.height / 1.4f, 0, SpriteMeshType.FullRect);
                sprites[index].name = index < 2 ? "Painted survivor " + index : "Painted infected " + index;
                sprites[index].hideFlags = HideFlags.DontSave;
            }
            scanned = true;
        }
    }
}
