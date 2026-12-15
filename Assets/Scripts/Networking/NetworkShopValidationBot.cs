using System;
using System.IO;
using System.Linq;
using UnityEngine;
using ZombieSurvival.Gameplay;
namespace ZombieSurvival.Networking
{
    // Explicit fixture only: server funds/remotely positions participants; requests still pass the real shop service.
    public sealed class NetworkShopValidationBot : MonoBehaviour
    {
        private NetworkGameManager game;
        private string role, folder;
        private int peers, step;
        private bool waiting, replay;
        private float deadline, replayAt;
        private readonly string[] products = { "invalid", "weapon/MP5", "upgrade/Health", "upgrade/Speed", "upgrade/Damage", "upgrade/Reload", "upgrade/Resistance", "ammo", "medkit" };
        public void Configure(NetworkGameManager manager, string name, string output, int count, ushort port)
        {
            game = manager; role = name; folder = output; peers = count; deadline = Time.realtimeSinceStartup + 55; game.ShopTestMode = true;
            if (!game.Session.StartSession(role == "host", "127.0.0.1", port, "Shop " + role)) Finish(false, "Session failed");
        }
        private void Update()
        {
            if (Time.realtimeSinceStartup > deadline) { Finish(false, "Timeout: " + game.Session.Status); return; }
            var actor = game.LocalPlayer; if (actor == null) return;
            if (!actor.State.ready) game.Ready(true);
            if (role == "host")
            {
                if (!game.IsPlaying && game.Players.Count == peers) game.TryStartMatch();
                if (Enumerable.Range(1, peers - 1).All(i => File.Exists(Path.Combine(folder, "client" + i + ".json"))))
                {
                    var state = game.Latest?.players;
                    if (state == null || state.Length != peers) return;
                    if (actor.State.coins != 500 || actor.State.primary != null && actor.State.primary != "") { Finish(false, "Foreign actor modified"); return; }
                    if (state.Where(p => p.id != 0).Any(p => p.coins != 12950 || p.primary != "MP5" || p.health != 120)) { Finish(false, "Server purchases not isolated"); return; }
                    Finish(true, "Three remote buyers; owner derived from sender, exact catalog prices, replicated purchases and no host-wallet changes");
                }
                return;
            }
            if (!game.IsPlaying || actor.State.coins < 20000 && step == 0) return;
            if (step < products.Length)
            {
                if (!waiting)
                {
                    var request = new PurchaseRequest { sequence = step + 1, round = game.CurrentRound, product = products[step] };
                    // Extra forged price/owner fields must be ignored; server owns both values.
                    game.Session.Send(0, "purchase", JsonUtility.ToJson(request).TrimEnd('}') + ",\"owner\":0,\"price\":-999}"); waiting = true; return;
                }
                var response = game.LastPurchaseResult;
                if (response == null || response.sequence != step + 1) return;
                if (response.success != (step != 0)) { Finish(false, "Unexpected purchase result: " + response.message); return; }
                step++; waiting = false; return;
            }
            var levels = actor.State.upgrades;
            if (actor.State.coins != 12950 || actor.State.primary != "MP5" || actor.State.health != 120 || actor.State.reserve != 300 || levels == null || levels.health != 1 || levels.speed != 1 || levels.damage != 1 || levels.reload != 1 || levels.resistance != 1) return;
            var inventory = actor.GetComponent<ZombieSurvival.Weapons.WeaponInventory>();
            if (inventory.Current?.Data.name != "MP5" || inventory.Current.Reserve != 300 || actor.GetComponent<ZombieSurvival.Player.PlayerUpgrades>().Levels.speed != 1 || actor.GetComponent<ZombieSurvival.Player.PlayerHealth>().Health != 120) return;
            if (!replay) { replay = true; replayAt = Time.realtimeSinceStartup; game.SendPurchase(new PurchaseRequest { sequence = 2, round = game.CurrentRound, product = "weapon/MP5" }); return; }
            if (game.LastPurchaseResult?.sequence != 2 || game.LastPurchaseResult.success || Time.realtimeSinceStartup - replayAt < 0.4f) return;
            Finish(true, "Weapon, five upgrades, reserve refill and medkit replicated; unknown product and replay rejected; forged price/owner ignored");
        }
        private void Finish(bool success, string detail)
        {
            File.WriteAllText(Path.Combine(folder, role + ".json"), JsonUtility.ToJson(new Report { success = success, detail = detail, role = role,
                state = game.LocalPlayer?.State, checksum = game.Map?.Checksum() }, true)); enabled = false;
        }
        [Serializable] private sealed class Report { public bool success; public string detail, role, checksum; public PlayerSnapshot state; }
    }
}
