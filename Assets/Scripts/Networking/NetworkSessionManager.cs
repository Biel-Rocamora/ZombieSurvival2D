using System;
using System.Collections.Generic;
using System.Text;
using Unity.Collections;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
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
            if (manager.IsListening) return false;
            if (string.IsNullOrWhiteSpace(name)) name = "Jugador";
            manager.NetworkConfig.ConnectionData = Encoding.UTF8.GetBytes(name.Substring(0, Mathf.Min(20, name.Length)));
            GetComponent<UnityTransport>().SetConnectionData(address, port, host ? "0.0.0.0" : null);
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
                    if (json.Length > 65536) return;
                    game.Receive(sender, captured, json);
                });
            }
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
            using (var writer = new FastBufferWriter(json.Length * 2 + 32, Allocator.Temp))
            {
                writer.WriteValueSafe(json);
                manager.CustomMessagingManager.SendNamedMessage("zs6/" + kind, client, writer, NetworkDelivery.ReliableFragmentedSequenced);
            }
        }
        public void Queue(ulong client, string kind, string json) => queued.Enqueue((client, kind, json));
        private void Update()
        {
            for (var i = 0; i < 4 && queued.Count > 0; i++)
            {
                var message = queued.Dequeue();
                if (manager.IsServer && manager.ConnectedClients.ContainsKey(message.client)) Send(message.client, message.kind, message.json);
            }
        }
        public void StopSession()
        {
            if (manager.IsListening) manager.Shutdown(); queued.Clear(); names.Clear(); game.ClearWorld(); Status = "Sesión cerrada";
        }
    }
}
