using System.Collections.Generic;
using UnityEngine;
using ZombieSurvival.Maps;
namespace ZombieSurvival.Presentation
{
    // Deterministic scenery, entirely cosmetic. One shared mesh for ground marks.
    public sealed class RuinedSceneDressing : MonoBehaviour
    {
        private readonly List<Vector3> vertices = new List<Vector3>();
        private readonly List<int> triangles = new List<int>();
        private readonly List<Color> colors = new List<Color>();
        private readonly List<SpriteRenderer> lamps = new List<SpriteRenderer>();
        private readonly List<Mesh> signMeshes = new List<Mesh>();
        private readonly List<MeshRenderer> signPanels = new List<MeshRenderer>();
        public readonly List<Rect> SignBounds = new List<Rect>();
        public readonly List<Rect> CrossingBounds = new List<Rect>();
        private Mesh mesh;
        private Material paint;
        private Font font;
        private MapDescription map;
        private bool clipWeather;
        private int weatherZone;
        public int MarkCount { get; private set; }
        private static Color C(uint value, float alpha = 1) { var c = IllustratedArt.Hex(value); c.a = alpha; return c; }
        public void Build(MapDescription description, Material material)
        {
            map = description; font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (map.theme == MapTheme.City) City(); else if (map.theme == MapTheme.Hospital) Hospital(); else Military();
            Weathering();
            var obj = new GameObject("Batched road markings, damage and vegetation", typeof(MeshFilter), typeof(MeshRenderer)); obj.transform.SetParent(transform, false);
            mesh = new Mesh { name = map.theme + " ground storytelling", hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild };
            if (vertices.Count > 65535) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(vertices); mesh.SetTriangles(triangles, 0); mesh.SetColors(colors);
            mesh.SetUVs(0, new List<Vector2>(new Vector2[vertices.Count])); mesh.RecalculateBounds(); mesh.UploadMeshData(true);
            obj.GetComponent<MeshFilter>().sharedMesh = mesh;
            paint = new Material(material) { name = "Scenery paint", mainTexture = Texture2D.whiteTexture, hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild };
            var renderer = obj.GetComponent<MeshRenderer>(); renderer.sharedMaterial = paint; renderer.sortingOrder = -6;
            foreach (var panel in signPanels) panel.sharedMaterial = paint;
        }
        private void City()
        {
            var yellow = C(0xD6B765, 0.72f); var white = C(0xD8D6BC, 0.68f);
            var xs = new[] { map.width / 3 + 0.5f, map.width * 2 / 3 + 0.5f }; var ys = new[] { map.height / 3 + 0.5f, map.height * 2 / 3 + 0.5f };
            var hx = MapPlacementRules.RoadHalf(map.width); var hy = MapPlacementRules.RoadHalf(map.height);
            foreach (var x in xs)
            {
                for (var y = 2f; y < map.height - 2; y += 0.5f)
                {
                    if (NearRoadJunction(y + 0.25f, ys, hy + 2.3f)) continue;
                    if ((y - 2) % 5 < 2.5f) { RoadPaint(x - 0.17f, y, 0.1f, 0.5f, yellow); RoadPaint(x + 0.12f, y, 0.1f, 0.5f, yellow); }
                }
            }
            foreach (var y in ys)
            {
                for (var x = 2f; x < map.width - 2; x += 0.5f)
                {
                    if (!NearRoadJunction(x + 0.25f, xs, hx + 2.3f) && (x - 2) % 5 < 2.5f)
                    { RoadPaint(x, y - 0.17f, 0.5f, 0.1f, yellow); RoadPaint(x, y + 0.12f, 0.5f, 0.1f, yellow); }
                }
            }
            foreach (var x in xs) foreach (var y in ys)
            {
                Crossing(new Rect(x - hx - 0.2f, y - hy - 2.1f, hx * 2 + 0.4f, 1.25f), true, white);
                Crossing(new Rect(x - hx - 0.2f, y + hy + 0.85f, hx * 2 + 0.4f, 1.25f), true, white);
                Crossing(new Rect(x - hx - 2.1f, y - hy - 0.2f, 1.25f, hy * 2 + 0.4f), false, white);
                Crossing(new Rect(x + hx + 0.85f, y - hy - 0.2f, 1.25f, hy * 2 + 0.4f), false, white);
                foreach (var side in new[] { -1, 1 })
                {
                    StreetDrain(new Vector2(x + side * (hx + 0.18f), y - hy - 3.1f), true);
                    StreetDrain(new Vector2(x - hx - 3.1f, y + side * (hy + 0.18f)), false);
                }
                // Street plates belong to the pavement, not the centre of an intersection.
                PavementSign(x + hx + 3.2f, y + hy + 1.35f, "CALLE " + (System.Array.IndexOf(ys, y) + 1).ToString("00"));
            }
            foreach (var room in map.rooms)
            {
                RoomSign(room,
                    room.role == 0 ? "MERCADO - CERRADO" : room.role == 1 ? "VIVIENDAS" : "CARGA / APARCAMIENTO", C(0x514132), C(0xD9B371));
                if (room.role == 2)
                {
                    for (var x = room.x + 1; x < room.x + room.width - 2; x += 3)
                    { Rect(x, room.y + 1, 0.08f, Mathf.Min(4, room.height - 2), C(0xB8B8A0, 0.6f)); }
                    continue;
                }
                // Boarded windows, alternating along the real building footprint.
                for (var x = room.x + 2; x < room.x + room.width - 2; x += 4)
                {
                    Rect(x, room.y - 0.75f, 1.8f, 0.5f, C(0x142D31)); Line(new Vector2(x, room.y - 0.7f), new Vector2(x + 1.8f, room.y - 0.25f), 0.14f, C(0xA47C4D));
                }
            }
            foreach (var prop in map.props)
            {
                if (prop.kind == 4)
                {
                    Rect(prop.x - 0.6f, prop.y - 0.35f, prop.width + 1.2f, 0.08f, yellow);
                    Rect(prop.x - 0.6f, prop.y - 1.2f, 0.08f, 0.85f, yellow); Rect(prop.x + prop.width + 0.5f, prop.y - 1.2f, 0.08f, 0.85f, yellow);
                }
                if (prop.kind == 0 && prop.variant == 0 && lamps.Count < 1) Lamp(new Vector2(prop.x + prop.width * 0.5f, prop.y + 0.5f), C(0xF99D49), 1.7f);
            }
        }
        private void Hospital()
        {
            var blue = C(0x358D9E, 0.8f); var green = C(0x58A184, 0.85f); var red = C(0xAD4C42, 0.9f);
            CorridorStripe(map.width / 2 + 0.5f - 3.2f, 2, 0.22f, map.height - 4, blue);
            CorridorStripe(map.width / 2 + 0.5f + 2.8f, 2, 0.22f, map.height - 4, green);
            foreach (var y in new[] { map.height / 3 + 0.5f, map.height * 2 / 3 + 0.5f })
            {
                CorridorStripe(2, y + 0.5f, map.width - 4, 0.2f, blue);
                CorridorStripe(2, y - 0.6f, map.width - 4, 0.2f, green);
                for (var x = 7; x < map.width - 7; x += 12)
                {
                    if (GroundClear(new Rect(x - 1.1f, y - 0.5f, 2.2f, 1), true)) Arrow(new Vector2(x, y), Vector2.right, C(0xE6EBDA, 0.85f));
                    if (GroundClear(new Rect(x + 2.6f, y - 0.4f, 0.8f, 0.8f), true)) Cross(new Vector2(x + 3, y), 0.65f, red);
                }
            }
            for (var i = 0; i < map.rooms.Length; i++)
            {
                var room = map.rooms[i]; var accent = room.role == 2 ? red : room.role == 1 ? blue : green;
                RoomSign(room,
                    room.role == 0 ? "URGENCIAS / " + (i + 1).ToString("00") : room.role == 1 ? "QUIROFANO / UCI" : "DIAGNOSTICO / AISLAMIENTO", accent, C(0xF4E9D1));
                var entrance = new Vector2(room.x - 1 + (room.width + 2) / 2 + 0.5f, room.y - 0.5f);
                Rect(entrance.x - 1.5f, entrance.y, 3, 0.4f, accent);
                Cross(new Vector2(room.x + 1.5f, room.y + room.height - 2.5f), 1.0f, accent);
                Blood(entrance + Vector2.up * 1.5f, (uint)(i + map.seed), 0.9f);
                if (room.role == 2)
                {
                    for (var x = room.x; x < room.x + room.width; x++) Rect(x, room.y + room.height - 0.3f, 0.45f, 0.15f, C(0xD5B75F));
                    Lamp(new Vector2(room.x + 0.5f, room.y + room.height - 0.5f), C(0xF05449), 2.5f);
                }
            }
        }
        private void Military()
        {
            var centre = new Vector2(map.width / 2f, map.height / 2f); var yellow = C(0xD5BB70, 0.85f);
            Rect(centre.x - 9, centre.y - 9, 18, 18, C(0x4C5753, 0.75f));
            Ring(centre, 7.2f, 0.18f, yellow);
            Rect(centre.x - 2.0f, centre.y - 3, 0.65f, 6, yellow); Rect(centre.x + 1.35f, centre.y - 3, 0.65f, 6, yellow); Rect(centre.x - 2, centre.y - 0.3f, 4, 0.6f, yellow);
            for (var x = 2; x < map.width - 2; x += 3)
            {
                Rect(x, 1.3f, 0.15f, 1, C(0xADB398)); Rect(x, map.height - 2.3f, 0.15f, 1, C(0xADB398));
            }
            for (var y = 2; y < map.height - 2; y += 3)
            {
                Rect(1.3f, y, 1, 0.15f, C(0xADB398)); Rect(map.width - 2.3f, y, 1, 0.15f, C(0xADB398));
            }
            Outline(1.6f, 1.6f, map.width - 3.2f, map.height - 3.2f, 0.1f, C(0xB6BBA6));
            foreach (var room in map.rooms)
            {
                RoomSign(room,
                    room.role == 0 ? "BARRACONES" : room.role == 1 ? "ARMERIA / SUMINISTROS" : "PUESTO DE MANDO", C(0x313D32), yellow);
                for (var x = room.x; x < room.x + room.width; x++) Rect(x, room.y - 1.2f, 0.45f, 0.35f, (x % 2 == 0) ? yellow : C(0x28322C));
            }
            for (var i = 0; i < map.playerSpawns.Length; i++)
            {
                var p = map.playerSpawns[i];
                Lamp(new Vector2(p.x - 4, p.y + 4), C(0xF5AE49), 3);
            }
            // Wheel ruts and vehicle bays provide direction in the open yard.
            for (var y = 5f; y < map.height - 5; y += 1.2f)
            { Rect(centre.x - 12, y, 0.5f, 0.6f, C(0x302E26, 0.3f)); Rect(centre.x - 9.5f, y, 0.5f, 0.6f, C(0x302E26, 0.3f)); }
        }
        private void Weathering()
        {
            clipWeather = true;
            for (var y = 3; y < map.height - 3; y += 4) for (var x = 3; x < map.width - 3; x += 4)
            {
                if (!map.Open(x, y)) continue;
                var hash = unchecked((uint)(x * 73856093 ^ y * 19349663 ^ map.seed));
                var point = new Vector2(x + ((hash >> 3) % 17) * 0.09f, y + ((hash >> 9) % 13) * 0.11f);
                weatherZone = Zone(point); var edge = NearEdge(x, y);
                if (map.theme == MapTheme.Military && Mathf.Abs(point.x - map.width / 2f) < 9 && Mathf.Abs(point.y - map.height / 2f) < 9) continue;
                var vertical = map.theme == MapTheme.City ? Mathf.Min(Mathf.Abs(x - map.width / 3), Mathf.Abs(x - map.width * 2 / 3)) <= MapPlacementRules.RoadHalf(map.width) : hash % 2 == 0;
                var along = vertical ? Vector2.up : Vector2.right; var across = new Vector2(-along.y, along.x);
                if (hash % 5 == 0)
                {
                    var a = point;
                    for (var segment = 0; segment < 3; segment++)
                    { var b = a + along * (0.32f + ((hash >> segment) % 4) * 0.13f) + across * (segment % 2 == 0 ? 0.17f : -0.24f); Line(a, b, 0.025f, C(0x202723, 0.38f)); a = b; }
                }
                if (hash % 11 == 0)
                {
                    if (map.theme == MapTheme.City && weatherZone == 0)
                        Patch(point, along * (1.3f + hash % 3 * 0.3f), across * 0.7f, hash, C(0x1B2528, 0.16f));
                    else if (map.theme == MapTheme.Hospital)
                        Line(point - along * 0.3f, point + along * 1.2f, 0.11f, C(0x545F59, 0.10f));
                    else Patch(point, along * 1.4f, across * 0.36f, hash, C(0x625744, 0.14f));
                }
                var vegetation = map.theme == MapTheme.City ? weatherZone == 1 && edge : map.theme == MapTheme.Military && edge;
                if (vegetation && hash % 3 == 0)
                    for (var n = 0; n < 5; n++)
                    { var root = point + across * n * 0.1f; Line(root, root + along * (0.13f + n % 3 * 0.1f) + across * (n % 2 == 0 ? 0.1f : -0.12f), 0.035f, C(0x686E47, 0.58f)); }
                if (edge && hash % 3 == 0)
                    for (var n = 0; n < 3; n++)
                    { var p = point + along * n * 0.28f; Patch(p, along * 0.19f, across * 0.12f, hash + (uint)n, C(0x9B8F77, 0.48f)); }
                if (edge && hash % 19 == 0) Blood(point, hash, 0.36f);
            }
            foreach (var prop in map.props)
            {
                if (!(map.theme == MapTheme.City && (prop.kind == 0 || prop.kind == 1) || map.theme == MapTheme.Military && (prop.kind == 0 || prop.kind == 4))) continue;
                var horizontal = prop.quarterTurns % 2 != 0; var along = horizontal ? Vector2.right : Vector2.up; var across = new Vector2(-along.y, along.x);
                var rear = new Vector2(prop.x + prop.width / 2f, prop.y + prop.height / 2f) - along * ((horizontal ? prop.width : prop.height) / 2f + 0.35f);
                weatherZone = Zone(rear);
                foreach (var side in new[] { -0.55f, 0.55f })
                    for (var n = 0; n < 4; n++) Line(rear + across * side - along * n * 0.43f, rear + across * side - along * (n * 0.43f + 0.30f), 0.09f, C(0x202321, 0.22f));
            }
            clipWeather = false;
        }
        private void Blood(Vector2 point, uint seed, float size)
        {
            var previous = clipWeather; var zone = weatherZone; clipWeather = true; weatherZone = Zone(point);
            var along = seed % 2 == 0 ? Vector2.up : Vector2.right; var across = new Vector2(-along.y, along.x);
            for (var n = 0; n < 4; n++) Patch(point + along * n * size * 0.38f + across * (n % 2 == 0 ? 0.08f : -0.12f), along * size * (0.5f + n * 0.07f), across * size * 0.20f, seed + (uint)n, C(0x653F35, 0.38f));
            clipWeather = previous; weatherZone = zone;
        }
        private int Zone(Vector2 point)
        {
            var x = Mathf.FloorToInt(point.x); var y = Mathf.FloorToInt(point.y);
            if (map.theme == MapTheme.City) return MapPlacementRules.CitySurface(map, x, y);
            foreach (var room in map.rooms) if (room.Contains(x, y)) return room.role + 2; return 0;
        }
        private bool NearEdge(int x, int y)
        { var zone = Zone(new Vector2(x, y)); foreach (var offset in new[] { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left }) if (!map.Open(x + offset.x, y + offset.y) || Zone(new Vector2(x + offset.x, y + offset.y)) != zone) return true; return x < 5 || y < 5 || x > map.width - 6 || y > map.height - 6; }
        private void Patch(Vector2 point, Vector2 length, Vector2 width, uint seed, Color color)
        {
            // Unequal, elongated chipped edges; no circular pool or repeated disc cluster.
            var outline = new[] { new Vector2(-0.54f, -0.25f), new Vector2(-0.28f, -0.47f), new Vector2(0.40f, -0.35f), new Vector2(0.58f, 0.11f), new Vector2(0.21f, 0.38f), new Vector2(-0.43f, 0.29f) };
            for (var i = 0; i < outline.Length; i++)
            {
                var a = outline[i]; var b = outline[(i + 1) % outline.Length];
                var jitter = 0.82f + ((seed >> (i * 3)) % 7) * 0.04f;
                Quad(point, point + length * a.x * jitter + width * a.y, point + length * b.x + width * b.y * jitter, point, color);
            }
        }
        private static bool NearRoadJunction(float value, float[] centres, float reach)
        { foreach (var centre in centres) if (Mathf.Abs(value - centre) <= reach) return true; return false; }
        private void RoadPaint(float x, float y, float width, float height, Color color)
        {
            // Sparse chips expose the asphalt. World coordinates keep wear deterministic.
            for (var py = y; py < y + height - 0.001f; py += 0.13f)
                for (var px = x; px < x + width - 0.001f; px += 0.13f)
                {
                    var hash = unchecked((uint)(Mathf.FloorToInt(px * 41) * 73856093 ^ Mathf.FloorToInt(py * 41) * 19349663 ^ map.seed));
                    if (hash % 23 == 0) continue;
                    var tint = color; tint.a *= 0.67f + hash % 11 * 0.03f;
                    Rect(px, py, Mathf.Min(0.13f, x + width - px), Mathf.Min(0.13f, y + height - py), tint);
                }
        }
        private void StreetDrain(Vector2 point, bool vertical)
        {
            var along = vertical ? Vector2.up : Vector2.right;
            var across = new Vector2(-along.y, along.x);
            var bounds = new Rect(point.x - (vertical ? 0.18f : 0.5f), point.y - (vertical ? 0.5f : 0.18f), vertical ? 0.36f : 1, vertical ? 1 : 0.36f);
            if (!GroundClear(bounds)) return;
            Rect(bounds.x, bounds.y, bounds.width, bounds.height, C(0x252E2E));
            for (var n = -3; n <= 3; n++)
                Line(point + along * n * 0.12f - across * 0.14f, point + along * n * 0.12f + across * 0.14f, 0.045f, C(0x758080));
        }
        private void Crossing(Rect bounds, bool verticalTraffic, Color color)
        {
            CrossingBounds.Add(bounds);
            var span = verticalTraffic ? bounds.width : bounds.height;
            var count = Mathf.Max(3, Mathf.FloorToInt(span / 0.9f));
            var spacing = span / count; var stripe = spacing * 0.58f;
            for (var i = 0; i < count; i++)
                if (verticalTraffic) RoadPaint(bounds.x + (i + 0.5f) * spacing - stripe / 2, bounds.y, stripe, bounds.height, color);
                else RoadPaint(bounds.x, bounds.y + (i + 0.5f) * spacing - stripe / 2, bounds.width, stripe, color);
        }
        private bool GroundClear(Rect bounds, bool corridorOnly = false)
        {
            if (bounds.xMin < 1 || bounds.yMin < 1 || bounds.xMax > map.width - 1 || bounds.yMax > map.height - 1) return false;
            for (var y = Mathf.FloorToInt(bounds.yMin); y <= Mathf.FloorToInt(bounds.yMax - 0.001f); y++)
                for (var x = Mathf.FloorToInt(bounds.xMin); x <= Mathf.FloorToInt(bounds.xMax - 0.001f); x++)
                {
                    if (!map.Open(x, y)) return false;
                    if (corridorOnly) foreach (var room in map.rooms) if (room.Contains(x, y)) return false;
                }
            foreach (var prop in map.props) if (bounds.Overlaps(new Rect(prop.x - 0.15f, prop.y - 0.15f, prop.width + 0.3f, prop.height + 0.3f))) return false;
            return true;
        }
        private void CorridorStripe(float x, float y, float width, float height, Color color)
        {
            var vertical = height > width; var length = vertical ? height : width;
            for (var along = 0f; along < length; along += 0.5f)
            {
                var segment = new Rect(x + (vertical ? 0 : along), y + (vertical ? along : 0), vertical ? width : Mathf.Min(0.5f, length - along), vertical ? Mathf.Min(0.5f, length - along) : height);
                if (GroundClear(segment, true)) Rect(segment.x, segment.y, segment.width, segment.height, color);
            }
        }
        private void PavementSign(float x, float y, string text)
        {
            foreach (var offset in new[] { 0f, 5.2f, -5.2f })
            {
                var bounds = new Rect(x + offset - 2.4f, y - 0.32f, 4.8f, 0.64f);
                if (!GroundClear(bounds)) continue;
                var pavement = true;
                for (var py = Mathf.FloorToInt(bounds.yMin); py <= Mathf.FloorToInt(bounds.yMax); py++)
                    for (var px = Mathf.FloorToInt(bounds.xMin); px <= Mathf.FloorToInt(bounds.xMax); px++) if (MapPlacementRules.CitySurface(map, px, py) != 1) pavement = false;
                if (!pavement) continue;
                var clear = true;
                foreach (var cell in map.shopCells) if (bounds.Overlaps(new Rect(cell.x - 0.5f, cell.y - 0.5f, 2, 2))) clear = false;
                foreach (var cell in map.playerSpawns) if (bounds.Overlaps(new Rect(cell.x - 0.5f, cell.y - 0.5f, 2, 2))) clear = false;
                if (!clear) continue;
                Sign(bounds.center.x, bounds.center.y, bounds.width, bounds.height, text, C(0x214D49), C(0xE2D6AF)); return;
            }
        }
        private void RoomSign(MapRoom room, string text, Color background, Color foreground)
        {
            if (map.theme == MapTheme.City && room.role == 2)
            {
                var bounds = new Rect(room.x + 0.3f, room.y + room.height - 1.0f, Mathf.Min(8, room.width - 0.6f), 0.64f);
                if (GroundClear(bounds)) Sign(bounds.center.x, bounds.center.y, bounds.width, bounds.height, text, background, foreground);
                return;
            }
            // Use an actual uninterrupted wall run. Never cover the central doorway.
            var best = new Rect();
            foreach (var y in new[] { room.y + room.height, room.y - 1 })
            {
                var start = -1;
                for (var x = room.x - 1; x <= room.x + room.width + 1; x++)
                {
                    var solid = x <= room.x + room.width && !map.Open(x, y);
                    if (solid && start < 0) start = x;
                    if (solid || start < 0) continue;
                    if (x - start > best.width) best = new Rect(start, y, x - start, 1);
                    start = -1;
                }
            }
            if (best.width < 1.5f) return;
            Sign(best.center.x, best.center.y, Mathf.Min(9, best.width - 0.25f), 0.66f, text, background, foreground);
        }
        private void Sign(float x, float y, float w, float h, string text, Color background, Color foreground)
        {
            SignBounds.Add(new Rect(x - w / 2, y - h / 2, w, h));
            var panel = new GameObject("Mounted sign panel", typeof(MeshFilter), typeof(MeshRenderer)); panel.transform.SetParent(transform, false);
            var panelMesh = new Mesh { name = "Sign panel", hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild };
            panelMesh.vertices = new[] { new Vector3(x - w / 2, y - h / 2), new Vector3(x + w / 2, y - h / 2), new Vector3(x + w / 2, y + h / 2), new Vector3(x - w / 2, y + h / 2) };
            panelMesh.triangles = new[] { 0, 2, 1, 0, 3, 2 }; panelMesh.uv = new Vector2[4];
            var tint = QualitySettings.activeColorSpace == ColorSpace.Linear ? background.linear : background;
            panelMesh.colors = new[] { tint, tint, tint, tint }; panelMesh.RecalculateBounds();
            panel.GetComponent<MeshFilter>().sharedMesh = panelMesh; var panelRenderer = panel.GetComponent<MeshRenderer>(); panelRenderer.sortingOrder = 2;
            signMeshes.Add(panelMesh); signPanels.Add(panelRenderer);
            var obj = new GameObject(text, typeof(TextMesh)); obj.transform.SetParent(transform, false); obj.transform.localPosition = new Vector3(x, y, 0);
            var label = obj.GetComponent<TextMesh>(); label.text = text; label.font = font; label.fontSize = 64; label.characterSize = 0.1f;
            label.anchor = TextAnchor.MiddleCenter; label.alignment = TextAlignment.Center; label.color = foreground;
            var renderer = obj.GetComponent<MeshRenderer>(); renderer.sharedMaterial = font.material; renderer.sortingOrder = 3;
            var bounds = renderer.bounds.size; if (bounds.x > 0 && bounds.y > 0) obj.transform.localScale = Vector3.one * Mathf.Min(w * 0.9f / bounds.x, h * 0.68f / bounds.y);
        }
        private void Lamp(Vector2 point, Color color, float size)
        {
            if (lamps.Count >= 12) return;
            var library = Resources.Load<PresentationLibrary>("PresentationLibrary"); if (library == null || library.glow == null) return;
            var obj = new GameObject("Atmosphere glow", typeof(SpriteRenderer)); obj.transform.SetParent(transform, false); obj.transform.localPosition = point; obj.transform.localScale = Vector3.one * size;
            var renderer = obj.GetComponent<SpriteRenderer>(); renderer.sprite = library.glow; renderer.sharedMaterial = library.material; renderer.sortingOrder = -3; color.a = 0.55f; renderer.color = color; lamps.Add(renderer);
        }
        private void Update()
        {
            var reduced = UI.SettingsUI.Data?.reducedEffects == true;
            for (var i = 0; i < lamps.Count; i++) { var color = lamps[i].color; color.a = reduced ? 0.5f : 0.42f + Mathf.Sin(Time.time * 2.4f + i * 3) * 0.13f; lamps[i].color = color; }
        }
        private void OnDestroy() { Release(mesh); foreach (var sign in signMeshes) Release(sign); Release(paint); }
        private static void Release(Object resource)
        { if (resource != null) { if (Application.isPlaying) Destroy(resource); else DestroyImmediate(resource); } }
        private void Rect(float x, float y, float w, float h, Color color)
        { Quad(new Vector2(x, y), new Vector2(x + w, y), new Vector2(x + w, y + h), new Vector2(x, y + h), color); }
        private void Outline(float x, float y, float w, float h, float thickness, Color color)
        { Rect(x, y, w, thickness, color); Rect(x, y + h - thickness, w, thickness, color); Rect(x, y, thickness, h, color); Rect(x + w - thickness, y, thickness, h, color); }
        private void Line(Vector2 a, Vector2 b, float width, Color color)
        { var normal = new Vector2(-(b - a).y, (b - a).x).normalized * width / 2; Quad(a - normal, b - normal, b + normal, a + normal, color); }
        private void Quad(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color color)
        {
            if (clipWeather)
            {
                var minX = Mathf.FloorToInt(Mathf.Min(a.x, b.x, c.x, d.x)); var maxX = Mathf.FloorToInt(Mathf.Max(a.x, b.x, c.x, d.x));
                var minY = Mathf.FloorToInt(Mathf.Min(a.y, b.y, c.y, d.y)); var maxY = Mathf.FloorToInt(Mathf.Max(a.y, b.y, c.y, d.y));
                for (var y = minY; y <= maxY; y++) for (var x = minX; x <= maxX; x++) if (!map.Open(x, y) || Zone(new Vector2(x, y)) != weatherZone) return;
            }
            var i = vertices.Count; vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d); var paintColor = QualitySettings.activeColorSpace == ColorSpace.Linear ? color.linear : color; for (var n = 0; n < 4; n++) colors.Add(paintColor); triangles.AddRange(new[] { i, i + 2, i + 1, i, i + 3, i + 2 }); MarkCount++;
        }
        private void Ring(Vector2 point, float radius, float width, Color color)
        { for (var i = 0; i < 48; i++) { var a = i * Mathf.PI / 24; var b = (i + 1) * Mathf.PI / 24; Line(point + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius, point + new Vector2(Mathf.Cos(b), Mathf.Sin(b)) * radius, width, color); } }
        private void Cross(Vector2 point, float size, Color color)
        { Rect(point.x - size / 2, point.y - size / 6, size, size / 3, color); Rect(point.x - size / 6, point.y - size / 2, size / 3, size, color); }
        private void Arrow(Vector2 point, Vector2 direction, Color color)
        { Line(point - direction, point + direction, 0.16f, color); Line(point + direction, point + new Vector2(-direction.y, direction.x) * 0.5f, 0.16f, color); Line(point + direction, point - new Vector2(-direction.y, direction.x) * 0.5f, 0.16f, color); }
    }
}
