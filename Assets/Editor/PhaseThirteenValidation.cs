using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using ZombieSurvival.Gameplay;
using ZombieSurvival.Networking;
using ZombieSurvival.Persistence;
using ZombieSurvival.Player;
using ZombieSurvival.UI;
using ZombieSurvival.Weapons;
using Object = UnityEngine.Object;
namespace ZombieSurvival.Editor
{
    [InitializeOnLoad] public static class PhaseThirteenValidation
    {
        [MenuItem("Tools/Zombie Survival/Validate Phase 13 Interfaces")]
        public static void Validate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            CompleteProjectGenerator.Generate(); var path = CompleteProjectGenerator.Root + "/Scenes/MainMenu.unity"; var guid = AssetDatabase.AssetPathToGUID(path);
            CompleteProjectGenerator.Generate(); if (guid != AssetDatabase.AssetPathToGUID(path) || EditorBuildSettings.scenes[0].path != path) throw new InvalidOperationException("Main menu generation/build order");
            EditorApplication.ExecuteMenuItem("Window/General/Game");
            SessionState.SetBool("ZombieSurvival.Phase13", true); EditorApplication.EnterPlaymode();
        }
        static PhaseThirteenValidation()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("ZombieSurvival.Phase13", false)) return;
                SessionState.EraseBool("ZombieSurvival.Phase13"); EditorApplication.delayCall += async () => { try { await Run(); } finally { EditorApplication.ExitPlaymode(); } };
            };
        }
        private static async Task Run()
        {
            var report = new StringBuilder(); var errors = 0; Gamepad device = null; NetworkGameManager network = null;
            var oldVolume = AudioListener.volume; var oldScale = Time.timeScale;
            Application.LogCallback capture = (message, stack, type) => { if (type == LogType.Error || type == LogType.Exception) { errors++; report.AppendLine(type + ": " + message); } };
            Application.logMessageReceived += capture;
            try
            {
                SaveManager.ValidationRoot = Path.GetFullPath("Temp/ProfileValidation-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(SaveManager.Root);
                SettingsUI.Load(); Require(SettingsUI.Data.playerName == "Jugador", "Default profile");
                SettingsUI.Data.playerName = "  Prueba  "; SettingsUI.Data.volume = 4; SettingsUI.Data.port = 0; SettingsUI.Data.indicators = false;
                Require(SettingsUI.Save(), "Settings write"); SettingsUI.Load(); Require(SettingsUI.Data.playerName == "Prueba" && SettingsUI.Data.volume == 1 && SettingsUI.Data.port == 1 && !SettingsUI.Data.indicators, "Settings persistence/clamp");
                File.WriteAllText(Path.Combine(SaveManager.Root, "settings.json"), "not-json"); SettingsUI.Load(); Require(SettingsUI.Data.playerName == "Jugador", "Corrupt settings fallback");
                SettingsUI.Data.port = 17813; SettingsUI.Save();
                Require(!LobbyUI.ValidEndpoint("bad address", "7777") && !LobbyUI.ValidEndpoint("127.0.0.1", "0") && !LobbyUI.ValidEndpoint("127.0.0.1", "65536") && LobbyUI.ValidEndpoint("127.0.0.1", "17813"), "Endpoint validation");
                report.AppendLine("PASS: isolated profile, atomic settings/reload, normalization, corrupt JSON fallback and IP/port validation");
                await Load("MainMenu"); var ui = MainMenuUI.Instance; Require(ui != null, "Main menu component");
                foreach (var page in new[] { MenuPage.Home, MenuPage.Settings, MenuPage.Statistics, MenuPage.Credits }) { ui.Navigate(page); var count = ui.DrawCount; await Wait(0.25f); Require(ui.DrawCount > count, "Page GUI did not render: " + page); }
                ui.Navigate(MenuPage.Home); await Screenshot("MainMenu", report);
                ui.OpenNetwork(false); await WaitScene("NetworkTest"); await Wait(0.3f); network = Object.FindAnyObjectByType<NetworkGameManager>(); ui = MainMenuUI.Instance;
                Require(network != null && ui != null, "Network interface route");
                Require(LobbyUI.Connect(network, true), "Host from interface command"); await Wait(0.4f);
                Require(network.Players.Count == 1 && network.RoomCode.Length == 8 && !network.TryStartMatch(), "Lobby host/room/start gate");
                var draws = ui.DrawCount; await Wait(0.2f); Require(ui.DrawCount > draws, "Lobby not rendering"); await Screenshot("Lobby", report);
                ui.Pause(true); Require(MainMenuUI.InputBlocked && Time.timeScale == oldScale, "Network pause froze authority"); ui.Pause(false);
                ui.MainMenu(); await WaitScene("MainMenu"); await Wait(0.3f);
                Require(Object.FindAnyObjectByType<NetworkSessionManager>() == null, "Network singleton leaked across menu return"); network = null;
                report.AppendLine("PASS: menu pages render, LAN route, real host creation, room ID, start readiness gate, network pause and clean return");
                MainMenuUI.Instance.OpenLocal(); await WaitScene("LocalTest"); await Wait(0.3f);
                var local = Object.FindAnyObjectByType<LocalMultiplayerManager>(); device = InputSystem.AddDevice<Gamepad>();
                Require(local.StartLocal(2, new[] { device }, false), "Local interface start"); await Wait(0.2f);
                await Screenshot("LocalHUD", report);
                var buyer = local.Players[0]; buyer.GetComponent<Rigidbody2D>().position = local.Map.World(local.Map.shopCells[0]); await Wait(0.2f);
                var shop = buyer.GetComponent<PlayerShopUI>(); Require(shop.TryOpen(), "Shop interface open near marker"); await Wait(0.2f); await Screenshot("Shop", report);
                MainMenuUI.Instance.Back(); Require(!shop.IsOpen && !MainMenuUI.Instance.Paused, "Escape from shop opened pause");
                ui = MainMenuUI.Instance; ui.Pause(true); Require(MainMenuUI.InputBlocked && Time.timeScale == 0, "Local pause");
                InputSystem.QueueStateEvent(device, new GamepadState { leftStick = Vector2.right }); InputSystem.Update();
                var actor = local.Players[1]; actor.GetComponent<LocalPlayerInput>().SampleForValidation(); actor.GetComponent<PlayerController2D>().Simulate(1);
                Require(actor.GetComponent<Rigidbody2D>().linearVelocity.sqrMagnitude < 0.001f, "Paused input leaked");
                ui.Pause(false); Require(Time.timeScale == oldScale, "Local resume");
                InputSystem.QueueStateEvent(device, new GamepadState()); InputSystem.Update();
                var rewards = actor.GetComponent<PlayerRewards>(); actor.GetComponent<PlayerHealth>().ReceiveDamage(new DamageInfo(null, 1000, actor.transform.position, Vector2.zero));
                Require(rewards.Deaths == 1, "Death counter"); local.Players[0].GetComponent<PlayerRewards>().RecordDamage(25, true);
                for (var i = 0; i < 30; i++) local.Players[0].GetComponent<PlayerRewards>().RecordKill(100);
                Require(local.Result != null && local.Result.standings.Single(p => p.number == 2).deaths == 1, "Result deaths");
                await Wait(0.3f); Require(SaveManager.Read<MatchHistory>("history.json").matches.Length == 2, "History participant ownership");
                Require(!SaveManager.Record(local.Result, 1) && SaveManager.Read<MatchHistory>("history.json").matches.Length == 2, "History duplicate accepted");
                await Screenshot("Victory", report);
                Require(local.Replay() && local.Result == null && local.Players.All(p => p.GetComponent<PlayerRewards>().Deaths == 0), "Replay/reset deaths");
                ui.MainMenu(); await WaitScene("MainMenu"); await Wait(0.2f);
                Require(!MainMenuUI.InputBlocked && Time.timeScale == oldScale, "Menu transition left pause active");
                report.AppendLine("PASS: local menu/start, virtual gamepad pause suppression, resume, authoritative deaths, victory, per-participant deduplicated history, replay and return");
                Require(errors == 0, "Runtime/GUI errors logged"); report.AppendLine("PHASE 13 INTERFACES PASSED");
            }
            catch (Exception e) { report.AppendLine("PHASE 13 INTERFACES FAILED: " + e); Debug.LogException(e); }
            finally
            {
                if (network != null) network.Session.StopSession(); if (device != null && device.added) InputSystem.RemoveDevice(device);
                SaveManager.ValidationRoot = null; SettingsUI.Load(); AudioListener.volume = oldVolume; Time.timeScale = oldScale;
                Application.logMessageReceived -= capture; File.WriteAllText("Temp/phase13-results.txt", report.ToString());
            }
        }
        private static async Task Screenshot(string name, StringBuilder report)
        {
            Directory.CreateDirectory("Documentation/InterfacePreviews"); var path = Path.GetFullPath("Documentation/InterfacePreviews/" + name + ".png");
            if (File.Exists(path)) File.Delete(path); ScreenCapture.CaptureScreenshot(path); var deadline = Time.realtimeSinceStartup + 4;
            while (!File.Exists(path) && Time.realtimeSinceStartup < deadline) await Wait(0.1f);
            report.AppendLine(File.Exists(path) ? "Screenshot exported: " + name : "Screenshot pending manual capture (Game view not repainting): " + name);
        }
        private static async Task Load(string name)
        {
            var op = EditorSceneManager.LoadSceneAsyncInPlayMode(CompleteProjectGenerator.Root + "/Scenes/" + name + ".unity", new LoadSceneParameters(LoadSceneMode.Single));
            while (!op.isDone) await Task.Yield(); await Wait(0.2f);
        }
        private static async Task WaitScene(string name) { var end = Time.realtimeSinceStartup + 10; while (SceneManager.GetActiveScene().name != name && Time.realtimeSinceStartup < end) await Wait(0.1f); Require(SceneManager.GetActiveScene().name == name, "Scene route " + name); }
        private static async Task Wait(float seconds) { var end = Time.realtimeSinceStartup + seconds; while (Time.realtimeSinceStartup < end) { Require(EditorApplication.isPlaying, "Validation interrupted"); await Task.Yield(); } }
        private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
    }
}
