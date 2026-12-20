using L = ZombieSurvival.UI.GameLanguage;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ZombieSurvival.Player;
using ZombieSurvival.Weapons;
namespace ZombieSurvival.Gameplay
{
    public sealed class ShopProduct
    {
        public string id, label, detail;
        public int price;
        public WeaponData weapon;
        public UpgradeKind? upgrade;
    }
    [CreateAssetMenu(menuName = "Zombie Survival/Shop Catalog")]
    public sealed class ShopCatalog : ScriptableObject
    {
        public WeaponData[] weapons = Array.Empty<WeaponData>();
        public Sprite marker;
        [Min(1)] public int ammoPrice = 250, medkitPrice = 300;
        public WeaponData Weapon(string id) => weapons.FirstOrDefault(w => w != null && w.name == id);
        public static int UpgradePrice(int current) => current == 0 ? 1000 : current == 1 ? 2500 : current == 2 ? 5000 : 0;
        public IEnumerable<ShopProduct> Products(UpgradeLevels levels)
        {
            foreach (var weapon in weapons) if (weapon != null && !weapon.IsMelee) yield return new ShopProduct { id = "weapon/" + weapon.name, label = weapon.displayName,
                price = weapon.price, weapon = weapon, detail = L.Text("Daño ") + weapon.damage + " | " + weapon.roundsPerMinute + L.Text(" RPM | Cargador ") + weapon.magazineSize + L.Text(" | Reserva ") + weapon.maxReserve };
            yield return new ShopProduct { id = "ammo", label = L.Text("Munición"), price = ammoPrice, detail = L.Text("Llenar reserva del arma equipada; no recarga el cargador") };
            yield return new ShopProduct { id = "medkit", label = L.Text("Botiquín"), price = medkitPrice, detail = L.Text("Recuperar 50 HP, hasta tu máximo") };
            foreach (UpgradeKind kind in Enum.GetValues(typeof(UpgradeKind)))
            {
                var level = levels.Get(kind);
                var effects = kind == UpgradeKind.Health ? "120 / 150 / 200 HP" : kind == UpgradeKind.Damage ? "+10 / +20 / +35 %" : kind == UpgradeKind.Speed ? "+10 / +20 / +30 %" : "-10 / -20 / -30 %";
                yield return new ShopProduct { id = "upgrade/" + kind, label = UpgradeName(kind) + " " + level + "/3", detail = effects, price = UpgradePrice(level), upgrade = kind };
            }
        }
        public static string UpgradeName(UpgradeKind kind) => L.Text(UpgradeKey(kind));
        public static string UpgradeKey(UpgradeKind kind) => kind == UpgradeKind.Health ? "Salud" : kind == UpgradeKind.Speed ? "Velocidad" : kind == UpgradeKind.Damage ? "Daño" : kind == UpgradeKind.Reload ? "Recarga" : "Resistencia";
    }
    [Serializable] public sealed class PurchaseRequest { public int sequence, round; public string product; public bool replace; }
    [Serializable] public sealed class PurchaseResult { public int sequence; public bool success; public string message; }
    public sealed class ShopService
    {
        public const float InteractionDistance = 2.5f;
        private readonly ShopCatalog catalog;
        private readonly Dictionary<GameObject, int> sequences = new Dictionary<GameObject, int>();
        public ShopService(ShopCatalog value) => catalog = value;
        public void Reset() => sequences.Clear();
        public static bool Near(GameObject actor, Vector2[] shops)
        {
            if (actor == null || shops == null) return false;
            var body = actor.GetComponent<Rigidbody2D>(); var position = body != null && body.simulated ? body.position : (Vector2)actor.transform.position;
            return shops.Any(p => (p - position).sqrMagnitude <= InteractionDistance * InteractionDistance);
        }
        public PurchaseResult Buy(GameObject actor, PurchaseRequest request, int round, bool playing, bool authority, Vector2[] shops)
        {
            var result = new PurchaseResult { sequence = request?.sequence ?? 0, message = "Compra rechazada" };
            if (!authority || !playing || actor == null || catalog == null || request == null || request.sequence <= 0 || request.round != round || request.product == null || request.product.Length > 64) return result;
            if (sequences.TryGetValue(actor, out var previous) && request.sequence <= previous) { result.message = "Solicitud duplicada o antigua"; return result; }
            sequences[actor] = request.sequence;
            var health = actor.GetComponent<PlayerHealth>(); var wallet = actor.GetComponent<PlayerRewards>(); var inventory = actor.GetComponent<WeaponInventory>(); var upgrades = actor.GetComponent<PlayerUpgrades>();
            if (health == null || !health.HasAuthority || !health.IsAlive || wallet == null || wallet.Locked || inventory == null || upgrades == null || !Near(actor, shops)) { result.message = "Acércate a la tienda con el jugador vivo"; return result; }
            var product = catalog.Products(upgrades.Levels).FirstOrDefault(p => p.id == request.product);
            if (product == null || product.price < 0) { result.message = "Producto no disponible"; return result; }
            if (product.weapon != null)
            {
                var existing = inventory.At(product.weapon.slot);
                if (existing?.Data == product.weapon) { result.message = "Ya tienes esa arma"; return result; }
                if (existing != null && !request.replace) { result.message = "Confirma reemplazar el arma de esa ranura"; return result; }
            }
            if (product.upgrade.HasValue && upgrades.Levels.Get(product.upgrade.Value) >= 3) { result.message = "Mejora al máximo"; return result; }
            if (request.product == "ammo" && (inventory.Current == null || inventory.Current.Data.IsMelee || inventory.Current.Reserve >= inventory.Current.Data.maxReserve)) { result.message = "Reserva llena o arma no válida"; return result; }
            if (request.product == "medkit" && health.Health >= health.MaxHealth) { result.message = "Salud completa"; return result; }
            if (!wallet.TrySpend(product.price)) { result.message = "Monedas insuficientes"; return result; }
            if (product.weapon != null) inventory.Grant(product.weapon);
            else if (product.upgrade.HasValue) upgrades.Advance(product.upgrade.Value);
            else if (request.product == "ammo") inventory.Current.AddReserve(inventory.Current.Data.maxReserve);
            else health.Heal(50);
            Presentation.PresentationSystem.Emit(actor, Presentation.Cue.Purchase, actor.transform.position);
            result.success = true; result.message = "Compra realizada"; return result;
        }
    }
}
