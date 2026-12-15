using System;
using System.IO;
using System.Security.Cryptography;
using UnityEngine;
namespace ZombieSurvival.Maps
{
    [Serializable]
    public sealed class MapDescription
    {
        public int version = 1, seed, width, height;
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
