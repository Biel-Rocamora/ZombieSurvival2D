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
using ZombieSurvival.Zombies;
using Object = UnityEngine.Object;
using Debug = UnityEngine.Debug;
namespace ZombieSurvival.Editor
{
    [InitializeOnLoad] public static class PhaseTenValidation
    {
        [MenuItem("Tools/Zombie Survival/Validate Phase 10 Rules")]
        public static void ValidateRules() { SessionState.SetBool("ZombieSurvival.Phase10", true); EditorApplication.EnterPlaymode(); }
        static PhaseTenValidation()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("ZombieSurvival.Phase10", false)) return;
                SessionState.EraseBool("ZombieSurvival.Phase10");
                EditorApplication.delayCall += async () => { try { await Rules(); } finally { EditorApplication.ExitPlaymode(); } };
            };
        }
        private static async Task Rules()
        {
            var report = new StringBuilder(); Scene sandbox = default; Gamepad device = null; var errors = 0;
            Application.LogCallback capture = (message, stack, type) => { if (type == LogType.Exception || type == LogType.Error) { errors++; report.AppendLine(message); } };
            Application.logMessageReceived += capture;
            try
            {
                int living = 0, calls = 0; bool accept = false;
                var director = new WaveDirector((type, scale) => { calls++; if (!accept) return false; living++; return true; }, () => living);
                director.Begin(); for (var i = 0; i < 3; i++) director.Tick(1);
                Require(director.Snapshot().spawned == 0 && !director.Snapshot().resting, "Blocked spawn consumed budget"); accept = true;
                for (var wave = 1; wave <= 20; wave++)
                {
                    var total = 8 + (wave - 1) * 4;
                    Require(director.Snapshot().number == wave && director.Snapshot().total == total, "Wave count formula");
                    var unlocked = Enumerable.Range(0, total).Select(i => WaveDirector.KindFor(wave, i)).Distinct().ToArray();
                    Require(wave >= 3 || unlocked.SequenceEqual(new[] { ZombieKind.Normal }), "Early special type");
                    if (wave == 3) Require(unlocked.Contains(ZombieKind.Runner), "Runner missing");
                    if (wave == 5) Require(unlocked.Contains(ZombieKind.Tank), "Tank missing");
                    if (wave == 6) Require(unlocked.Contains(ZombieKind.Toxic), "Toxic missing");
                    if (wave == 7) Require(unlocked.Contains(ZombieKind.Explosive), "Explosive missing");
                    if (wave == 8) Require(unlocked.Length == 5, "Mixed wave missing types");
                    if (wave % 10 == 0) Require(unlocked.Contains(ZombieKind.Boss), "Boss missing");
                    while (director.Snapshot().spawned < total)
                    {
                        if (living == 25) { var before = calls; director.Tick(1); Require(calls == before, "Exceeded 25 active"); living = 0; }
                        director.Tick(0.5f); Require(living <= 25, "Active overflow");
                    }
                    living = 1; director.Tick(1); Require(!director.Snapshot().resting, "Rest with living enemy");
                    living = 0; director.Tick(0.01f); Require(director.Snapshot().restRemaining == 10, "Rest duration");
                    director.Tick(9.99f); Require(director.Snapshot().number == wave && director.Snapshot().resting, "Early next wave");
                    director.Tick(0.02f); Require(director.Snapshot().number == wave + 1, "Next wave not started");
                }
                director.Stop(); var frozen = calls; director.Tick(100); Require(calls == frozen && !director.Snapshot().running, "Stopped wave spawned");
                director.Begin(); Require(director.Snapshot().number == 1 && director.Snapshot().spawned == 0, "Replay wave reset");
                report.AppendLine("PASS: waves 1-20, exact budgets, unlocks, boss every ten, ten-second rests, blocked retries, cap 25, stop and replay");
                sandbox = SceneManager.CreateScene("Wave validation " + Guid.NewGuid(), new CreateSceneParameters(LocalPhysicsMode.Physics2D));
                var root = new GameObject("Wave test world"); SceneManager.MoveGameObjectToScene(root, sandbox);
                var nav = root.AddComponent<ZombieNavigation>(); var grid = new NavigationGrid(70, 70, new Vector2(-35, -35));
                for (var y = 0; y < 70; y++) for (var x = 0; x < 70; x++) grid.Set(x, y, true); nav.UseGrid(grid);
                var spawner = root.AddComponent<ZombieSpawner>(); spawner.enabled = false;
                var names = new[] { "Normal", "Runner", "Tank", "Toxic", "Explosive", "Boss" };
                var prefabs = names.Select(n => AssetDatabase.LoadAssetAtPath<GameObject>(CompleteProjectGenerator.Root + "/Prefabs/Zombie" + n + ".prefab")).ToArray();
                spawner.Configure(prefabs, nav, Array.Empty<Vector2>(), false);
                ZombieAI first = null;
                for (var i = 0; i < 25; i++)
                {
                    var zombie = spawner.TrySpawn(0, new Vector2(-20 + i % 6 * 2, -20 + i / 6 * 2), WaveDirector.HealthMultiplier(2));
                    Require(zombie != null && zombie.GetComponent<ZombieHealth>().Health == 108 && zombie.GetComponent<ZombieHealth>().Data.health == 100, "Scaled spawn modified asset or failed");
                    zombie.enabled = false; if (first == null) first = zombie; Physics2D.SyncTransforms();
                }
                Require(spawner.ActiveCount == 25 && spawner.TrySpawn(0, Vector2.zero) == null, "Spawner cap");
                first.GetComponent<ZombieHealth>().ReceiveDamage(new DamageInfo(null, int.MaxValue, first.transform.position, Vector2.zero));
                var boss = spawner.TrySpawn(5, Vector2.zero, WaveDirector.HealthMultiplier(10));
                Require(boss != null && boss.GetComponent<ZombieHealth>().Health == 2580 && boss.GetComponent<ZombieHealth>().Data.health == 1500, "Boss scaling"); boss.enabled = false;
                spawner.SetAuthority(false); Require(spawner.TrySpawn(0, Vector2.one * 10) == null, "Non-authority spawned"); spawner.Clear();
                report.AppendLine("PASS: real prefabs in isolated 2D physics scene; 25 active cap, slot reuse, normal 108 HP, boss 2580 HP, unchanged assets and authority gate");
                var unload = SceneManager.UnloadSceneAsync(sandbox); while (!unload.isDone) await Task.Yield(); sandbox = default;
                device = InputSystem.AddDevice<Gamepad>(); var operation = SceneManager.LoadSceneAsync(CompleteProjectGenerator.Root + "/Scenes/LocalTest.unity"); while (!operation.isDone) await Task.Yield();
                var manager = Object.FindAnyObjectByType<LocalMultiplayerManager>(); manager.enabled = false;
                Require(manager.StartLocal(2, new[] { device }, true) && manager.Wave.running && manager.Wave.number == 1 && manager.Wave.total == 8, "Local wave not started");
                for (var i = 0; i < 30; i++) manager.Players[0].GetComponent<PlayerRewards>().RecordKill(100);
                manager.SimulateWaves(100); Require(!manager.Wave.running && manager.Result != null, "Victory did not stop waves");
                manager.StopLocal(); Require(manager.Wave.number == 0 && !manager.Wave.running, "Lobby wave reset");
                Require(manager.StartLocal(2, new[] { device }, true) && manager.Wave.number == 1 && manager.Wave.spawned == 0, "Local replay wave reset"); manager.StopLocal();
                Require(manager.StartLocal(2, new[] { device }, false) && !manager.Wave.running, "Legacy no-zombie tests enabled waves"); manager.StopLocal();
                Require(errors == 0, "Runtime errors logged"); report.AppendLine("PASS: local match starts waves, victory freezes progression, lobby/replay reset and no-zombie fixture remains isolated");
                report.AppendLine("PHASE 10 RULES PASSED");
            }
            catch (Exception exception) { report.AppendLine("PHASE 10 RULES FAILED: " + exception); Debug.LogException(exception); }
            finally { if (sandbox.IsValid()) SceneManager.UnloadSceneAsync(sandbox); if (device != null && device.added) InputSystem.RemoveDevice(device); Application.logMessageReceived -= capture; File.WriteAllText("Temp/phase10-rules.txt", report.ToString()); }
        }
        [MenuItem("Tools/Zombie Survival/Validate Phase 10 Network (four processes)")]
        public static async void ValidateNetwork()
        {
            var folder = Path.GetFullPath("Temp/WaveValidation-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(folder);
            var report = new StringBuilder(); var processes = new List<Process>();
            try
            {
                PhaseSixValidation.Build(); var roles = new[] { "host", "client1", "client2", "client3" };
                foreach (var role in roles) { processes.Add(Launch(role, folder)); await Task.Delay(role == "host" ? 1200 : 700); }
                var deadline = DateTime.UtcNow.AddSeconds(75);
                while (roles.Any(role => !File.Exists(Path.Combine(folder, role + ".json"))) && DateTime.UtcNow < deadline) await Task.Delay(250);
                string checksum = null;
                foreach (var role in roles)
                {
                    var json = File.ReadAllText(Path.Combine(folder, role + ".json")); report.AppendLine(role + ": " + json);
                    var item = JsonUtility.FromJson<Report>(json);
                    Require(item.success && item.firstWave && item.restSeen && item.secondHealth && item.identities && item.maxActive <= 25, "Wave evidence failed: " + role);
                    Require(checksum == null || checksum == item.checksum, "Map mismatch"); checksum = item.checksum;
                }
                report.AppendLine("PHASE 10 NETWORK PASSED - four independent Windows processes, real ten-second rest and scaled live spawns");
            }
            catch (Exception exception) { report.AppendLine("PHASE 10 NETWORK FAILED: " + exception); Debug.LogException(exception); }
            finally { report.AppendLine("Evidence folder: " + folder); File.WriteAllText("Temp/phase10-network.txt", report.ToString()); foreach (var process in processes) { try { if (!process.HasExited) process.Kill(); } catch (InvalidOperationException) { } process.Dispose(); } }
        }
        private static Process Launch(string role, string folder) => Process.Start(new ProcessStartInfo { FileName = Path.GetFullPath("Builds/LAN/ZombieSurvival2D.exe"), WorkingDirectory = Path.GetFullPath("Builds/LAN"),
            Arguments = "-batchmode -nographics --zs-role " + role + " --zs-players 4 --zs-waves 1 --zs-port 17778 --zs-results \"" + folder + "\" -logFile \"" + Path.Combine(folder, role + ".log") + "\"", UseShellExecute = false, CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden });
        private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
        [Serializable] private sealed class Report { public bool success = false, firstWave = false, restSeen = false, secondHealth = false, identities = false; public int maxActive = 0; public string checksum = null; }
    }
}
