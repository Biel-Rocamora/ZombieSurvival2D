using System;
using System.Collections.Generic;
using UnityEngine;
namespace ZombieSurvival.Maps
{
    public static class MapLayoutGenerator
    {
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
        // Layout v3: actual streets, clinical wards and an open military compound.
        public static MapDescription Generate(int seed, int width = 80, int height = 80, MapTheme theme = MapTheme.City)
        {
            if (width < 48 || height < 48 || width > 128 || height > 128) throw new ArgumentOutOfRangeException();
            if (!Enum.IsDefined(typeof(MapTheme), theme)) throw new ArgumentOutOfRangeException(nameof(theme));
            var rng = new Rng(seed);
            var map = new MapDescription { seed = seed, width = width, height = height, theme = theme, floors = new bool[width * height] };
            Fill(map, new RectInt(1, 1, width - 2, height - 2), true);
            var rooms = new List<MapRoom>();
            if (theme == MapTheme.City) City(map, rooms, rng);
            else if (theme == MapTheme.Hospital) Hospital(map, rooms, rng);
            else Military(map, rooms);
            map.rooms = rooms.ToArray();
            var corners = new[] { 0, theme == MapTheme.City ? 2 : theme == MapTheme.Hospital ? 3 : 1, theme == MapTheme.Military ? 3 : rooms.Count - 1, theme == MapTheme.City ? 6 : theme == MapTheme.Hospital ? 8 : 2 };
            map.playerSpawns = Array.ConvertAll(corners, i => Centre(rooms[i]));
            if (theme != MapTheme.Military)
            {
                var left = theme == MapTheme.City ? width / 3 : width / 4; var right = theme == MapTheme.City ? width * 2 / 3 : width * 3 / 4;
                map.playerSpawns = new[] { new Vector2Int(left, height / 3), new Vector2Int(right, height / 3), new Vector2Int(right, height * 2 / 3), new Vector2Int(left, height * 2 / 3) };
            }
            else
            {
                var dx = width / 7; var dy = height / 7;
                map.playerSpawns = new[] { new Vector2Int(width / 2 - dx, height / 2 - dy), new Vector2Int(width / 2 + dx, height / 2 - dy), new Vector2Int(width / 2 + dx, height / 2 + dy), new Vector2Int(width / 2 - dx, height / 2 + dy) };
            }
            var zombies = new List<Vector2Int>();
            for (var i = 0; i < rooms.Count; i++) zombies.Add(Centre(rooms[i]));
            map.zombieSpawns = zombies.ToArray();
            map.shopCells = Array.ConvertAll(map.playerSpawns, p => p + new Vector2Int(2, 2));
            var reserved = new HashSet<Vector2Int>();
            foreach (var group in new[] { map.playerSpawns, map.zombieSpawns, map.shopCells }) foreach (var cell in group)
                for (var y = -1; y <= 1; y++) for (var x = -1; x <= 1; x++)
                { var point = cell + new Vector2Int(x, y); reserved.Add(point); Set(map, point.x, point.y, true); }
            if (theme == MapTheme.Military)
                for (var y = height / 2 - 9; y <= height / 2 + 9; y++) for (var x = width / 2 - 9; x <= width / 2 + 9; x++) reserved.Add(new Vector2Int(x, y));
            var props = new List<MapProp>();
            if (theme == MapTheme.Hospital)
            {
                TryPlace(map, new Vector2Int(width / 2 - 1, 3), 4, props, reserved);
                TryPlace(map, new Vector2Int(width / 2 - 2, height / 2 - 2), 3, props, reserved);
            }
            if (theme != MapTheme.Hospital) for (var i = 0; i < map.playerSpawns.Length; i++)
                TryPlace(map, map.playerSpawns[i] + new Vector2Int(theme == MapTheme.Military ? -7 : -5, -2), theme == MapTheme.Military ? i % 2 == 0 ? 0 : 4 : i % 3, props, reserved);
            for (var i = 0; i < rooms.Count; i++)
            {
                var room = rooms[i]; var kind = theme == MapTheme.Hospital ? room.role : theme == MapTheme.Military ? (i + 1) % 6 : room.role == 2 ? 2 : 3;
                if (theme == MapTheme.Hospital)
                {
                    var size = PropSize(theme, kind);
                    if (!TryPlace(map, new Vector2Int(room.x + room.width - size.x - 1, room.y + room.height - size.y - 1), kind, props, reserved)) PlaceInRoom(map, room, kind, props, reserved, rng, 30);
                    if (!TryPlace(map, new Vector2Int(room.x + 1, room.y + 1), kind, props, reserved)) PlaceInRoom(map, room, kind, props, reserved, rng, 20);
                }
                else PlaceInRoom(map, room, kind, props, reserved, rng, 30);
            }
            for (var attempt = 0; attempt < 160 && props.Count < 40; attempt++)
            {
                var kind = attempt % 6;
                if (theme == MapTheme.Hospital && kind == 4) continue;
                if (theme == MapTheme.City && kind != 3)
                {
                    var road = attempt % 2 == 0 ? width / 3 : width * 2 / 3;
                    var point = attempt % 4 < 2 ? new Vector2Int(road - 2, rng.Next(4, height - 8)) : new Vector2Int(rng.Next(4, width - 8), (attempt % 2 == 0 ? height / 3 : height * 2 / 3) - 2);
                    TryPlace(map, point, kind, props, reserved);
                }
                else if (theme == MapTheme.Military && attempt % 3 == 0)
                {
                    var point = new Vector2Int(rng.Next(width / 3, width * 2 / 3), rng.Next(height / 3, height * 2 / 3));
                    if (Vector2.Distance(point, new Vector2(width / 2f, height / 2f)) > 8) TryPlace(map, point, kind, props, reserved);
                }
                else PlaceInRoom(map, rooms[rng.Next(0, rooms.Count)], kind, props, reserved, rng, 1);
            }
            map.props = props.ToArray(); MapValidator.Validate(map); return map;
        }
        private static void City(MapDescription map, List<MapRoom> rooms, Rng rng)
        {
            var xs = new[] { 3, map.width / 3 + 6, map.width * 2 / 3 + 6 };
            var xe = new[] { map.width / 3 - 6, map.width * 2 / 3 - 6, map.width - 3 };
            var ys = new[] { 3, map.height / 3 + 6, map.height * 2 / 3 + 6 };
            var ye = new[] { map.height / 3 - 6, map.height * 2 / 3 - 6, map.height - 3 };
            if (map.width < 64) { xs = new[] { 3, map.width / 3 + 3, map.width * 2 / 3 + 3 }; xe = new[] { map.width / 3 - 3, map.width * 2 / 3 - 3, map.width - 3 }; }
            if (map.height < 64) { ys = new[] { 3, map.height / 3 + 3, map.height * 2 / 3 + 3 }; ye = new[] { map.height / 3 - 3, map.height * 2 / 3 - 3, map.height - 3 }; }
            for (var row = 0; row < 3; row++) for (var col = 0; col < 3; col++)
            {
                var inset = map.width >= 64 ? rng.Next(0, 2) : 0;
                Building(map, rooms, new RectInt(xs[col] + inset, ys[row], xe[col] - xs[col] - inset, ye[row] - ys[row]), (row + col) % 3);
            }
        }
        private static void Hospital(MapDescription map, List<MapRoom> rooms, Rng rng)
        {
            var xs = new[] { 3, map.width / 4 + 2, map.width / 2 + 5, map.width * 3 / 4 + 2 };
            var xe = new[] { map.width / 4 - 2, map.width / 2 - 5, map.width * 3 / 4 - 2, map.width - 3 };
            var ys = new[] { 3, map.height / 3 + 2, map.height * 2 / 3 + 2 };
            var ye = new[] { map.height / 3 - 2, map.height * 2 / 3 - 2, map.height - 3 };
            if (map.width < 64) { xs[2] = map.width / 2 + 3; xe[1] = map.width / 2 - 3; }
            for (var row = 0; row < 3; row++) for (var col = 0; col < 4; col++)
                Building(map, rooms, new RectInt(xs[col], ys[row], xe[col] - xs[col], ye[row] - ys[row]), (col + row + rng.Next(0, 2)) % 3);
        }
        private static void Military(MapDescription map, List<MapRoom> rooms)
        {
            var bw = Mathf.Max(11, map.width / 4); var bh = Mathf.Max(10, map.height / 4);
            Building(map, rooms, new RectInt(4, 4, bw, bh), 0);
            Building(map, rooms, new RectInt(map.width - bw - 4, 4, bw, bh), 1);
            Building(map, rooms, new RectInt(4, map.height - bh - 4, bw, bh), 2);
            Building(map, rooms, new RectInt(map.width - bw - 4, map.height - bh - 4, bw, bh), 0);
            var cw = Mathf.Max(10, map.width / 4);
            Building(map, rooms, new RectInt(map.width / 2 - cw / 2, 4, cw, Mathf.Max(8, bh - 3)), 1);
            Building(map, rooms, new RectInt(map.width / 2 - cw / 2, map.height - bh + 1, cw, Mathf.Max(8, bh - 5)), 2);
            if (map.width < 64)
                foreach (var room in rooms.GetRange(4, 2)) Fill(map, new RectInt(room.x - 1, room.y - 1, room.width + 2, room.height + 2), true);
        }
        private static void Building(MapDescription map, List<MapRoom> rooms, RectInt outer, int role)
        {
            Fill(map, outer, false);
            var inner = new RectInt(outer.x + 1, outer.y + 1, outer.width - 2, outer.height - 2); Fill(map, inner, true);
            var cx = outer.x + outer.width / 2; var cy = outer.y + outer.height / 2;
            for (var offset = -1; offset <= 1; offset++)
            {
                Set(map, cx + offset, outer.yMin, true); Set(map, cx + offset, outer.yMax - 1, true);
                Set(map, outer.xMin, cy + offset, true); Set(map, outer.xMax - 1, cy + offset, true);
            }
            rooms.Add(new MapRoom { x = inner.x, y = inner.y, width = inner.width, height = inner.height, role = role });
        }
        private static Vector2Int Centre(MapRoom room) => new Vector2Int(room.x + room.width / 2, room.y + room.height / 2);
        private static void PlaceInRoom(MapDescription map, MapRoom room, int kind, List<MapProp> props, HashSet<Vector2Int> reserved, Rng rng, int attempts)
        {
            var size = PropSize(map.theme, kind);
            if (room.width < size.x + 2 || room.height < size.y + 2) return;
            for (var i = 0; i < attempts && props.Count < 40; i++)
            {
                var point = new Vector2Int(rng.Next(room.x + 1, room.x + room.width - size.x), rng.Next(room.y + 1, room.y + room.height - size.y));
                if (TryPlace(map, point, kind, props, reserved)) return;
            }
        }
        private static bool TryPlace(MapDescription map, Vector2Int point, int kind, List<MapProp> props, HashSet<Vector2Int> reserved)
        {
            if (props.Count >= 40) return false;
            var size = PropSize(map.theme, kind); var cells = new List<Vector2Int>();
            for (var y = 0; y < size.y; y++) for (var x = 0; x < size.x; x++)
            {
                var cell = point + new Vector2Int(x, y);
                if (cell.x <= 1 || cell.y <= 1 || cell.x >= map.width - 2 || cell.y >= map.height - 2 || reserved.Contains(cell) || !map.Open(cell.x, cell.y)) return false;
                cells.Add(cell);
            }
            foreach (var cell in cells) Set(map, cell.x, cell.y, false);
            if (!MapValidator.AllConnected(map)) { foreach (var cell in cells) Set(map, cell.x, cell.y, true); return false; }
            props.Add(new MapProp { x = point.x, y = point.y, width = size.x, height = size.y, kind = kind }); return true;
        }
        public static Vector2Int PropSize(MapTheme theme, int kind)
        {
            if (kind < 0 || kind > 5) throw new ArgumentOutOfRangeException(nameof(kind));
            if (theme == MapTheme.City) return kind == 0 ? new Vector2Int(2, 4) : kind == 1 ? new Vector2Int(3, 6) : kind == 2 ? new Vector2Int(4, 4) : kind == 3 ? new Vector2Int(6, 5) : new Vector2Int(4, 2);
            if (theme == MapTheme.Hospital) return kind == 0 ? new Vector2Int(2, 3) : kind == 1 || kind == 2 ? new Vector2Int(3, 3) : kind == 3 ? new Vector2Int(4, 2) : kind == 4 ? new Vector2Int(3, 5) : new Vector2Int(2, 2);
            return kind == 0 ? new Vector2Int(4, 6) : kind == 1 ? new Vector2Int(3, 3) : kind == 2 ? new Vector2Int(4, 3) : kind == 3 ? new Vector2Int(5, 4) : kind == 4 ? new Vector2Int(4, 3) : new Vector2Int(3, 2);
        }
        private static void Fill(MapDescription map, RectInt area, bool value)
        { for (var y = area.yMin; y < area.yMax; y++) for (var x = area.xMin; x < area.xMax; x++) Set(map, x, y, value); }
        private static void Set(MapDescription map, int x, int y, bool value)
        { if (x > 0 && y > 0 && x < map.width - 1 && y < map.height - 1) map.floors[y * map.width + x] = value; }
    }
}
