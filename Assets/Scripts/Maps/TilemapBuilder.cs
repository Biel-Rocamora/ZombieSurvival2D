using UnityEngine;
using UnityEngine.Tilemaps;
using ZombieSurvival.Presentation;
namespace ZombieSurvival.Maps
{
    [RequireComponent(typeof(Grid))]
    public sealed class TilemapBuilder : MonoBehaviour
    {
        [SerializeField] private TileBase floorTile, wallTile;
        [SerializeField] private Material spriteMaterial;
        [SerializeField] private Tilemap floors, walls;
        public Tilemap Walls => walls;
        public MapTheme CurrentTheme { get; private set; }
        public int PropCount { get; private set; }
        private GameObject scenery;
        public void Configure(TileBase floor, TileBase wall, Material material)
        { floorTile = floor; wallTile = wall; spriteMaterial = material; Initialize(); }
        private void Initialize()
        {
            if (floors == null) floors = Create("Floors", -10);
            if (walls == null)
            {
                walls = Create("Walls", 0);
                walls.gameObject.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
                var composite = walls.gameObject.AddComponent<CompositeCollider2D>(); composite.geometryType = CompositeCollider2D.GeometryType.Polygons;
                var collider = walls.gameObject.AddComponent<TilemapCollider2D>(); collider.compositeOperation = Collider2D.CompositeOperation.Merge;
            }
        }
        private Tilemap Create(string name, int order)
        {
            var obj = new GameObject(name, typeof(Tilemap), typeof(TilemapRenderer)); obj.transform.SetParent(transform, false);
            var renderer = obj.GetComponent<TilemapRenderer>(); renderer.sharedMaterial = spriteMaterial; renderer.sortingOrder = order;
            return obj.GetComponent<Tilemap>();
        }
        public void Build(MapDescription map)
        {
            MapValidator.Validate(map); Initialize();
            IllustratedArt.PrepareTiles(map.theme);
            floors.GetComponent<TilemapRenderer>().mode = TilemapRenderer.Mode.Chunk;
            walls.GetComponent<TilemapRenderer>().mode = TilemapRenderer.Mode.Chunk;
            IllustratedArt.WarmActors();
            var geometry = walls.GetComponent<CompositeCollider2D>(); geometry.generationType = CompositeCollider2D.GenerationType.Manual; geometry.useDelaunayMesh = true;
            transform.position = new Vector3(-map.width / 2f, -map.height / 2f);
            floors.ClearAllTiles(); walls.ClearAllTiles();
            var ground = new TileBase[map.floors.Length]; var solid = new TileBase[map.floors.Length];
            var library = Resources.Load<MapThemeLibrary>("MapThemes"); var visual = library != null ? library.Get(map.theme) : null;
            var zones = new int[ground.Length]; var props = new bool[ground.Length];
            foreach (var room in map.rooms) for (var y = room.y; y < room.y + room.height; y++) for (var x = room.x; x < room.x + room.width; x++) zones[y * map.width + x] = 2 + room.role;
            foreach (var prop in map.props) for (var y = 0; y < prop.height; y++) for (var x = 0; x < prop.width; x++) props[(prop.y + y) * map.width + prop.x + x] = true;
            for (var i = 0; i < ground.Length; i++)
            {
                var surface = zones[i] == 0 ? 0 : zones[i];
                if (map.theme == MapTheme.City && zones[i] == 0)
                {
                    var cx = i % map.width; var cy = i / map.width;
                    surface = MapPlacementRules.CitySurface(map, cx, cy) == 0 ? 0 : 1;
                }
                ground[i] = map.floors[i] || props[i] ? IllustratedArt.Floor(map.theme, surface, i % map.width, i / map.width) : null;
                var x = i % map.width; var y = i / map.width;
                var mask = (map.Open(x, y + 1) ? 1 : 0) | (map.Open(x + 1, y) ? 2 : 0) |
                    (map.Open(x, y - 1) ? 4 : 0) | (map.Open(x - 1, y) ? 8 : 0);
                solid[i] = map.floors[i] ? null : props[i] && visual != null ? library.propCollider : IllustratedArt.Wall(map.theme, mask);
            }
            var bounds = new BoundsInt(0, 0, 0, map.width, map.height, 1);
            floors.SetTilesBlock(bounds, ground); walls.SetTilesBlock(bounds, solid);
            walls.GetComponent<TilemapCollider2D>().ProcessTilemapChanges(); geometry.GenerateGeometry(); Physics2D.SyncTransforms();
            CurrentTheme = map.theme; PropCount = 0;
            if (scenery != null) { scenery.SetActive(false); if (Application.isPlaying) Destroy(scenery); else DestroyImmediate(scenery); }
            scenery = new GameObject("Environment props"); scenery.transform.SetParent(transform, false);
            if (map.theme == MapTheme.City)
            {
                var streets = new GameObject("Illustrated streets"); streets.transform.SetParent(scenery.transform, false);
                streets.AddComponent<CityStreetSurface>().Build(map, spriteMaterial);
            }
            if (visual != null) foreach (var prop in map.props)
            {
                var obj = new GameObject(SceneryAtlas.Name(map.theme, prop.kind), typeof(SpriteRenderer)); obj.transform.SetParent(scenery.transform, false);
                obj.transform.localPosition = new Vector3(prop.x + prop.width * 0.5f, prop.y + prop.height * 0.5f, 0);
                var renderer = obj.GetComponent<SpriteRenderer>(); renderer.sprite = IllustratedArt.Prop(map.theme, prop.kind); renderer.sharedMaterial = spriteMaterial; renderer.sortingOrder = 1;
                if (renderer.sprite != null)
                {
                    var width = prop.quarterTurns % 2 == 0 ? prop.width : prop.height;
                    var height = prop.quarterTurns % 2 == 0 ? prop.height : prop.width;
                    var scale = Mathf.Min(width / renderer.sprite.bounds.size.x, height / renderer.sprite.bounds.size.y);
                    obj.transform.localScale = new Vector3(scale, scale, 1);
                    obj.transform.localRotation = Quaternion.Euler(0, 0, prop.quarterTurns * 90);
                    renderer.flipX = prop.variant % 2 == 1 && prop.kind != 4;
                    renderer.color = prop.variant == 0 ? Color.white : prop.variant == 1 ? new Color(0.94f, 0.91f, 0.86f) : prop.variant == 2 ? new Color(0.85f, 0.89f, 0.91f) : new Color(0.91f, 0.95f, 0.89f);
                }
                PropCount++;
            }
            scenery.AddComponent<RuinedSceneDressing>().Build(map, spriteMaterial);
        }
    }
}
