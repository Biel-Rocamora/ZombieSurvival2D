using L = ZombieSurvival.UI.GameLanguage;
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using ZombieSurvival.Gameplay;
using ZombieSurvival.Maps;
using ZombieSurvival.UI;
using ZombieSurvival.Weapons;

namespace ZombieSurvival.Player
{
    // Offline practice tools; no transport messages or competitive match are created.
    public sealed class TrainingSandbox : MonoBehaviour
    {
        private LocalMultiplayerManager local;
        private Vector2 scroll;
        private float previousScale = 1;
        private int tab, zombieType, quantity = 1;
        private string feedback = "Abre el panel con F1. ESC: pausa. Sin limite de bajas ni estadisticas guardadas.";
        public bool PanelOpen { get; private set; }
        public bool Invulnerable { get; private set; }
        public bool UnlimitedReserve { get; private set; }
        public bool Active => local != null && local.IsTraining && local.Running;
        public GameObject Actor => Active ? local.Players[0].gameObject : null;
        public WeaponData[] Weapons => Resources.Load<ShopCatalog>("ShopCatalog").weapons
            .Concat(new[] { Actor?.GetComponent<WeaponInventory>().Knife?.Data }).Where(w => w != null).Distinct().ToArray();
        public void Configure(LocalMultiplayerManager manager)
        {
            ClosePanel(); local = manager; Invulnerable = UnlimitedReserve = false;
            tab = zombieType = 0; quantity = 1; scroll = Vector2.zero;
            feedback = "F1: panel de entrenamiento. Las cajas turquesas dan reserva; R recarga el arma.";
        }
        public void OpenPanel()
        {
            if (!Active || PanelOpen || MainMenuUI.Instance?.Paused == true) return;
            Actor.GetComponent<PlayerShopUI>()?.Close();
            previousScale = Time.timeScale; Time.timeScale = 0; PanelOpen = true; MenuNavigation.Reset();
            Actor.GetComponent<PlayerController2D>().SetMovementInput(Vector2.zero, false);
        }
        public void ClosePanel()
        {
            if (!PanelOpen) return;
            Time.timeScale = previousScale; PanelOpen = false; MenuNavigation.Reset();
        }
        public void SetInvulnerable(bool value)
        {
            Invulnerable = value;
            if (Actor != null) Actor.GetComponent<PlayerHealth>().Protect(value ? 3600 : 0);
        }
        public void SetUnlimitedReserve(bool value) { UnlimitedReserve = value; if (value) Refill(); }
        public bool Equip(WeaponData weapon)
        {
            if (Actor == null || weapon == null || !Weapons.Contains(weapon)) return false;
            Actor.GetComponent<WeaponInventory>().Grant(weapon);
            feedback = "Equipada: " + weapon.displayName; return true;
        }
        public void Refill(bool announce = true)
        {
            if (Actor == null) return;
            var inventory = Actor.GetComponent<WeaponInventory>();
            foreach (var slot in new[] { WeaponSlot.Primary, WeaponSlot.Secondary })
            {
                var state = inventory.At(slot); if (state != null && !state.Data.IsMelee) state.AddReserve(state.Data.maxReserve);
            }
            if (announce) feedback = "Reserva llena. Pulsa recargar para llenar el cargador.";
        }
        public void EmptyAmmo()
        {
            if (Actor == null) return;
            foreach (var slot in new[] { WeaponSlot.Primary, WeaponSlot.Secondary })
                Actor.GetComponent<WeaponInventory>().At(slot)?.ApplyReplica(0, 0, 0);
            feedback = "Armas vacias: prueba una caja turquesa o compra municion.";
        }
        public void Heal()
        {
            if (Actor == null) return;
            var hp = Actor.GetComponent<PlayerHealth>();
            if (hp.IsAlive) hp.Heal(hp.MaxHealth);
            else Actor.GetComponent<PlayerRespawn>().Simulate(10);
            if (Invulnerable) hp.Protect(3600);
            feedback = "Salud restaurada.";
        }
        public void GrantCoins() { if (Actor != null) { Actor.GetComponent<PlayerRewards>().GrantCoins(10000); feedback = "+10.000 monedas para probar la tienda."; } }
        public void TestDamage(int amount)
        {
            if (Actor == null) return;
            SetInvulnerable(false);
            Actor.GetComponent<PlayerHealth>().ReceiveDamage(new DamageInfo(null, amount, Actor.transform.position, Vector2.zero));
            feedback = amount >= 1000 ? "Reaparicion en cinco segundos al continuar." : "Daño recibido: prueba curacion o botiquin.";
        }
        public void AdvanceUpgrade(UpgradeKind kind)
        {
            if (Actor != null) feedback = Actor.GetComponent<PlayerUpgrades>().Advance(kind) ? "Mejora aplicada: " + ShopCatalog.UpgradeKey(kind) : "Mejora al maximo.";
        }
        public void TeleportToShop()
        {
            if (Actor == null) return;
            var body = Actor.GetComponent<Rigidbody2D>(); body.position = local.Map.World(local.Map.shopCells[0]);
            body.linearVelocity = Vector2.zero; Actor.transform.position = body.position;
            local.Cameras[0].GetComponent<PlayerCameraController>().SnapToTarget();
            feedback = "Estas junto a la tienda. Cierra el panel y usa tu tecla de interaccion (E por defecto).";
        }
        public void ChangeMap(MapTheme theme)
        {
            ClosePanel(); local.StartTraining(theme);
        }
        private void Update() => ReadControls(true);
#if UNITY_EDITOR
        public void SampleForValidation() => ReadControls(false);
#endif
        private void ReadControls(bool requireFocus)
        {
            if (!Active || MainMenuUI.Instance?.Paused == true || SettingsUI.CapturingBinding) return;
            if (PanelOpen) MenuNavigation.Sample();
            if ((!requireFocus || Application.isFocused) && (Keyboard.current?.f1Key.wasPressedThisFrame == true || Gamepad.current?.selectButton.wasPressedThisFrame == true))
            { if (PanelOpen) ClosePanel(); else OpenPanel(); }
        }
        private void LateUpdate()
        {
            if (!Active || Time.timeScale <= 0) return;
            if (Invulnerable) Actor.GetComponent<PlayerHealth>().Protect(3600);
            if (UnlimitedReserve) Refill(false);
        }
        private void OnDestroy() => ClosePanel();
        private void OnGUI()
        {
            if (!Active || MainMenuUI.Instance?.Paused == true) return;
            GUI.depth = -110;
            using (NeonUI.Use())
            {
                if (!PanelOpen)
                {
                    GUI.Label(new Rect(16, 110, 620, 30), L.Text("ENTRENAMIENTO | ") + MapThemeLibrary.Name(local.Map.theme) + " | Zombis " + local.Spawner.ActiveCount + "/25", NeonUI.Small);
                    if (NeonUI.Button(new Rect(Screen.width - 225, 12, 213, 38), "F1 / SELECT")) OpenPanel();
                    return;
                }
                using var nav = MenuNavigation.Begin();
                NeonUI.Background(0);
                var width = Mathf.Min(900, Screen.width - 24); var height = Mathf.Min(740, Screen.height - 24);
                GUILayout.BeginArea(new Rect((Screen.width - width) / 2, (Screen.height - height) / 2, width, height), GUI.skin.box);
                GUILayout.Label(L.Text("ENTRENAMIENTO"), NeonUI.Title);
                GUILayout.Label(L.Text("1 jugador | Simulacion pausada mientras usas el panel"), NeonUI.Muted);
                GUILayout.BeginHorizontal();
                var labels = new[] { L.Text("MAPAS"), L.Text("ZOMBIS"), L.Text("ARMAS"), L.Text("JUGADOR") };
                for (var i = 0; i < labels.Length; i++) if (NeonUI.Button((tab == i ? "> " : "") + labels[i])) { tab = i; scroll = Vector2.zero; }
                GUILayout.EndHorizontal();
                scroll = GUILayout.BeginScrollView(scroll);
                if (tab == 0)
                {
                    GUILayout.Label(L.Text("Explora los tres entornos. Cambiar mapa o reiniciar restaura el jugador y elimina los zombis."), NeonUI.Muted);
                    foreach (MapTheme theme in Enum.GetValues(typeof(MapTheme)))
                        if (NeonUI.Button(L.Text("CARGAR: ") + MapThemeLibrary.Name(theme))) { ChangeMap(theme); GUIUtility.ExitGUI(); }
                    if (NeonUI.Button(L.Text("REINICIAR ENTRENAMIENTO"))) { ChangeMap(local.Map.theme); GUIUtility.ExitGUI(); }
                }
                if (tab == 1)
                {
                    var names = new[] { L.Text("Normal"), L.Text("Corredor"), L.Text("Tanque"), L.Text("Toxico"), L.Text("Explosivo"), L.Text("Jefe") };
                    GUILayout.Label(L.Text("Tipo de zombi"), NeonUI.Subtitle);
                    for (var row = 0; row < 2; row++)
                    {
                        GUILayout.BeginHorizontal();
                        for (var col = 0; col < 3; col++) { var i = row * 3 + col; if (NeonUI.Button((zombieType == i ? "> " : "") + names[i])) zombieType = i; }
                        GUILayout.EndHorizontal();
                    }
                    GUILayout.BeginHorizontal();
                    foreach (var count in new[] { 1, 5, 10 }) if (NeonUI.Button((quantity == count ? "> " : "") + count + L.Text(" zombis"))) quantity = count;
                    GUILayout.EndHorizontal();
                    if (NeonUI.Button(L.Text("GENERAR CERCA DEL JUGADOR"))) { var made = local.SpawnTrainingZombies(zombieType, quantity); feedback = "Generados " + made + "/" + quantity + ". Maximo 25 vivos; se respetan paredes y distancia segura."; }
                    if (NeonUI.Button(local.Wave.running ? L.Text("DETENER OLEADAS") : L.Text("ACTIVAR OLEADAS"))) local.SetTrainingWaves(!local.Wave.running);
                    if (NeonUI.Button(L.Text("ELIMINAR ZOMBIS Y DETENER OLEADAS"))) { local.ClearTrainingZombies(); feedback = "Zona despejada."; }
                    GUILayout.Label(L.Text("Vivos: ") + local.Spawner.ActiveCount + L.Text("/25. Al cerrar el panel empezaran a moverse."), NeonUI.Muted);
                }
                if (tab == 2)
                {
                    GUILayout.Label(L.Text("Equipar gratis (reemplaza el arma de su ranura)"), NeonUI.Muted);
                    foreach (var weapon in Weapons) if (NeonUI.Button(L.Text(weapon.displayName) + L.Text(" | Daño ") + weapon.damage + L.Text(" | Cargador ") + weapon.magazineSize)) Equip(weapon);
                    if (NeonUI.Button(L.Text("LLENAR RESERVA"))) Refill();
                    if (NeonUI.Button(L.Text("VACIAR ARMAS Y RESERVA"))) EmptyAmmo();
                    if (NeonUI.Button(L.Text("RESERVA INFINITA: ") + (UnlimitedReserve ? L.Text("SI") : L.Text("NO")))) SetUnlimitedReserve(!UnlimitedReserve);
                    GUILayout.Label(L.Text("La reserva infinita mantiene la recarga real del arma. Desactivala para comprobar las cajas y la tienda."), NeonUI.Muted);
                }
                if (tab == 3)
                {
                    if (NeonUI.Button(L.Text("INVULNERABILIDAD: ") + (Invulnerable ? L.Text("SI") : L.Text("NO")))) SetInvulnerable(!Invulnerable);
                    if (NeonUI.Button(L.Text("CURAR / REAPARECER"))) Heal();
                    if (NeonUI.Button(L.Text("RECIBIR 25 DE DAÑO"))) TestDamage(25);
                    if (NeonUI.Button(L.Text("PROBAR MUERTE Y REAPARICION"))) TestDamage(1000);
                    if (NeonUI.Button(L.Text("+10.000 MONEDAS"))) GrantCoins();
                    if (NeonUI.Button(L.Text("IR A LA TIENDA"))) TeleportToShop();
                    foreach (UpgradeKind kind in Enum.GetValues(typeof(UpgradeKind)))
                        if (NeonUI.Button(ShopCatalog.UpgradeName(kind) + " " + Actor.GetComponent<PlayerUpgrades>().Levels.Get(kind) + L.Text("/3: MEJORAR"))) AdvanceUpgrade(kind);
                    GUILayout.Label(L.Text("Movimiento, carrera, esquiva, recarga, cuchillo, suministros y compras usan los controles normales. Si mueres reapareces a los cinco segundos."), NeonUI.Muted);
                }
                GUILayout.EndScrollView();
                GUILayout.Label(L.Message(feedback), NeonUI.Muted);
                if (NeonUI.Button(L.Text("VOLVER A PRACTICAR (F1 / SELECT)"))) ClosePanel();
                GUILayout.EndArea();
            }
        }
    }
}
