using System;
using System.Collections.Generic;
using UnityEngine;
namespace ZombieSurvival.Maps
{
    public static class MapValidator
    {
        public static void Validate(MapDescription map)
        {
            if (map == null || map.version != 1 || map.width < 48 || map.height < 48 || map.width > 128 || map.height > 128 ||
                map.floors == null || map.floors.Length != map.width * map.height || map.playerSpawns == null ||
                map.playerSpawns.Length != 4 || map.zombieSpawns == null || map.zombieSpawns.Length == 0 ||
                map.shopCells == null || map.shopCells.Length == 0) throw new InvalidOperationException("Invalid map description.");
            var seen = new HashSet<Vector2Int>();
            foreach (var group in new[] { map.playerSpawns, map.zombieSpawns, map.shopCells }) foreach (var cell in group)
            {
                if (!seen.Add(cell)) throw new InvalidOperationException("Map points overlap.");
                for (var y = -1; y <= 1; y++) for (var x = -1; x <= 1; x++)
                    if (!map.Open(cell.x + x, cell.y + y)) throw new InvalidOperationException("Point lacks safe floor clearance.");
            }
            for (var x = 0; x < map.width; x++) if (map.Open(x, 0) || map.Open(x, map.height - 1)) throw new InvalidOperationException("Open map border.");
            for (var y = 0; y < map.height; y++) if (map.Open(0, y) || map.Open(map.width - 1, y)) throw new InvalidOperationException("Open map border.");
            if (!AllConnected(map)) throw new InvalidOperationException("Disconnected floor or inaccessible point.");
        }
        public static bool AllConnected(MapDescription map)
        {
            var total = 0; var start = -1;
            for (var i = 0; i < map.floors.Length; i++) if (map.floors[i]) { total++; start = i; }
            if (start < 0) return false;
            var visited = new bool[map.floors.Length]; var queue = new Queue<int>(); queue.Enqueue(start); visited[start] = true; var count = 0;
            var dx = new[] { 1, 0, -1, 0 }; var dy = new[] { 0, 1, 0, -1 };
            while (queue.Count > 0)
            {
                var cell = queue.Dequeue(); count++;
                for (var i = 0; i < 4; i++)
                {
                    var x = cell % map.width + dx[i]; var y = cell / map.width + dy[i];
                    if (!map.Open(x, y)) continue;
                    var next = y * map.width + x;
                    if (!visited[next]) { visited[next] = true; queue.Enqueue(next); }
                }
            }
            return count == total;
        }
    }
}
