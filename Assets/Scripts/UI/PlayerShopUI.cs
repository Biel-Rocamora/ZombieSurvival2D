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
        public bool IsOpen { get; private set; }
        public string Feedback { get; set; } = "";
        public void Configure(Camera camera, ShopCatalog data, Func<bool> running, Func<bool> living, Func<Vector2[]> positions,
            Func<int> wallet, Func<UpgradeLevels> upgrades, Action<string, bool> buy, Gamepad device = null, bool keys = true)
        { view = camera; catalog = data; playing = running; alive = living; shops = positions; coins = wallet; levels = upgrades; purchase = buy; pad = device; keyboard = keys; }
        public bool TryOpen()
        {
            if (catalog == null || !playing() || !alive() || !ShopService.Near(gameObject, shops())) return false;
            IsOpen = true; Feedback = "La partida continúa mientras compras"; return true;
        }
        public void Close() => IsOpen = false;
        public void Buy(string product, bool replacement = false) { if (IsOpen) purchase(product, replacement); }
        private void Update()
        {
            if (view == null || playing == null) return;
            if (!playing() || !alive() || !ShopService.Near(gameObject, shops())) { Close(); return; }
            if (MainMenuUI.InputBlocked) return;
            if (!Application.isFocused) return;
            var toggle = keyboard ? AccessibleInput.Interact : pad != null && pad.added && (IsOpen ? pad.buttonNorth.wasPressedThisFrame : AccessibleInput.Pad(pad, SettingsUI.Data?.padInteract, "buttonNorth").wasPressedThisFrame);
            if (toggle) { if (IsOpen) Close(); else TryOpen(); return; }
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
        private void OnGUI()
        {
            if (MainMenuUI.InputBlocked) return;
            using var theme = NeonUI.Use();
            if (view == null || catalog == null || playing == null || !playing()) return;
            var pixels = view.pixelRect; var area = new Rect(pixels.x, Screen.height - pixels.yMax, pixels.width, pixels.height);
            if (!IsOpen)
            {
                if (alive() && ShopService.Near(gameObject, shops())) GUI.Box(new Rect(area.x + 8, area.yMax - 80, Mathf.Min(300, area.width - 16), 28), keyboard ? (SettingsUI.Data?.interactKey ?? "E") + ": TIENDA" : SettingsUI.PadLabel(SettingsUI.Data?.padInteract ?? "buttonNorth") + ": TIENDA"); return;
            }
            GUI.depth = -10;
            GUI.BeginGroup(area);
            var oldEnabled = GUI.enabled; GUI.enabled = oldEnabled && keyboard;
            var top = area.height < 320 ? 8 : 112;
            var height = area.height - top - 12;
            GUI.Box(new Rect(8, top, area.width - 16, height), GUIContent.none);
            GUILayout.BeginArea(new Rect(16, top + 8, area.width - 32, Mathf.Max(24, height - 48)));
            scroll = GUILayout.BeginScrollView(scroll);
            GUILayout.Label("TIENDA | Monedas " + coins() + (keyboard ? "" : " | A: comprar"));
            replace = GUILayout.Toggle(replace, "Confirmar reemplazo de arma (LB)");
            GUILayout.Label(Feedback);
            var rows = catalog.Products(levels()).ToArray();
            for (var i = 0; i < rows.Length; i++)
            {
                var product = rows[i]; var old = GUI.backgroundColor;
                if (!keyboard && selected == i) GUI.backgroundColor = Color.yellow;
                if (NeonUI.Button(product.label + " | " + product.price + " monedas", GUILayout.Height(26))) Buy(product.id, replace);
                GUI.backgroundColor = old; GUILayout.Label(product.detail, GUILayout.Height(30));
            }
            GUILayout.EndScrollView();
            GUILayout.EndArea();
            if (NeonUI.Button(new Rect(16, top + height - 34, area.width - 32, 26), keyboard ? "CERRAR (" + (SettingsUI.Data?.interactKey ?? "E") + " / Esc)" : "CERRAR (Y / B)")) Close();
            GUI.enabled = oldEnabled; GUI.EndGroup();
        }
    }
}
