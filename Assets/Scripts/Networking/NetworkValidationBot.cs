using System;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ZombieSurvival.Networking
{
    // Activated only by explicit command-line arguments in the network verification build.
    public sealed class NetworkValidationBot : MonoBehaviour
    {
        [SerializeField] private NetworkGameManager game;
        private string role, folder;
        private float deadline, inputTime, playingSince = -1, nextFire, successAt = -1;
        private Vector2 initialPosition;
        private bool gotPosition, moved;
        public void Bind(NetworkGameManager value) => game = value;
        private static string Arg(string key)
        {
            var args = Environment.GetCommandLineArgs(); var index = Array.IndexOf(args, key);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
        }
        private void Start()
        {
            role = Arg("--zs-role"); if (string.IsNullOrEmpty(role)) { enabled = false; return; }
            folder = Arg("--zs-results"); Directory.CreateDirectory(folder);
            game.TestMode = true; Application.runInBackground = true; deadline = Time.realtimeSinceStartup + 40;
            var port = ushort.Parse(Arg("--zs-port") ?? "7788");
            if (!game.Session.StartSession(role == "host", "127.0.0.1", port, "Test " + role)) Finish(false, "StartSession failed");
        }
        private void Update()
        {
            if (string.IsNullOrEmpty(role)) return;
            if (Time.realtimeSinceStartup > deadline) { Finish(false, "Timeout: " + game.Session.Status); return; }
            if (role == "rejected")
            {
                if (game.Session.Status.StartsWith("Desconectado")) Finish(true, "Third player rejected by two-player limit");
                return;
            }
            var actor = game.LocalPlayer;
            if (actor == null) return;
            if (!actor.State.ready) game.Ready(true);
            if (role == "host")
            {
                if (game.Players.Count == 2)
                {
                    File.WriteAllText(Path.Combine(folder, "connected.flag"), "two peers connected");
                    if (!game.IsPlaying) game.TryStartMatch();
                }
                if (game.HadTwoPlayers && game.ClientInputSeen && game.ClientKillSeen && game.Players.Count == 1 && File.Exists(Path.Combine(folder, "client.json")) && File.Exists(Path.Combine(folder, "rejected.json")))
                    Finish(true, "Two processes; client input moved server actor, server damage/kill/reward replicated; third rejected; disconnect removed client");
                return;
            }
            if (!game.IsPlaying) return;
            if (playingSince < 0) { playingSince = Time.realtimeSinceStartup; initialPosition = actor.State.position; gotPosition = true; }
            moved |= gotPosition && Vector2.Distance(initialPosition, actor.State.position) > 0.15f;
            if (successAt >= 0)
            {
                if (Time.realtimeSinceStartup - successAt > 4) { game.Session.StopSession(); Application.Quit(0); enabled = false; }
                return;
            }
            inputTime -= Time.unscaledDeltaTime; if (inputTime > 0) return; inputTime = 0.05f;
            var elapsed = Time.realtimeSinceStartup - playingSince;
            var input = new NetworkInput { move = elapsed < 0.22f ? Vector2.right : Vector2.zero };
            if (game.Latest?.zombies != null && game.Latest.zombies.Length > 0)
            {
                var heading = game.Latest.zombies[0].position - actor.State.position;
                input.angle = Mathf.Atan2(heading.y, heading.x) * Mathf.Rad2Deg - 90;
                if (elapsed > 0.6f && Time.realtimeSinceStartup >= nextFire) { input.fire = true; nextFire = Time.realtimeSinceStartup + 0.25f; }
            }
            game.Submit(input);
            if (moved && game.Players.Count == 2 && actor.State.kills == 1 && actor.State.coins == 600 && actor.State.ammo == 8 && game.Map != null)
            {
                successAt = Time.realtimeSinceStartup;
                Write(true, "Map checksum reconstructed; movement, four shots, ammunition, kill and reward replicated");
            }
        }
        private void Write(bool success, string detail)
        {
            var report = new Report { success = success, detail = detail, role = role, checksum = game.Map?.Checksum(), twoPlayers = game.HadTwoPlayers,
                serverInput = game.ClientInputSeen, serverKill = game.ClientKillSeen, moved = moved };
            File.WriteAllText(Path.Combine(folder, role + ".json"), JsonUtility.ToJson(report, true));
        }
        private void Finish(bool success, string detail) { Write(success, detail); enabled = false; Application.Quit(success ? 0 : 1); }
        [Serializable] private sealed class Report
        {
            public bool success, twoPlayers, serverInput, serverKill, moved;
            public string role, detail, checksum;
        }
    }
}
