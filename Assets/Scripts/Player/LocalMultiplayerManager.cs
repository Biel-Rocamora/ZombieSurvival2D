using L = ZombieSurvival.UI.GameLanguage;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using ZombieSurvival.Maps;
using ZombieSurvival.UI;
using ZombieSurvival.Weapons;
using ZombieSurvival.Zombies;
namespace ZombieSurvival.Player
{
    public sealed class LocalMultiplayerManager : MonoBehaviour
    {
        [SerializeField] private MapSettings settings;
        [SerializeField] private TilemapBuilder tilemaps;
        [SerializeField] private ZombieNavigation navigation;
        [SerializeField] private ZombieSpawner spawner;
        [SerializeField] private ProjectileWorld projectiles;
        [SerializeField] private GameObject playerPrefab;
        [SerializeField] private GameObject[] zombiePrefabs;
        [SerializeField] private Camera menuCamera;
        private readonly List<LocalPlayerView> players = new List<LocalPlayerView>();
        private readonly List<Camera> cameras = new List<Camera>();
        private int selected = 2;
        private string message = "Un teclado/ratón y un mando distinto para cada jugador adicional.";
        public IReadOnlyList<LocalPlayerView> Players => players;
        public IReadOnlyList<Camera> Cameras => cameras;
        public MapDescription Map { get; private set; }
        public bool Running => players.Count > 0;
        public bool IsTraining { get; private set; }
        public TrainingSandbox Training => GetComponent<TrainingSandbox>();
        public ZombieSpawner Spawner => spawner;
        public string Message => message;
        public ZombieSurvival.Gameplay.PlayerResult[] Standings() => match.Standings();
        public bool Replay() => StartLocal(players.Count, activeDevices);
        public bool UseKeyboardForFirst = true;
        public ZombieSurvival.Gameplay.MatchMode SelectedMode { get; set; }
        public ZombieSurvival.Gameplay.MatchMode ActiveMode => match.Mode;
        public MapTheme SelectedTheme { get; set; }
        private ZombieSurvival.Gameplay.CompetitiveMatch match;
        private Gamepad[] activeDevices;
        private ZombieSurvival.Gameplay.WaveDirector waves;
        private ZombieSurvival.Gameplay.ShopCatalog shopCatalog;
        private ZombieSurvival.Gameplay.ShopService shop;
        private int purchaseSequence;
        public ZombieSurvival.Gameplay.WaveSnapshot Wave => waves.Snapshot();
        public ZombieSurvival.Gameplay.MatchResult Result => match?.Result;
        public void Configure(MapSettings config, TilemapBuilder builder, ZombieNavigation nav, ZombieSpawner source,
            ProjectileWorld world, GameObject prefab, GameObject[] types, Camera menu)
        { settings = config; tilemaps = builder; navigation = nav; spawner = source; projectiles = world; playerPrefab = prefab; zombiePrefabs = types; menuCamera = menu; }
        private void Awake()
        {
            spawner.SetAuthority(false); projectiles.SetAuthority(false); match = new ZombieSurvival.Gameplay.CompetitiveMatch(() => Time.timeAsDouble);
            waves = new ZombieSurvival.Gameplay.WaveDirector((type, scale) => spawner.TrySpawnNext(type, scale), () => spawner.ActiveCount);
            shopCatalog = Resources.Load<ZombieSurvival.Gameplay.ShopCatalog>("ShopCatalog"); shop = new ZombieSurvival.Gameplay.ShopService(shopCatalog);
            match.Finished += _ =>
            {
                match.Result.mapChecksum = Map.Checksum();
                match.Result.theme = Map.theme;
                spawner.SetAuthority(false); projectiles.SetAuthority(false);
                waves.Stop();
                foreach (var zombie in UnityEngine.Object.FindObjectsByType<ZombieAI>()) if (zombie.gameObject.scene == navigation.gameObject.scene) zombie.SetAuthority(false);
                foreach (var actor in players) { actor.GetComponent<PlayerController2D>().enabled = false; actor.GetComponent<LocalPlayerInput>().enabled = false; actor.GetComponent<WeaponController>().SetAuthority(false); actor.GetComponent<WeaponController>().enabled = false; actor.GetComponent<PlayerHealth>().SetAuthority(false); }
            };
        }
        public bool StartLocal(int count, Gamepad[] devices = null, bool zombies = true)
            => StartSession(count, devices, zombies, false);
        public bool StartTraining(MapTheme theme)
        {
            SelectedTheme = theme;
            return StartSession(1, null, false, true);
        }
        private bool StartSession(int count, Gamepad[] devices, bool zombies, bool training)
        {
            devices = devices ?? Gamepad.all.ToArray();
            var required = count - (UseKeyboardForFirst ? 1 : 0);
            if (count < (training ? 1 : 2) || count > 4 || devices.Length < required || devices.Take(required).Any(d => d == null || !d.added) || devices.Take(required).Distinct().Count() != required)
            { message = "Se necesitan " + required + " mandos diferentes conectados."; return false; }
            StopLocal(); IsTraining = training;
            if (training) SelectedMode = ZombieSurvival.Gameplay.MatchMode.Survival;
            Map = MapLayoutGenerator.Generate(MapSeedManager.NewSeed(), settings.width, settings.height, SelectedTheme); tilemaps.Build(Map);
            activeDevices = devices;
            ShopMarkers.Build(transform, Map, shopCatalog);
            var grid = new NavigationGrid(Map.width, Map.height, new Vector2(-Map.width / 2f, -Map.height / 2f));
            for (var y = 0; y < Map.height; y++) for (var x = 0; x < Map.width; x++) grid.Set(x, y, Map.Open(x, y));
            navigation.UseGrid(grid); projectiles.SetAuthority(true);
            menuCamera.enabled = false; menuCamera.GetComponent<AudioListener>().enabled = false;
            var layout = SplitScreenLayout.ForCount(count);
            for (var i = 0; i < count; i++)
            {
                var actor = Instantiate(playerPrefab); actor.name = "Local Player " + (i + 1);
                actor.AddComponent<PlayerUpgrades>();
                actor.GetComponent<PlayerHealth>().AllowPlayerDamage = SelectedMode == ZombieSurvival.Gameplay.MatchMode.PlayerVersusPlayer;
                actor.GetComponent<PlayerInputReader>().enabled = false; actor.GetComponent<PlayerCombat>().enabled = false;
                actor.GetComponent<Rigidbody2D>().position = new SpawnPointManager(Map).PlayerPosition(i);
                actor.GetComponent<WeaponController>().BindWorld(projectiles);
                var info = actor.AddComponent<LocalPlayerView>(); info.Configure(i + 1, training); players.Add(info);
                if (!training) match.Register((ulong)i, i + 1, info.DisplayName, actor.GetComponent<PlayerRewards>());
                else actor.GetComponent<PlayerRewards>().ResetRound();
                var obj = new GameObject("Player Camera " + (i + 1), typeof(Camera), typeof(PlayerCameraController), typeof(PlayerDirectionIndicator));
                var camera = obj.GetComponent<Camera>(); camera.rect = layout[i]; camera.orthographic = true; camera.orthographicSize = 7;
                camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = menuCamera.backgroundColor;
                obj.transform.position = new Vector3(actor.transform.position.x, actor.transform.position.y, -10);
                if (i == 0) { obj.tag = "MainCamera"; obj.AddComponent<AudioListener>(); }
                obj.GetComponent<PlayerCameraController>().Configure(actor.transform, new Rect(-Map.width / 2f, -Map.height / 2f, Map.width, Map.height));
                obj.GetComponent<PlayerDirectionIndicator>().Configure(info, () => players.Cast<IPlayerViewTarget>());
                var keyboard = UseKeyboardForFirst && i == 0;
                actor.AddComponent<LocalPlayerInput>().Configure(camera, keyboard ? null : devices[i - (UseKeyboardForFirst ? 1 : 0)], keyboard); cameras.Add(camera);
                var store = actor.AddComponent<PlayerShopUI>();
                store.Configure(camera, shopCatalog, () => Running && Result == null, () => actor.GetComponent<PlayerHealth>().IsAlive,
                    () => new SpawnPointManager(Map).ShopPositions(), () => actor.GetComponent<PlayerRewards>().Coins, () => actor.GetComponent<PlayerUpgrades>().Levels,
                    (product, replace) => store.Feedback = shop.Buy(actor, new ZombieSurvival.Gameplay.PurchaseRequest { sequence = ++purchaseSequence, round = 1, product = product, replace = replace },
                        1, Running && Result == null, true, new SpawnPointManager(Map).ShopPositions()).message,
                    keyboard ? null : devices[i - (UseKeyboardForFirst ? 1 : 0)], keyboard);
                actor.AddComponent<PlayerRespawn>().Configure(() => Running && (IsTraining || match.Phase == ZombieSurvival.Gameplay.MatchPhase.Playing),
                    () => Array.ConvertAll(Map.playerSpawns, cell => Map.World(cell)), () =>
                    {
                        actor.GetComponent<PlayerInputReader>().enabled = false; actor.GetComponent<PlayerCombat>().enabled = false;
                        actor.GetComponent<LocalPlayerInput>().enabled = true; actor.GetComponent<WeaponController>().SetAuthority(true);
                        camera.GetComponent<PlayerCameraController>().SnapToTarget();
                    });
            }
            spawner.Configure(zombiePrefabs, navigation, new SpawnPointManager(Map).ZombiePositions(), false); spawner.SetAuthority(zombies || training);
            var supplies = tilemaps.GetComponent<ZombieSurvival.Gameplay.AmmoSupplyWorld>() ?? tilemaps.gameObject.AddComponent<ZombieSurvival.Gameplay.AmmoSupplyWorld>();
            supplies.Configure(Map, true, () => Running && Result == null, () => players.ConvertAll(p => p.gameObject));
            match.SetMode(SelectedMode); if (!training) match.Begin();
            if (zombies) waves.Begin();
            if (training) (Training ?? gameObject.AddComponent<TrainingSandbox>()).Configure(this);
            return true;
        }
        public void StopLocal()
        {
            Training?.ClosePanel(); IsTraining = false;
            match?.Clear();
            waves?.Reset();
            shop?.Reset();
            spawner.Clear(); spawner.SetAuthority(false); projectiles.SetAuthority(false);
            foreach (var actor in players) if (actor != null) { actor.gameObject.SetActive(false); Destroy(actor.gameObject); }
            players.Clear();
            foreach (var camera in cameras) if (camera != null) { camera.gameObject.SetActive(false); Destroy(camera.gameObject); }
            cameras.Clear(); menuCamera.enabled = true; menuCamera.GetComponent<AudioListener>().enabled = true;
        }
        public void SetTrainingWaves(bool enabled) { if (!IsTraining) return; if (enabled) waves.Begin(); else waves.Reset(); }
        public void ClearTrainingZombies() { if (!IsTraining) return; waves.Reset(); spawner.Clear(); }
        public int SpawnTrainingZombies(int type, int count)
        {
            if (!IsTraining || !Running) return 0;
            Physics2D.SyncTransforms();
            var origin = players[0].GetComponent<Rigidbody2D>().position; var created = 0;
            // Nearby rings keep test targets visible while preserving walls and safe distance.
            for (var radius = 5; radius <= 11 && created < Mathf.Clamp(count, 1, 25); radius += 2)
                for (var step = 0; step < 32 && created < Mathf.Clamp(count, 1, 25); step++)
                {
                    var angle = step * Mathf.PI / 16; var point = origin + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                    if (spawner.TrySpawn(type, point) != null) { created++; Physics2D.SyncTransforms(); }
                }
            return created;
        }
        public void SimulateWaves(float seconds) { if (Running && (IsTraining || match.Phase == ZombieSurvival.Gameplay.MatchPhase.Playing)) waves.Tick(seconds); }
        private void Update() => SimulateWaves(Time.deltaTime);
        private void OnGUI()
        {
            if (MainMenuUI.Instance != null) return;
            if (Running && Result != null) { VictoryScreenUI.Draw(Result, StopLocal, () => StartLocal(players.Count, activeDevices)); return; }
            if (!Running)
            {
                GUILayout.BeginArea(new Rect(15, 15, 520, 240), GUI.skin.box); GUILayout.Label(L.Text("PANTALLA DIVIDIDA LOCAL"));
                SelectedTheme = (MapTheme)GUILayout.Toolbar((int)SelectedTheme, new[] { L.Text("Ciudad"), "Hospital", L.Text("Base militar") });
                selected = GUILayout.Toolbar(selected - 2, new[] { "2 jugadores", "3 jugadores", "4 jugadores" }) + 2;
                UseKeyboardForFirst = GUILayout.Toggle(UseKeyboardForFirst, "J1 con teclado y ratón (desmarcar para solo mandos)");
                GUILayout.Label(L.Message(message)); GUILayout.Label(L.Text("Mandos detectados: ") + Gamepad.all.Count);
                if (GUILayout.Button(L.Text("INICIAR"))) StartLocal(selected);
                if (GUILayout.Button(L.Text("VOLVER A RED"))) SceneManager.LoadScene("NetworkTest"); GUILayout.EndArea();
            }
            else
            {
                if (Wave.running) foreach (var camera in cameras)
                {
                    var area = camera.pixelRect; GUI.Box(new Rect(area.x + 8, Screen.height - area.yMax + 59, Mathf.Min(430, area.width - 16), 24), Wave.Label);
                }
                if (AccessibleInput.Standings) VictoryScreenUI.DrawStandings(match.Standings(), ActiveMode);
                GUILayout.BeginArea(new Rect(10, Screen.height - 42, Screen.width - 20, 38), GUI.skin.box); GUILayout.BeginHorizontal();
                if (GUILayout.Button(L.Text("Indicadores"))) foreach (var camera in cameras) { var marker = camera.GetComponent<PlayerDirectionIndicator>(); marker.ShowIndicators = !marker.ShowIndicators; }
                if (GUILayout.Button(L.Text("Distancias"))) foreach (var camera in cameras) { var marker = camera.GetComponent<PlayerDirectionIndicator>(); marker.ShowDistances = !marker.ShowDistances; }
                if (GUILayout.Button(L.Text("VOLVER AL MENÚ LOCAL"))) StopLocal(); GUILayout.EndHorizontal(); GUILayout.EndArea();
                foreach (var actor in players) if (!actor.GetComponent<LocalPlayerInput>().DeviceAvailable) GUI.Label(new Rect(10, Screen.height - 70, 500, 25), "J" + actor.Number + L.Text(": dispositivo desconectado"));
            }
        }
    }
}
