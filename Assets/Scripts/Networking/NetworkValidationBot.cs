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
        private bool gotPosition, moved, uniqueActorsSeen;
        private int peers = 2;
        private bool victory;
        private bool themeCycle;
        private int targetRounds = 2;
        private int activeRound;
        private readonly System.Collections.Generic.Dictionary<int, string> frozenResults = new System.Collections.Generic.Dictionary<int, string>();
        private readonly System.Collections.Generic.Dictionary<int, float> resultTimes = new System.Collections.Generic.Dictionary<int, float>();
        private readonly System.Collections.Generic.HashSet<ulong> clientKills = new System.Collections.Generic.HashSet<ulong>();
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
            peers = int.Parse(Arg("--zs-players") ?? "2"); game.Session.SetCapacity(peers);
            victory = Arg("--zs-victory") == "1"; game.VictoryTestMode = victory;
            themeCycle = Arg("--zs-theme-cycle") == "1"; if (themeCycle) targetRounds = 3;
            if (victory) deadline = Time.realtimeSinceStartup + 100;
            var port = ushort.Parse(Arg("--zs-port") ?? "7788");
            if (Arg("--zs-pvp") == "1")
            {
                if (int.TryParse(Arg("--zs-theme"), out var theme) && Enum.IsDefined(typeof(ZombieSurvival.Maps.MapTheme), theme)) game.SelectedTheme = (ZombieSurvival.Maps.MapTheme)theme;
                game.gameObject.AddComponent<NetworkPvpValidationBot>().Configure(game, role, folder, peers, port); enabled = false; return;
            }
            if (Arg("--zs-shop") == "1") { game.gameObject.AddComponent<NetworkShopValidationBot>().Configure(game, role, folder, peers, port); enabled = false; return; }
            if (Arg("--zs-waves") == "1") { game.gameObject.AddComponent<NetworkWaveValidationBot>().Configure(game, role, folder, peers, port); enabled = false; return; }
            if (!game.Session.StartSession(role == "host", "127.0.0.1", port, "Test " + role)) Finish(false, "StartSession failed");
        }
        private void Update()
        {
            if (string.IsNullOrEmpty(role)) return;
            if (Time.realtimeSinceStartup > deadline) { Finish(false, "Timeout: " + game.Session.Status); return; }
            if (role == "rejected")
            {
                if (game.Session.Status.StartsWith("Desconectado")) Finish(true, "Extra player rejected by capacity limit");
                return;
            }
            var actor = game.LocalPlayer;
            if (actor == null) return;
            if (victory && game.Result != null) { HandleVictory(); return; }
            uniqueActorsSeen |= game.Players.Count == peers && game.Players.Values.Select(p => p.State.number).Distinct().Count() == peers && game.Players.Values.Select(p => p.State.sessionId).Distinct().Count() == peers;
            if (!actor.State.ready) game.Ready(true);
            if (role == "host")
            {
                if (game.Latest?.players != null) foreach (var item in game.Latest.players) if (item.id != 0 && item.kills >= 1) clientKills.Add(item.id);
                if (game.Players.Count == peers)
                {
                    File.WriteAllText(Path.Combine(folder, "connected.flag"), "two peers connected");
                    if (!game.IsPlaying) game.TryStartMatch();
                }
                var reports = peers == 2 ? File.Exists(Path.Combine(folder, "client.json")) : Enumerable.Range(1, peers - 1).All(i => File.Exists(Path.Combine(folder, "client" + i + ".json")));
                if (game.MaxObservedPlayers == peers && game.InputOwnerCount == peers - 1 && clientKills.Count == peers - 1 && game.Players.Count == 1 && reports && File.Exists(Path.Combine(folder, "rejected.json")))
                    Finish(true, "All peers connected; remote inputs, kills and rewards validated; extra peer rejected; disconnected clients removed");
                return;
            }
            if (!game.IsPlaying) return;
            if (playingSince < 0 || activeRound != game.CurrentRound) { activeRound = game.CurrentRound; playingSince = Time.realtimeSinceStartup; initialPosition = actor.State.position; gotPosition = true; moved = false; successAt = -1; nextFire = 0; }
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
                var heading = game.Latest.zombies.OrderBy(z => Vector2.Distance(z.position, actor.State.position)).First().position - actor.State.position;
                input.angle = Mathf.Atan2(heading.y, heading.x) * Mathf.Rad2Deg - 90;
                if (elapsed > 0.6f && Time.realtimeSinceStartup >= nextFire) { input.fire = true; nextFire = Time.realtimeSinceStartup + 0.25f; }
            }
            if (victory)
            {
                if (actor.State.number != 2 || actor.State.ammo == 0 || actor.State.reload > 0) input.fire = false;
                if (actor.State.number == 2 && actor.State.ammo == 0 && actor.State.reload <= 0) input.reload = true;
            }
            game.Submit(input);
            if (!victory && moved && game.Players.Count == peers && actor.State.kills == 1 && actor.State.coins == 600 && actor.State.ammo == 8 && game.Map != null)
            {
                successAt = Time.realtimeSinceStartup;
                Write(true, "Map checksum reconstructed; movement, four shots, ammunition, kill and reward replicated");
            }
        }
        private void HandleVictory()
        {
            var result = game.Result; var json = JsonUtility.ToJson(result, true);
            if (!frozenResults.ContainsKey(result.round))
            {
                if (game.IsPlaying || result.standings.Length != peers || result.standings[0].kills != 30 || result.standings[0].number != 2 || result.mapChecksum != game.Map.Checksum() || result.theme != game.Map.theme || themeCycle && (int)game.Map.theme != result.round - 1) { Finish(false, "Invalid synchronized result"); return; }
                frozenResults[result.round] = json; resultTimes[result.round] = Time.realtimeSinceStartup;
                game.Submit(new NetworkInput { fire = true, melee = true, reload = true, move = Vector2.one });
            }
            if (frozenResults[result.round] != json) { Finish(false, "Result changed after finish"); return; }
            if (Time.realtimeSinceStartup - resultTimes[result.round] < 0.4f) return;
            File.WriteAllText(Path.Combine(folder, role + "-round" + result.round + ".json"), json);
            if (role == "host")
            {
                var acknowledged = Enumerable.Range(1, peers - 1).All(i => File.Exists(Path.Combine(folder, "client" + i + "-round" + result.round + ".json")));
                if (!acknowledged) return;
                if (result.round < targetRounds) { game.ReturnToLobby(); if (themeCycle) game.SelectedTheme = (ZombieSurvival.Maps.MapTheme)result.round; return; }
                if (Enumerable.Range(1, peers - 1).All(i => File.Exists(Path.Combine(folder, "client" + i + ".json")))) Finish(true, targetRounds + " complete 30-kill rounds, frozen results received by all peers and replay completed");
            }
            else if (result.round >= targetRounds)
            {
                if (successAt < 0) { successAt = Time.realtimeSinceStartup; Write(true, targetRounds + " authoritative 30-kill results received; lobby and new map replay verified"); }
                if (Time.realtimeSinceStartup - successAt > 4) { game.Session.StopSession(); enabled = false; Application.Quit(0); }
            }
        }
        private void Write(bool success, string detail)
        {
            var report = new Report { success = success, detail = detail, role = role, checksum = game.Map?.Checksum(), twoPlayers = game.HadTwoPlayers,
                serverInput = game.ClientInputSeen, serverKill = game.ClientKillSeen, moved = moved, peerCount = game.MaxObservedPlayers,
                uniqueActors = uniqueActorsSeen, visualEvents = game.ReceivedVisualEvents, localEffects = Presentation.PresentationSystem.For(game.WorldScene)?.EventCount ?? 0, renderedRemoteEffects = Presentation.PresentationSystem.For(game.WorldScene)?.RemoteEventCount ?? 0 };
            File.WriteAllText(Path.Combine(folder, role + ".json"), JsonUtility.ToJson(report, true));
        }
        private void Finish(bool success, string detail) { Write(success, detail); enabled = false; Application.Quit(success ? 0 : 1); }
        [Serializable] private sealed class Report
        {
            public bool success, twoPlayers, serverInput, serverKill, moved, uniqueActors;
            public int peerCount;
            public int visualEvents, localEffects, renderedRemoteEffects;
            public string role, detail, checksum;
        }
    }
}
