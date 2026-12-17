using System;
using UnityEngine;
namespace ZombieSurvival.Networking
{
    [Serializable] public sealed class NetworkInput
    {
        public Vector2 move;
        public float angle;
        public bool sprint, dodge, fire, reload, melee;
        public int slot = -1;
    }
    [Serializable] public sealed class MapHandshake { public int protocol = 8, seed, width, height; public ZombieSurvival.Maps.MapTheme theme; public string checksum, session; }
    [Serializable] public sealed class MapChunk { public int index, total; public string session, data; }
    [Serializable] public sealed class PlayerSnapshot
    {
        public ulong id;
        public int number, health, ammo, reserve, slot, kills, coins;
        public string name, sessionId;
        public string primary, secondary;
        public ZombieSurvival.Player.UpgradeLevels upgrades;
        public Vector2 position;
        public float angle, reload, respawn;
        public bool ready;
    }
    [Serializable] public sealed class ZombieSnapshot { public int id, type, health; public Vector2 position; public float angle; }
    [Serializable] public sealed class WorldSnapshot
    {
        public int sequence, round;
        public ZombieSurvival.Gameplay.MatchMode mode, nextMode;
        public bool playing, finished;
        public ZombieSurvival.Gameplay.WaveSnapshot wave;
        public ZombieSurvival.Gameplay.MatchResult result;
        public ZombieSurvival.Gameplay.PlayerResult[] standings;
        public PlayerSnapshot[] players;
        public ZombieSnapshot[] zombies;
    }
    [Serializable] public sealed class ShotMessage { public ulong player; public Vector2 origin, direction; }
    [Serializable] public sealed class ActionMessage { public ulong player; public bool reload; }
}
