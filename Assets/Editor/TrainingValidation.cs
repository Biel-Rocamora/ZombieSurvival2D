using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using ZombieSurvival.Gameplay;
using ZombieSurvival.Maps;
using ZombieSurvival.Persistence;
using ZombieSurvival.Player;
using ZombieSurvival.UI;
using ZombieSurvival.Weapons;
using ZombieSurvival.Zombies;
using Object = UnityEngine.Object;

namespace ZombieSurvival.Editor
{
    [InitializeOnLoad] public static class TrainingValidation
    {
        private const string Pending = "ZS.TrainingValidation";
        static TrainingValidation()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Pending, false)) return;
                SessionState.EraseBool(Pending);
                EditorApplication.delayCall += async () => { try { await Run(); } finally { EditorApplication.ExitPlaymode(); } };
            };
        }
        [MenuItem("Tools/Zombie Survival/Validate Single Player Training")]
        public static void Validate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            EditorApplication.isPaused = false; SessionState.SetBool(Pending, true); EditorApplication.EnterPlaymode();
        }
        private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
        private static async Task Wait(float seconds = 0.15f)
        {
            var until = Time.realtimeSinceStartup + seconds; var frame = Time.frameCount; var deadline = DateTime.UtcNow.AddSeconds(seconds + 20);
            while (Time.realtimeSinceStartup < until || Time.frameCount < frame + 3)
            { Require(EditorApplication.isPlaying && DateTime.UtcNow < deadline, "Editor stopped advancing frames"); await Task.Yield(); }
        }
        private static async Task Load(string scene)
        {
            var load = SceneManager.LoadSceneAsync(CompleteProjectGenerator.Root + "/Scenes/" + scene + ".unity");
            while (!load.isDone) await Task.Yield(); await Wait();
        }
        private static async Task Capture(string name)
        {
            ScreenCapture.CaptureScreenshot("Documentation/TrainingPreviews/" + name + ".png"); await Wait(0.25f);
        }
        private static async Task Run()
        {
            var report = new StringBuilder(DateTime.Now.ToString("O") + "\n");
            var profile = SaveManager.ValidationRoot; var scale = Time.timeScale; var volume = AudioListener.volume; var background = Application.runInBackground;
            var errors = new System.Collections.Generic.List<string>(); Gamepad pad = null; Keyboard keyboard = null; var previousKeyboard = Keyboard.current;
            Application.LogCallback capture = (message, stack, type) => { if (type == LogType.Exception || type == LogType.Error) errors.Add(message + "\n" + stack); };
            try
            {
                SaveManager.ValidationRoot = Path.GetFullPath("Temp/TrainingProfile-" + Guid.NewGuid().ToString("N"));
                SettingsUI.Load(); Application.runInBackground = true; Time.timeScale = 1; AudioListener.volume = 0;
                Application.logMessageReceived += capture; Directory.CreateDirectory("Documentation/TrainingPreviews");
                pad = InputSystem.AddDevice<Gamepad>(); keyboard = InputSystem.AddDevice<Keyboard>(); keyboard.MakeCurrent();
                await Load("MainMenu"); var menu = MainMenuUI.Instance; Require(menu != null, "Missing main menu");
                await Capture("MainMenu"); menu.Navigate(MenuPage.Training); await Wait(); await Capture("MapSelection");
                menu.OpenTraining(MapTheme.City); await Wait(0.5f);
                var local = Object.FindAnyObjectByType<LocalMultiplayerManager>();
                Require(local != null && local.IsTraining && local.Players.Count == 1 && local.Cameras.Count == 1 && local.Cameras[0].rect == new Rect(0, 0, 1, 1), "Menu did not start single player fullscreen");
                Require(!local.Wave.running && local.Result == null, "Training must start empty and without a result");
                Require(!local.StartLocal(1), "Competitive local mode incorrectly accepts one player");
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.F1)); InputSystem.Update(); local.Training.SampleForValidation();
                Require(local.Training.PanelOpen && Time.timeScale == 0, "F1 did not open tools");
                InputSystem.QueueStateEvent(keyboard, new KeyboardState()); InputSystem.QueueStateEvent(pad, new GamepadState().WithButton(GamepadButton.Select)); InputSystem.Update(); pad.MakeCurrent(); local.Training.SampleForValidation();
                Require(!local.Training.PanelOpen && Time.timeScale == 1, "Gamepad Select did not close tools");
                InputSystem.QueueStateEvent(pad, new GamepadState()); InputSystem.Update();
                report.AppendLine("PASS: main menu training entry, setup, one player, fullscreen camera, empty sandbox; competitive one-player guard preserved");
                foreach (MapTheme theme in Enum.GetValues(typeof(MapTheme)))
                {
                    local.Training.ChangeMap(theme); await Wait(0.3f);
                    var tools = local.Training; var actor = tools.Actor; var hp = actor.GetComponent<PlayerHealth>(); var rewards = actor.GetComponent<PlayerRewards>();
                    Require(local.Map.theme == theme && local.Players.Count == 1 && local.Cameras.Count == 1, "Map switch leaked players or cameras");
                    for (var type = 0; type < 6; type++)
                    {
                        local.ClearTrainingZombies(); await Wait();
                        Require(local.SpawnTrainingZombies(type, 1) == 1, "Cannot spawn type " + type + " in " + theme);
                        var zombie = Object.FindObjectsByType<ZombieHealth>().First(z => z.gameObject.activeInHierarchy && !z.IsDead);
                        Require((int)zombie.Data.kind == type && Vector2.Distance(zombie.transform.position, actor.transform.position) >= 4, "Wrong type or unsafe spawn");
                    }
                    local.ClearTrainingZombies(); await Wait();
                    for (var n = 0; n < 4; n++) local.SpawnTrainingZombies(0, 10);
                    Require(local.Spawner.ActiveCount > 0 && local.Spawner.ActiveCount <= 25, "Spawn cap exceeded");
                    local.ClearTrainingZombies(); await Wait(); Require(local.Spawner.ActiveCount == 0, "Clear failed");
                    local.SetTrainingWaves(true); local.SimulateWaves(1); Require(local.Wave.running && local.Spawner.ActiveCount > 0, "Training waves did not spawn");
                    local.ClearTrainingZombies(); await Wait(); Require(!local.Wave.running, "Clear did not stop waves");
                    foreach (var weapon in tools.Weapons)
                    {
                        Require(tools.Equip(weapon), "Cannot equip " + weapon.name);
                        var inventory = actor.GetComponent<WeaponInventory>(); Require(inventory.Current.Data == weapon, "Wrong equipped weapon");
                        if (weapon.IsMelee)
                        {
                            actor.GetComponent<WeaponController>().Simulate(10);
                            Require(actor.GetComponent<WeaponController>().TryMelee(), "Knife attack failed"); continue;
                        }
                        actor.GetComponent<WeaponController>().Simulate(10);
                        Require(actor.GetComponent<WeaponController>().TryFire() && inventory.Current.Magazine == weapon.magazineSize - 1, "Real weapon fire failed: " + weapon.name);
                        Require(actor.GetComponent<WeaponController>().TryReload(), "Reload failed: " + weapon.name);
                        actor.GetComponent<WeaponController>().Simulate(10); Require(inventory.Current.Magazine == weapon.magazineSize, "Reload did not complete");
                    }
                    tools.TeleportToShop(); tools.SetUnlimitedReserve(true); tools.EmptyAmmo(); await Wait();
                    var state = actor.GetComponent<WeaponInventory>().At(WeaponSlot.Secondary);
                    Require(state.Reserve == state.Data.maxReserve && state.Magazine == 0, "Infinite reserve must preserve real reload");
                    tools.SetUnlimitedReserve(false); tools.EmptyAmmo(); await Wait(); Require(state.Reserve == 0, "Infinite reserve did not turn off");
                    var supplies = AmmoSupplyWorld.For(actor.scene); supplies.ResetRound();
                    actor.GetComponent<Rigidbody2D>().position = local.Map.World(local.Map.playerSpawns[0]);
                    Require(supplies.TryCollect(actor, Time.time) > 0, "Supply failed in training");
                    tools.TeleportToShop(); tools.GrantCoins(); tools.TestDamage(25);
                    var shop = actor.GetComponent<PlayerShopUI>(); Require(shop.TryOpen(), "Shop not reachable");
                    var wallet = rewards.Coins; shop.Buy("medkit"); Require(hp.Health == 100 && rewards.Coins == wallet - 300, "Training shop purchase failed"); shop.Close();
                    tools.SetInvulnerable(true); hp.ReceiveDamage(new DamageInfo(null, 50, actor.transform.position, Vector2.zero)); Require(hp.Health == 100, "Invulnerability failed");
                    tools.SetInvulnerable(false); tools.TestDamage(25); Require(hp.Health == 75, "Invulnerability did not turn off"); tools.Heal();
                    foreach (UpgradeKind kind in Enum.GetValues(typeof(UpgradeKind))) tools.AdvanceUpgrade(kind);
                    Require(actor.GetComponent<PlayerUpgrades>().Levels.health == 1, "Upgrade did not apply");
                    for (var kill = 0; kill < 40; kill++) rewards.RecordKill(100);
                    Require(local.Result == null && rewards.Kills == 40 && !rewards.Locked, "Training ended at competitive target");
                    var motor = actor.GetComponent<PlayerController2D>(); motor.SetMovementInput(Vector2.right, false); motor.Simulate(1);
                    tools.OpenPanel(); actor.GetComponent<LocalPlayerInput>().SampleForValidation(); motor.Simulate(1);
                    Require(MainMenuUI.InputBlocked && Time.timeScale == 0 && actor.GetComponent<Rigidbody2D>().linearVelocity.sqrMagnitude < 0.001f, "Panel does not pause/block controls");
                    await Wait(); await Capture(theme + "-Panel"); MainMenuUI.Instance.Back(); Require(!tools.PanelOpen && Time.timeScale == 1, "Escape did not close panel");
                    MainMenuUI.Instance.Pause(true); Require(Time.timeScale == 0, "Pause failed"); MainMenuUI.Instance.Pause(false); Require(Time.timeScale == 1, "Resume failed");
                    await Capture(theme + "-Gameplay");
                    report.AppendLine("PASS: " + theme + ": all six zombie types, safe spawning/cap/clear, waves, all catalog weapons firing/reloading, supplies, shop, upgrades, god mode, pause and 40 kills without ending");
                }
                local.Training.TestDamage(1000); Require(!local.Training.Actor.GetComponent<PlayerHealth>().IsAlive, "Death fixture failed");
                await Wait(5.4f); Require(local.Training.Actor.GetComponent<PlayerHealth>().IsAlive, "Real five-second training respawn failed");
                local.Training.OpenPanel(); local.Training.ChangeMap(MapTheme.City); await Wait();
                Require(Time.timeScale == 1 && !local.Training.PanelOpen && !local.Training.Invulnerable && !local.Training.UnlimitedReserve && local.Players[0].GetComponent<PlayerRewards>().Kills == 0, "Reset leaked practice state");
                local.UseKeyboardForFirst = false; Require(local.StartTraining(MapTheme.Hospital), "Gamepad solo training failed");
                Require(local.Players[0].GetComponent<LocalPlayerInput>().DeviceAvailable, "No assigned gamepad");
                MainMenuUI.Instance.MainMenu(); await Wait(0.4f);
                Require(SceneManager.GetActiveScene().name == "MainMenu" && Time.timeScale == 1, "Exit did not restore menu/time");
                Require(SaveManager.Read<MatchHistory>("history.json").matches.Length == 0, "Training polluted match history");
                await Load("LocalTest"); local = Object.FindAnyObjectByType<LocalMultiplayerManager>(); local.UseKeyboardForFirst = true;
                Require(local.StartLocal(2, new[] { pad }, false) && !local.IsTraining, "Normal two-player mode regressed");
                for (var kill = 0; kill < 30; kill++) local.Players[0].GetComponent<PlayerRewards>().RecordKill(100);
                Require(local.Result != null && local.Result.goal == 30, "Competitive victory no longer works");
                local.StopLocal(); Require(errors.Count == 0, "Runtime errors: " + string.Join("\n", errors));
                report.AppendLine("PASS: real five-second respawn, reset cleanup, gamepad solo, return to menu, no history entries, normal two-player victory at 30");
                report.AppendLine("TRAINING PASSED");
            }
            catch (Exception e) { report.AppendLine("TRAINING FAILED: " + e); Debug.LogException(e); }
            finally
            {
                Application.logMessageReceived -= capture; if (pad != null && pad.added) InputSystem.RemoveDevice(pad);
                if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard); previousKeyboard?.MakeCurrent();
                Time.timeScale = scale; Application.runInBackground = background; SaveManager.ValidationRoot = profile; SettingsUI.Load(); AudioListener.volume = volume;
                File.WriteAllText("Documentation/TRAINING_RESULTS.txt", report.ToString());
            }
        }
    }
}
