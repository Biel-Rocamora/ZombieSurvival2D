using System;
using System.Collections.Generic;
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
using ZombieSurvival.Player;
using ZombieSurvival.Persistence;
using ZombieSurvival.Presentation;
using ZombieSurvival.UI;
using ZombieSurvival.Weapons;
using Object = UnityEngine.Object;

namespace ZombieSurvival.Editor
{
    [InitializeOnLoad]
    public static class QualityUpgradeValidation
    {
        private const string Request = "Temp/quality-upgrade-request.txt", Pending = "ZS.QualityUpgrade.Pending";
        private static double ready;
        private static bool running;
        public static MapTheme NetworkThemeForValidation { get; set; }
        static QualityUpgradeValidation()
        {
            ready = EditorApplication.timeSinceStartup + 4;
            EditorApplication.update += () =>
            {
                // A recompile can abandon an async Play Mode fixture. A new request
                // returns that orphaned session to Edit Mode before starting afresh.
                if (File.Exists(Request) && !running && EditorApplication.isPlaying && !EditorApplication.isCompiling && !EditorApplication.isUpdating)
                { EditorApplication.ExitPlaymode(); return; }
                if (!File.Exists(Request) || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.timeSinceStartup < ready) return;
                var command = File.ReadAllText(Request).Trim(); File.Delete(Request);
                if (command == "rules") Validate();
                else if(command=="online-install") UnityEditor.PackageManager.Client.Add("com.unity.services.multiplayer");
                else if(command=="online-windows") OnlineRelease.BuildWindows();
                else if(command=="online-relay") OnlineRelease.ValidateRelay();
                else if(command=="online-web") OnlineRelease.BuildWeb();
                else if(command=="feet-audio") { ModernActorValidation.Validate(); ActionAudioValidation.Validate(); }
                else if(command=="feet-audio-build") ModernActorValidation.BuildFeetAndAudio();
                else if(command=="entrances-build")
                {
                    SceneryCleanupValidation.Validate();
                    StreetReleaseBuild.BuildPackage("Builds/ZombieSurvival2D-Entradas-Limpias-LAN","Documentation/ENTRANCES_BUILD_RESULTS.txt");
                }
                else if (command == "training") TrainingValidation.Validate();
                else if (command == "menus") ModernMenuValidation.Validate();
                else if (command == "themes") ThemeIdentityValidation.Validate();
                else if (command == "theme-network") ThemeIdentityValidation.ValidateNetworkAllThemes();
                else if (command == "network") ValidateNetwork();
                else if (command == "build")
                {
                    try { PhaseSixValidation.Build(); File.WriteAllText("Documentation/QUALITY_BUILD_RESULTS.txt", DateTime.Now.ToString("O") + "\nWINDOWS BUILD PASSED"); }
                    catch (Exception e) { File.WriteAllText("Documentation/QUALITY_BUILD_RESULTS.txt", "BUILD FAILED: " + e); Debug.LogException(e); }
                }
            };
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Pending, false)) return;
                SessionState.EraseBool(Pending); EditorApplication.delayCall += async () => { running = true; try { await Run(); } finally { running = false; EditorApplication.ExitPlaymode(); } };
            };
        }
        [MenuItem("Tools/Zombie Survival/Validate PvP Shop and Illustrated Art")]
        public static void Validate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            EditorApplication.isPaused = false;
            SessionState.SetBool(Pending, true); EditorApplication.EnterPlaymode();
        }
        private static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
        private static async Task Load(string name)
        { var load = SceneManager.LoadSceneAsync(CompleteProjectGenerator.Root + "/Scenes/" + name + ".unity"); while (!load.isDone) await Task.Yield(); await Wait(0.2f); }
        private static async Task Wait(float seconds)
        { var until = Time.realtimeSinceStartup + seconds; var frame = Time.frameCount; var deadline = DateTime.UtcNow.AddSeconds(seconds + 10); while (Time.realtimeSinceStartup < until || Time.frameCount <= frame + 1) { Require(EditorApplication.isPlaying && DateTime.UtcNow < deadline, "Validation interrupted or game frames stopped"); await Task.Yield(); } }

        private static async Task Run()
        {
            var report = new StringBuilder(DateTime.Now.ToString("O") + "\n"); var devices = new List<Gamepad>();
            var background = Application.runInBackground; var scale = Time.timeScale; Application.runInBackground = true; Time.timeScale = 1;
            var profile = SaveManager.ValidationRoot; var volume = AudioListener.volume;
            var previousKeyboard = Keyboard.current; Keyboard keyboard = null;
            SaveManager.ValidationRoot = Path.GetFullPath("Temp/QualityProfile-" + Guid.NewGuid().ToString("N")); SettingsUI.Load();
            var errors = new List<string>(); Application.LogCallback capture = (message, stack, type) => { if (type == LogType.Exception || type == LogType.Error) errors.Add(message + "\n" + stack); };
            Application.logMessageReceived += capture;
            try
            {
                for (var i = 0; i < 4; i++) devices.Add(InputSystem.AddDevice<Gamepad>());
                keyboard = InputSystem.AddDevice<Keyboard>(); keyboard.MakeCurrent();
                await Load("LocalTest"); var local = Object.FindAnyObjectByType<LocalMultiplayerManager>(); local.UseKeyboardForFirst = true;
                local.SelectedMode = MatchMode.PlayerVersusPlayer;
                Require(local.StartLocal(4, devices.ToArray()), "PvP local start failed");
                Require(local.Players.All(p => p.GetComponentInChildren<ModernActorRig>()?.Source != null), "Modern animated player body missing");
                await Wait(0.2f);
                var previewBody=local.Players[0].GetComponent<Rigidbody2D>();var previewOrigin=previewBody.position;
                previewBody.position=previewOrigin+new Vector2(2,-1);local.Players[0].transform.position=previewBody.position;
                local.Cameras[0].GetComponent<PlayerCameraController>().SnapToTarget();await Wait(0.1f);
                ModernActorValidation.CaptureGameplay(local.Cameras[0]);
                previewBody.position=previewOrigin;local.Players[0].transform.position=previewOrigin;
                local.Cameras[0].GetComponent<PlayerCameraController>().SnapToTarget();await Wait(0.1f);
                Require(local.Wave.running && local.Players.All(p => p.GetComponent<PlayerHealth>().AllowPlayerDamage), "PvP must keep zombie waves and enable player damage");
                var shooter = local.Players[0].gameObject; var target = local.Players[1].gameObject;
                var a = shooter.GetComponent<PlayerHealth>(); var b = target.GetComponent<PlayerHealth>(); var stats = shooter.GetComponent<PlayerRewards>();
                var supply = AmmoSupplyWorld.For(shooter.scene); var weapon = shooter.GetComponent<WeaponInventory>().Current;
                weapon.ApplyReplica(weapon.Magazine, 0, 0);
                var firstSupply = supply.TryCollect(shooter, Time.time + 30); var secondSupply = supply.TryCollect(shooter, Time.time + 30);
                Require(firstSupply > 0 && secondSupply == 0, "Ammo replenishment/cooldown: added=" + firstSupply + "/" + secondSupply + ", distance=" + supply.Nearest(shooter.GetComponent<Rigidbody2D>().position) + ", alive=" + a.IsAlive + ", scene=" + shooter.scene.name + "/" + supply.gameObject.scene.name + ", reserve=" + weapon.Reserve);
                report.AppendLine("PASS: four-player PvP starts with zombie waves; authoritative ammo stations refill and enforce cooldown");

                var shop = shooter.GetComponent<PlayerShopUI>(); var shopPoint = new SpawnPointManager(local.Map).ShopPositions()[0];
                shooter.GetComponent<Rigidbody2D>().position = shopPoint + Vector2.one * 10; shooter.transform.position = shopPoint + Vector2.one * 10;
                Require(!shop.TryOpen(), "Shop opened outside range");
                shooter.GetComponent<Rigidbody2D>().position = shopPoint; shooter.transform.position = shopPoint; Physics2D.SyncTransforms();
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.E)); InputSystem.Update(); keyboard.MakeCurrent(); shop.SampleForValidation();
                Require(shop.IsOpen, "E did not open shop at marker: blocked=" + MainMenuUI.InputBlocked + ", currentDevice=" + (Keyboard.current == keyboard) + ", alive=" + a.IsAlive + ", distance=" + Vector2.Distance(shooter.GetComponent<Rigidbody2D>().position, shopPoint));
                InputSystem.QueueStateEvent(keyboard, new KeyboardState()); InputSystem.Update();
                b.ReceiveDamage(new DamageInfo(null, 10, Vector2.zero, Vector2.zero));
                shop.Buy("medkit"); // Full health must be rejected without spending.
                Require(stats.Coins == 500, "Invalid full-health medkit spent coins");
                a.ReceiveDamage(new DamageInfo(null, 30, Vector2.zero, Vector2.zero)); shop.Buy("medkit");
                Require(a.Health == 100 && stats.Coins == 200 && local.Wave.running, "Shop purchase or live match failed"); shop.Close();
                report.AppendLine("PASS: shop rejects out-of-range opening; E opens at marker; buys medkit; invalid purchase preserves wallet; waves continue");

                // Use a real swept projectile against a player collider in a clear map corridor.
                var map = local.Map; var lane = Vector2Int.zero; var found = false;
                for (var y = 2; y < map.height - 2 && !found; y++) for (var x = 2; x < map.width - 6 && !found; x++)
                    if (Enumerable.Range(0, 5).All(n => map.Open(x + n, y))) { lane = new Vector2Int(x, y); found = true; }
                Require(found, "No clear projectile lane");
                var origin = map.World(lane); shooter.GetComponent<Rigidbody2D>().position = origin; shooter.transform.position = origin;
                var destination = origin + Vector2.right * 3; target.GetComponent<Rigidbody2D>().position = destination; target.transform.position = destination;
                b.ResetHealth(); Physics2D.SyncTransforms();
                var world = Object.FindAnyObjectByType<ProjectileWorld>();
                Require(world.Spawn(shooter, weapon.Data, origin, Vector2.right), "Projectile spawn failed"); world.Simulate(0.2f);
                Require(b.Health < 100 && a.Health == 100 && stats.Hits == 1, "PvP projectile did not damage opponent exactly once");
                var hp = a.Health; a.ReceiveDamage(new DamageInfo(shooter, 1000, origin, Vector2.zero)); Require(a.Health == hp, "Self damage allowed");
                b.Protect(2); hp = b.Health; b.ReceiveDamage(new DamageInfo(shooter, 1000, destination, Vector2.zero)); Require(b.Health == hp, "Spawn protection ignored");
                b.Simulate(2.1f); b.ReceiveDamage(new DamageInfo(shooter, 1000, destination, Vector2.zero)); b.ReceiveDamage(new DamageInfo(shooter, 1000, destination, Vector2.zero));
                Require(stats.PlayerKills == 1 && target.GetComponent<PlayerRewards>().Deaths == 1, "Fatal PvP hit counted twice");
                report.AppendLine("PASS: real projectile hits opponent; self damage, protection and duplicate fatal hits handled");

                for (var i = 0; i < 30; i++) stats.RecordKill(100);
                Require(local.Result == null && local.Standings().First(p => p.id == 0).kills == 1, "Zombie kills advanced PvP victory");
                for (var i = 1; i < 10; i++) { b.ResetHealth(); b.ReceiveDamage(new DamageInfo(shooter, 1000, destination, Vector2.zero)); }
                Require(local.Result?.mode == MatchMode.PlayerVersusPlayer && local.Result.goal == 10 && local.Result.winnerId == 0 && stats.PlayerKills == 10, "PvP victory threshold");
                var frozen = JsonUtility.ToJson(local.Result); stats.RecordPlayerKill(300); Require(JsonUtility.ToJson(local.Result) == frozen, "Finished result changed");
                local.StopLocal(); local.SelectedMode = MatchMode.Survival; Require(local.StartLocal(4, devices.ToArray(), false), "Survival restart");
                shooter = local.Players[0].gameObject; target = local.Players[1].gameObject; b = target.GetComponent<PlayerHealth>();
                b.ReceiveDamage(new DamageInfo(shooter, 1000, Vector2.zero, Vector2.zero));
                Require(b.Health == 100 && WeaponProjectile.Ignore(target.GetComponent<Collider2D>(), shooter), "Survival friendly fire regression");
                stats = shooter.GetComponent<PlayerRewards>(); for (var i = 0; i < 30; i++) stats.RecordKill(100);
                Require(local.Result?.goal == 30 && local.Result.mode == MatchMode.Survival, "Survival victory regression");
                report.AppendLine("PASS: zombies give no PvP score; 10-player-kill victory freezes result; Survival resets and keeps 30-zombie goal without friendly fire");

                // World rendering now has its own fixture: ThemeIdentityValidation
                // captures each live map and overview before any match is ended.
                // Keep this regression focused on rules and shared art contracts.
                foreach (MapTheme theme in Enum.GetValues(typeof(MapTheme)))
                {
                    IllustratedArt.PrepareTiles(theme);
                    Require(IllustratedArt.Wall(theme, 0).colliderType == UnityEngine.Tilemaps.Tile.ColliderType.Grid && IllustratedArt.Wall(theme, 0) != IllustratedArt.Wall(theme, 4), "Connected walls/collider");
                    Require(IllustratedArt.Wall(theme, 0).colliderType == UnityEngine.Tilemaps.Tile.ColliderType.Grid && IllustratedArt.Wall(theme, 0).sprite.texture == IllustratedArt.Floor(theme, 0).sprite.texture, "Tile collision hull/atlas sharing");
                    Require(IllustratedArt.Actor(false, ActorPose.Walk, 0) != IllustratedArt.Actor(false, ActorPose.Walk, 2), "Walk frames not distinct");
                }
                var unload = Resources.UnloadUnusedAssets(); while (!unload.isDone) await Task.Yield();
                foreach (MapTheme theme in Enum.GetValues(typeof(MapTheme)))
                    Require(IllustratedArt.Wall(theme, 0).sprite != null && IllustratedArt.Wall(theme, 0).colliderType == UnityEngine.Tilemaps.Tile.ColliderType.Grid, "Tile sprite lost during resource cleanup");
                local.StopLocal(); Require(errors.Count == 0, "Runtime errors: " + string.Join("\n", errors));
                report.AppendLine("PASS: three theme atlases, grid collision hulls and movement frames survive resource cleanup; live scene rendering is covered by Themed Worlds and Ammo");
                report.AppendLine("QUALITY RULES PASSED");
            }
            catch (Exception e) { report.AppendLine("QUALITY RULES FAILED: " + e); Debug.LogException(e); }
            finally
            {
                Application.logMessageReceived -= capture;
                Application.runInBackground = background; Time.timeScale = scale;
                SaveManager.ValidationRoot = profile; SettingsUI.Load(); AudioListener.volume = volume;
                foreach (var device in devices) if (device.added) InputSystem.RemoveDevice(device);
                if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard); previousKeyboard?.MakeCurrent();
                File.WriteAllText("Documentation/QUALITY_RULES_RESULTS.txt", report.ToString());
            }
        }
        [MenuItem("Tools/Zombie Survival/Validate PvP Network (four processes)")]
        public static async void ValidateNetwork()
        {
            var folder = Path.GetFullPath("Temp/PvpNetwork-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(folder);
            var processes = new List<System.Diagnostics.Process>(); var report = new StringBuilder(DateTime.Now.ToString("O") + "\n");
            try
            {
                foreach (var role in new[] { "host", "client1", "client2", "client3" })
                {
                    processes.Add(System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo {
                        FileName = Path.GetFullPath("Builds/LAN/ZombieSurvival2D.exe"), WorkingDirectory = Path.GetFullPath("Builds/LAN"),
                        Arguments = "-batchmode -nographics --zs-role " + role + " --zs-pvp 1 --zs-theme " + (int)NetworkThemeForValidation + " --zs-players 4 --zs-port 17782 --zs-results \"" + folder + "\" -logFile \"" + Path.Combine(folder, role + ".log") + "\"",
                        UseShellExecute = false, CreateNoWindow = true, WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden }));
                    await Task.Delay(role == "host" ? 1600 : 700);
                }
                var deadline = DateTime.UtcNow.AddSeconds(90); string hash = null, frozen = null;
                foreach (var role in new[] { "host", "client1", "client2", "client3" })
                {
                    var path = Path.Combine(folder, role + ".json");
                    while (!File.Exists(path) && DateTime.UtcNow < deadline) await Task.Delay(200);
                    Require(File.Exists(path), "Missing process report: " + role);
                    var json = File.ReadAllText(path); report.AppendLine(role + ": " + json);
                    var result = JsonUtility.FromJson<NetworkReport>(json); Require(result.success, role + " failed: " + json);
                    Require(hash == null || hash == result.checksum, "Peer maps differ"); hash = result.checksum;
                    var final = JsonUtility.ToJson(result.result); Require(frozen == null || frozen == final, "Peer results differ"); frozen = final;
                    string log;
                    using (var stream = new FileStream(Path.Combine(folder, role + ".log"), FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (var reader = new StreamReader(stream)) log = reader.ReadToEnd();
                    Require(!log.Contains("Sprite outline generation failed") && !log.Contains("MissingReferenceException:") && !log.Contains("NullReferenceException:") && !log.Contains("InvalidOperationException:"), "Player runtime error: " + role);
                }
                report.AppendLine("QUALITY NETWORK PASSED");
            }
            catch (Exception e) { report.AppendLine("QUALITY NETWORK FAILED: " + e); Debug.LogException(e); }
            finally
            {
                foreach (var process in processes) if (process != null) { try { if (!process.HasExited) process.Kill(); } catch (InvalidOperationException) { } process.Dispose(); }
                report.AppendLine("Evidence: " + folder); File.WriteAllText("Documentation/QUALITY_NETWORK_RESULTS.txt", report.ToString());
            }
        }
        [Serializable] private sealed class NetworkReport { public bool success = false; public string checksum = null; public MatchResult result = null; }
    }
}
// Shared editor request dispatcher.
namespace ZombieSurvival.Editor
{
    [InitializeOnLoad] public static class ModernMenuValidation
    {
        private const string Pending="ZS.ModernMenus";
        static ModernMenuValidation()
        {
            EditorApplication.playModeStateChanged+=state=>
            {
                if(state!=PlayModeStateChange.EnteredPlayMode||!SessionState.GetBool(Pending,false))return;
                SessionState.EraseBool(Pending);EditorApplication.delayCall+=async()=>{try{await Run();}finally{EditorApplication.ExitPlaymode();}};
            };
        }
        [MenuItem("Tools/Zombie Survival/Validate Modern Menus")]
        public static void Validate(){if(EditorApplication.isPlayingOrWillChangePlaymode)return;EditorApplication.isPaused=false;SessionState.SetBool(Pending,true);EditorApplication.EnterPlaymode();}
        private static void Require(bool v,string message){if(!v)throw new InvalidOperationException(message);}
        private static async Task Wait(float seconds=.35f)
        {
            var until=Time.realtimeSinceStartup+seconds;var frame=Time.frameCount;var deadline=DateTime.UtcNow.AddSeconds(seconds+20);
            while(Time.realtimeSinceStartup<until||Time.frameCount<frame+3){Require(EditorApplication.isPlaying&&DateTime.UtcNow<deadline,"Frames stopped");await Task.Delay(10);}
        }
        private static async Task Capture(string name){await Wait();ScreenCapture.CaptureScreenshot("Documentation/ModernMenuPreviews/"+name+".png");await Wait(.15f);}
        private static async Task Run()
        {
            var report=new StringBuilder(DateTime.Now.ToString("O")+"\n");var previous=SaveManager.ValidationRoot;var scale=Time.timeScale;var background=Application.runInBackground;Gamepad pad=null;
            var errors=new System.Collections.Generic.List<string>();Application.LogCallback listener=(message,stack,type)=>{if(type==LogType.Exception||type==LogType.Error)errors.Add(message+"\n"+stack);};
            try
            {
                SaveManager.ValidationRoot=Path.GetFullPath("Temp/ModernMenusProfile-"+Guid.NewGuid().ToString("N"));SettingsUI.Load();Time.timeScale=1;Application.runInBackground=true;
                Application.logMessageReceived+=listener;Directory.CreateDirectory("Documentation/ModernMenuPreviews");pad=InputSystem.AddDevice<Gamepad>();
                var load=SceneManager.LoadSceneAsync(CompleteProjectGenerator.Root+"/Scenes/MainMenu.unity");while(!load.isDone)await Task.Delay(10);await Wait();
                var menu=MainMenuUI.Instance;Require(menu!=null,"Menu not installed");await Capture("Home");
                // Exercise the new Rect controls through the same gamepad input path as the menus.
                InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.South));await Wait(.1f);
                InputSystem.QueueStateEvent(pad,new GamepadState());await Wait(.3f);
                Require(SceneManager.GetActiveScene().name=="NetworkTest"&&MainMenuUI.Instance.Page==MenuPage.Lan,"Gamepad did not activate first home card");await Capture("LAN");
                MainMenuUI.Instance.MainMenu();await Wait();menu=MainMenuUI.Instance;
                foreach(var page in new[]{MenuPage.Settings,MenuPage.Training,MenuPage.Statistics,MenuPage.Credits}){menu.Navigate(page);await Capture(page.ToString());}
                SettingsUI.Data.interfaceScale=1.5f;SettingsUI.Data.highContrast=true;SettingsUI.Data.reducedEffects=true;menu.Navigate(MenuPage.Home);await Capture("Home-Accessible");
                Require(NeonUI.ReducedMotion,"Reduced effects ignored");menu.Navigate(MenuPage.Settings);await Capture("Settings-Accessible");
                SettingsUI.Data.interfaceScale=1;SettingsUI.Data.highContrast=false;SettingsUI.Data.reducedEffects=false;menu.OpenTraining(Maps.MapTheme.Hospital);await Wait(.6f);
                var local=UnityEngine.Object.FindAnyObjectByType<LocalMultiplayerManager>();Require(local!=null&&local.IsTraining,"Training route regressed");
                local.Training.OpenPanel();await Capture("Training-Panel");local.Training.ClosePanel();MainMenuUI.Instance.Pause(true);await Capture("Pause");MainMenuUI.Instance.Pause(false);
                local.Training.TeleportToShop();local.Training.GrantCoins();local.Training.TestDamage(25);
                var store=local.Players[0].GetComponent<PlayerShopUI>();Require(store.TryOpen(),"Shop did not open");await Capture("Shop");store.Buy("medkit");Require(local.Players[0].GetComponent<PlayerHealth>().Health==100,"Shop purchase regressed");store.Close();
                MainMenuUI.Instance.MainMenu();await Wait();Require(Time.timeScale==1,"Pause leaked time scale");Require(errors.Count==0,string.Join("\n",errors));
                report.AppendLine("PASS: new home Rect card activated by gamepad; LAN, settings, training, history and credits rendered");
                report.AppendLine("PASS: 150% interface scale, high contrast, reduced motion; training, pause, real shop and medkit purchase; return to main menu");report.AppendLine("MODERN MENUS PASSED");
            }
            catch(Exception e){report.AppendLine("MODERN MENUS FAILED: "+e);Debug.LogException(e);}
            finally{Application.logMessageReceived-=listener;if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);Time.timeScale=scale;Application.runInBackground=background;SaveManager.ValidationRoot=previous;SettingsUI.Load();File.WriteAllText("Documentation/MODERN_MENU_RESULTS.txt",report.ToString());}
        }
    }
}
// Menu validation fixture.
