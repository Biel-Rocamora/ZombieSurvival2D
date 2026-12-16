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
            GUILayout.Label("MODO DE PARTIDA", NeonUI.Subtitle);
            var value = (ZombieSurvival.Gameplay.MatchMode)MenuNavigation.Toolbar((int)mode, new[] { "SUPERVIVENCIA", "PvP + ZOMBIS" });
            GUILayout.Label(value == ZombieSurvival.Gameplay.MatchMode.PlayerVersusPlayer ? "Todos contra todos con zombis. Gana quien elimine a 10 jugadores. Los zombis dan monedas, no puntos PvP." : "Compite por llegar a 30 bajas de zombis. Sin fuego entre jugadores.", NeonUI.Muted); return value;
        }
        private static void Themes(System.Action<MapTheme> set, MapTheme value) => set((MapTheme)MenuNavigation.Toolbar((int)value, new[] { "CIUDAD", "HOSPITAL", "BASE MILITAR" }));
        public static void DrawConnection(NetworkGameManager game, bool online)
        {
            game.SelectedMode = Modes(game.SelectedMode);
            var data = SettingsUI.Data; portText = portText ?? data.port.ToString();
            GUILayout.Label(online ? "CONEXIÓN ONLINE" : "RED LOCAL", NeonUI.Title);
            GUILayout.Label(online ? "Conexión directa por IP pública. Relay por código requiere configurar los servicios de Unity; aún no está disponible. El anfitrión necesita conectividad UDP en el puerto elegido." : "Conecta equipos en la misma red. Usa la IP local del anfitrión y el mismo puerto UDP.", NeonUI.Muted);
            GUILayout.Label("Nombre"); data.playerName = MenuNavigation.TextField(data.playerName, 20);
            GUILayout.Label("IP del anfitrión"); data.address = MenuNavigation.TextField(data.address, 64);
            GUILayout.Label("Puerto UDP"); portText = MenuNavigation.TextField(portText, 5);
            GUILayout.Label("Ambientación al crear sala", NeonUI.Subtitle); Themes(v => game.SelectedTheme = v, game.SelectedTheme);
            var valid = ValidEndpoint(data.address, portText); GUI.enabled = valid;
            if (NeonUI.Button("CREAR PARTIDA")) Connect(game, true); if (NeonUI.Button("UNIRSE A PARTIDA")) Connect(game, false); GUI.enabled = true;
            if (!valid) GUILayout.Label("Introduce una dirección IP válida y un puerto entre 1 y 65535.", NeonUI.Muted);
            GUILayout.Label(game.Session.Status + " " + game.Notice, NeonUI.Muted);
        }
        public static bool Connect(NetworkGameManager game, bool host)
        {
            var data = SettingsUI.Data; if (!ValidEndpoint(data.address, portText ?? data.port.ToString())) return false;
            data.port = ushort.Parse(portText ?? data.port.ToString()); data.Validate(); SaveManager.Write("settings.json", data);
            return game.Session.StartSession(host, data.address, (ushort)data.port, data.playerName);
        }
        public static void Draw(NetworkGameManager game, System.Action leave)
        {
            GUILayout.Label("SALA DE ESPERA", NeonUI.Title);
            var host = game.Players.Values.FirstOrDefault(p => p.OwnerId == 0);
            GUILayout.Label("Sala de " + (host != null ? host.State.name : "anfitrión") + " · " + game.Players.Count + "/4", NeonUI.Subtitle);
            GUILayout.Label("ID de sesión: " + game.RoomCode + " · " + game.Session.Status, NeonUI.Muted);
            GUILayout.Label("Este ID identifica la sesión; para unirse se usa la IP y el puerto.", NeonUI.Muted);
            if (NeonUI.Button("COPIAR ID DE SESIÓN")) GUIUtility.systemCopyBuffer = game.RoomCode;
            foreach (var actor in game.Players.Values.OrderBy(p => p.Number)) GUILayout.Label("J" + actor.Number + "  " + actor.State.name + "  /  " + (actor.State.ready ? "✓ PREPARADO" : "ESPERANDO") + (actor.OwnerId == 0 ? "  [HOST]" : ""));
            if (game.Session.Manager.IsServer) game.SelectedMode = Modes(game.SelectedMode);
            else GUILayout.Label(game.LobbyMode == ZombieSurvival.Gameplay.MatchMode.PlayerVersusPlayer ? "Modo: PvP + ZOMBIS" : "Modo: SUPERVIVENCIA", NeonUI.Subtitle);
            if (game.Session.Manager.IsServer) Themes(v => game.SelectedTheme = v, game.SelectedTheme);
            GUILayout.Label("Mapa actual: " + (game.Map != null ? MapThemeLibrary.Name(game.Map.theme) + " · Semilla " + game.Map.seed : "Recibiendo mapa…"), NeonUI.Muted);
            if (game.Session.Manager.IsServer) GUILayout.Label("Siguiente partida: " + MapThemeLibrary.Name(game.SelectedTheme), NeonUI.Subtitle);
            if (game.LocalPlayer != null && NeonUI.Button(game.LocalPlayer.State.ready ? "CANCELAR PREPARADO" : "ESTOY PREPARADO")) game.Ready(!game.LocalPlayer.State.ready);
            if (game.Session.Manager.IsServer)
            {
                GUI.enabled = game.Players.Count >= 2 && game.Players.Values.All(p => p.State.ready);
                if (NeonUI.Button("INICIAR PARTIDA")) game.TryStartMatch(); GUI.enabled = true;
                GUILayout.Label("Se necesitan entre 2 y 4 jugadores, todos preparados.", NeonUI.Muted);
            }
            GUILayout.Label(game.Notice, NeonUI.Muted); if (NeonUI.Button("ABANDONAR SALA")) leave();
        }
        public static void DrawLocal(LocalMultiplayerManager game, System.Action back)
        {
            GUILayout.Label("PANTALLA DIVIDIDA", NeonUI.Title); Themes(v => game.SelectedTheme = v, game.SelectedTheme);
            game.SelectedMode = Modes(game.SelectedMode);
            localCount = MenuNavigation.Toolbar(localCount - 2, new[] { "2 JUGADORES", "3 JUGADORES", "4 JUGADORES" }) + 2;
            game.UseKeyboardForFirst = MenuNavigation.Toggle(game.UseKeyboardForFirst, "J1 con teclado y ratón");
            var required = localCount - (game.UseKeyboardForFirst ? 1 : 0);
            GUILayout.Label("Mandos detectados: " + Gamepad.all.Count + " · Necesarios: " + required, NeonUI.Subtitle);
            GUILayout.Label("WASD mover · Shift correr · Espacio esquivar · R recargar · E tienda\nMando: sticks mover/apuntar · RT disparar · A esquivar · X recargar · Y tienda · Start pausa", NeonUI.Muted);
            GUILayout.Label(game.Message, NeonUI.Muted); GUI.enabled = Gamepad.all.Count >= required;
            if (NeonUI.Button("INICIAR PARTIDA LOCAL")) game.StartLocal(localCount); GUI.enabled = true;
            if (NeonUI.Button("MENÚ PRINCIPAL")) back();
        }
    }
}
