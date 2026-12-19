using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Unity.Collections;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
namespace ZombieSurvival.Networking
{
    [RequireComponent(typeof(NetworkManager), typeof(UnityTransport))]
    public sealed class NetworkSessionManager : MonoBehaviour
    {
        private NetworkManager manager;
        private NetworkGameManager game;
        private readonly Dictionary<ulong, string> names = new Dictionary<ulong, string>();
        private readonly Queue<(ulong client, string kind, string json)> queued = new Queue<(ulong, string, string)>();
        public NetworkManager Manager => manager;
        public int Capacity { get; private set; } = 4;
        public bool Connecting { get; private set; }
        public bool Online { get; private set; }
        public string JoinCode { get; private set; } = "";
        private int connectionAttempt;
        private float connectionDeadline;
        private static Task initialization;
        public static string AuthenticationProfile { get; set; } = "default";
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetServicesTask() => initialization = null;
        public void SetCapacity(int count)
        {
            if (manager.IsListening) throw new InvalidOperationException("Capacity cannot change while listening.");
            Capacity = Mathf.Clamp(count, 2, 4);
        }
        public string Status { get; private set; } = "Sin conexión";
        public void Bind(NetworkGameManager value) => game = value;
        private void Awake()
        {
            manager = GetComponent<NetworkManager>();
            manager.NetworkConfig.EnableSceneManagement = false; manager.NetworkConfig.ConnectionApproval = true;
            manager.NetworkConfig.NetworkTransport = GetComponent<UnityTransport>(); manager.NetworkConfig.PlayerPrefab = null;
            manager.ConnectionApprovalCallback = Approve;
            manager.OnClientConnectedCallback += Connected; manager.OnClientDisconnectCallback += Disconnected;
        }
        public bool StartSession(bool host, string address, ushort port, string name)
        {
            if (manager.IsListening || Connecting) return false;
            if (Application.platform == RuntimePlatform.WebGLPlayer) { Status = "En navegador utiliza ONLINE y un codigo de sala."; return false; }
            Online=false;JoinCode="";
            var transport=GetComponent<UnityTransport>();transport.UseWebSockets=false;transport.UseEncryption=false;
            transport.SetConnectionData(address, port, host ? "0.0.0.0" : null);
            return StartConfigured(host,name);
        }
        public static string NormalizeCode(string code) => (code ?? "").Trim().ToUpperInvariant();
        public static bool ValidJoinCode(string code)
        {
            code=NormalizeCode(code);if(code.Length!=6)return false;
            foreach(var c in code)if(!(c>='A'&&c<='Z'||c>='0'&&c<='9'))return false;
            return true;
        }
        public async Task<bool> StartOnlineAsync(bool host,string code,string name)
        {
            if(manager.IsListening||Connecting)return false;
            code=NormalizeCode(code);
            if(!host&&!ValidJoinCode(code)){Status="Introduce el codigo de sala de 6 caracteres.";return false;}
            var attempt=++connectionAttempt;Connecting=true;Online=true;JoinCode="";
            Status="Conectando con Unity Relay...";
            try
            {
                if(initialization==null||initialization.IsFaulted)initialization=UnityServices.InitializeAsync(new InitializationOptions().SetProfile(AuthenticationProfile));
                await initialization;
                if(this==null||attempt!=connectionAttempt)return false;
                if(!AuthenticationService.Instance.IsSignedIn)await AuthenticationService.Instance.SignInAnonymouslyAsync();
                if(this==null||attempt!=connectionAttempt)return false;
                var transport=GetComponent<UnityTransport>();
                var webSockets=Application.platform==RuntimePlatform.WebGLPlayer||Array.IndexOf(Environment.GetCommandLineArgs(),"--zs-relay-wss")>=0;
                var protocol=webSockets?"wss":"dtls";
                // Map artwork is generated on the main thread. Retain packets arriving during that initial load.
                transport.MaxPacketQueueSize=Mathf.Max(1024,transport.MaxPacketQueueSize);
                transport.DisconnectTimeoutMS=60000;
                if(host)
                {
                    var allocation=await RelayService.Instance.CreateAllocationAsync(Capacity-1);
                    if(this==null||attempt!=connectionAttempt)return false;
                    var issued=await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
                    if(this==null||attempt!=connectionAttempt)return false;
                    transport.SetRelayServerData(AllocationUtils.ToRelayServerData(allocation,protocol));JoinCode=issued;
                }
                else
                {
                    var allocation=await RelayService.Instance.JoinAllocationAsync(code);
                    if(this==null||attempt!=connectionAttempt)return false;
                    transport.SetRelayServerData(AllocationUtils.ToRelayServerData(allocation,protocol));JoinCode=code;
                }
                transport.UseWebSockets=webSockets;transport.UseEncryption=true;
                if(!StartConfigured(host,name)){JoinCode="";return false;}
                Status=host?"Sala online creada":"Conectando a la sala...";
                return true;
            }
            catch(Exception e)
            {
                if(this!=null&&attempt==connectionAttempt)
                {
                    JoinCode="";Status=e is RelayServiceException?"No se pudo acceder a Relay. Comprueba el codigo, que la sala siga abierta y la conexion a Internet.":"No se pudo iniciar ONLINE. Revisa la conexion y la configuracion de servicios de Unity.";
                    Debug.LogWarning("Online connection failed: "+e.GetType().Name+": "+e.Message);
                }
                return false;
            }
            finally{if(this!=null&&attempt==connectionAttempt)Connecting=false;}
        }
        private bool StartConfigured(bool host,string name)
        {
            if (string.IsNullOrWhiteSpace(name)) name = "Jugador";
            manager.NetworkConfig.ConnectionData = Encoding.UTF8.GetBytes(name.Substring(0, Mathf.Min(20, name.Length)));
            if (host) game.PrepareHost();
            var success = host ? manager.StartHost() : manager.StartClient();
            if (!success) { Status = "No se pudo iniciar la conexión"; return false; }
            foreach (var kind in new[] { "input", "ready", "lobby", "map", "snapshot", "shot", "action", "mapRequest", "mapChunk", "purchase", "purchaseResult", "fx" })
            {
                var captured = kind;
                manager.CustomMessagingManager.RegisterNamedMessageHandler("zs6/" + kind, (sender, reader) =>
                {
                    if (reader.Length > 131072) return;
                    reader.ReadValueSafe(out string json);
                    if(captured=="ready"&&Array.IndexOf(Environment.GetCommandLineArgs(),"--zs-relay-test")>=0)Debug.Log("Relay ready received from "+sender+": "+json);
                    if (json.Length > 65536) return;
                    game.Receive(sender, captured, json);
                });
            }
            connectionDeadline=host?0:Time.realtimeSinceStartup+25;
            Status = host ? "Sala creada" : "Conectando..."; return true;
        }
        private void Approve(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
        {
            response.Approved = names.Count < Capacity && request.Payload.Length <= 80;
            response.CreatePlayerObject = false; response.Pending = false;
            response.Reason = response.Approved ? "" : "Sala completa (" + Capacity + " jugadores).";
            if (response.Approved) names[request.ClientNetworkId] = Encoding.UTF8.GetString(request.Payload);
        }
        private void Connected(ulong id)
        {
            if(id==manager.LocalClientId)connectionDeadline=0;
            Status = "Conectado";
            if (manager.IsServer) game.AddClient(id, names.TryGetValue(id, out var name) ? name : "Jugador");
        }
        private void Disconnected(ulong id)
        {
            if (manager.IsServer) { names.Remove(id); game.RemoveClient(id); }
            else if (id == manager.LocalClientId || !manager.IsConnectedClient)
            {
                Status = "Desconectado: " + manager.DisconnectReason;
                game.ClearWorld();
            }
        }
        public void Send(ulong client, string kind, string json)
        {
            if (!manager.IsListening) return;
            if(kind=="ready"&&Array.IndexOf(Environment.GetCommandLineArgs(),"--zs-relay-test")>=0)Debug.Log("Relay ready sent from "+manager.LocalClientId+" to "+client+": "+json);
            using (var writer = new FastBufferWriter(json.Length * 2 + 32, Allocator.Temp))
            {
                writer.WriteValueSafe(json);
                manager.CustomMessagingManager.SendNamedMessage("zs6/" + kind, client, writer, NetworkDelivery.ReliableFragmentedSequenced);
            }
        }
        public void Queue(ulong client, string kind, string json) => queued.Enqueue((client, kind, json));
        private void Update()
        {
            if(connectionDeadline>0&&Time.realtimeSinceStartup>connectionDeadline&&!manager.IsConnectedClient)
            {StopSession();Status="La sala no responde. Comprueba el codigo y vuelve a intentarlo.";}
            for (var i = 0; i < 4 && queued.Count > 0; i++)
            {
                var message = queued.Dequeue();
                if (manager.IsServer && manager.ConnectedClients.ContainsKey(message.client)) Send(message.client, message.kind, message.json);
            }
        }
        public void StopSession()
        {
            connectionAttempt++;Connecting=false;Online=false;JoinCode="";connectionDeadline=0;
            if (manager.IsListening) manager.Shutdown(); queued.Clear(); names.Clear(); game.ClearWorld(); Status = "Sesión cerrada";
        }
        private void OnDestroy(){connectionAttempt++;}
    }
}
