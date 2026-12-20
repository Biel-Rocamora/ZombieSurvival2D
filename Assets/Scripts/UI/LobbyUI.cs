using L = ZombieSurvival.UI.GameLanguage;
using System.Linq;
using System.Net;
using UnityEngine;
using UnityEngine.InputSystem;
using ZombieSurvival.Networking;
using ZombieSurvival.Player;
using ZombieSurvival.Maps;
using ZombieSurvival.Persistence;
namespace ZombieSurvival.UI
{
    public static class LobbyUI
    {
        private static string portText;
        private static int localCount = 2;
        public static bool ValidEndpoint(string address, string port) => IPAddress.TryParse(address, out _) && ushort.TryParse(port, out var value) && value > 0;
        private static ZombieSurvival.Gameplay.MatchMode Modes(ZombieSurvival.Gameplay.MatchMode mode)
        {
            GUILayout.Label(L.Text("MODO DE PARTIDA"), NeonUI.Subtitle);
            var value = (ZombieSurvival.Gameplay.MatchMode)MenuNavigation.Toolbar((int)mode, new[] { L.Text("SUPERVIVENCIA"), L.Text("PvP + ZOMBIS") });
            GUILayout.Label(value == ZombieSurvival.Gameplay.MatchMode.PlayerVersusPlayer ? L.Text("Todos contra todos con zombis. Gana quien elimine a 10 jugadores. Los zombis dan monedas, no puntos PvP.") : L.Text("Compite por llegar a 30 bajas de zombis. Sin fuego entre jugadores."), NeonUI.Muted); return value;
        }
        private static void Themes(System.Action<MapTheme> set, MapTheme value) => set((MapTheme)MenuNavigation.Toolbar((int)value, new[] { L.Text("CIUDAD"), L.Text("HOSPITAL"), L.Text("BASE MILITAR") }));
        private static string joinCode = "";
        public static void DrawConnection(NetworkGameManager game, bool online)
        {
            game.SelectedMode = Modes(game.SelectedMode);
            var data = SettingsUI.Data; portText = portText ?? data.port.ToString();
            GUILayout.Label(online ? L.Text("JUGAR ONLINE") : L.Text("RED LOCAL"), NeonUI.Title);
            GUILayout.Label(online ? L.Text("Crea una sala y comparte su codigo. El anfitrion debe mantener el juego abierto durante la partida.") : L.Text("Conecta equipos en la misma red. Usa la IP local del anfitrion y el mismo puerto UDP."), NeonUI.Muted);
            GUILayout.Label(L.Text("Nombre")); data.playerName = MenuNavigation.TextField(data.playerName, 20);
            GUILayout.Label(L.Text("Ambientacion al crear sala"), NeonUI.Subtitle); Themes(v => game.SelectedTheme = v, game.SelectedTheme);
            if(online)
            {
                GUI.enabled=!game.Session.Connecting;
                if(NeonUI.Button(L.Text("CREAR SALA ONLINE"))) ConnectOnline(game,true);
                GUILayout.Space(10);GUILayout.Label(L.Text("Codigo de sala"));joinCode=NetworkSessionManager.NormalizeCode(MenuNavigation.TextField(joinCode,6));
                GUI.enabled=!game.Session.Connecting&&NetworkSessionManager.ValidJoinCode(joinCode);
                if(NeonUI.Button(L.Text("UNIRSE CON CODIGO")))ConnectOnline(game,false);
                GUI.enabled=true;
                if(game.Session.Connecting&&NeonUI.Button(L.Text("CANCELAR CONEXION")))game.Session.StopSession();
            }
            else if(Application.platform==RuntimePlatform.WebGLPlayer)GUILayout.Label(L.Text("En navegador utiliza JUGAR ONLINE para conectar con tus amigos."),NeonUI.Muted);
            else
            {
                GUILayout.Label(L.Text("IP del anfitrion")); data.address = MenuNavigation.TextField(data.address, 64);
                GUILayout.Label(L.Text("Puerto UDP")); portText = MenuNavigation.TextField(portText, 5);
                var valid = ValidEndpoint(data.address, portText); GUI.enabled = valid;
                if (NeonUI.Button(L.Text("CREAR PARTIDA"))) Connect(game, true); if (NeonUI.Button(L.Text("UNIRSE A PARTIDA"))) Connect(game, false); GUI.enabled = true;
                if (!valid) GUILayout.Label(L.Text("Introduce una direccion IP valida y un puerto entre 1 y 65535."), NeonUI.Muted);
            }
            GUILayout.Label(GameLanguage.Message(game.Session.Status) + " " + GameLanguage.Message(game.Notice), NeonUI.Muted);
        }
        private static async void ConnectOnline(NetworkGameManager game,bool host)
        {
            var data=SettingsUI.Data;data.Validate();SaveManager.Write("settings.json",data);
            await game.Session.StartOnlineAsync(host,joinCode,data.playerName);
        }
        public static bool Connect(NetworkGameManager game, bool host)
        {
            var data = SettingsUI.Data; if (!ValidEndpoint(data.address, portText ?? data.port.ToString())) return false;
            data.port = ushort.Parse(portText ?? data.port.ToString()); data.Validate(); SaveManager.Write("settings.json", data);
            return game.Session.StartSession(host, data.address, (ushort)data.port, data.playerName);
        }
        public static void Draw(NetworkGameManager game, System.Action leave)
        {
            GUILayout.Label(L.Text("SALA DE ESPERA"), NeonUI.Title);
            var host = game.Players.Values.FirstOrDefault(p => p.OwnerId == 0);
            GUILayout.Label(L.Text("Sala de ") + (host != null ? host.State.name : L.Text("anfitrión")) + " · " + game.Players.Count + "/4", NeonUI.Subtitle);
            if(game.Session.Online)
            {
                GUILayout.Label(L.Text("CODIGO DE SALA: ")+game.Session.JoinCode,NeonUI.Title);
                GUILayout.Label(L.Text("Comparte este codigo para que tus amigos se unan desde ONLINE."),NeonUI.Muted);
                if(NeonUI.Button(L.Text("COPIAR CODIGO")))GUIUtility.systemCopyBuffer=game.Session.JoinCode;
            }
            else
            {
                GUILayout.Label(L.Text("ID de sesion: ")+game.RoomCode+" / "+GameLanguage.Message(game.Session.Status),NeonUI.Muted);
                GUILayout.Label(L.Text("Para unirse en LAN se usa la IP y el puerto del anfitrion."),NeonUI.Muted);
            }
            foreach (var actor in game.Players.Values.OrderBy(p => p.Number)) GUILayout.Label("J" + actor.Number + "  " + actor.State.name + "  /  " + (actor.State.ready ? L.Text("✓ PREPARADO") : L.Text("ESPERANDO")) + (actor.OwnerId == 0 ? L.Text("  [HOST]") : ""));
            if (game.Session.Manager.IsServer) game.SelectedMode = Modes(game.SelectedMode);
            else GUILayout.Label(game.LobbyMode == ZombieSurvival.Gameplay.MatchMode.PlayerVersusPlayer ? L.Text("Modo: PvP + ZOMBIS") : L.Text("Modo: SUPERVIVENCIA"), NeonUI.Subtitle);
            if (game.Session.Manager.IsServer) Themes(v => game.SelectedTheme = v, game.SelectedTheme);
            GUILayout.Label(L.Text("Mapa actual: ") + (game.Map != null ? MapThemeLibrary.Name(game.Map.theme) + L.Text(" · Semilla ") + game.Map.seed : L.Text("Recibiendo mapa…")), NeonUI.Muted);
            if (game.Session.Manager.IsServer) GUILayout.Label(L.Text("Siguiente partida: ") + MapThemeLibrary.Name(game.SelectedTheme), NeonUI.Subtitle);
            if (game.LocalPlayer != null && NeonUI.Button(game.LocalPlayer.State.ready ? L.Text("CANCELAR PREPARADO") : L.Text("ESTOY PREPARADO"))) game.Ready(!game.LocalPlayer.State.ready);
            if (game.Session.Manager.IsServer)
            {
                GUI.enabled = game.Players.Count >= 2 && game.Players.Values.All(p => p.State.ready);
                if (NeonUI.Button(L.Text("INICIAR PARTIDA"))) game.TryStartMatch(); GUI.enabled = true;
                GUILayout.Label(L.Text("Se necesitan entre 2 y 4 jugadores, todos preparados."), NeonUI.Muted);
            }
            GUILayout.Label(GameLanguage.Message(game.Notice), NeonUI.Muted); if (NeonUI.Button(L.Text("ABANDONAR SALA"))) leave();
        }
        public static void DrawLocal(LocalMultiplayerManager game, System.Action back)
        {
            GUILayout.Label(L.Text("PANTALLA DIVIDIDA"), NeonUI.Title); Themes(v => game.SelectedTheme = v, game.SelectedTheme);
            game.SelectedMode = Modes(game.SelectedMode);
            localCount = MenuNavigation.Toolbar(localCount - 2, new[] { L.Text("2 JUGADORES"), L.Text("3 JUGADORES"), L.Text("4 JUGADORES") }) + 2;
            game.UseKeyboardForFirst = MenuNavigation.Toggle(game.UseKeyboardForFirst, L.Text("J1 con teclado y ratón"));
            var required = localCount - (game.UseKeyboardForFirst ? 1 : 0);
            GUILayout.Label(L.Text("Mandos detectados: ") + Gamepad.all.Count + L.Text(" · Necesarios: ") + required, NeonUI.Subtitle);
            GUILayout.Label(L.Text("WASD mover · Shift correr · Espacio esquivar · R recargar · E tienda\nMando: sticks mover/apuntar · RT disparar · A esquivar · X recargar · Y tienda · Start pausa"), NeonUI.Muted);
            GUILayout.Label(GameLanguage.Message(game.Message), NeonUI.Muted); GUI.enabled = Gamepad.all.Count >= required;
            if (NeonUI.Button(L.Text("INICIAR PARTIDA LOCAL"))) game.StartLocal(localCount); GUI.enabled = true;
            if (NeonUI.Button(L.Text("MENÚ PRINCIPAL"))) back();
        }
    }
}
