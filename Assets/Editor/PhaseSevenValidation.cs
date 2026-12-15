using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;
namespace ZombieSurvival.Editor
{
    public static class PhaseSevenValidation
    {
        [MenuItem("Tools/Zombie Survival/Validate Phase 7 (five processes)")]
        public static async void Validate()
        {
            var folder = Path.GetFullPath("Temp/FourPlayers-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(folder);
            var processes = new List<Process>();
            try
            {
                PhaseSixValidation.Build(); processes.Add(Launch("host", folder)); await Task.Delay(1200);
                for (var i = 1; i <= 3; i++) { processes.Add(Launch("client" + i, folder)); await Task.Delay(700); }
                var deadline = DateTime.UtcNow.AddSeconds(55);
                while (!File.Exists(Path.Combine(folder, "connected.flag")) && DateTime.UtcNow < deadline) await Task.Delay(200);
                if (!File.Exists(Path.Combine(folder, "connected.flag"))) throw new InvalidOperationException("Four players did not connect");
                processes.Add(Launch("rejected", folder));
                var roles = new[] { "host", "client1", "client2", "client3", "rejected" };
                foreach (var role in roles) while (!File.Exists(Path.Combine(folder, role + ".json")) && DateTime.UtcNow < deadline) await Task.Delay(200);
                var report = "Phase 7: four participants plus rejected fifth, independent Windows processes\n"; string hash = null;
                foreach (var role in roles)
                {
                    var json = File.ReadAllText(Path.Combine(folder, role + ".json")); var result = JsonUtility.FromJson<Report>(json);
                    report += role + ": " + json + "\n";
                    if (!result.success) throw new InvalidOperationException(role + " failed: " + json);
                    if (role == "rejected") continue;
                    if (result.peerCount != 4 || !result.uniqueActors) throw new InvalidOperationException("Four identities not observed: " + role);
                    if (hash != null && hash != result.checksum) throw new InvalidOperationException("Map mismatch"); hash = result.checksum;
                }
                File.WriteAllText("Temp/phase7-results.txt", report + "PHASE 7 VERIFICATION PASSED\nEvidence folder: " + folder);
                Debug.Log("PHASE 7 VERIFICATION PASSED");
            }
            catch (Exception exception) { File.WriteAllText("Temp/phase7-results.txt", "PHASE 7 VERIFICATION FAILED: " + exception + "\nEvidence folder: " + folder); Debug.LogException(exception); }
            finally { foreach (var process in processes) { try { if (!process.HasExited) process.Kill(); } catch (InvalidOperationException) { } process.Dispose(); } }
        }
        private static Process Launch(string role, string folder) => Process.Start(new ProcessStartInfo {
            FileName = Path.GetFullPath("Builds/LAN/ZombieSurvival2D.exe"), WorkingDirectory = Path.GetFullPath("Builds/LAN"),
            Arguments = "-batchmode -nographics --zs-role " + role + " --zs-players 4 --zs-port 17777 --zs-results \"" + folder + "\" -logFile \"" + Path.Combine(folder, role + ".log") + "\"",
            UseShellExecute = false, CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden });
        [Serializable] private sealed class Report { public bool success = false, uniqueActors = false; public int peerCount = 0; public string checksum = null; }
    }
}
