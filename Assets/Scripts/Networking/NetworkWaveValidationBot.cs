using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using ZombieSurvival.Weapons;
using ZombieSurvival.Zombies;
namespace ZombieSurvival.Networking
{
    // Explicit --zs-waves fixture: observes real spawning/scaling; host removes wave-one targets without awarding kills.
    public sealed class NetworkWaveValidationBot : MonoBehaviour
    {
        private NetworkGameManager game;
        private string role, folder;
        private int peers, maxActive;
        private float deadline, restAt = -1;
        private bool firstWave, restSeen, secondHealth, identities;
        private readonly Dictionary<ZombieHealth, float> born = new Dictionary<ZombieHealth, float>();
        public void Configure(NetworkGameManager manager, string name, string output, int count, ushort port)
        {
            game = manager; role = name; folder = output; peers = count; deadline = Time.realtimeSinceStartup + 65;
            game.WaveTestMode = true;
            if (!game.Session.StartSession(role == "host", "127.0.0.1", port, "Wave " + role)) Finish(false, "Session failed");
        }
        private void Update()
        {
            if (Time.realtimeSinceStartup > deadline) { Finish(false, "Wave verification timeout: " + game.Session.Status); return; }
            var actor = game.LocalPlayer; if (actor == null) return;
            identities |= game.Players.Count == peers && game.Players.Values.Select(p => p.Number).Distinct().Count() == peers;
            if (!actor.State.ready) game.Ready(true);
            if (role == "host" && !game.IsPlaying && game.Players.Count == peers) game.TryStartMatch();
            if (!game.IsPlaying || game.Wave == null) return;
            var wave = game.Wave;
            maxActive = Math.Max(maxActive, wave.active);
            if (maxActive > 25) { Finish(false, "Active cap exceeded"); return; }
            firstWave |= wave.number == 1 && wave.total == 8 && wave.spawned > 0;
            if (wave.resting)
            {
                if (wave.number != 1 || wave.total != 8 || wave.spawned != 8 || wave.active != 0 || wave.restRemaining > 10.01f) { Finish(false, "Invalid rest state"); return; }
                restSeen = true; if (restAt < 0) restAt = Time.realtimeSinceStartup;
            }
            if (role == "host")
            {
                foreach (var zombie in UnityEngine.Object.FindObjectsByType<ZombieHealth>())
                {
                    if (zombie.IsDead) continue;
                    zombie.GetComponent<ZombieAI>().enabled = false; zombie.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
                    if (!born.ContainsKey(zombie)) born[zombie] = Time.realtimeSinceStartup;
                    if (wave.number == 1 && Time.realtimeSinceStartup - born[zombie] > 0.25f) zombie.ReceiveDamage(new DamageInfo(null, int.MaxValue, zombie.transform.position, Vector2.zero));
                }
            }
            if (wave.number != 2 || wave.spawned < 2) return;
            secondHealth |= game.Latest?.zombies != null && game.Latest.zombies.Length > 0 && game.Latest.zombies.All(z => z.type == 0 && z.health == 108);
            if (!firstWave || !restSeen || wave.total != 12 || !secondHealth || !identities || Time.realtimeSinceStartup - restAt < 9.5f) { Finish(false, "Missing progression, health scaling or rest"); return; }
            if (role == "host" && !Enumerable.Range(1, peers - 1).All(i => File.Exists(Path.Combine(folder, "client" + i + ".json")))) return;
            Finish(true, "Wave 1 (8), ten-second rest, wave 2 (12), normal HP 108 and wave state replicated");
        }
        private void Finish(bool success, string detail)
        {
            File.WriteAllText(Path.Combine(folder, role + ".json"), JsonUtility.ToJson(new Report { success = success, detail = detail,
                role = role, firstWave = firstWave, restSeen = restSeen, secondHealth = secondHealth, identities = identities,
                maxActive = maxActive, checksum = game.Map?.Checksum() }, true));
            enabled = false;
        }
        [Serializable] private sealed class Report { public bool success, firstWave, restSeen, secondHealth, identities; public int maxActive; public string role, detail, checksum; }
    }
}
