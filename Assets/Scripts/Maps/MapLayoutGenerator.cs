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
        // Layout v4: curated placements by purpose, safe access and restrained repetition.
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
            // Protect the three-cell doorways plus their approach on both sides.
            foreach (var room in rooms)
            {
                if (theme == MapTheme.City && room.role == 2) continue;
                foreach (var door in new[] { new Vector2Int(room.x - 1, room.y + room.height / 2), new Vector2Int(room.x + room.width, room.y + room.height / 2), new Vector2Int(room.x + room.width / 2, room.y - 1), new Vector2Int(room.x + room.width / 2, room.y + room.height) })
                    for (var y = -2; y <= 2; y++) for (var x = -2; x <= 2; x++) reserved.Add(door + new Vector2Int(x, y));
            }
            if (theme == MapTheme.City) CityProps(map, props, reserved, rng);
            else if (theme == MapTheme.Hospital) HospitalProps(map, props, reserved, rng);
            else MilitaryProps(map, props, reserved, rng);
            map.props = props.ToArray(); MapValidator.Validate(map); return map;
        }
        private static void City(MapDescription map, List<MapRoom> rooms, Rng rng)
        {
            var xs = new[] { 3, map.width / 3 + 6, map.width * 2 / 3 + 6 };
            var xe = new[] { map.width / 3 - 6, map.width * 2 / 3 - 6, map.width - 3 };
            var ys = new[] { 3, map.height / 3 + 6, map.height * 2 / 3 + 6 };
            var ye = new[] { map.height / 3 - 6, map.height * 2 / 3 - 6, map.height - 3 };
            if (map.width < 64) { xs = new[] { 3, map.width / 3 + 5, map.width * 2 / 3 + 5 }; xe = new[] { map.width / 3 - 5, map.width * 2 / 3 - 5, map.width - 3 }; }
            if (map.height < 64) { ys = new[] { 3, map.height / 3 + 5, map.height * 2 / 3 + 5 }; ye = new[] { map.height / 3 - 5, map.height * 2 / 3 - 5, map.height - 3 }; }
            for (var row = 0; row < 3; row++) for (var col = 0; col < 3; col++)
            {
                var inset = map.width >= 64 ? rng.Next(0, 2) : 0;
                var outer = new RectInt(xs[col] + inset, ys[row], xe[col] - xs[col] - inset, ye[row] - ys[row]); var role = (row + col) % 3;
                if (role == 2) rooms.Add(new MapRoom { x = outer.x + 1, y = outer.y + 1, width = outer.width - 2, height = outer.height - 2, role = role });
                else Building(map, rooms, outer, role);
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
        private static void CityProps(MapDescription map, List<MapProp> props, HashSet<Vector2Int> reserved, Rng rng)
        {
            // Bus shelters face a horizontal road from its northern pavement, never the carriageway.
            foreach (var road in new[] { map.height / 3, map.height * 2 / 3 })
                for (var attempt = 0; attempt < 90; attempt++)
                {
                    var point = new Vector2Int(rng.Next(4, map.width - 8), road + MapPlacementRules.RoadHalf(map.height) + 1);
                    if (!TryPlace(map, point, 4, props, reserved)) continue;
                    TryPlace(map, new Vector2Int(point.x - 1, road + 1), 1, props, reserved, 1); break;
                }
            for (var attempt = 0; attempt < 140 && Count(props, 0) < 4; attempt++)
            {
                var horizontal = rng.Next(0, 2) == 0; var road = rng.Next(0, 2) == 0 ? (horizontal ? map.height : map.width) / 3 : (horizontal ? map.height : map.width) * 2 / 3;
                var positive = rng.Next(0, 2) == 0; var half = MapPlacementRules.RoadHalf(horizontal ? map.height : map.width);
                var lane = positive ? road + 1 : road - half;
                var point = horizontal ? new Vector2Int(rng.Next(3, map.width - 7), lane) : new Vector2Int(lane, rng.Next(3, map.height - 7));
                TryPlace(map, point, 0, props, reserved, horizontal ? positive ? 1 : 3 : positive ? 0 : 2);
            }
            var first = rng.Next(0, map.rooms.Length);
            for (var i = 0; i < map.rooms.Length; i++)
            {
                var room = map.rooms[(first + i) % map.rooms.Length];
                if (room.role == 2)
                {
                    PlaceInRoom(map, room, 2, props, reserved, rng, 45);
                    PlaceInRoom(map, room, 0, props, reserved, rng, 35);
                    PlaceInRoom(map, room, 5, props, reserved, rng, 35);
                }
                else PlaceInRoom(map, room, 3, props, reserved, rng, 45);
            }
        }
        private static void HospitalProps(MapDescription map, List<MapProp> props, HashSet<Vector2Int> reserved, Rng rng)
        {
            TryPlace(map, new Vector2Int(map.width / 2 - 1, 3), 4, props, reserved);
            TryPlace(map, new Vector2Int(map.width / 2 - 2, 9), 3, props, reserved);
            foreach (var room in map.rooms)
            {
                var kind = room.role == 1 ? 1 : room.role == 2 && Count(props, 2) < 2 ? 2 : 0;
                PlaceInRoom(map, room, kind, props, reserved, rng, 55);
                if (room.role == 0 && room.width >= 10) PlaceInRoom(map, room, 0, props, reserved, rng, 30);
                PlaceInRoom(map, room, 5, props, reserved, rng, 30);
            }
        }
        private static void MilitaryProps(MapDescription map, List<MapProp> props, HashSet<Vector2Int> reserved, Rng rng)
        {
            // Towers belong at the perimeter; vehicles and tents remain outdoors.
            foreach (var x in new[] { 2, map.width - 5 }) foreach (var y in new[] { map.height / 3, map.height * 2 / 3 })
                TryPlace(map, new Vector2Int(x, y), 1, props, reserved);
            foreach (var room in map.rooms) if (room.role == 1)
                for (var i = 0; i < 2; i++) PlaceInRoom(map, room, 5, props, reserved, rng, 45);
            foreach (var kind in new[] { 0, 4, 3, 2 })
                for (var attempt = 0; attempt < 120 && Count(props, kind) < MapPlacementRules.Cap(map.theme, kind); attempt++)
                    TryPlace(map, new Vector2Int(rng.Next(3, map.width - 7), rng.Next(3, map.height - 8)), kind, props, reserved);
        }
        private static int Count(List<MapProp> props, int kind) { var count = 0; foreach (var prop in props) if (prop.kind == kind) count++; return count; }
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
        private static bool TryPlace(MapDescription map, Vector2Int point, int kind, List<MapProp> props, HashSet<Vector2Int> reserved, int quarterTurns = 0)
        {
            if (Count(props, kind) >= MapPlacementRules.Cap(map.theme, kind)) return false;
            var size = OrientedSize(map.theme, kind, quarterTurns); var cells = new List<Vector2Int>();
            var candidate = new MapProp { x = point.x, y = point.y, width = size.x, height = size.y, kind = kind, quarterTurns = quarterTurns,
                variant = (int)(unchecked((uint)(map.seed ^ point.x * 73856093 ^ point.y * 19349663 ^ kind * 83492791)) % 4) };
            if (!MapPlacementRules.Allowed(map, candidate)) return false;
            foreach (var previous in props) if (!MapPlacementRules.Separated(map.theme, previous, candidate)) return false;
            for (var y = 0; y < size.y; y++) for (var x = 0; x < size.x; x++)
            {
                var cell = point + new Vector2Int(x, y);
                if (cell.x <= 1 || cell.y <= 1 || cell.x >= map.width - 2 || cell.y >= map.height - 2 || reserved.Contains(cell) || !map.Open(cell.x, cell.y)) return false;
                cells.Add(cell);
            }
            foreach (var cell in cells) Set(map, cell.x, cell.y, false);
            if (!MapValidator.AllConnected(map)) { foreach (var cell in cells) Set(map, cell.x, cell.y, true); return false; }
            props.Add(candidate); return true;
        }
        public static Vector2Int OrientedSize(MapTheme theme, int kind, int quarterTurns)
        { var size = PropSize(theme, kind); return quarterTurns % 2 == 0 ? size : new Vector2Int(size.y, size.x); }
        public static Vector2Int PropSize(MapTheme theme, int kind)
        {
            if (kind < 0 || kind > 5) throw new ArgumentOutOfRangeException(nameof(kind));
            if (theme == MapTheme.City) return kind == 0 ? new Vector2Int(2, 4) : kind == 1 ? new Vector2Int(3, 6) : kind == 2 || kind == 3 ? new Vector2Int(4, 4) : new Vector2Int(4, 2);
            if (theme == MapTheme.Hospital) return kind == 0 ? new Vector2Int(2, 3) : kind == 1 || kind == 2 ? new Vector2Int(3, 3) : kind == 3 ? new Vector2Int(4, 2) : kind == 4 ? new Vector2Int(3, 5) : new Vector2Int(2, 2);
            return kind == 0 ? new Vector2Int(4, 6) : kind == 1 ? new Vector2Int(3, 3) : kind == 2 ? new Vector2Int(4, 3) : kind == 3 ? new Vector2Int(5, 4) : kind == 4 ? new Vector2Int(4, 3) : new Vector2Int(3, 2);
        }
        private static void Fill(MapDescription map, RectInt area, bool value)
        { for (var y = area.yMin; y < area.yMax; y++) for (var x = area.xMin; x < area.xMax; x++) Set(map, x, y, value); }
        private static void Set(MapDescription map, int x, int y, bool value)
        { if (x > 0 && y > 0 && x < map.width - 1 && y < map.height - 1) map.floors[y * map.width + x] = value; }
    }
    public static class MapPlacementRules
    {
        public static int RoadHalf(int dimension) => dimension >= 64 ? 3 : 2;
        public static int CitySurface(MapDescription map, int x, int y)
        {
            foreach (var room in map.rooms) if (room.Contains(x, y)) return room.role == 2 ? 2 : 3;
            var dx = Mathf.Min(Mathf.Abs(x - map.width / 3), Mathf.Abs(x - map.width * 2 / 3));
            var dy = Mathf.Min(Mathf.Abs(y - map.height / 3), Mathf.Abs(y - map.height * 2 / 3));
            return dx <= RoadHalf(map.width) || dy <= RoadHalf(map.height) ? 0 : 1;
        }
        public static int Cap(MapTheme theme, int kind)
        { var caps = theme == MapTheme.City ? new[] { 6, 2, 2, 3, 2, 3 } : theme == MapTheme.Hospital ? new[] { 10, 3, 2, 1, 1, 8 } : new[] { 2, 4, 5, 2, 3, 5 }; return caps[kind]; }
        public static bool Separated(MapTheme theme, MapProp a, MapProp b)
        {
            var curbPair = theme == MapTheme.City && (a.kind == 4 && (b.kind == 0 || b.kind == 1) || b.kind == 4 && (a.kind == 0 || a.kind == 1));
            var gap = curbPair ? 0 : 1;
            if (a.x < b.x + b.width + gap && a.x + a.width + gap > b.x && a.y < b.y + b.height + gap && a.y + a.height + gap > b.y) return false;
            if (a.kind != b.kind) return true;
            var minimum = theme == MapTheme.City ? a.kind == 0 ? 9 : a.kind == 4 || a.kind == 1 ? 18 : 12 : theme == MapTheme.Hospital ? a.kind == 0 ? 4.5f : a.kind == 2 ? 12 : 6 : a.kind == 0 ? 16 : a.kind == 1 ? 20 : 7;
            return Vector2.Distance(new Vector2(a.x + a.width / 2f, a.y + a.height / 2f), new Vector2(b.x + b.width / 2f, b.y + b.height / 2f)) >= minimum;
        }
        public static MapRoom Room(MapDescription map, MapProp p, int margin = 0)
        { foreach (var room in map.rooms) if (p.x >= room.x + margin && p.y >= room.y + margin && p.x + p.width <= room.x + room.width - margin && p.y + p.height <= room.y + room.height - margin) return room; return null; }
        public static bool NearJunction(MapDescription map, MapProp p)
        { foreach (var x in new[] { map.width / 3, map.width * 2 / 3 }) foreach (var y in new[] { map.height / 3, map.height * 2 / 3 }) if (p.x < x + 7 && p.x + p.width > x - 7 && p.y < y + 7 && p.y + p.height > y - 7) return true; return false; }
        public static bool Allowed(MapDescription map, MapProp p)
        {
            var room = Room(map, p, 1);
            if (map.theme == MapTheme.City)
            {
                if (p.kind == 2 || p.kind == 5) return room != null && room.role == 2 && p.quarterTurns == 0;
                if (p.kind == 3) return room != null && room.role != 2 && p.quarterTurns == 0;
                if (p.kind == 0 && room?.role == 2) return p.quarterTurns == 0;
                if (NearJunction(map, p)) return false;
                if (p.kind == 4)
                {
                    if (p.quarterTurns != 0 || p.y != map.height / 3 + RoadHalf(map.height) + 1 && p.y != map.height * 2 / 3 + RoadHalf(map.height) + 1) return false;
                    for (var y = p.y; y < p.y + p.height; y++) for (var x = p.x; x < p.x + p.width; x++) if (CitySurface(map, x, y) != 1) return false;
                    return true;
                }
                if (p.kind != 0 && p.kind != 1) return false;
                var horizontal = p.quarterTurns % 2 != 0;
                foreach (var centre in horizontal ? new[] { map.height / 3, map.height * 2 / 3 } : new[] { map.width / 3, map.width * 2 / 3 })
                {
                    var start = horizontal ? p.y : p.x; var end = start + (horizontal ? p.height : p.width); var half = RoadHalf(horizontal ? map.height : map.width);
                    if (!(start >= centre - half && end <= centre || start >= centre + 1 && end <= centre + half + 1)) continue;
                    var valid = true; for (var y = p.y; y < p.y + p.height; y++) for (var x = p.x; x < p.x + p.width; x++) if (CitySurface(map, x, y) != 0) valid = false;
                    if (valid) return true;
                }
                return false;
            }
            if (map.theme == MapTheme.Hospital)
            {
                if (p.quarterTurns != 0) return false;
                if (p.kind == 4) return p.y >= 2 && p.y + p.height <= 9 && Mathf.Abs(p.x + p.width / 2f - map.width / 2f) <= 2;
                if (p.kind == 3) return p.y >= 9 && p.y + p.height <= 13 && Mathf.Abs(p.x + p.width / 2f - map.width / 2f) <= 2;
                if (room == null) return false;
                return p.kind == 5 || p.kind == 0 && room.role != 1 || p.kind == 1 && room.role == 1 || p.kind == 2 && room.role == 2;
            }
            if (p.quarterTurns != 0) return false;
            if (p.kind == 5) return room != null && room.role == 1;
            foreach (var building in map.rooms) if (p.x < building.x + building.width + 1 && p.x + p.width > building.x - 1 && p.y < building.y + building.height + 1 && p.y + p.height > building.y - 1) return false;
            if (p.x < map.width / 2 + 10 && p.x + p.width > map.width / 2 - 9 && p.y < map.height / 2 + 10 && p.y + p.height > map.height / 2 - 9) return false;
            return p.kind != 1 || p.x <= 5 || p.y <= 5 || p.x + p.width >= map.width - 5 || p.y + p.height >= map.height - 5;
        }
    }
}
