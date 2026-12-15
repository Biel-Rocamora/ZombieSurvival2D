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
            if (!Application.isFocused) return;
            var toggle = keyboard ? Keyboard.current?.eKey.wasPressedThisFrame == true : pad != null && pad.added && pad.buttonNorth.wasPressedThisFrame;
            if (toggle) { if (IsOpen) Close(); else TryOpen(); return; }
            if (!IsOpen) return;
            if ((keyboard && Keyboard.current?.escapeKey.wasPressedThisFrame == true) || (!keyboard && pad?.buttonEast.wasPressedThisFrame == true)) { Close(); return; }
            if (!keyboard && pad != null && pad.added)
            {
                var products = catalog.Products(levels()).ToArray();
                if (pad.dpad.up.wasPressedThisFrame) selected = (selected + products.Length - 1) % products.Length;
                if (pad.dpad.down.wasPressedThisFrame) selected = (selected + 1) % products.Length;
                if (pad.leftShoulder.wasPressedThisFrame) replace = !replace;
                if (pad.buttonSouth.wasPressedThisFrame) Buy(products[selected].id, replace);
                scroll.y = selected * 65;
            }
        }
        private void OnGUI()
        {
            if (view == null || catalog == null || playing == null || !playing()) return;
            var pixels = view.pixelRect; var area = new Rect(pixels.x, Screen.height - pixels.yMax, pixels.width, pixels.height);
            if (!IsOpen)
            {
                if (alive() && ShopService.Near(gameObject, shops())) GUI.Box(new Rect(area.x + 8, area.yMax - 80, Mathf.Min(300, area.width - 16), 28), keyboard ? "E: TIENDA" : "Y: TIENDA"); return;
            }
            GUI.BeginGroup(area);
            var oldEnabled = GUI.enabled; GUI.enabled = oldEnabled && keyboard;
            var height = Mathf.Max(150, area.height - 155);
            GUILayout.BeginArea(new Rect(8, 78, area.width - 16, height), GUI.skin.box);
            GUILayout.Label("TIENDA | Monedas " + coins() + (keyboard ? "" : " | A: comprar"));
            replace = GUILayout.Toggle(replace, "Confirmar reemplazo de arma (LB)");
            GUILayout.Label(Feedback);
            scroll = GUILayout.BeginScrollView(scroll, GUILayout.Height(Mathf.Max(40, height - 108)));
            var rows = catalog.Products(levels()).ToArray();
            for (var i = 0; i < rows.Length; i++)
            {
                var product = rows[i]; var old = GUI.backgroundColor;
                if (!keyboard && selected == i) GUI.backgroundColor = Color.yellow;
                if (GUILayout.Button(product.label + " | " + product.price + " monedas", GUILayout.Height(26))) Buy(product.id, replace);
                GUI.backgroundColor = old; GUILayout.Label(product.detail, GUILayout.Height(30));
            }
            GUILayout.EndScrollView();
            if (GUILayout.Button(keyboard ? "CERRAR (E / Esc)" : "CERRAR (Y / B)")) Close();
            GUILayout.EndArea(); GUI.enabled = oldEnabled; GUI.EndGroup();
        }
    }
}
