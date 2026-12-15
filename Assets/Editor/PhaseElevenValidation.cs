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
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using ZombieSurvival.Gameplay;
using ZombieSurvival.Player;
using ZombieSurvival.UI;
using ZombieSurvival.Weapons;
using ZombieSurvival.Zombies;
using Object = UnityEngine.Object;
using Debug = UnityEngine.Debug;
namespace ZombieSurvival.Editor
{
    [InitializeOnLoad] public static class PhaseElevenValidation
    {
        [MenuItem("Tools/Zombie Survival/Validate Phase 11 Rules")]
        public static void ValidateRules()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            CompleteProjectGenerator.Generate();
            var path = CompleteProjectGenerator.Root + "/Resources/ShopCatalog.asset"; var guid = AssetDatabase.AssetPathToGUID(path);
            CompleteProjectGenerator.Generate(); if (guid != AssetDatabase.AssetPathToGUID(path)) throw new InvalidOperationException("Catalog GUID changed");
            SessionState.SetBool("ZombieSurvival.Phase11", true); EditorApplication.EnterPlaymode();
        }
        static PhaseElevenValidation()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("ZombieSurvival.Phase11", false)) return;
                SessionState.EraseBool("ZombieSurvival.Phase11"); EditorApplication.delayCall += async () => { try { await Rules(); } finally { EditorApplication.ExitPlaymode(); } };
            };
        }
        private static async Task Rules()
        {
            var report = new StringBuilder(); Scene sandbox = default; Gamepad device = null; var errors = 0;
            Application.LogCallback capture = (message, stack, type) => { if (type == LogType.Error || type == LogType.Exception) { errors++; report.AppendLine(message); } }; Application.logMessageReceived += capture;
            try
            {
                var catalog = Resources.Load<ShopCatalog>("ShopCatalog"); Require(catalog != null && catalog.weapons.Length == 7, "Catalog generation");
                var prices = new[] { 0, 1500, 2000, 2500, 3000, 3500, 5000 }; Require(catalog.weapons.Select(w => w.price).SequenceEqual(prices), "Weapon prices");
                report.AppendLine("PASS: generated resource catalog, seven master prices and preserved GUID on repeated generation");
                sandbox = SceneManager.CreateScene("Shop validation " + Guid.NewGuid(), new CreateSceneParameters(LocalPhysicsMode.Physics2D));
                var actor = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(CompleteProjectGenerator.Root + "/Prefabs/SurvivalPlayer.prefab")); SceneManager.MoveGameObjectToScene(actor, sandbox);
                var body = actor.GetComponent<Rigidbody2D>(); body.position = Vector2.zero; body.rotation = 0;
                actor.GetComponent<PlayerInputReader>().enabled = false; actor.GetComponent<PlayerCombat>().enabled = false; actor.GetComponent<PlayerController2D>().enabled = false; actor.GetComponent<WeaponController>().enabled = false;
                var up = actor.AddComponent<PlayerUpgrades>(); var hp = actor.GetComponent<PlayerHealth>(); var wallet = actor.GetComponent<PlayerRewards>(); var inventory = actor.GetComponent<WeaponInventory>();
                var service = new ShopService(catalog); var shops = new[] { Vector2.zero }; var sequence = 0;
                PurchaseResult Buy(string id, bool replace = false) => service.Buy(actor, new PurchaseRequest { sequence = ++sequence, round = 1, product = id, replace = replace }, 1, true, true, shops);
                Require(!Buy("weapon/MP5").success && wallet.Coins == 500, "Insufficient funds charged");
                Require(!wallet.TrySpend(-10) && wallet.Coins == 500, "Negative spend minted coins");
                wallet.RecordKill(200000); var balance = wallet.Coins;
                body.position = Vector2.one * 10; Require(!Buy("upgrade/Health").success && wallet.Coins == balance, "Out-of-range purchase"); body.position = Vector2.zero;
                Require(!service.Buy(actor, new PurchaseRequest { sequence = ++sequence, round = 1, product = "medkit" }, 1, false, true, shops).success, "Closed match purchase");
                Require(!service.Buy(actor, new PurchaseRequest { sequence = ++sequence, round = 1, product = "medkit" }, 1, true, false, shops).success, "Non-authority purchase");
                Require(!service.Buy(actor, new PurchaseRequest { sequence = ++sequence, round = 0, product = "medkit" }, 1, true, true, shops).success, "Old round purchase");
                Require(!Buy("unknown").success && wallet.Coins == balance, "Unknown product charged");
                Require(Buy("weapon/MP5").success && wallet.Coins == balance - 2000 && inventory.Current.Data.name == "MP5", "Weapon purchase"); balance = wallet.Coins;
                Require(!Buy("weapon/MP5").success && !Buy("weapon/AK47").success && wallet.Coins == balance, "Duplicate/replacement without consent");
                Require(Buy("weapon/AK47", true).success && inventory.At(WeaponSlot.Primary).Data.name == "AK47" && wallet.Coins == balance - 3000, "Confirmed replacement"); balance = wallet.Coins;
                Require(!service.Buy(actor, new PurchaseRequest { sequence = sequence, round = 1, product = "weapon/DesertEagle", replace = true }, 1, true, true, shops).success && wallet.Coins == balance, "Replay charged");
                hp.ReceiveDamage(new DamageInfo(null, 1000, Vector2.zero, Vector2.zero)); Require(!Buy("upgrade/Health").success && wallet.Coins == balance, "Dead player purchase"); hp.ResetHealth();
                report.AppendLine("PASS: insufficient/negative funds, unknown product, wrong authority/state/round/range/death, duplicates, replay and replacement consent; exact weapon debits");
                foreach (UpgradeKind kind in Enum.GetValues(typeof(UpgradeKind)))
                {
                    foreach (var price in new[] { 1000, 2500, 5000 }) { balance = wallet.Coins; Require(Buy("upgrade/" + kind).success && wallet.Coins == balance - price, "Upgrade price/level"); }
                    balance = wallet.Coins; Require(!Buy("upgrade/" + kind).success && wallet.Coins == balance, "Upgrade cap charged");
                }
                Require(hp.MaxHealth == 200 && hp.Health == 200 && Mathf.Approximately(up.SpeedMultiplier, 1.3f) && Mathf.Approximately(up.DamageMultiplier, 1.35f) && Mathf.Approximately(up.ReloadMultiplier, 0.7f) && Mathf.Approximately(up.Resistance, 0.3f), "Upgrade effects");
                actor.GetComponent<PlayerController2D>().SetMovementInput(Vector2.right, false); actor.GetComponent<PlayerController2D>().Simulate(1); Require(Mathf.Abs(body.linearVelocity.x - 5.85f) < 0.001f, "Speed upgrade not applied"); body.linearVelocity = Vector2.zero;
                hp.ReceiveDamage(new DamageInfo(null, 20, Vector2.zero, Vector2.zero)); Require(hp.Health == 186, "Resistance not applied");
                Require(Buy("medkit").success && hp.Health == 200, "Medkit amount/cap"); balance = wallet.Coins; Require(!Buy("medkit").success && wallet.Coins == balance, "Full health charged");
                inventory.Current.ConsumeRound(); var data = inventory.Current.Data; var worldObject = new GameObject("Shop test projectiles"); SceneManager.MoveGameObjectToScene(worldObject, sandbox); var world = worldObject.AddComponent<ProjectileWorld>();
                actor.GetComponent<WeaponController>().BindWorld(world); Require(actor.GetComponent<WeaponController>().TryReload(), "Reload failed");
                Require(Mathf.Abs(inventory.Current.ReloadRemaining - data.reloadSeconds * 0.7f) < 0.0001f, "Reload upgrade not applied"); inventory.Tick(data.reloadSeconds);
                var magazine = inventory.Current.Magazine; Require(Buy("ammo").success && inventory.Current.Reserve == data.maxReserve && inventory.Current.Magazine == magazine, "Ammo refill");
                balance = wallet.Coins; Require(!Buy("ammo").success && wallet.Coins == balance, "Full ammo charged"); inventory.Select(WeaponSlot.Knife); Require(!Buy("ammo").success, "Knife ammo purchase"); inventory.Select(WeaponSlot.Primary);
                report.AppendLine("PASS: all fifteen upgrade levels and costs, level cap, real movement 5.85 units/s, resistance, faster reload, healing/reserve caps and unchanged magazine");
                var target = new GameObject("Damage target", typeof(CircleCollider2D)); SceneManager.MoveGameObjectToScene(target, sandbox); target.transform.position = Vector2.up * 2;
                var targetHealth = target.AddComponent<ZombieHealth>(); targetHealth.Configure(AssetDatabase.LoadAssetAtPath<ZombieData>(CompleteProjectGenerator.Root + "/Data/Zombies/Normal.asset")); Physics2D.SyncTransforms();
                var pistol = catalog.Weapon("M1911"); world.Spawn(actor, pistol, Vector2.zero, Vector2.up); up.ResetRound(); world.Simulate(0.1f);
                Require(targetHealth.Health == 66 && pistol.damage == 25, "Damage upgrade/snapshot mutated or not applied");
                foreach (UpgradeKind kind in Enum.GetValues(typeof(UpgradeKind))) for (var i = 0; i < 3; i++) up.Advance(kind);
                hp.ResetHealth(); var respawn = actor.AddComponent<PlayerRespawn>(); respawn.enabled = false; respawn.Configure(() => true, () => new[] { new Vector2(10, 10) }, () => { });
                balance = wallet.Coins; var kills = wallet.Kills; var gun = inventory.Current.Data;
                hp.ReceiveDamage(new DamageInfo(null, 1000, Vector2.zero, Vector2.zero)); respawn.Simulate(5);
                Require(hp.Health == 100 && hp.MaxHealth == 200 && up.Levels.damage == 3 && inventory.Current.Data == gun && wallet.Coins == balance && wallet.Kills == kills, "Respawn lost upgrades/inventory/wallet");
                inventory.ApplyReplica("", "M1911", catalog); Require(inventory.At(WeaponSlot.Primary) == null && inventory.At(WeaponSlot.Secondary).Data == pistol, "Replica kept purchased primary across round reset");
                report.AppendLine("PASS: projectile damage upgraded to 34 and captured at launch, immutable base damage; respawn preserves upgrades/weapon/wallet with 100 HP; replica clears previous-round weapon");
                var unload = SceneManager.UnloadSceneAsync(sandbox); while (!unload.isDone) await Task.Yield(); sandbox = default;
                device = InputSystem.AddDevice<Gamepad>(); var operation = SceneManager.LoadSceneAsync(CompleteProjectGenerator.Root + "/Scenes/LocalTest.unity"); while (!operation.isDone) await Task.Yield();
                var manager = Object.FindAnyObjectByType<LocalMultiplayerManager>(); Require(manager.StartLocal(2, new[] { device }, false), "Local start");
                var buyer = manager.Players[1]; buyer.GetComponent<Rigidbody2D>().position = new ZombieSurvival.Maps.SpawnPointManager(manager.Map).ShopPositions()[0];
                var ui = buyer.GetComponent<PlayerShopUI>(); Require(ui.TryOpen() && !manager.Players[0].GetComponent<PlayerShopUI>().IsOpen, "Per-player shop opening");
                var until = Time.realtimeSinceStartup + 0.15f; while (Time.realtimeSinceStartup < until) await Task.Yield();
                InputSystem.QueueStateEvent(device, new GamepadState { leftStick = Vector2.right }); InputSystem.Update(); buyer.GetComponent<LocalPlayerInput>().SampleForValidation(); buyer.GetComponent<PlayerController2D>().Simulate(1);
                Require(buyer.GetComponent<Rigidbody2D>().linearVelocity.sqrMagnitude < 0.001f, "Shop input leaked into movement");
                ui.Buy("ammo"); Require(buyer.GetComponent<PlayerRewards>().Coins == 250 && manager.Players[0].GetComponent<PlayerRewards>().Coins == 500, "Local wallet isolation"); ui.Close();
                Require(manager.transform.Find("Shop markers").childCount == manager.Map.shopCells.Length, "Shop marker count"); manager.StopLocal(); manager.StartLocal(2, new[] { device }, false);
                Require(manager.Players.All(p => p.GetComponent<PlayerRewards>().Coins == 500 && p.GetComponent<PlayerUpgrades>().Levels.health == 0), "Local round reset"); manager.StopLocal();
                Require(errors == 0, "Runtime errors logged"); report.AppendLine("PASS: split-screen shop ownership, input suppression, marker positions, separate wallets and round reset"); report.AppendLine("PHASE 11 RULES PASSED");
            }
            catch (Exception exception) { report.AppendLine("PHASE 11 RULES FAILED: " + exception); Debug.LogException(exception); }
            finally { if (sandbox.IsValid()) SceneManager.UnloadSceneAsync(sandbox); if (device != null && device.added) InputSystem.RemoveDevice(device); Application.logMessageReceived -= capture; File.WriteAllText("Temp/phase11-rules.txt", report.ToString()); }
        }
        [MenuItem("Tools/Zombie Survival/Validate Phase 11 Network (four processes)")]
        public static async void ValidateNetwork()
        {
            var folder = Path.GetFullPath("Temp/ShopValidation-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(folder); var processes = new List<Process>(); var report = new StringBuilder();
            try
            {
                PhaseSixValidation.Build(); var roles = new[] { "host", "client1", "client2", "client3" };
                foreach (var role in roles) { processes.Add(Launch(role, folder)); await Task.Delay(role == "host" ? 1200 : 700); }
                var deadline = DateTime.UtcNow.AddSeconds(65);
                while (roles.Any(role => !File.Exists(Path.Combine(folder, role + ".json"))) && DateTime.UtcNow < deadline) await Task.Delay(250);
                string checksum = null;
                foreach (var role in roles) { var json = File.ReadAllText(Path.Combine(folder, role + ".json")); report.AppendLine(role + ": " + json); var item = JsonUtility.FromJson<Report>(json); Require(item.success && (checksum == null || item.checksum == checksum), "Shop network failed: " + role); checksum = item.checksum; }
                report.AppendLine("PHASE 11 NETWORK PASSED - three remote buyers, four Windows processes, exact costs, weapon/upgrades/ammo/health replication and rejected replay/forgery");
            }
            catch (Exception exception) { report.AppendLine("PHASE 11 NETWORK FAILED: " + exception); Debug.LogException(exception); }
            finally { report.AppendLine("Evidence folder: " + folder); File.WriteAllText("Temp/phase11-network.txt", report.ToString()); foreach (var process in processes) { try { if (!process.HasExited) process.Kill(); } catch (InvalidOperationException) { } process.Dispose(); } }
        }
        private static Process Launch(string role, string folder) => Process.Start(new ProcessStartInfo { FileName = Path.GetFullPath("Builds/LAN/ZombieSurvival2D.exe"), WorkingDirectory = Path.GetFullPath("Builds/LAN"),
            Arguments = "-batchmode -nographics --zs-role " + role + " --zs-players 4 --zs-shop 1 --zs-port 17779 --zs-results \"" + folder + "\" -logFile \"" + Path.Combine(folder, role + ".log") + "\"", UseShellExecute = false, CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden });
        private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
        [Serializable] private sealed class Report { public bool success = false; public string checksum = null; }
    }
}
