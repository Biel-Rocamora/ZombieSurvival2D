using System;
using System.Collections.Generic;
using UnityEngine;

namespace ZombieSurvival.Zombies
{
    // Four-neighbour A*: no diagonal corner cutting. Shared by fixed and procedural maps.
    public sealed class NavigationGrid
    {
        public readonly int Width, Height;
        public readonly Vector2 Origin;
        public readonly float CellSize;
        private readonly bool[] open;
        public NavigationGrid(int width, int height, Vector2 origin, float cellSize = 1)
        {
            if (width < 1 || height < 1 || cellSize <= 0) throw new ArgumentOutOfRangeException();
            Width = width; Height = height; Origin = origin; CellSize = cellSize;
            open = new bool[width * height];
        }
        public bool Walkable(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height && open[y * Width + x];
        public void Set(int x, int y, bool value) => open[y * Width + x] = value;
        public Vector2 Centre(int x, int y) => Origin + new Vector2(x + 0.5f, y + 0.5f) * CellSize;
        public Vector2Int Cell(Vector2 position)
        {
            var p = (position - Origin) / CellSize;
            return new Vector2Int(Mathf.FloorToInt(p.x), Mathf.FloorToInt(p.y));
        }
        public bool Walkable(Vector2 position) { var p = Cell(position); return Walkable(p.x, p.y); }
        public List<Vector2> FindPath(Vector2 from, Vector2 to)
        {
            var start = Cell(from); var goal = Cell(to);
            var result = new List<Vector2>();
            if (!Walkable(start.x, start.y) || !Walkable(goal.x, goal.y)) return result;
            var source = start.y * Width + start.x; var destination = goal.y * Width + goal.x;
            var cost = new int[open.Length]; var parent = new int[open.Length]; var closed = new bool[open.Length];
            for (var i = 0; i < cost.Length; i++) { cost[i] = int.MaxValue; parent[i] = -1; }
            var queue = new MinHeap(); cost[source] = 0; queue.Push(source, Heuristic(source, destination));
            var dx = new[] { 1, 0, -1, 0 }; var dy = new[] { 0, 1, 0, -1 };
            while (queue.Count > 0)
            {
                var cell = queue.Pop();
                if (closed[cell]) continue;
                if (cell == destination)
                {
                    for (var p = destination; p != source; p = parent[p]) result.Add(Centre(p % Width, p / Width));
                    result.Reverse(); return result;
                }
                closed[cell] = true;
                for (var i = 0; i < 4; i++)
                {
                    var x = cell % Width + dx[i]; var y = cell / Width + dy[i];
                    if (!Walkable(x, y)) continue;
                    var next = y * Width + x;
                    if (closed[next] || cost[cell] + 1 >= cost[next]) continue;
                    cost[next] = cost[cell] + 1; parent[next] = cell;
                    queue.Push(next, cost[next] + Heuristic(next, destination));
                }
            }
            return result;
        }
        private int Heuristic(int a, int b) => Mathf.Abs(a % Width - b % Width) + Mathf.Abs(a / Width - b / Width);
        private sealed class MinHeap
        {
            private readonly List<(int cell, int priority)> heap = new List<(int, int)>();
            public int Count => heap.Count;
            public void Push(int cell, int priority)
            {
                heap.Add((cell, priority)); var i = heap.Count - 1;
                while (i > 0)
                {
                    var parent = (i - 1) / 2;
                    if (!Less(heap[i], heap[parent])) break;
                    var value = heap[i]; heap[i] = heap[parent]; heap[parent] = value; i = parent;
                }
            }
            public int Pop()
            {
                var result = heap[0].cell; var last = heap[heap.Count - 1]; heap.RemoveAt(heap.Count - 1);
                if (heap.Count == 0) return result;
                heap[0] = last; var i = 0;
                while (i * 2 + 1 < heap.Count)
                {
                    var child = i * 2 + 1;
                    if (child + 1 < heap.Count && Less(heap[child + 1], heap[child])) child++;
                    if (!Less(heap[child], heap[i])) break;
                    var value = heap[i]; heap[i] = heap[child]; heap[child] = value; i = child;
                }
                return result;
            }
            private static bool Less((int cell, int priority) a, (int cell, int priority) b)
                => a.priority < b.priority || (a.priority == b.priority && a.cell < b.cell);
        }
    }
}
