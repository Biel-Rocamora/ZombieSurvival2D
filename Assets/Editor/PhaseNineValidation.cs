using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using ZombieSurvival.Gameplay;
using ZombieSurvival.Player;
using ZombieSurvival.Weapons;
using Object = UnityEngine.Object;
using Debug = UnityEngine.Debug;
namespace ZombieSurvival.Editor
{
    [InitializeOnLoad] public static class PhaseNineValidation
    {
        [MenuItem("Tools/Zombie Survival/Validate Phase 9 Rules")]
        public static void ValidateRules() { SessionState.SetBool("ZombieSurvival.Phase9Rules", true); EditorApplication.EnterPlaymode(); }
        static PhaseNineValidation()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("ZombieSurvival.Phase9Rules", false)) return;
                SessionState.EraseBool("ZombieSurvival.Phase9Rules");
                EditorApplication.delayCall += async () => { try { await Rules(); } finally { EditorApplication.ExitPlaymode(); } };
            };
        }
        private static async Task Rules()
        {
            var report = new StringBuilder(); var objects = new List<GameObject>(); Gamepad device = null;
            try
            {
                var first = new GameObject("Rule first"); objects.Add(first); var a = first.AddComponent<PlayerRewards>();
                var second = new GameObject("Rule second"); objects.Add(second); var b = second.AddComponent<PlayerRewards>();
                double clock = 0; var match = new CompetitiveMatch(() => clock); var finished = 0; match.Finished += _ => finished++;
                match.Register(1, 1, "First", a); match.Register(2, 2, "Second", b); match.Begin();
                clock = 1; b.RecordDamage(20, false); a.RecordDamage(10, false);
                Require(match.Standings()[0].id == 2, "Damage tie-break");
                a.RecordDamage(10, false); a.RecordKill(100); clock = 2; b.RecordKill(100);
                Require(match.Standings()[0].id == 1, "Last kill time tie-break");
                for (var i = 1; i < 29; i++) a.RecordKill(100);
                Require(match.Result == null && a.Kills == 29, "Premature victory");
                a.RecordKill(100); var frozen = JsonUtility.ToJson(match.Result); b.RecordKill(100); a.RecordDamage(99, true); a.RecordShot(1);
                Require(finished == 1 && match.Result.winnerId == 1 && a.Kills == 30 && b.Kills == 1 && JsonUtility.ToJson(match.Result) == frozen, "Finish latch/stat freeze");
                match.ToLobby(); match.Begin(); Require(match.Round == 2 && a.Kills == 0 && b.Kills == 0 && a.Coins == 500, "Round reset");
                a.RecordShot(8); a.RecordDamage(5, true); Require(Mathf.Abs(match.Standings().First(r => r.id == 1).accuracy - 12.5f) < 0.001f, "Pellet accuracy");
                match.Clear(); report.AppendLine("PASS: 29/30 threshold, one winner, frozen statistics, tie-breaks, reset and pellet accuracy");
                var body = first.AddComponent<Rigidbody2D>(); body.gravityScale = 0; var health = first.AddComponent<PlayerHealth>();
                var respawn = first.AddComponent<PlayerRespawn>(); var restored = false;
                respawn.Configure(() => true, () => new[] { new Vector2(11, 12) }, () => restored = true); a.RecordKill(100);
                var kills = a.Kills; var coins = a.Coins;
                health.ReceiveDamage(new DamageInfo(null, 100, Vector2.zero, Vector2.zero));
                Require(!health.IsAlive && respawn.Remaining == 5, "Death countdown");
                respawn.Simulate(4.9f); Require(!health.IsAlive, "Early respawn"); respawn.Simulate(0.2f);
                Require(restored && health.Health == 100 && health.IsProtected && body.position == new Vector2(11, 12), "Respawn state");
                health.ReceiveDamage(new DamageInfo(null, 10, Vector2.zero, Vector2.zero)); Require(health.Health == 100, "Protection damage");
                health.Simulate(2.01f); health.ReceiveDamage(new DamageInfo(null, 10, Vector2.zero, Vector2.zero));
                Require(health.Health == 90 && a.Kills == kills && a.Coins == coins, "Protection expiry/preserved rewards");
                report.AppendLine("PASS: five-second respawn, 100 HP, preserved kills/coins and two-second invulnerability");
                foreach (var obj in objects) Object.Destroy(obj); objects.Clear();
                device = InputSystem.AddDevice<Gamepad>();
                var operation = SceneManager.LoadSceneAsync(CompleteProjectGenerator.Root + "/Scenes/LocalTest.unity"); while (!operation.isDone) await Task.Yield();
                var manager = Object.FindAnyObjectByType<LocalMultiplayerManager>(); Require(manager.StartLocal(2, new[] { device }, false), "Local session start");
                for (var i = 0; i < 30; i++) manager.Players[0].GetComponent<PlayerRewards>().RecordKill(100);
                Require(manager.Result != null && manager.Result.standings[0].kills == 30 && manager.Players.All(p => !p.GetComponent<PlayerController2D>().enabled), "Local shared victory");
                manager.StopLocal(); Require(manager.StartLocal(2, new[] { device }, false) && manager.Result == null && manager.Players.All(p => p.ViewKills == 0), "Local replay reset"); manager.StopLocal();
                report.AppendLine("PASS: split-screen uses shared rules, freezes all actors and restarts with clean statistics");
                report.AppendLine("PHASE 9 RULES PASSED");
            }
            catch (Exception exception) { report.AppendLine("PHASE 9 RULES FAILED: " + exception); Debug.LogException(exception); }
            finally { foreach (var obj in objects) Object.Destroy(obj); if (device != null && device.added) InputSystem.RemoveDevice(device); File.WriteAllText("Temp/phase9-rules.txt", report.ToString()); }
        }
        [MenuItem("Tools/Zombie Survival/Validate Phase 9 Network (two rounds)")]
        public static async void ValidateNetwork()
        {
            var folder = Path.GetFullPath("Temp/VictoryValidation-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(folder);
            var processes = new List<Process>(); var report = new StringBuilder();
            try
            {
                PhaseSixValidation.Build(); var roles = new[] { "host", "client1", "client2", "client3" };
                foreach (var role in roles) { processes.Add(Launch(role, folder)); await Task.Delay(role == "host" ? 1200 : 700); }
                var deadline = DateTime.UtcNow.AddSeconds(115);
                while (roles.Any(role => !File.Exists(Path.Combine(folder, role + ".json"))) && DateTime.UtcNow < deadline)
                {
                    foreach (var role in roles)
                    {
                        var path = Path.Combine(folder, role + ".json");
                        if (File.Exists(path) && !JsonUtility.FromJson<Report>(File.ReadAllText(path)).success) throw new InvalidOperationException(role + " failed: " + File.ReadAllText(path));
                    }
                    await Task.Delay(250);
                }
                CheckReports(folder, report);
                report.AppendLine("PHASE 9 NETWORK PASSED - 60 actual projectile kills across two rounds; four independent Windows processes");
            }
            catch (Exception exception) { report.AppendLine("PHASE 9 NETWORK FAILED: " + exception); Debug.LogException(exception); }
            finally
            {
                report.AppendLine("Evidence folder: " + folder); File.WriteAllText("Temp/phase9-network.txt", report.ToString());
                foreach (var process in processes) { try { if (!process.HasExited) process.Kill(); } catch (InvalidOperationException) { } process.Dispose(); }
            }
        }
        [MenuItem("Tools/Zombie Survival/Recheck Latest Phase 9 Evidence")]
        public static void RecheckLatestEvidence()
        {
            var folder = Directory.Exists("Temp") ? Directory.GetDirectories("Temp", "VictoryValidation-*").OrderByDescending(Directory.GetLastWriteTimeUtc).FirstOrDefault() : null;
            if (folder == null) { Debug.LogWarning("Run Validate Phase 9 Network first; no saved evidence found."); return; }
            var report = new StringBuilder();
            try { CheckReports(folder, report); report.AppendLine("PHASE 9 NETWORK PASSED - saved evidence rechecked with microsecond timestamp tolerance"); }
            catch (Exception exception) { report.AppendLine("PHASE 9 NETWORK FAILED: " + exception); Debug.LogException(exception); }
            report.AppendLine("Evidence folder: " + folder); File.WriteAllText("Temp/phase9-network.txt", report.ToString());
        }
        private static void CheckReports(string folder, StringBuilder report)
        {
                var roles = new[] { "host", "client1", "client2", "client3" };
                string previousMap = null;
                foreach (var role in roles)
                {
                    var json = File.ReadAllText(Path.Combine(folder, role + ".json")); var result = JsonUtility.FromJson<Report>(json);
                    Require(result.success && result.peerCount == 4 && result.uniqueActors, role + " failed: " + json); report.AppendLine(role + ": " + json);
                }
                for (var round = 1; round <= 2; round++)
                {
                    string canonical = null;
                    foreach (var role in roles)
                    {
                        var json = File.ReadAllText(Path.Combine(folder, role + "-round" + round + ".json"));
                        var result = JsonUtility.FromJson<MatchResult>(json);
                        Require(result.round == round && result.standings.Length == 4 && result.standings[0].kills == 30 && result.standings[0].number == 2, "Wrong winner");
                        Require(canonical == null || Equivalent(JsonUtility.FromJson<MatchResult>(canonical), result), "Result differs across peers"); canonical = json;
                    }
                    var shared = JsonUtility.FromJson<MatchResult>(canonical); Require(previousMap != shared.mapChecksum, "Replay reused map"); previousMap = shared.mapChecksum;
                    report.AppendLine("ROUND " + round + " same result on all four peers (timestamp tolerance 0.000001s): " + canonical);
                }
        }
        internal static bool Equivalent(MatchResult a, MatchResult b)
        {
            if (a.id != b.id || a.theme != b.theme || a.round != b.round || a.winnerId != b.winnerId || a.winnerName != b.winnerName || a.mapChecksum != b.mapChecksum || Math.Abs(a.elapsed - b.elapsed) > 0.000001 || a.standings.Length != b.standings.Length) return false;
            for (var i = 0; i < a.standings.Length; i++)
            {
                var x = a.standings[i]; var y = b.standings[i];
                if (x.id != y.id || x.number != y.number || x.name != y.name || x.kills != y.kills || x.deaths != y.deaths || x.damage != y.damage || x.shots != y.shots || x.coins != y.coins || x.accuracy != y.accuracy || Math.Abs(x.lastKillTime - y.lastKillTime) > 0.000001) return false;
            }
            return true;
        }
        private static Process Launch(string role, string folder) => Process.Start(new ProcessStartInfo {
            FileName = Path.GetFullPath("Builds/LAN/ZombieSurvival2D.exe"), WorkingDirectory = Path.GetFullPath("Builds/LAN"),
            Arguments = "-batchmode -nographics --zs-role " + role + " --zs-players 4 --zs-victory 1 --zs-port 17777 --zs-results \"" + folder + "\" -logFile \"" + Path.Combine(folder, role + ".log") + "\"",
            UseShellExecute = false, CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden });
        private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
        [Serializable] private sealed class Report { public bool success = false, uniqueActors = false; public int peerCount = 0; }
    }
}
