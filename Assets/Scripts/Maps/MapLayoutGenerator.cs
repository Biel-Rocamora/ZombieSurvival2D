using System;
using System.Collections.Generic;
using UnityEngine;
namespace ZombieSurvival.Maps
{
    public static class MapLayoutGenerator
    {
        // Versioned integer RNG: reproducible without dependence on Unity's global random state.
        private sealed class Rng
        {
            private uint state;
            public Rng(int seed) { state = (uint)seed ^ 0x9e3779b9; if (state == 0) state = 1; }
            public int Next(int min, int max)
            {
                state ^= state << 13; state ^= state >> 17; state ^= state << 5;
                return min + (int)(state % (uint)(max - min));
            }
        }
        public static MapDescription Generate(int seed, int width = 80, int height = 80)
        {
            if (width < 48 || height < 48 || width > 128 || height > 128) throw new ArgumentOutOfRangeException();
            var rng = new Rng(seed);
            var map = new MapDescription { seed = seed, width = width, height = height, floors = new bool[width * height] };
            var rooms = new List<RectInt>();
            var anchors = new[] { new Vector2Int(10, 10), new Vector2Int(width - 11, 10), new Vector2Int(width - 11, height - 11), new Vector2Int(10, height - 11) };
            foreach (var anchor in anchors)
            {
                var w = rng.Next(8, 13); var h = rng.Next(8, 13);
                rooms.Add(new RectInt(anchor.x - w / 2 + rng.Next(-2, 3), anchor.y - h / 2 + rng.Next(-2, 3), w, h));
            }
            for (var attempt = 0; attempt < 160 && rooms.Count < 18; attempt++)
            {
                var w = rng.Next(7, 14); var h = rng.Next(7, 14);
                var room = new RectInt(rng.Next(2, width - w - 2), rng.Next(2, height - h - 2), w, h);
                var padding = new RectInt(room.x - 2, room.y - 2, room.width + 4, room.height + 4);
                if (rooms.Exists(r => r.Overlaps(padding))) continue;
                rooms.Add(room);
            }
            var centres = new List<Vector2Int>();
            foreach (var room in rooms)
            {
                for (var y = room.yMin; y < room.yMax; y++) for (var x = room.xMin; x < room.xMax; x++) Set(map, x, y, true);
                centres.Add(new Vector2Int(room.x + room.width / 2, room.y + room.height / 2));
            }
            for (var i = 1; i < centres.Count; i++)
            {
                var from = centres[i - 1]; var to = centres[i];
                var bend = rng.Next(0, 2) == 0 ? new Vector2Int(to.x, from.y) : new Vector2Int(from.x, to.y);
                Corridor(map, from, bend); Corridor(map, bend, to);
            }
            map.playerSpawns = centres.GetRange(0, 4).ToArray();
            // A fifth distinct point is guaranteed even for the smallest supported map.
            var shop = map.playerSpawns[0] + new Vector2Int(2, 2);
            map.shopCells = new[] { shop };
            var zombies = new List<Vector2Int>();
            for (var i = 4; i < centres.Count; i++) zombies.Add(centres[i]);
            if (zombies.Count == 0) zombies.Add(map.playerSpawns[2] + new Vector2Int(2, 2));
            map.zombieSpawns = zombies.ToArray();
            var reserved = new HashSet<Vector2Int>();
            foreach (var group in new[] { map.playerSpawns, map.zombieSpawns, map.shopCells }) foreach (var cell in group)
                for (var y = -1; y <= 1; y++) for (var x = -1; x <= 1; x++)
                { var point = cell + new Vector2Int(x, y); reserved.Add(point); Set(map, point.x, point.y, true); }
            for (var i = 0; i < 40; i++)
            {
                var room = rooms[rng.Next(0, rooms.Count)]; var point = new Vector2Int(rng.Next(room.xMin + 1, room.xMax - 1), rng.Next(room.yMin + 1, room.yMax - 1));
                if (reserved.Contains(point) || !map.Open(point.x, point.y)) continue;
                Set(map, point.x, point.y, false);
                if (!MapValidator.AllConnected(map)) Set(map, point.x, point.y, true);
            }
            MapValidator.Validate(map); return map;
        }
        private static void Set(MapDescription map, int x, int y, bool value)
        { if (x > 0 && y > 0 && x < map.width - 1 && y < map.height - 1) map.floors[y * map.width + x] = value; }
        private static void Corridor(MapDescription map, Vector2Int from, Vector2Int to)
        {
            var position = from;
            while (true)
            {
                for (var y = -1; y <= 1; y++) for (var x = -1; x <= 1; x++) Set(map, position.x + x, position.y + y, true);
                if (position == to) break;
                if (position.x != to.x) position.x += Math.Sign(to.x - position.x); else position.y += Math.Sign(to.y - position.y);
            }
        }
    }
}
