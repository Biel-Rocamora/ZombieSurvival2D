using System;
using System.Collections.Generic;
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
using ZombieSurvival.Persistence;
using ZombieSurvival.Player;
using ZombieSurvival.Presentation;
using ZombieSurvival.UI;
using ZombieSurvival.Zombies;
using Object = UnityEngine.Object;
namespace ZombieSurvival.Editor
{
    [InitializeOnLoad] public static class PhaseFifteenPlayValidation
    {
        [MenuItem("Tools/Zombie Survival/Validate Phase 15 Menus and Performance")]
        public static void Validate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            EditorApplication.ExecuteMenuItem("Window/General/Game"); SessionState.SetBool("ZombieSurvival.Phase15Play", true); EditorApplication.EnterPlaymode();
        }
        static PhaseFifteenPlayValidation()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("ZombieSurvival.Phase15Play", false)) return;
                SessionState.EraseBool("ZombieSurvival.Phase15Play"); EditorApplication.delayCall += async () => { try { await Run(); } finally { EditorApplication.ExitPlaymode(); } };
            };
        }
        private static async Task Run()
        {
            var report = new StringBuilder(); var devices = new List<Gamepad>(); var errors = 0;
            var volume = AudioListener.volume; var scale = Time.timeScale;
            Application.LogCallback capture = (message, stack, type) => { if (type == LogType.Error || type == LogType.Exception) { errors++; report.AppendLine(type + ": " + message); } };
            Application.logMessageReceived += capture;
            try
            {
                SaveManager.ValidationRoot = Path.GetFullPath("Temp/Phase15PlayProfile-" + Guid.NewGuid().ToString("N")); SettingsUI.Load();
                for (var i = 0; i < 4; i++) devices.Add(InputSystem.AddDevice<Gamepad>());
                await Load("MainMenu"); var menu = MainMenuUI.Instance; menu.Navigate(MenuPage.Home); await Wait(0.3f);
                for (var i = 0; i < 3; i++) { await Press(devices[0], GamepadButton.DpadDown); report.AppendLine("Menu step " + i + ": " + MenuNavigation.Diagnostic + ", draws=" + menu.DrawCount); }
                await Press(devices[0], GamepadButton.South); report.AppendLine("Submit: " + MenuNavigation.Diagnostic + ", page=" + menu.Page);
                Require(menu.Page == MenuPage.Settings, "Gamepad did not navigate Home to Settings");
                await Press(devices[0], GamepadButton.DpadRight); // first slider: master volume
                Require(SettingsUI.Data.volume > 0.8f, "Gamepad slider did not change master gain");
                for (var i = 0; i < 8; i++) await Press(devices[0], GamepadButton.DpadDown);
                await Press(devices[0], GamepadButton.South); Require(SettingsUI.CapturingBinding, "Controller could not select keyboard binding");
                await Press(devices[0], GamepadButton.East); Require(!SettingsUI.CapturingBinding && menu.Page == MenuPage.Settings, "Controller B did not cancel capture in place");
                await Press(devices[0], GamepadButton.East); Require(menu.Page == MenuPage.Home, "Gamepad back from Settings");
                report.AppendLine("PASS: virtual gamepad navigates to options, adjusts slider and returns using B");
                SettingsUI.Data.interfaceScale = 1.5f; SettingsUI.Data.highContrast = true; menu.Navigate(MenuPage.Settings); await Wait(0.3f);
                Directory.CreateDirectory("Documentation/Phase15Evidence"); ScreenCapture.CaptureScreenshot(Path.GetFullPath("Documentation/Phase15Evidence/AccessibilityOptions.png")); await Wait(0.3f);
                await Load("LocalTest"); var local = Object.FindAnyObjectByType<LocalMultiplayerManager>(); local.UseKeyboardForFirst = false;
                Require(local.StartLocal(4, devices.ToArray(), false), "Four-player local session failed");
                var spawner = Object.FindAnyObjectByType<ZombieSpawner>(); spawner.SetAuthority(true);
                var map = local.Map;
                for (var y = 1; y < map.height - 1 && spawner.ActiveCount < 25; y++)
                    for (var x = 1; x < map.width - 1 && spawner.ActiveCount < 25; x++) if (map.Open(x, y)) spawner.TrySpawn((x + y) % 4, map.World(new Vector2Int(x, y)));
                Require(spawner.ActiveCount == 25 && local.Players.Count == 4 && local.Cameras.Count == 4, "Stress population missing");
                await Wait(1);
                var frames = new List<float>(); var end = Time.realtimeSinceStartup + 8; var previousFrame = -1;
                while (Time.realtimeSinceStartup < end)
                {
                    if (Time.frameCount != previousFrame) { previousFrame = Time.frameCount; frames.Add(Time.unscaledDeltaTime); }
                    await Task.Yield();
                }
                Require(frames.Count >= 10 && local.Players.Count == 4 && spawner.ActiveCount == 25, "Stress population: players=" + local.Players.Count + ", enemies=" + spawner.ActiveCount + ", frames=" + frames.Count);
                var navigation = Object.FindAnyObjectByType<ZombieNavigation>(); Require(navigation.Grid.SearchCount > 0, "No A-star searches ran");
                frames.Sort(); report.AppendLine("MEASURED EDITOR ONLY: " + SystemInfo.processorType + " / " + SystemInfo.graphicsDeviceName + "; four views, 25 live enemies; " + frames.Count + " frames; mean " + (frames.Average() * 1000).ToString("0.00") + " ms; p95 " + (frames[(int)(frames.Count * 0.95f)] * 1000).ToString("0.00") + " ms; searches " + navigation.Grid.SearchCount);
                report.AppendLine("This is an editor diagnostic with idle players, not proof of 60 FPS in the standalone build or four separate computers.");
                var system = PresentationSystem.For(SceneManager.GetActiveScene()); SettingsUI.Data.reducedEffects = true; system.Tick(5);
                var before = system.EventCount; system.Play(new VisualEvent { cue = Cue.Explosion, position = local.Players[0].transform.position });
                Require(system.ActiveParticles == 0 && system.EventCount == before + 1, "Reduced FX changed events or emitted particles");
                SettingsUI.Data.reducedEffects = false; system.Play(new VisualEvent { cue = Cue.Explosion, position = local.Players[0].transform.position }); Require(system.ActiveParticles > 0, "FX did not resume");
                var livingIndex = Enumerable.Range(0, local.Players.Count).First(i => local.Players[i].ViewHealth > 0);
                var shopper = local.Players[livingIndex]; var shop = shopper.GetComponent<PlayerShopUI>();
                shopper.GetComponent<Rigidbody2D>().position = new ZombieSurvival.Maps.SpawnPointManager(local.Map).ShopPositions()[0];
                var oldInteract = SettingsUI.Data.padInteract; var oldDodge = SettingsUI.Data.padDodge;
                SettingsUI.Data.padInteract = "buttonSouth"; SettingsUI.Data.padDodge = "buttonNorth";
                await Press(devices[livingIndex], GamepadButton.South); Require(shop.IsOpen, "Remapped A did not open shop");
                var feedback = shop.Feedback; await Press(devices[livingIndex], GamepadButton.South);
                Require(shop.IsOpen && shop.Feedback != feedback, "Remapped shop button intercepted A purchase");
                await Press(devices[livingIndex], GamepadButton.East); Require(!shop.IsOpen, "Shop B close failed");
                SettingsUI.Data.padInteract = oldInteract; SettingsUI.Data.padDodge = oldDodge;
                report.AppendLine("PASS: controller B cancels keyboard capture; remapped A opens shop, A purchases without closing and B closes");
                var grid = new NavigationGrid(8, 8, Vector2.zero); for (var y = 0; y < 8; y++) for (var x = 0; x < 8; x++) grid.Set(x, y, true);
                var path = new List<Vector2>(); var first = grid.FindPath(new Vector2(0.5f, 0.5f), new Vector2(7.5f, 7.5f), path).ToArray();
                Require(first.Length == 14 && ReferenceEquals(path, grid.FindPath(new Vector2(0.5f, 0.5f), new Vector2(7.5f, 7.5f), path)) && first.SequenceEqual(path), "Reusable path workspace changed shortest route");
                grid.FindPath(new Vector2(-1, -1), Vector2.one, path); Require(path.Count == 0, "Invalid route retained old path");
                ScreenCapture.CaptureScreenshot(Path.GetFullPath("Documentation/Phase15Evidence/FourPlayerStress.png")); await Wait(0.3f);
                Require(errors == 0, "Runtime errors logged"); report.AppendLine("PASS: four-player/25-enemy editor stress; reduced FX keeps events; reusable shortest-path output and invalid-path reset");
                report.AppendLine("PHASE 15 MENUS AND PERFORMANCE PASSED");
            }
            catch (Exception e) { report.AppendLine("PHASE 15 MENUS AND PERFORMANCE FAILED: " + e); Debug.LogException(e); }
            finally
            {
                foreach (var device in devices) InputSystem.RemoveDevice(device);
                SaveManager.ValidationRoot = null; SettingsUI.Load(); AudioListener.volume = volume; Time.timeScale = scale;
                Application.logMessageReceived -= capture; File.WriteAllText("Temp/phase15-play-results.txt", report.ToString());
            }
        }
        private static async Task Press(Gamepad device, GamepadButton button) { InputSystem.QueueStateEvent(device, new GamepadState().WithButton(button)); await Wait(0.12f); InputSystem.QueueStateEvent(device, new GamepadState()); await Wait(0.2f); }
        private static async Task Load(string name) { var op = EditorSceneManager.LoadSceneAsyncInPlayMode(CompleteProjectGenerator.Root + "/Scenes/" + name + ".unity", new LoadSceneParameters(LoadSceneMode.Single)); while (!op.isDone) await Task.Yield(); await Wait(0.3f); }
        private static async Task Wait(float seconds) { var end = Time.realtimeSinceStartup + seconds; while (Time.realtimeSinceStartup < end) { Require(EditorApplication.isPlaying, "Validation interrupted"); await Task.Yield(); } }
        private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
    }
}
