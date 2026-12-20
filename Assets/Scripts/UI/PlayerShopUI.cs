using L = ZombieSurvival.UI.GameLanguage;
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using ZombieSurvival.Gameplay;
using ZombieSurvival.Player;
namespace ZombieSurvival.UI
{
    public sealed class PlayerShopUI : MonoBehaviour
    {
        private Camera view;
        private ShopCatalog catalog;
        private Func<bool> playing, alive;
        private Func<Vector2[]> shops;
        private Func<int> coins;
        private Func<UpgradeLevels> levels;
        private Action<string, bool> purchase;
        private Gamepad pad;
        private bool keyboard, replace;
        private int selected;
        private Vector2 scroll;
        private float guidanceUntil;
        private Weapons.WeaponInventory inventory;
        private int lastReserve = -1;
        private string lastWeapon, ammoFeedback;
        private float ammoFeedbackUntil;
        public bool IsOpen { get; private set; }
        public string Feedback { get; set; } = "";
        public void Configure(Camera camera, ShopCatalog data, Func<bool> running, Func<bool> living, Func<Vector2[]> positions,
            Func<int> wallet, Func<UpgradeLevels> upgrades, Action<string, bool> buy, Gamepad device = null, bool keys = true)
        { view = camera; catalog = data; playing = running; alive = living; shops = positions; coins = wallet; levels = upgrades; purchase = buy; pad = device; keyboard = keys; inventory = GetComponent<Weapons.WeaponInventory>(); lastReserve = -1; }
        public bool TryOpen()
        {
            if (catalog == null || !playing() || !alive() || !ShopService.Near(gameObject, shops())) return false;
            IsOpen = true; Feedback = "La partida continúa mientras compras"; return true;
        }
        public void Close() => IsOpen = false;
        public void Buy(string product, bool replacement = false) { if (IsOpen) purchase(product, replacement); }
        private void Update() => ReadControls(true);
#if UNITY_EDITOR
        public void SampleForValidation() => ReadControls(false);
#endif
        private void ReadControls(bool requireFocus)
        {
            if (view == null || playing == null) return;
            if (!playing() || !alive()) { Close(); return; }
            var ammunition = inventory?.Current;
            if (ammunition != null)
            {
                if (lastReserve >= 0 && lastWeapon == ammunition.Data.name && ammunition.Reserve > lastReserve)
                { ammoFeedback = "+" + (ammunition.Reserve - lastReserve) + " BALAS DE RESERVA | " + (keyboard ? SettingsUI.Data?.reloadKey ?? "R" : SettingsUI.PadLabel(SettingsUI.Data?.padReload ?? "buttonWest")) + ": RECARGAR"; ammoFeedbackUntil = Time.unscaledTime + 4; }
                lastWeapon = ammunition.Data.name; lastReserve = ammunition.Reserve;
            }
            if (!ShopService.Near(gameObject, shops())) Close();
            if (MainMenuUI.InputBlocked) return;
            if (requireFocus && !Application.isFocused) return;
            var toggle = keyboard ? AccessibleInput.Interact : pad != null && pad.added && (IsOpen ? pad.buttonNorth.wasPressedThisFrame : AccessibleInput.Pad(pad, SettingsUI.Data?.padInteract, "buttonNorth").wasPressedThisFrame);
            if (toggle) { if (IsOpen) Close(); else if (!TryOpen()) { Feedback = "Acercate al punto TIENDA naranja: " + Mathf.CeilToInt(NearestShop(out _)) + " m"; guidanceUntil = Time.unscaledTime + 4; } return; }
            if (!IsOpen) return;
            if ((keyboard && MainMenuUI.Instance == null && Keyboard.current?.escapeKey.wasPressedThisFrame == true) || (!keyboard && pad?.buttonEast.wasPressedThisFrame == true)) { Close(); return; }
            if (!keyboard && pad != null && pad.added)
            {
                var products = catalog.Products(levels()).ToArray();
                if (pad.dpad.up.wasPressedThisFrame) selected = (selected + products.Length - 1) % products.Length;
                if (pad.dpad.down.wasPressedThisFrame) selected = (selected + 1) % products.Length;
                if (pad.leftShoulder.wasPressedThisFrame) replace = !replace;
                if (pad.buttonSouth.wasPressedThisFrame) Buy(products[selected].id, replace);
                scroll.y = 90 + selected * 65;
            }
        }
        public float NearestShop(out Vector2 point)
        {
            point = transform.position; var best = float.PositiveInfinity; if (shops == null) return best;
            foreach (var shop in shops()) { var distance = Vector2.Distance(transform.position, shop); if (distance < best) { best = distance; point = shop; } } return best;
        }
        private void OnGUI()
        {
            if (MainMenuUI.InputBlocked) return;
            using var theme = NeonUI.Use();
            if (view == null || catalog == null || playing == null || !playing()) return;
            var pixels = view.pixelRect; var area = new Rect(pixels.x, Screen.height - pixels.yMax, pixels.width, pixels.height);
            if (!IsOpen)
            {
                var distance = NearestShop(out var point); var delta = point - (Vector2)transform.position;
                var direction = Mathf.Abs(delta.x) > Mathf.Abs(delta.y) ? delta.x > 0 ? ">" : "<" : delta.y > 0 ? "^" : "v";
                var key = keyboard ? SettingsUI.Data?.interactKey ?? "E" : SettingsUI.PadLabel(SettingsUI.Data?.padInteract ?? "buttonNorth");
                if (!float.IsInfinity(distance)) NeonUI.Tag(new Rect(area.x + 8, area.yMax - 105, Mathf.Min(370, area.width - 16), 28), distance <= ShopService.InteractionDistance ? key + L.Text(": ABRIR TIENDA") : L.Text("TIENDA ") + direction + " " + Mathf.CeilToInt(distance) + L.Text(" m (acercate)"), NeonUI.Cyan);
                if (guidanceUntil > Time.unscaledTime) NeonUI.Tag(new Rect(area.x + 8, area.yMax - 138, Mathf.Min(440, area.width - 16), 28), GameLanguage.Message(Feedback), NeonUI.Cyan);
                var supplies = ZombieSurvival.Gameplay.AmmoSupplyWorld.For(gameObject.scene);
                if (supplies != null) GUI.Label(new Rect(area.x + 8, area.yMax - 75, area.width - 16, 24), L.Text("MUNICION GRATIS: ") + Mathf.CeilToInt(supplies.Nearest(transform.position)) + " m", NeonUI.Small);
                if (ammoFeedbackUntil > Time.unscaledTime) NeonUI.Tag(new Rect(area.x + 8, area.yMax - 170, Mathf.Min(460, area.width - 16), 28), GameLanguage.Message(ammoFeedback), NeonUI.Cyan);
                else if (inventory?.Current != null && !inventory.Current.Data.IsMelee && inventory.Current.Magazine + inventory.Current.Reserve == 0)
                    NeonUI.Tag(new Rect(area.x + 8, area.yMax - 170, Mathf.Min(460, area.width - 16), 28), L.Text("SIN MUNICION: busca una caja turquesa"), NeonUI.Cyan);
                return;
            }
            GUI.depth = -10;
            GUI.BeginGroup(area);
            var oldEnabled = GUI.enabled; GUI.enabled = oldEnabled && keyboard;
            var top = area.height < 320 ? 8 : 112;
            var height = area.height - top - 12;
            GUI.Box(new Rect(8, top, area.width - 16, height), GUIContent.none);
            GUILayout.BeginArea(new Rect(16, top + 8, area.width - 32, Mathf.Max(24, height - 48)));
            scroll = GUILayout.BeginScrollView(scroll);
            GUILayout.Label(L.Text("TIENDA | Monedas ") + coins() + (keyboard ? "" : L.Text(" | A: comprar")));
            replace = NeonUI.Toggle(replace, L.Text("Confirmar reemplazo de arma (LB)"));
            GUILayout.Label(GameLanguage.Message(Feedback));
            var rows = catalog.Products(levels()).ToArray();
            for (var i = 0; i < rows.Length; i++)
            {
                var product = rows[i]; var old = GUI.backgroundColor;
                if (!keyboard && selected == i) GUI.backgroundColor = Color.yellow;
                if (NeonUI.Button(GameLanguage.Text(product.label) + " | " + product.price + L.Text(" monedas"), GUILayout.Height(26))) Buy(product.id, replace);
                GUI.backgroundColor = old; GUILayout.Label(product.detail, GUILayout.Height(30));
            }
            GUILayout.EndScrollView();
            GUILayout.EndArea();
            if (NeonUI.Button(new Rect(16, top + height - 34, area.width - 32, 26), keyboard ? L.Text("CERRAR (") + (SettingsUI.Data?.interactKey ?? "E") + " / Esc)" : L.Text("CERRAR (Y / B)"))) Close();
            GUI.enabled = oldEnabled; GUI.EndGroup();
        }
    }
}
