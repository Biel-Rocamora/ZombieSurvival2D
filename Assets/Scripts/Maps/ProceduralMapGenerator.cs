using System;
using UnityEngine;
using UnityEngine.InputSystem;
using ZombieSurvival.Player;
using ZombieSurvival.Weapons;
using ZombieSurvival.Zombies;
namespace ZombieSurvival.Maps
{
    [DefaultExecutionOrder(-200)]
    public sealed class ProceduralMapGenerator : MonoBehaviour
    {
        [SerializeField] private MapSettings settings;
        [SerializeField] private TilemapBuilder builder;
        [SerializeField] private ZombieNavigation navigation;
        [SerializeField] private ZombieSpawner spawner;
        [SerializeField] private GameObject[] zombieTypes;
        [SerializeField] private PlayerHealth player;
        [SerializeField] private Camera view;
        [SerializeField] private SurvivalDiagnostics diagnostics;
        [SerializeField] private bool randomSeed = true;
        [SerializeField] private int fixedSeed = 12345;
        public bool HasAuthority { get; set; } = true;
        public MapDescription Current { get; private set; }
        public MapTheme Theme { get; set; }
        public void Configure(MapSettings config, TilemapBuilder tilemaps, ZombieNavigation nav, ZombieSpawner source,
            GameObject[] types, PlayerHealth actor, Camera camera, SurvivalDiagnostics diagnostic)
        { settings = config; builder = tilemaps; navigation = nav; spawner = source; zombieTypes = types; player = actor; view = camera; diagnostics = diagnostic; }
        private void Start() { if (HasAuthority) Generate(randomSeed ? MapSeedManager.NewSeed() : fixedSeed); }
        private void Update()
        {
            if (HasAuthority && Application.isFocused && Keyboard.current != null && Keyboard.current.nKey.wasPressedThisFrame) Generate(MapSeedManager.NewSeed());
        }
        public void Generate(int seed)
        {
            if (!HasAuthority) throw new InvalidOperationException("Only authority may choose a new map.");
            Apply(MapLayoutGenerator.Generate(seed, settings.width, settings.height, Theme));
        }
        public void Apply(MapDescription map)
        {
            MapValidator.Validate(map); spawner.Clear();
            var worlds = gameObject.scene.GetRootGameObjects();
            foreach (var root in worlds)
            {
                var world = root.GetComponent<ProjectileWorld>(); if (world != null) { world.SetAuthority(false); world.SetAuthority(HasAuthority); }
            }
            builder.Build(map);
            var grid = new NavigationGrid(map.width, map.height, new Vector2(-map.width / 2f, -map.height / 2f));
            for (var y = 0; y < map.height; y++) for (var x = 0; x < map.width; x++) grid.Set(x, y, map.Open(x, y));
            navigation.UseGrid(grid);
            var spawnPoints = new SpawnPointManager(map);
            var body = player.GetComponent<Rigidbody2D>(); body.position = spawnPoints.PlayerPosition(0); body.linearVelocity = Vector2.zero;
            player.ResetHealth();
            view.GetComponent<PlayerCameraController>().Configure(player.transform, new Rect(-map.width / 2f, -map.height / 2f, map.width, map.height));
            spawner.Configure(zombieTypes, navigation, spawnPoints.ZombiePositions());
            spawner.SetAuthority(HasAuthority);
            Current = map;
            if (diagnostics != null) diagnostics.ExtraInfo = MapThemeLibrary.Name(map.theme) + " | Semilla " + map.seed + " | N: nuevo mapa";
        }
    }
}
