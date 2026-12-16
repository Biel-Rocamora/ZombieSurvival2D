using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Debug = UnityEngine.Debug;
namespace ZombieSurvival.Editor
{
    public static class PhaseSixValidation
    {
        [MenuItem("Tools/Zombie Survival/Build LAN Test")]
        public static void Build()
        {
            var result = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = System.IO.File.Exists(CompleteProjectGenerator.Root + "/Scenes/MainMenu.unity")
                    ? new[] { CompleteProjectGenerator.Root + "/Scenes/MainMenu.unity", CompleteProjectGenerator.Root + "/Scenes/NetworkTest.unity", CompleteProjectGenerator.Root + "/Scenes/LocalTest.unity" }
                    : System.IO.File.Exists(CompleteProjectGenerator.Root + "/Scenes/LocalTest.unity")
                    ? new[] { CompleteProjectGenerator.Root + "/Scenes/NetworkTest.unity", CompleteProjectGenerator.Root + "/Scenes/LocalTest.unity" }
                    : new[] { CompleteProjectGenerator.Root + "/Scenes/NetworkTest.unity" }, target = BuildTarget.StandaloneWindows64,
                locationPathName = "Builds/LAN/ZombieSurvival2D.exe", options = BuildOptions.Development });
            if (result.summary.result != BuildResult.Succeeded) throw new InvalidOperationException("LAN build failed: " + result.summary.result);
            Debug.Log("LAN build PASSED");
        }
        [MenuItem("Tools/Zombie Survival/Validate Phase 6 (three processes)")]
        public static async void Validate()
        {
            var folder = Path.GetFullPath("Temp/NetworkValidation-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(folder);
            var executable = Path.GetFullPath("Builds/LAN/ZombieSurvival2D.exe");
            Process host = null, client = null, rejected = null;
            try
            {
                Build(); host = Launch(executable, "host", folder); await Task.Delay(1500); client = Launch(executable, "client", folder);
                var deadline = DateTime.UtcNow.AddSeconds(50);
                while (!File.Exists(Path.Combine(folder, "connected.flag")) && DateTime.UtcNow < deadline) await Task.Delay(200);
                if (!File.Exists(Path.Combine(folder, "connected.flag"))) throw new InvalidOperationException("Two processes did not connect");
                rejected = Launch(executable, "rejected", folder);
                while ((!File.Exists(Path.Combine(folder, "host.json")) || !File.Exists(Path.Combine(folder, "client.json")) || !File.Exists(Path.Combine(folder, "rejected.json"))) && DateTime.UtcNow < deadline) await Task.Delay(200);
                var report = "Phase 6: three standalone processes, loopback UDP\n";
                string checksum = null;
                foreach (var role in new[] { "host", "client", "rejected" })
                {
                    var path = Path.Combine(folder, role + ".json");
                    if (!File.Exists(path)) throw new InvalidOperationException("Missing process report: " + role + " (logs in " + folder + ")");
                    var json = File.ReadAllText(path); report += role + ": " + json + "\n";
                    var result = JsonUtility.FromJson<BasicReport>(json);
                    if (!result.success) throw new InvalidOperationException(role + " failed: " + json);
                    if (role != "rejected")
                    {
                        if (!result.twoPlayers || string.IsNullOrEmpty(result.checksum)) throw new InvalidOperationException("Missing peer/map verification");
                        if (checksum != null && checksum != result.checksum) throw new InvalidOperationException("Peer map checksums differ");
                        checksum = result.checksum;
                    }
                }
                File.WriteAllText("Temp/phase6-results.txt", report + "PHASE 6 VERIFICATION PASSED\nEvidence folder: " + folder);
                Debug.Log("PHASE 6 VERIFICATION PASSED");
            }
            catch (Exception exception) { File.WriteAllText("Temp/phase6-results.txt", "PHASE 6 VERIFICATION FAILED: " + exception + "\nEvidence folder: " + folder); Debug.LogException(exception); }
            finally
            {
                foreach (var process in new[] { host, client, rejected }) if (process != null) { if (!process.HasExited) process.Kill(); process.Dispose(); }
            }
        }
        private static Process Launch(string executable, string role, string folder)
            => Process.Start(new ProcessStartInfo { FileName = executable, WorkingDirectory = Path.GetDirectoryName(executable),
                Arguments = "-batchmode -nographics --zs-role " + role + " --zs-port 17777 --zs-results \"" + folder + "\" -logFile \"" + Path.Combine(folder, role + ".log") + "\"",
                UseShellExecute = false, CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden });
        [Serializable] private sealed class BasicReport { public bool success = false, twoPlayers = false; public string checksum = null; }
    }
}
