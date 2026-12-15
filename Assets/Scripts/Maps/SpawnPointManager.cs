using System;
using UnityEngine;
namespace ZombieSurvival.Maps
{
    public sealed class SpawnPointManager
    {
        private readonly MapDescription map;
        public SpawnPointManager(MapDescription description) { MapValidator.Validate(description); map = description; }
        public Vector2 PlayerPosition(int index)
        {
            if (index < 0 || index >= map.playerSpawns.Length) throw new ArgumentOutOfRangeException(nameof(index));
            return map.World(map.playerSpawns[index]);
        }
        public Vector2[] ZombiePositions() => Array.ConvertAll(map.zombieSpawns, cell => map.World(cell));
        public Vector2[] ShopPositions() => Array.ConvertAll(map.shopCells, cell => map.World(cell));
    }
}
