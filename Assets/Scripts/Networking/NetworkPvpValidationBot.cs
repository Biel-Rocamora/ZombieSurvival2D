using System;
using System.IO;
using System.Linq;
using UnityEngine;
using ZombieSurvival.Gameplay;
using ZombieSurvival.Player;
using ZombieSurvival.UI;
using ZombieSurvival.Weapons;

namespace ZombieSurvival.Networking
{
    // Runs only when the executable receives --zs-pvp 1. Damage fixtures run on host;
    // client purchases still use the real transport and owner-validated shop service.
    public sealed class NetworkPvpValidationBot : MonoBehaviour
    {
        private NetworkGameManager game;
        private string role, folder;
        private int peers, stage;
        private float deadline, next;
        private bool purchaseSent, lobbySeen, deathSeen, ammoSeen;
        public void Configure(NetworkGameManager manager, string name, string output, int count, ushort port)
        {
            game = manager; role = name; folder = output; peers = count; deadline = Time.realtimeSinceStartup + 75;
            game.TestMode = true; game.WaveTestMode = true; game.SelectedMode = MatchMode.PlayerVersusPlayer;
            if (!game.Session.StartSession(role == "host", "127.0.0.1", port, "PvP " + role)) Finish(false, "Session failed");
        }
        private string Flag(string name) => Path.Combine(folder, name + ".flag");
        private bool ClientsFlag(string suffix) => Enumerable.Range(1, peers - 1).All(i => File.Exists(Flag("client" + i + suffix)));
        private void Update()
        {
            if (Time.realtimeSinceStartup > deadline) { Finish(false, "Timeout at stage " + stage + ": " + game.Session.Status); return; }
            var actor = game.LocalPlayer; if (actor == null || game.Latest == null || game.Players.Count != peers) return;
            if (game.LobbyMode == MatchMode.PlayerVersusPlayer && !game.IsPlaying && game.Result == null)
            { lobbySeen = true; File.WriteAllText(Flag(role + "-lobby"), "PvP lobby replicated"); }
            if (!actor.State.ready && game.Result == null) game.Ready(true);
            if (role != "host") { Client(actor); return; }
            Host(actor);
        }
        private void Client(NetworkPlayer actor)
        {
            var victim = game.Latest.players.FirstOrDefault(p => p.number == 2);
            if (victim != null && victim.health == 0 && victim.respawn > 0) { deathSeen = true; File.WriteAllText(Flag(role + "-death"), "Authoritative death/respawn received"); }
            if (game.Result != null)
            {
                var result = game.Result;
                Finish(lobbySeen && deathSeen && ammoSeen && result.mode == MatchMode.PlayerVersusPlayer && result.goal == 10 && result.winnerId == 0 && result.standings[0].kills == 10,
                    "Lobby mode, supply reserve, purchase, death countdown and ten-kill PvP result replicated"); return;
            }
            if (!game.IsPlaying || game.ActiveMode != MatchMode.PlayerVersusPlayer || game.Wave?.running != true) return;
            var ammunition = actor.GetComponent<WeaponInventory>().Current;
            ammoSeen |= ammunition != null && actor.State.reserve == ammunition.Data.magazineSize * 2 && ammunition.Reserve == actor.State.reserve;
            // Replica health must ignore locally applied damage.
            var hp = actor.GetComponent<PlayerHealth>(); var before = hp.Health;
            hp.ReceiveDamage(new DamageInfo(null, 1000, actor.transform.position, Vector2.zero));
            if (hp.Health != before) { Finish(false, "Replica applied damage locally"); return; }
            if (!purchaseSent && actor.State.health == 50 && actor.State.coins == 500)
            {
                var ui = actor.GetComponent<PlayerShopUI>(); if (ui == null || !ui.TryOpen()) return;
                ui.Buy("medkit"); purchaseSent = true;
            }
            if (purchaseSent && ammoSeen && game.LastPurchaseResult?.success == true && actor.State.health == 100 && actor.State.coins == 200)
                File.WriteAllText(Flag(role + "-shop"), "Remote supply reserve, UI medkit purchase and exact wallet replicated");
        }
        private void Host(NetworkPlayer actor)
        {
            if (stage == 0)
            {
                if (!ClientsFlag("-lobby") || !game.TryStartMatch()) return;
                foreach (var other in game.Players.Values)
                {
                    var ammunition = other.GetComponent<WeaponInventory>().Current; ammunition.ApplyReplica(ammunition.Magazine, 0, 0);
                    var supplies = AmmoSupplyWorld.For(game.WorldScene);
                    if (supplies.TryCollect(other.gameObject, Time.time) <= 0) { Finish(false, "Authoritative supply refill failed: player=" + other.Number + " playing=" + game.IsPlaying + " health=" + other.GetComponent<PlayerHealth>().Health + " distance=" + supplies.Nearest(other.GetComponent<Rigidbody2D>().position) + " actorScene=" + other.gameObject.scene.name + " supplyScene=" + supplies.gameObject.scene.name + " reserve=" + ammunition.Reserve); return; }
                    var hp = other.GetComponent<PlayerHealth>();
                    if (other.OwnerId != 0)
                    {
                        var point = game.ShopPositions[0] + Vector2.right * ((other.Number - 2) * 0.6f);
                        other.GetComponent<Rigidbody2D>().position = point; other.transform.position = point;
                        hp.ReceiveDamage(new DamageInfo(null, 50, point, Vector2.zero));
                    }
                    hp.Protect(60);
                }
                stage = 1; return;
            }
            var target = game.Players.Values.First(p => p.Number == 2); var health = target.GetComponent<PlayerHealth>();
            var stats = actor.GetComponent<PlayerRewards>();
            if (stage == 1)
            {
                if (!ClientsFlag("-shop") || game.Latest.zombies.Length == 0) return;
                for (var i = 0; i < 35; i++) stats.RecordKill(100);
                if (game.Result != null || stats.PlayerKills != 0) { Finish(false, "Zombie kills advanced PvP"); return; }
                health.Protect(0); health.ReceiveDamage(new DamageInfo(actor.gameObject, 1000, target.transform.position, Vector2.zero));
                stage = 2; next = Time.realtimeSinceStartup + 5.3f; return;
            }
            if (stage == 2)
            {
                if (!ClientsFlag("-death") || Time.realtimeSinceStartup < next || !health.IsAlive) return;
                if (!health.IsProtected || stats.PlayerKills != 1) { Finish(false, "Real respawn/protection failed"); return; }
                stage = 3; next = Time.realtimeSinceStartup;
            }
            if (stage == 3 && Time.realtimeSinceStartup >= next && game.Result == null)
            {
                target.GetComponent<PlayerRespawn>().Cancel(); health.SetAuthority(true); health.ResetHealth();
                health.ReceiveDamage(new DamageInfo(actor.gameObject, 1000, target.transform.position, Vector2.zero)); next = Time.realtimeSinceStartup + 0.15f;
            }
            if (game.Result != null && Enumerable.Range(1, peers - 1).All(i => File.Exists(Path.Combine(folder, "client" + i + ".json"))))
                Finish(stats.PlayerKills == 10 && game.Result.mode == MatchMode.PlayerVersusPlayer && game.Result.goal == 10,
                    "Four peers; live zombies; three remote shop buyers; real five-second respawn; PvP score and frozen victory");
        }
        private void Finish(bool success, string detail)
        {
            File.WriteAllText(Path.Combine(folder, role + ".json"), JsonUtility.ToJson(new Report { success = success, detail = detail, role = role, checksum = game.Map?.Checksum(), result = game.Result }, true));
            enabled = false;
        }
        [Serializable] private sealed class Report { public bool success; public string detail, role, checksum; public MatchResult result; }
    }
}
