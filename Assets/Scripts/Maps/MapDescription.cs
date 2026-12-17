using System;
using System.IO;
using System.Security.Cryptography;
using UnityEngine;
namespace ZombieSurvival.Maps
{
    public enum MapTheme { City, Hospital, Military }
    [Serializable] public sealed class MapRoom { public int x, y, width, height, role; public bool Contains(int px, int py) => px >= x && py >= y && px < x + width && py < y + height; }
    [Serializable] public sealed class MapProp { public int x, y, width, height, kind, quarterTurns, variant; }
    [Serializable]
    public sealed class MapDescription
    {
        public int version = 4, seed, width, height;
        public MapTheme theme;
        public MapRoom[] rooms = Array.Empty<MapRoom>();
        public MapProp[] props = Array.Empty<MapProp>();
        public bool[] floors;
        public Vector2Int[] playerSpawns, zombieSpawns, shopCells;
        public bool Open(int x, int y) => x >= 0 && y >= 0 && x < width && y < height && floors[y * width + x];
        public Vector2 World(Vector2Int cell) => new Vector2(cell.x + 0.5f - width / 2f, cell.y + 0.5f - height / 2f);
        public string ToJson() => JsonUtility.ToJson(this);
        public string Checksum()
        {
            using (var stream = new MemoryStream())
            using (var writer = new BinaryWriter(stream))
            {
                writer.Write(version); writer.Write(seed); writer.Write(width); writer.Write(height);
                writer.Write((int)theme);
                writer.Write(rooms.Length); foreach (var room in rooms) { writer.Write(room.x); writer.Write(room.y); writer.Write(room.width); writer.Write(room.height); writer.Write(room.role); }
                writer.Write(props.Length); foreach (var prop in props) { writer.Write(prop.x); writer.Write(prop.y); writer.Write(prop.width); writer.Write(prop.height); writer.Write(prop.kind); writer.Write(prop.quarterTurns); writer.Write(prop.variant); }
                foreach (var value in floors) writer.Write(value);
                foreach (var group in new[] { playerSpawns, zombieSpawns, shopCells })
                {
                    writer.Write(group.Length);
                    foreach (var cell in group) { writer.Write(cell.x); writer.Write(cell.y); }
                }
                writer.Flush();
                using (var hash = SHA256.Create()) return BitConverter.ToString(hash.ComputeHash(stream.ToArray())).Replace("-", "").ToLowerInvariant();
            }
        }
    }
}
