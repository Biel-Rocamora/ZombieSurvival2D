using UnityEngine;
using UnityEngine.Tilemaps;
namespace ZombieSurvival.Maps
{
    [RequireComponent(typeof(Grid))]
    public sealed class TilemapBuilder : MonoBehaviour
    {
        [SerializeField] private TileBase floorTile, wallTile;
        [SerializeField] private Material spriteMaterial;
        [SerializeField] private Tilemap floors, walls;
        public Tilemap Walls => walls;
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
            transform.position = new Vector3(-map.width / 2f, -map.height / 2f);
            floors.ClearAllTiles(); walls.ClearAllTiles();
            var ground = new TileBase[map.floors.Length]; var solid = new TileBase[map.floors.Length];
            for (var i = 0; i < ground.Length; i++) { ground[i] = map.floors[i] ? floorTile : null; solid[i] = map.floors[i] ? null : wallTile; }
            var bounds = new BoundsInt(0, 0, 0, map.width, map.height, 1);
            floors.SetTilesBlock(bounds, ground); walls.SetTilesBlock(bounds, solid);
            walls.GetComponent<TilemapCollider2D>().ProcessTilemapChanges(); Physics2D.SyncTransforms();
        }
    }
}
