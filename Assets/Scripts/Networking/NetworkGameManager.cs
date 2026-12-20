using L = ZombieSurvival.UI.GameLanguage;
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using ZombieSurvival.Maps;
using ZombieSurvival.Player;
using ZombieSurvival.Weapons;
using ZombieSurvival.Zombies;
namespace ZombieSurvival.Networking
{
    public sealed class NetworkGameManager : MonoBehaviour
    {
        [SerializeField] private NetworkSessionManager session;
        [SerializeField] private MapSettings settings;
        [SerializeField] private TilemapBuilder tilemaps;
        [SerializeField] private ZombieNavigation navigation;
        [SerializeField] private ZombieSpawner spawner;
        [SerializeField] private ProjectileWorld projectiles;
        [SerializeField] private GameObject playerPrefab;
        [SerializeField] private GameObject[] zombiePrefabs;
        [SerializeField] private Camera view;
        private readonly Dictionary<ulong, NetworkPlayer> players = new Dictionary<ulong, NetworkPlayer>();
        private readonly Dictionary<ZombieHealth, int> zombieIds = new Dictionary<ZombieHealth, int>();
        private readonly Dictionary<int, GameObject> zombieViews = new Dictionary<int, GameObject>();
        private readonly Dictionary<ulong, float> correctionRequests = new Dictionary<ulong, float>();
        private MapHandshake handshake;
        private string[] chunks;
        private int sequence, lastSequence = -1, nextZombieId;
        private float snapshotTime, inputTime;
        private string address = "127.0.0.1", port = "7777", playerName = "Jugador", notice = "";
        private readonly NetworkInput pending = new NetworkInput();
        private ZombieSurvival.Gameplay.CompetitiveMatch match;
        private ZombieData validationData;
        private ZombieSurvival.Gameplay.WaveDirector waves;
        private ZombieSurvival.Gameplay.ShopCatalog shopCatalog;
        private ZombieSurvival.Gameplay.ShopService shop;
        private int purchaseSequence;
        public ZombieSurvival.Gameplay.PurchaseResult LastPurchaseResult { get; private set; }
        public Vector2[] ShopPositions => Map != null ? new SpawnPointManager(Map).ShopPositions() : Array.Empty<Vector2>();
        public ZombieSurvival.Gameplay.WaveSnapshot Wave => session.Manager.IsServer ? waves.Snapshot() : Latest?.wave;
        public bool VictoryTestMode { get; set; }
        public bool WaveTestMode { get; set; }
        public bool ShopTestMode { get; set; }
        public ZombieSurvival.Gameplay.MatchMode SelectedMode { get; set; }
        public ZombieSurvival.Gameplay.MatchMode ActiveMode => session.Manager.IsServer ? match.Mode : Latest?.mode ?? ZombieSurvival.Gameplay.MatchMode.Survival;
        public ZombieSurvival.Gameplay.MatchMode LobbyMode => session.Manager.IsServer ? SelectedMode : Latest?.nextMode ?? ZombieSurvival.Gameplay.MatchMode.Survival;
        public MapTheme SelectedTheme { get; set; }
        public string Notice => notice;
        public int ReceivedVisualEvents { get; private set; }
        public UnityEngine.SceneManagement.Scene WorldScene => navigation.gameObject.scene;
        public void SendVisual(Presentation.VisualEvent message) => Broadcast("fx", JsonUtility.ToJson(message));
        public string RoomCode => handshake?.session?.Substring(0, 8) ?? "Recibiendo…";
        public int CurrentRound => session.Manager.IsServer ? match.Round : Latest?.round ?? 0;
        public ZombieSurvival.Gameplay.MatchResult Result => session.Manager.IsServer
            ? (match.Phase == ZombieSurvival.Gameplay.MatchPhase.Finished ? match.Result : null) : (Latest != null && Latest.finished ? Latest.result : null);
        public IReadOnlyDictionary<ulong, NetworkPlayer> Players => players;
        public NetworkSessionManager Session => session;
        public MapDescription Map { get; private set; }
        public bool IsPlaying { get; private set; }
        public bool TestMode { get; set; }
        public bool HadTwoPlayers { get; private set; }
        public bool ClientInputSeen { get; private set; }
        public bool ClientKillSeen { get; private set; }
        public int MaxObservedPlayers { get; private set; }
        private readonly HashSet<ulong> inputOwners = new HashSet<ulong>();
        public int InputOwnerCount => inputOwners.Count;
        public WorldSnapshot Latest { get; private set; }
        public NetworkPlayer LocalPlayer => session.Manager.IsListening && players.TryGetValue(session.Manager.LocalClientId, out var actor) ? actor : null;
        public void Configure(NetworkSessionManager connection, MapSettings mapSettings, TilemapBuilder builder, ZombieNavigation nav,
            ZombieSpawner source, ProjectileWorld world, GameObject actor, GameObject[] zombies, Camera camera)
        { session = connection; settings = mapSettings; tilemaps = builder; navigation = nav; spawner = source; projectiles = world; playerPrefab = actor; zombiePrefabs = zombies; view = camera; }
        private void Awake()
        {
            match = new ZombieSurvival.Gameplay.CompetitiveMatch(() => Time.timeAsDouble); match.Finished += _ => FinishMatch();
            waves = new ZombieSurvival.Gameplay.WaveDirector((type, scale) => spawner.TrySpawnNext(type, scale), () => spawner.ActiveCount);
            shopCatalog = Resources.Load<ZombieSurvival.Gameplay.ShopCatalog>("ShopCatalog"); shop = new ZombieSurvival.Gameplay.ShopService(shopCatalog);
            session.Bind(this); spawner.SetAuthority(false); projectiles.SetAuthority(false);
            projectiles.Launched += (shooter, data, origin, direction) =>
            {
                if (!session.Manager.IsServer) return;
                var actor = shooter.GetComponent<NetworkPlayer>(); if (actor == null) return;
                Broadcast("shot", JsonUtility.ToJson(new ShotMessage { player = actor.OwnerId, origin = origin, direction = direction }));
            };
        }
        public void PrepareHost()
        {
            ClearWorld();
            ApplyMap(MapLayoutGenerator.Generate(TestMode ? 12345 : MapSeedManager.NewSeed(), settings.width, settings.height, SelectedTheme), true);
            handshake = new MapHandshake { seed = Map.seed, width = Map.width, height = Map.height, theme = Map.theme, checksum = Map.Checksum(), session = Guid.NewGuid().ToString("N") };
            projectiles.SetAuthority(true);
        }
        private void ApplyMap(MapDescription map, bool preparingHost = false)
        {
            tilemaps.Build(map);
            var grid = new NavigationGrid(map.width, map.height, new Vector2(-map.width / 2f, -map.height / 2f));
            for (var y = 0; y < map.height; y++) for (var x = 0; x < map.width; x++) grid.Set(x, y, map.Open(x, y));
            navigation.UseGrid(grid); spawner.Configure(zombiePrefabs, navigation, new SpawnPointManager(map).ZombiePositions(), false);
            Map = map;
            var supplies = tilemaps.GetComponent<ZombieSurvival.Gameplay.AmmoSupplyWorld>() ?? tilemaps.gameObject.AddComponent<ZombieSurvival.Gameplay.AmmoSupplyWorld>();
            // The first host map is prepared before StartHost sets IsServer.
            supplies.Configure(map, preparingHost || session.Manager.IsServer, () => IsPlaying, () => players.Values.Select(p => p.gameObject));
            ZombieSurvival.UI.ShopMarkers.Build(transform, map, shopCatalog);
        }
        public void AddClient(ulong id, string name)
        {
            if (Map == null || players.ContainsKey(id)) return;
            var number = Enumerable.Range(1, 4).First(n => players.Values.All(p => p.State.number != n));
            var actor = CreateActor(id, number, name, handshake.session + "/" + id, true);
            actor.GetComponent<Rigidbody2D>().position = new SpawnPointManager(Map).PlayerPosition(number - 1);
            players.Add(id, actor);
            match.Register(id, number, name, actor.GetComponent<PlayerRewards>());
            if (id == session.Manager.LocalClientId) Follow(actor);
            else session.Send(id, "map", JsonUtility.ToJson(handshake));
        }
        private NetworkPlayer CreateActor(ulong id, int number, string name, string identity, bool server)
        {
            var instance = Instantiate(playerPrefab); instance.name = "Network Player " + number;
            var actor = instance.AddComponent<NetworkPlayer>();
            actor.Configure(id, number, name, identity, server, projectiles);
            if (server) instance.AddComponent<PlayerRespawn>().Configure(() => IsPlaying, () => Array.ConvertAll(Map.playerSpawns, cell => Map.World(cell)), () =>
            {
                actor.GetComponent<PlayerInputReader>().enabled = false; actor.GetComponent<PlayerCombat>().enabled = false; actor.GetComponent<WeaponController>().SetAuthority(true);
                if (id == session.Manager.LocalClientId) { Follow(actor); view.GetComponent<PlayerCameraController>().SnapToTarget(); }
            });
            return actor;
        }
        public void RemoveClient(ulong id)
        {
            // A rejected connection never joined the lobby and must not stop an existing match.
            if (!players.TryGetValue(id, out var actor)) return;
            match.Remove(id);
            Destroy(actor.gameObject); players.Remove(id);
            IsPlaying = false; spawner.Clear(); spawner.SetAuthority(false);
            waves.Stop();
            if (match.Phase != ZombieSurvival.Gameplay.MatchPhase.Finished) match.ToLobby();
            foreach (var player in players.Values) { player.State.ready = false; player.GetComponent<PlayerController2D>().SetMovementInput(Vector2.zero, false); }
            notice = "Jugador desconectado; se ha detenido la partida.";
        }
        public bool TryStartMatch()
        {
            if (!session.Manager.IsServer || match.Phase != ZombieSurvival.Gameplay.MatchPhase.Lobby || players.Count < 2 || players.Count > session.Capacity || players.Values.Any(p => !p.State.ready)) return false;
            ClearZombies();
            if (match.Round > 0 || Map.theme != SelectedTheme)
            {
                ApplyMap(MapLayoutGenerator.Generate(TestMode ? 12345 + match.Round : MapSeedManager.NewSeed(), settings.width, settings.height, SelectedTheme));
                handshake.seed = Map.seed; handshake.theme = Map.theme; handshake.checksum = Map.Checksum(); Broadcast("map", JsonUtility.ToJson(handshake));
            }
            match.SetMode(SelectedMode); match.Begin(); projectiles.SetAuthority(true);
            shop.Reset(); tilemaps.GetComponent<ZombieSurvival.Gameplay.AmmoSupplyWorld>()?.ResetRound();
            foreach (var actor in players.Values)
            {
                actor.GetComponent<PlayerRespawn>().Cancel();
                actor.GetComponent<PlayerUpgrades>().ResetRound(); actor.GetComponent<ZombieSurvival.UI.PlayerShopUI>()?.Close();
                actor.GetComponent<PlayerHealth>().AllowPlayerDamage = ActiveMode == ZombieSurvival.Gameplay.MatchMode.PlayerVersusPlayer; actor.GetComponent<PlayerHealth>().SetAuthority(true); actor.GetComponent<PlayerHealth>().ResetHealth(); actor.GetComponent<PlayerInputReader>().enabled = false; actor.GetComponent<PlayerCombat>().enabled = false;
                actor.GetComponent<WeaponInventory>().ResetLoadout(); actor.GetComponent<WeaponController>().SetAuthority(true);
                actor.GetComponent<Rigidbody2D>().position = new SpawnPointManager(Map).PlayerPosition(actor.State.number - 1);
            }
            IsPlaying = true; spawner.SetAuthority(true);
            spawner.Configure(zombiePrefabs, navigation, new SpawnPointManager(Map).ZombiePositions(), false);
            waves.Reset(); if (!TestMode || WaveTestMode) waves.Begin();
            if (TestMode && ShopTestMode)
            {
                foreach (var actor in players.Values.Where(p => p.OwnerId != 0))
                {
                    actor.GetComponent<Rigidbody2D>().position = ShopPositions[0] + Vector2.right * ((actor.Number - 2) * 0.4f);
                    actor.GetComponent<PlayerRewards>().RecordKill(20000);
                    actor.GetComponent<PlayerHealth>().ReceiveDamage(new DamageInfo(null, 50, actor.transform.position, Vector2.zero));
                }
            }
            if (TestMode && !WaveTestMode && !ShopTestMode)
            {
                foreach (var remote in players.Values.Where(p => p.OwnerId != NetworkManager.ServerClientId).OrderBy(p => p.State.number).Take(VictoryTestMode ? 1 : 4))
                {
                    SpawnValidationTarget(remote);
                }
            }
            return true;
        }
        private void SpawnValidationTarget(NetworkPlayer owner)
        {
            var target = Instantiate(zombiePrefabs[0], owner.GetComponent<Rigidbody2D>().position + Vector2.up * 1.2f, Quaternion.identity);
            target.GetComponent<ZombieAI>().Configure(navigation); target.GetComponent<ZombieAI>().enabled = false;
            if (!VictoryTestMode) return;
            if (validationData == null) { validationData = Instantiate(target.GetComponent<ZombieHealth>().Data); validationData.health = 1; }
            var health = target.GetComponent<ZombieHealth>(); health.Configure(validationData);
            health.Died += (_, __) => { if (IsPlaying && owner != null) SpawnValidationTarget(owner); };
        }
        private void ClearZombies()
        {
            spawner.Clear();
            foreach (var zombie in UnityEngine.Object.FindObjectsByType<ZombieHealth>()) if (zombie.gameObject.scene == navigation.gameObject.scene)
            { zombie.gameObject.SetActive(false); Destroy(zombie.gameObject); }
            zombieIds.Clear();
        }
        private void FinishMatch()
        {
            match.Result.mapChecksum = Map.Checksum();
            match.Result.theme = Map.theme;
            IsPlaying = false; spawner.SetAuthority(false); projectiles.SetAuthority(false);
            waves.Stop();
            foreach (var actor in players.Values)
            {
                actor.GetComponent<PlayerController2D>().enabled = false; actor.GetComponent<WeaponController>().SetAuthority(false);
                actor.GetComponent<WeaponController>().enabled = false; actor.GetComponent<PlayerHealth>().SetAuthority(false);
            }
            foreach (var zombie in UnityEngine.Object.FindObjectsByType<ZombieAI>()) if (zombie.gameObject.scene == navigation.gameObject.scene) zombie.SetAuthority(false);
        }
        public void ReturnToLobby()
        {
            if (!session.Manager.IsServer) { session.Send(0, "lobby", "return"); return; }
            if (match.Phase != ZombieSurvival.Gameplay.MatchPhase.Finished) return;
            match.ToLobby(); IsPlaying = false; ClearZombies();
            foreach (var actor in players.Values) actor.State.ready = false;
        }
        public void Ready(bool value)
        {
            if (session.Manager.IsServer) { if (LocalPlayer != null) LocalPlayer.State.ready = value; }
            else session.Send(NetworkManager.ServerClientId, "ready", value ? "1" : "0");
        }
        public void Purchase(string product, bool replace = false) => SendPurchase(new ZombieSurvival.Gameplay.PurchaseRequest { sequence = ++purchaseSequence, round = CurrentRound, product = product, replace = replace });
        public void SendPurchase(ZombieSurvival.Gameplay.PurchaseRequest request)
        {
            if (session.Manager.IsServer) ProcessPurchase(session.Manager.LocalClientId, request);
            else session.Send(0, "purchase", JsonUtility.ToJson(request));
        }
        private void ProcessPurchase(ulong sender, ZombieSurvival.Gameplay.PurchaseRequest request)
        {
            if (!players.TryGetValue(sender, out var actor)) return;
            var result = shop.Buy(actor.gameObject, request, match.Round, IsPlaying, session.Manager.IsServer, ShopPositions);
            if (sender == session.Manager.LocalClientId) ApplyPurchaseResult(result);
            else session.Send(sender, "purchaseResult", JsonUtility.ToJson(result));
        }
        private void ApplyPurchaseResult(ZombieSurvival.Gameplay.PurchaseResult result)
        {
            LastPurchaseResult = result; var ui = LocalPlayer?.GetComponent<ZombieSurvival.UI.PlayerShopUI>(); if (ui != null) ui.Feedback = result.message;
        }
        public void Submit(NetworkInput input)
        {
            if (session.Manager.IsServer) ProcessInput(session.Manager.LocalClientId, input);
            else session.Send(NetworkManager.ServerClientId, "input", JsonUtility.ToJson(input));
        }
        private void ProcessInput(ulong sender, NetworkInput input)
        {
            if (!IsPlaying || input == null || !players.TryGetValue(sender, out var actor) || !actor.GetComponent<PlayerHealth>().IsAlive) return;
            if (float.IsNaN(input.move.x) || float.IsNaN(input.move.y) || float.IsInfinity(input.move.x) || float.IsInfinity(input.move.y) || float.IsNaN(input.angle) || float.IsInfinity(input.angle)) return;
            if (Time.realtimeSinceStartup - actor.LastInput < 0.015f) return;
            actor.LastInput = Time.realtimeSinceStartup;
            var motor = actor.GetComponent<PlayerController2D>(); motor.SetMovementInput(Vector2.ClampMagnitude(input.move, 1), input.sprint);
            if (input.dodge) motor.RequestDodge();
            actor.GetComponent<Rigidbody2D>().rotation = Mathf.Repeat(input.angle + 180, 360) - 180;
            var inventory = actor.GetComponent<WeaponInventory>(); if (input.slot >= 0 && input.slot <= 2) inventory.Select((WeaponSlot)input.slot);
            var weapon = actor.GetComponent<WeaponController>();
            if (input.reload && weapon.TryReload()) Broadcast("action", JsonUtility.ToJson(new ActionMessage { player = sender, reload = true }));
            if (input.melee && weapon.TryMelee()) Broadcast("action", JsonUtility.ToJson(new ActionMessage { player = sender }));
            if (input.fire && weapon.TryFire() && inventory.Current.Data.IsMelee) Broadcast("action", JsonUtility.ToJson(new ActionMessage { player = sender }));
            if (sender != NetworkManager.ServerClientId && input.move.sqrMagnitude > 0) { ClientInputSeen = true; inputOwners.Add(sender); }
        }
        public void Receive(ulong sender, string kind, string json)
        {
            if (session.Manager.IsServer)
            {
                if (!players.ContainsKey(sender)) return;
                if (kind == "input") { try { ProcessInput(sender, JsonUtility.FromJson<NetworkInput>(json)); } catch (ArgumentException) { } }
                if (kind == "purchase") { try { ProcessPurchase(sender, JsonUtility.FromJson<ZombieSurvival.Gameplay.PurchaseRequest>(json)); } catch (ArgumentException) { } }
                if (kind == "ready" && !IsPlaying) players[sender].State.ready = json == "1";
                if (kind == "lobby") ReturnToLobby();
                if (kind == "mapRequest" && (!correctionRequests.TryGetValue(sender, out var previous) || Time.realtimeSinceStartup - previous > 2))
                {
                    correctionRequests[sender] = Time.realtimeSinceStartup;
                    var description = Map.ToJson(); var count = (description.Length + 255) / 256;
                    for (var i = 0; i < count; i++) session.Queue(sender, "mapChunk", JsonUtility.ToJson(new MapChunk {
                        index = i, total = count, session = handshake.session, data = description.Substring(i * 256, Mathf.Min(256, description.Length - i * 256)) }));
                }
                return;
            }
            if (sender != NetworkManager.ServerClientId) return;
            if (kind == "fx") { Presentation.PresentationSystem.For(WorldScene)?.Receive(JsonUtility.FromJson<Presentation.VisualEvent>(json)); ReceivedVisualEvents++; }
            if (kind == "purchaseResult") ApplyPurchaseResult(JsonUtility.FromJson<ZombieSurvival.Gameplay.PurchaseResult>(json));
            if (kind == "map")
            {
                handshake = JsonUtility.FromJson<MapHandshake>(json);
                Map = null; chunks = null;
                if (handshake.protocol != 9) { notice = "Versiones de protocolo incompatibles"; session.StopSession(); return; }
                try { ApplyMap(MapSeedManager.Reconstruct(handshake.seed, handshake.width, handshake.height, handshake.checksum, theme: handshake.theme)); }
                catch (InvalidOperationException) { session.Send(0, "mapRequest", "correction"); }
            }
            if (kind == "mapChunk" && handshake != null && Map == null)
            {
                var chunk = JsonUtility.FromJson<MapChunk>(json);
                if (chunk.session != handshake.session || chunk.total < 1 || chunk.total > 512 || chunk.index < 0 || chunk.index >= chunk.total || chunk.data.Length > 256) return;
                if (chunks == null || chunks.Length != chunk.total) chunks = new string[chunk.total]; chunks[chunk.index] = chunk.data;
                if (chunks.All(c => c != null)) { ApplyMap(MapSeedManager.Reconstruct(handshake.seed, handshake.width, handshake.height, handshake.checksum, string.Concat(chunks), handshake.theme)); chunks = null; }
            }
            if (kind == "snapshot" && Map != null) ApplySnapshot(JsonUtility.FromJson<WorldSnapshot>(json));
            if (kind == "action" && Map != null)
            {
                var action = JsonUtility.FromJson<ActionMessage>(json);
                if (players.TryGetValue(action.player, out var actor))
                {
                    var effects = actor.GetComponent<WeaponEffects>(); var inventory = actor.GetComponent<WeaponInventory>();
                    if (action.reload) effects.Reload(inventory.Current.Data); else effects.Shot(inventory.Knife.Data);
                }
            }
            if (kind == "shot" && Map != null)
            {
                var shot = JsonUtility.FromJson<ShotMessage>(json);
                if (players.TryGetValue(shot.player, out var actor))
                {
                    var data = actor.GetComponent<WeaponInventory>().Current?.Data;
                    if (data != null) { projectiles.SpawnCosmetic(actor.gameObject, data, shot.origin, shot.direction); actor.GetComponent<WeaponEffects>().Shot(data); }
                }
            }
        }
        private void ApplySnapshot(WorldSnapshot state)
        {
            if (state.sequence <= lastSequence || state.players == null || state.players.Length > 4 || state.zombies == null || state.zombies.Length > 25) return;
            lastSequence = state.sequence; IsPlaying = state.playing; Latest = state;
            if (state.finished) projectiles.SetAuthority(false);
            foreach (var data in state.players)
            {
                var first = !players.TryGetValue(data.id, out var actor);
                if (first) { actor = CreateActor(data.id, data.number, data.name, data.sessionId, false); players.Add(data.id, actor); }
                var teleported = first || Vector2.Distance(actor.transform.position, data.position) > 5;
                actor.GetComponent<PlayerHealth>().AllowPlayerDamage = state.mode == ZombieSurvival.Gameplay.MatchMode.PlayerVersusPlayer;
                actor.Apply(data, first); if (teleported && data.id == session.Manager.LocalClientId) { Follow(actor); view.GetComponent<PlayerCameraController>().SnapToTarget(); }
            }
            foreach (var id in players.Keys.Where(id => !state.players.Any(p => p.id == id)).ToArray()) { Destroy(players[id].gameObject); players.Remove(id); }
            foreach (var data in state.zombies)
            {
                if (!zombieViews.TryGetValue(data.id, out var obj))
                {
                    obj = Instantiate(zombiePrefabs[data.type]); obj.GetComponent<ZombieAI>().SetAuthority(false); obj.GetComponent<ZombieAI>().enabled = false;
                    obj.GetComponent<Rigidbody2D>().simulated = false; zombieViews.Add(data.id, obj);
                }
                obj.transform.SetPositionAndRotation(data.position, Quaternion.Euler(0, 0, data.angle));
            }
            foreach (var id in zombieViews.Keys.Where(id => !state.zombies.Any(z => z.id == id)).ToArray()) { Destroy(zombieViews[id]); zombieViews.Remove(id); }
        }
        private WorldSnapshot Capture()
        {
            var zombies = new List<ZombieSnapshot>();
            foreach (var zombie in UnityEngine.Object.FindObjectsByType<ZombieHealth>())
            {
                if (zombie.gameObject.scene != navigation.gameObject.scene || zombie.IsDead) continue;
                if (!zombieIds.TryGetValue(zombie, out var id)) { id = ++nextZombieId; zombieIds.Add(zombie, id); }
                var body = zombie.GetComponent<Rigidbody2D>();
                zombies.Add(new ZombieSnapshot { id = id, type = (int)zombie.Data.kind, health = zombie.Health, position = body.position, angle = body.rotation });
            }
            var snapshot = new WorldSnapshot { sequence = ++sequence, round = match.Round, mode = match.Mode, nextMode = SelectedMode, playing = IsPlaying, finished = match.Phase == ZombieSurvival.Gameplay.MatchPhase.Finished, players = players.Values.Select(p => p.Capture()).ToArray(), zombies = zombies.Take(25).ToArray(),
                result = match.Phase == ZombieSurvival.Gameplay.MatchPhase.Finished ? match.Result : null, standings = match.Standings(), wave = waves.Snapshot() };
            if (snapshot.players.Any(p => p.id != 0 && p.kills > 0)) ClientKillSeen = true;
            return snapshot;
        }
        private void Broadcast(string kind, string json)
        {
            foreach (var id in session.Manager.ConnectedClientsIds) if (id != NetworkManager.ServerClientId) session.Send(id, kind, json);
        }
        private void Follow(NetworkPlayer actor)
        {
            view.GetComponent<PlayerCameraController>().Configure(actor.transform, new Rect(-Map.width / 2f, -Map.height / 2f, Map.width, Map.height));
            var marker = view.GetComponent<ZombieSurvival.UI.PlayerDirectionIndicator>(); if (marker == null) marker = view.gameObject.AddComponent<ZombieSurvival.UI.PlayerDirectionIndicator>();
            marker.Configure(actor, () => players.Values.Cast<ZombieSurvival.UI.IPlayerViewTarget>());
            var store = actor.GetComponent<ZombieSurvival.UI.PlayerShopUI>(); if (store == null) store = actor.gameObject.AddComponent<ZombieSurvival.UI.PlayerShopUI>();
            store.Configure(view, shopCatalog, () => IsPlaying, () => actor.State.health > 0, () => ShopPositions, () => actor.State.coins, () => actor.State.upgrades ?? new UpgradeLevels(), Purchase);
        }
        private void Update()
        {
            if (!session.Manager.IsListening) return;
            HadTwoPlayers |= players.Count == 2;
            MaxObservedPlayers = Mathf.Max(MaxObservedPlayers, players.Count);
            if (session.Manager.IsServer)
            {
                if (IsPlaying && (!TestMode || WaveTestMode)) waves.Tick(Time.deltaTime);
                foreach (var actor in players.Values) if (!IsPlaying || Time.realtimeSinceStartup - actor.LastInput > 0.25f) actor.GetComponent<PlayerController2D>().SetMovementInput(Vector2.zero, false);
                snapshotTime -= Time.unscaledDeltaTime;
                if (snapshotTime <= 0) { snapshotTime = 1f / (IsPlaying ? ZombieSurvival.UI.SettingsUI.Data?.synchronizationHz ?? 10 : 2); Latest = Capture(); Broadcast("snapshot", JsonUtility.ToJson(Latest)); }
            }
            if (!TestMode) ReadInput();
        }
        private void ReadInput()
        {
            var actor = LocalPlayer; if (actor == null || !IsPlaying) return;
            if (ZombieSurvival.UI.MainMenuUI.InputBlocked || actor.GetComponent<ZombieSurvival.UI.PlayerShopUI>()?.IsOpen == true)
            {
                pending.move = Vector2.zero; pending.sprint = pending.dodge = pending.reload = pending.fire = pending.melee = false; pending.slot = -1;
                inputTime -= Time.unscaledDeltaTime; if (inputTime <= 0) { inputTime = 0.05f; Submit(pending); } return;
            }
            var keyboard = Keyboard.current; var mouse = Mouse.current;
            pending.move = Vector2.zero; pending.sprint = false;
            if (Application.isFocused && keyboard != null && mouse != null)
            {
                pending.move = AccessibleInput.Move;
                pending.sprint = AccessibleInput.Sprint;
                pending.dodge |= AccessibleInput.Dodge; pending.reload |= AccessibleInput.Reload;
                pending.fire |= AccessibleInput.Fire(actor.GetComponent<WeaponInventory>().Current?.Data.automatic == true);
                pending.melee |= AccessibleInput.Melee;
                if (AccessibleInput.Primary) pending.slot = 0; if (AccessibleInput.Secondary) pending.slot = 1; if (AccessibleInput.Knife) pending.slot = 2;
                var ray = view.ScreenPointToRay(mouse.position.ReadValue()); var plane = new Plane(Vector3.forward, actor.transform.position);
                if (plane.Raycast(ray, out var distance)) { var aim = ray.GetPoint(distance) - actor.transform.position; pending.angle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg - 90; }
            }
            inputTime -= Time.unscaledDeltaTime; if (inputTime > 0) return; inputTime = 0.05f; Submit(pending);
            pending.dodge = pending.reload = pending.fire = pending.melee = false; pending.slot = -1;
        }
        public void ClearWorld()
        {
            match?.Clear(); ClearZombies(); if (validationData != null) { Destroy(validationData); validationData = null; }
            waves?.Reset();
            shop?.Reset(); LastPurchaseResult = null;
            foreach (var actor in players.Values) if (actor != null) Destroy(actor.gameObject); players.Clear();
            foreach (var obj in zombieViews.Values) if (obj != null) Destroy(obj); zombieViews.Clear();
            foreach (var zombie in zombieIds.Keys) if (zombie != null) Destroy(zombie.gameObject); zombieIds.Clear();
            spawner.Clear(); spawner.SetAuthority(false); projectiles.SetAuthority(false);
            Map = null; handshake = null; chunks = null; IsPlaying = false; lastSequence = -1; correctionRequests.Clear();
        }
        private void OnGUI()
        {
            if (TestMode || ZombieSurvival.UI.MainMenuUI.Instance != null) return;
            if (Result != null) { ZombieSurvival.UI.VictoryScreenUI.Draw(Result, ReturnToLobby, session.Manager.IsServer ? (Action)(() => { ReturnToLobby(); Ready(true); }) : null); return; }
            if (IsPlaying)
            {
                if (Wave != null && Wave.running) GUI.Box(new Rect(10, 65, 430, 25), Wave.Label);
                if (AccessibleInput.Standings) ZombieSurvival.UI.VictoryScreenUI.DrawStandings(Latest?.standings, ActiveMode);
                GUILayout.BeginArea(new Rect(10, Screen.height - 45, 450, 40), GUI.skin.box); GUILayout.BeginHorizontal();
                if (GUILayout.Button(L.Text("Indicadores"))) { var marker = view.GetComponent<ZombieSurvival.UI.PlayerDirectionIndicator>(); if (marker != null) marker.ShowIndicators = !marker.ShowIndicators; }
                if (GUILayout.Button(L.Text("Distancias"))) { var marker = view.GetComponent<ZombieSurvival.UI.PlayerDirectionIndicator>(); if (marker != null) marker.ShowDistances = !marker.ShowDistances; }
                if (GUILayout.Button(L.Text("DESCONECTAR"))) session.StopSession(); GUILayout.EndHorizontal(); GUILayout.EndArea(); return;
            }
            GUILayout.BeginArea(new Rect(12, 12, 550, 335), GUI.skin.box);
            GUILayout.Label(L.Text("SUPERVIVENCIA LAN - HASTA CUATRO JUGADORES")); GUILayout.Label(L.Message(session.Status) + " " + L.Message(notice));
            if (!session.Manager.IsListening)
            {
                SelectedTheme = (MapTheme)GUILayout.Toolbar((int)SelectedTheme, new[] { L.Text("Ciudad"), "Hospital", L.Text("Base militar") });
                GUILayout.Label(L.Text("Nombre / IP del anfitrión / puerto")); playerName = GUILayout.TextField(playerName, 20); address = GUILayout.TextField(address, 64); port = GUILayout.TextField(port, 5);
                if (ushort.TryParse(port, out var value) && value > 0)
                { if (GUILayout.Button(L.Text("CREAR SALA"))) session.StartSession(true, address, value, playerName); if (GUILayout.Button(L.Text("UNIRSE"))) session.StartSession(false, address, value, playerName); }
                if (GUILayout.Button(L.Text("PANTALLA DIVIDIDA LOCAL"))) { Destroy(session.gameObject); UnityEngine.SceneManagement.SceneManager.LoadScene("LocalTest"); }
            }
            else
            {
                if (!IsPlaying && session.Manager.IsServer) SelectedTheme = (MapTheme)GUILayout.Toolbar((int)SelectedTheme, new[] { L.Text("Ciudad"), "Hospital", L.Text("Base militar") });
                foreach (var actor in players.Values) GUILayout.Label("J" + actor.State.number + " " + actor.State.name + " | " + (actor.State.ready ? L.Text("Preparado") : L.Text("Esperando")) + " | " + actor.State.health + " HP | " + actor.State.kills + L.Text(" bajas"));
                if (!IsPlaying && LocalPlayer != null && GUILayout.Button(LocalPlayer.State.ready ? L.Text("NO PREPARADO") : L.Text("PREPARADO"))) Ready(!LocalPlayer.State.ready);
                if (!IsPlaying && session.Manager.IsServer && GUILayout.Button(L.Text("INICIAR (mínimo dos, todos preparados)"))) TryStartMatch();
                if (Map != null) GUILayout.Label(MapThemeLibrary.Name(Map.theme) + L.Text(" | Semilla ") + Map.seed + " | " + Map.Checksum().Substring(0, 12));
                if (LocalPlayer != null) GUILayout.Label(L.Text("Munición ") + LocalPlayer.State.ammo + "/" + LocalPlayer.State.reserve + L.Text(" | Monedas ") + LocalPlayer.State.coins + (LocalPlayer.State.reload > 0 ? L.Text(" | RECARGANDO") : ""));
                if (GUILayout.Button(L.Text("DESCONECTAR"))) session.StopSession();
            }
            GUILayout.EndArea();
        }
    }
}
