using L = ZombieSurvival.UI.GameLanguage;
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using ZombieSurvival.Networking;
using ZombieSurvival.Persistence;
using ZombieSurvival.Player;
namespace ZombieSurvival.UI
{
    public enum MenuPage { Home, Lan, Online, Settings, Statistics, Credits, Training }
    [DefaultExecutionOrder(1000)] public sealed class MainMenuUI : MonoBehaviour
    {
        public static MainMenuUI Instance { get; private set; }
        public static bool InputBlocked => Instance != null && (Instance.Paused || Instance.local?.Training?.PanelOpen == true);
        public MenuPage Page { get; private set; }
        public bool Paused { get; private set; }
        public int DrawCount { get; private set; }
        private NetworkGameManager network;
        private LocalMultiplayerManager local;
        private Vector2 scroll;
        private string recorded;
        private float previousScale = 1;
        private bool confirmLeave;
        private float pageEntered;
        private ZombieSurvival.Maps.MapTheme trainingTheme;
        private bool trainingKeyboard = true;
        private static ZombieSurvival.Maps.MapTheme? pendingTraining;
        private static bool pendingTrainingKeyboard;
        public bool InGame => network != null ? network.IsPlaying : local != null && local.Running && local.Result == null;
        public static bool IsVerification => Environment.GetCommandLineArgs().Contains("--zs-role") || Environment.GetCommandLineArgs().Contains("--zs-relay-test");
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Reset() { Instance = null; pendingPage = null; pendingTraining = null; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] private static void Register() { SceneManager.sceneLoaded -= Loaded; SceneManager.sceneLoaded += Loaded; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] private static void Initial() => Install();
        private static void Loaded(Scene scene, LoadSceneMode mode) { if (mode == LoadSceneMode.Single) Install(); }
        private static void Install()
        {
            if (IsVerification) return;
            var name = SceneManager.GetActiveScene().name;
            if (name != "MainMenu" && name != "NetworkTest" && name != "LocalTest") return;
            if (UnityEngine.Object.FindAnyObjectByType<MainMenuUI>() == null) new GameObject("Application interface").AddComponent<MainMenuUI>();
        }
        private void Awake()
        {
            if (IsVerification) return;
            Instance = this; SettingsUI.Load(); pageEntered = Time.unscaledTime;
            network = UnityEngine.Object.FindAnyObjectByType<NetworkGameManager>(); local = UnityEngine.Object.FindAnyObjectByType<LocalMultiplayerManager>();
            Page = network != null ? MenuPage.Lan : MenuPage.Home;
        }
        private void Start()
        {
            if (IsVerification && SceneManager.GetActiveScene().name == "MainMenu") { SceneManager.LoadScene("NetworkTest"); return; }
            if (!IsVerification) SettingsUI.Apply(true);
            if (pendingTraining.HasValue && local != null)
            {
                var theme = pendingTraining.Value; pendingTraining = null;
                local.UseKeyboardForFirst = pendingTrainingKeyboard;
                if (!local.StartTraining(theme)) { Navigate(MenuPage.Training); quitMessage = local.Message; }
            }
        }
        public void Navigate(MenuPage page) { SettingsUI.CancelCapture(); MenuNavigation.Reset(); Page = page; scroll = Vector2.zero; pageEntered = Time.unscaledTime; }
        public void Pause(bool value)
        {
            if (Paused == value) return;
            local?.Training?.ClosePanel();
            Paused = value; confirmLeave = false; Navigate(MenuPage.Home);
            if (value) { previousScale = Time.timeScale; if (local != null) Time.timeScale = 0; }
            else if (local != null) Time.timeScale = previousScale;
        }
        public void OpenNetwork(bool online)
        {
            var next = online ? MenuPage.Online : MenuPage.Lan;
            if (network != null) { Navigate(next); return; }
            pendingPage = next; SceneManager.LoadScene("NetworkTest");
        }
        private static MenuPage? pendingPage;
        private void CloseSession() { if (network == null) return; network.Session.StopSession(); Destroy(network.Session.gameObject); }
        public void OpenLocal() { Pause(false); CloseSession(); SceneManager.LoadScene("LocalTest"); }
        public void OpenTraining(ZombieSurvival.Maps.MapTheme theme, bool keyboard = true)
        {
            Pause(false); CloseSession(); pendingTraining = theme; pendingTrainingKeyboard = keyboard;
            SceneManager.LoadScene("LocalTest");
        }
        public void MainMenu()
        {
            Pause(false); CloseSession(); local?.StopLocal(); SceneManager.LoadScene("MainMenu");
        }
        private void OnDestroy() { if (Paused && local != null) Time.timeScale = previousScale; if (Instance == this) Instance = null; }
        public void Back()
        {
            if (local?.Training?.PanelOpen == true) { local.Training.ClosePanel(); return; }
            var store = UnityEngine.Object.FindObjectsByType<PlayerShopUI>().FirstOrDefault(s => s.IsOpen);
            if (store != null) store.Close();
            else if (Paused && Page == MenuPage.Settings) Navigate(MenuPage.Home);
            else if (InGame || Paused) Pause(!Paused);
            else if (Page != MenuPage.Home && (network == null || !network.Session.Manager.IsListening)) Navigate(MenuPage.Home);
        }
        private void Update()
        {
            if ((!InGame || Paused) && local?.Training?.PanelOpen != true) MenuNavigation.Sample();
            if (Gamepad.all.Any(p => p.buttonEast.wasPressedThisFrame))
            {
                if (SettingsUI.CapturingBinding) SettingsUI.CancelCapture();
                else if (!InGame || Paused || local?.Training?.PanelOpen == true) Back();
            }
            if (pendingPage.HasValue && network != null) { Navigate(pendingPage.Value); pendingPage = null; }
            if (!SettingsUI.CapturingBinding && Application.isFocused && (Keyboard.current?.escapeKey.wasPressedThisFrame == true || Gamepad.all.Any(p => p.startButton.wasPressedThisFrame)))
            {
                Back();
            }
            var result = network != null ? network.Result : local != null ? local.Result : null;
            if (!IsVerification && result != null && recorded != result.id)
            {
                recorded = result.id;
                if (network != null && network.LocalPlayer != null) SaveManager.Record(result, network.LocalPlayer.Number);
                else if (local != null) foreach (var actor in local.Players) SaveManager.Record(result, actor.Number);
                if (Paused) Pause(false);
            }
        }
        private void OnGUI()
        {
            if (IsVerification || local?.Training?.PanelOpen == true) return;
            using var navigation = MenuNavigation.Begin();
            DrawCount++;
            GUI.depth = -100;
            using (NeonUI.Use())
            {
                var result = network != null ? network.Result : local != null ? local.Result : null;
                if (result != null) { VictoryScreenUI.Draw(result, network != null ? network.ReturnToLobby : (Action)local.StopLocal,
                    network != null ? network.Session.Manager.IsServer ? (Action)(() => { network.ReturnToLobby(); network.Ready(true); }) : null : () => local.Replay(), MainMenu); return; }
                if (InGame && !Paused)
                {
                    if (network != null) { GameplayHUD.Wave(Camera.main, network.Wave); if (AccessibleInput.Standings) VictoryScreenUI.DrawStandings(network.Latest?.standings, network.ActiveMode); }
                    else { foreach (var camera in local.Cameras) GameplayHUD.Wave(camera, local.Wave); if (AccessibleInput.Standings) VictoryScreenUI.DrawStandings(local.Standings(), local.ActiveMode); }
                    if (NeonUI.Button(new Rect(Screen.width - 176, Screen.height - 42, 168, 34), L.Text("ESC: MENU"))) Pause(true); return;
                }
                NeonUI.Background(Time.unscaledTime);
                using var transition = NeonUI.Enter(pageEntered);
                if (!Paused && network == null && local == null && Page == MenuPage.Home) { DrawModernHome(); return; }
                var width = Mathf.Min(800, Screen.width - 32); var height = Mathf.Min(700, Screen.height - 60);
                GUILayout.BeginArea(new Rect((Screen.width - width) / 2, (Screen.height - height) / 2, width, height), GUI.skin.box);
                scroll = GUILayout.BeginScrollView(scroll);
                if (Paused)
                {
                    GUILayout.Label(L.Text("PAUSA"), NeonUI.Title); GUILayout.Label(local?.IsTraining == true ? L.Text("Entrenamiento en pausa.") : network != null ? L.Text("La partida en red continúa. Tu jugador sigue siendo vulnerable.") : L.Text("Partida local detenida para todos los jugadores."), NeonUI.Muted);
                    if (Page == MenuPage.Settings) { SettingsUI.Draw(); if (NeonUI.Button(L.Text("VOLVER"))) Navigate(MenuPage.Home); }
                    else { if (NeonUI.Button(L.Text("CONTINUAR"))) Pause(false); if (NeonUI.Button(L.Text("OPCIONES"))) Navigate(MenuPage.Settings); LeaveButton(); }
                }
                else if (network != null && network.Session.Manager.IsListening) LobbyUI.Draw(network, () => confirmLeave = true);
                else if (local != null && Page != MenuPage.Training) LobbyUI.DrawLocal(local, MainMenu);
                else DrawPage();
                if (confirmLeave)
                {
                    GUILayout.Label(L.Text("¿Abandonar la sesión? Si eres anfitrión se cerrará para todos."), NeonUI.Subtitle);
                    if (NeonUI.Button(L.Text("CONFIRMAR · MENÚ PRINCIPAL"))) MainMenu(); if (NeonUI.Button(L.Text("CANCELAR"))) confirmLeave = false;
                }
                GUILayout.EndScrollView(); GUILayout.EndArea();
                GUI.Label(new Rect(18, Screen.height - 28, Screen.width - 36, 24), L.Text("ZOMBIE SURVIVAL 2D  /  ENTRENAMIENTO: 1  /  MULTIJUGADOR: 2-4"), NeonUI.Small);
            }
        }
        private void LeaveButton() { if (NeonUI.Button(L.Text("MENÚ PRINCIPAL"))) { if (local?.IsTraining == true) MainMenu(); else confirmLeave = true; } }
        private void DrawPage()
        {
            if (Page == MenuPage.Training)
            {
                GUILayout.Label(L.Text("ENTRENAMIENTO"), NeonUI.Title);
                GUILayout.Label(L.Text("Un jugador. Explora, equipa armas y prepara tus propias pruebas."), NeonUI.Subtitle);
                foreach (ZombieSurvival.Maps.MapTheme theme in Enum.GetValues(typeof(ZombieSurvival.Maps.MapTheme)))
                    if (NeonUI.Button((trainingTheme == theme ? "> " : "") + ZombieSurvival.Maps.MapThemeLibrary.Name(theme))) trainingTheme = theme;
                if (NeonUI.Button(L.Text("CONTROLES: ") + (trainingKeyboard ? L.Text("TECLADO Y RATON") : L.Text("MANDO")))) trainingKeyboard = !trainingKeyboard;
                GUILayout.Label(L.Text("F1 / Select abre el panel: zombis, armas, oleadas, salud, monedas y mejoras. Sin limite de bajas ni resultados guardados."), NeonUI.Muted);
                if (NeonUI.Button(L.Text("ENTRAR AL ENTRENAMIENTO")))
                {
                    if (!trainingKeyboard && Gamepad.all.Count == 0) quitMessage = "Conecta un mando o selecciona teclado y raton.";
                    else { OpenTraining(trainingTheme, trainingKeyboard); GUIUtility.ExitGUI(); }
                }
                if (!string.IsNullOrEmpty(quitMessage)) GUILayout.Label(GameLanguage.Message(quitMessage), NeonUI.Muted);
                if (NeonUI.Button(L.Text("VOLVER"))) { if (local != null) MainMenu(); else Navigate(MenuPage.Home); }
                return;
            }
            if (network != null && (Page == MenuPage.Lan || Page == MenuPage.Online)) { LobbyUI.DrawConnection(network, Page == MenuPage.Online); if (NeonUI.Button(L.Text("MENÚ PRINCIPAL"))) MainMenu(); return; }
            if (Page == MenuPage.Home)
            {
                GUILayout.Label("ZOMBIE\nSURVIVAL", NeonUI.Title); GUILayout.Label(L.Text("SOBREVIVE. COMPITE. ENTRENA."), NeonUI.Subtitle); GUILayout.Space(Screen.height < 600 ? 6 : 14);
                if (NeonUI.Button(L.Text("JUGAR ONLINE"))) OpenNetwork(true); if (NeonUI.Button(L.Text("JUGAR EN RED LOCAL"))) OpenNetwork(false);
                if (NeonUI.Button(L.Text("PANTALLA DIVIDIDA"))) OpenLocal();
                if (NeonUI.Button(L.Text("ENTRENAMIENTO · 1 JUGADOR"))) Navigate(MenuPage.Training);
                if (NeonUI.Button(L.Text("OPCIONES"))) Navigate(MenuPage.Settings);
                if (NeonUI.Button(L.Text("ESTADÍSTICAS"))) Navigate(MenuPage.Statistics); if (NeonUI.Button(L.Text("CRÉDITOS"))) Navigate(MenuPage.Credits);
                if (NeonUI.Button(L.Text("SALIR"))) { if (Application.isEditor) quitMessage = "En Unity, detén Play para salir."; else if(Application.platform==RuntimePlatform.WebGLPlayer) quitMessage="Para salir, cierra la pestaña del navegador."; else Application.Quit(); }
                if (!string.IsNullOrEmpty(quitMessage)) GUILayout.Label(GameLanguage.Message(quitMessage), NeonUI.Muted);
            }
            else
            {
                if (Page == MenuPage.Settings) { GUILayout.Label(L.Text("OPCIONES"), NeonUI.Title); SettingsUI.Draw(); }
                if (Page == MenuPage.Statistics) DrawHistory();
                if (Page == MenuPage.Credits)
                {
                    GUILayout.Label(L.Text("CRÉDITOS"), NeonUI.Title); GUILayout.Label("Zombie Survival 2D Multiplayer", NeonUI.Subtitle);
                    GUILayout.Label(L.Text("Proyecto académico · Biel Rocamora\nDesarrollo asistido por OpenAI Codex.\nMotor Unity 6 · Universal Render Pipeline · Unity Transport / Netcode for GameObjects.\nArte de entornos original generado por C#.\nInspiración estética: acción cenital oscura y neón. Sin recursos extraídos de Hotline Miami."));
                    GUILayout.Label(L.Text("Proceso, herramientas y decisiones documentados en Documentation/."), NeonUI.Muted);
                }
                if (NeonUI.Button(L.Text("VOLVER"))) Navigate(MenuPage.Home);
            }
        }
        private string quitMessage = "";
        private void DrawModernHome()
        {
            var compact = Screen.width < 1000 || Screen.height < 680;
            var width = Mathf.Min(1240, Screen.width - 48); var left = (Screen.width - width) / 2;
            var gap = compact ? 12 : 18;
            var top = compact ? 26 : Mathf.Max(60, (Screen.height - 600) / 2);
            var cardsX = compact ? left : left + width * .39f;
            var cardsY = compact ? top + 74 : top + 28;
            var cardsWidth = compact ? width : width * .61f;
            var cardW = (cardsWidth - gap) / 2;
            var cardH = compact ? Mathf.Clamp((Screen.height - 205) / 2, 70, 145) : 222;
            NeonUI.HomeHero(new Rect(left, top + (compact ? 0 : 35), compact ? width : width * .35f, compact ? 58 : 400), compact);
            if (NeonUI.ModeCard(new Rect(cardsX, cardsY, cardW, cardH), L.Text("RED LOCAL"), L.Text("Reune a tu grupo y sobrevive en LAN."), "2 - 4", NeonUI.Cyan, 0)) OpenNetwork(false);
            if (NeonUI.ModeCard(new Rect(cardsX + cardW + gap, cardsY, cardW, cardH), L.Text("ONLINE"), L.Text("Crea una sala y comparte su codigo."), "2 - 4", NeonUI.Lavender, 1)) OpenNetwork(true);
            if (NeonUI.ModeCard(new Rect(cardsX, cardsY + cardH + gap, cardW, cardH), L.Text("PANTALLA DIVIDIDA"), L.Text("Misma pantalla. Cada uno a su manera."), "2 - 4", NeonUI.Pink, 2)) OpenLocal();
            if (NeonUI.ModeCard(new Rect(cardsX + cardW + gap, cardsY + cardH + gap, cardW, cardH), L.Text("ENTRENAMIENTO"), L.Text("Explora, equipa y prepara tus pruebas."), L.Text("SOLO"), NeonUI.Gold, 3)) Navigate(MenuPage.Training);
            var footerY = cardsY + cardH * 2 + gap + (compact ? 18 : 32);
            var scale = SettingsUI.Data?.interfaceScale ?? 1;
            var itemW = Mathf.Min(190 * scale, (width - gap * 3) / 4); var itemH = 38 * Mathf.Min(scale, 1.5f);
            if (NeonUI.Button(new Rect(left, footerY, itemW, itemH), L.Text("OPCIONES"))) Navigate(MenuPage.Settings);
            if (NeonUI.Button(new Rect(left + itemW + gap, footerY, itemW, itemH), L.Text("ESTADISTICAS"))) Navigate(MenuPage.Statistics);
            if (NeonUI.Button(new Rect(left + (itemW + gap) * 2, footerY, itemW, itemH), L.Text("CREDITOS"))) Navigate(MenuPage.Credits);
            if (NeonUI.Button(new Rect(left + (itemW + gap) * 3, footerY, itemW, itemH), L.Text("SALIR")))
            { if (Application.isEditor) quitMessage = "En Unity, deten Play para salir."; else if(Application.platform==RuntimePlatform.WebGLPlayer) quitMessage="Para salir, cierra la pestaña del navegador."; else Application.Quit(); }
            if (!string.IsNullOrEmpty(quitMessage)) GUI.Label(new Rect(left, footerY + 43, width, 24), GameLanguage.Message(quitMessage), NeonUI.Muted);
            if (Screen.height >= 600) GUI.Label(new Rect(left, Screen.height - 36, width, 24), L.Text("ZOMBIE SURVIVAL 2D     /     MUEVETE. RESISTE. REPITE."), NeonUI.Small);
        }
        private static void DrawHistory()
        {
            GUILayout.Label(L.Text("ESTADÍSTICAS"), NeonUI.Title); var matches = SaveManager.Read<MatchHistory>("history.json").matches ?? Array.Empty<SavedMatch>();
            GUILayout.Label(L.Text("Historial de participantes de este equipo · hasta 100 registros"), NeonUI.Muted);
            GUILayout.Label(matches.Length + L.Text(" participaciones · ") + matches.Count(m => m.won) + L.Text(" victorias · ") + matches.Sum(m => m.kills) + L.Text(" bajas"), NeonUI.Subtitle);
            if (matches.Length == 0) GUILayout.Label(L.Text("Completa una partida para registrar tus resultados."));
            foreach (var m in matches) GUILayout.Label("J" + m.number + " · " + GameLanguage.KnownText(m.theme) + " · " + (m.won ? L.Text("VICTORIA") : L.Text("FIN")) + " · " + m.kills + L.Text(" bajas / ") + m.deaths + L.Text(" muertes · ") + m.accuracy.ToString("0") + "% · " + m.seconds.ToString("0") + "s");
        }
    }
}
