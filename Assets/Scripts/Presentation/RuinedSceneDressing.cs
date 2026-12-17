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
        private Mesh mesh;
        private Material paint;
        private Font font;
        private MapDescription map;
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
        }
        private void City()
        {
            var yellow = C(0xD6B765, 0.8f); var white = C(0xD8D6BC, 0.8f);
            var xs = new[] { map.width / 3f, map.width * 2 / 3f }; var ys = new[] { map.height / 3f, map.height * 2 / 3f };
            foreach (var x in xs)
            {
                for (var y = 3f; y < map.height - 3; y += 5) { Rect(x - 0.17f, y, 0.1f, 2.4f, yellow); Rect(x + 0.12f, y, 0.1f, 2.4f, yellow); }
                Rect(x - 3.65f, 2, 0.1f, map.height - 4, white); Rect(x + 3.65f, 2, 0.1f, map.height - 4, white);
            }
            foreach (var y in ys)
            {
                for (var x = 3f; x < map.width - 3; x += 5) { Rect(x, y - 0.17f, 2.4f, 0.1f, yellow); Rect(x, y + 0.12f, 2.4f, 0.1f, yellow); }
                Rect(2, y - 3.65f, map.width - 4, 0.1f, white); Rect(2, y + 3.65f, map.width - 4, 0.1f, white);
            }
            foreach (var x in xs) foreach (var y in ys)
            {
                Rect(x - 3.6f, y - 3.6f, 7.2f, 7.2f, C(0x30393B));
                for (var stripe = -3; stripe <= 3; stripe++)
                {
                    Rect(x + stripe * 0.9f, y - 6, 0.48f, 1.8f, white); Rect(x + stripe * 0.9f, y + 4.2f, 0.48f, 1.8f, white);
                    Rect(x - 6, y + stripe * 0.9f, 1.8f, 0.48f, white); Rect(x + 4.2f, y + stripe * 0.9f, 1.8f, 0.48f, white);
                }
                Sign(x - 1, y + 6.8f, 8, 0.8f, "EVACUACION  /  CALLE " + ((int)x % 9 + 1), C(0x214D49), C(0xE2D6AF));
            }
            foreach (var room in map.rooms)
            {
                Outline(room.x - 1.65f, room.y - 1.65f, room.width + 3.3f, room.height + 3.3f, 0.13f, C(0xB6AC8A));
                Sign(room.x + room.width / 2f, room.y + room.height - 1, Mathf.Min(8, room.width - 1), 0.75f,
                    room.role == 0 ? "MERCADO - CERRADO" : room.role == 1 ? "VIVIENDAS" : "TALLER / REFUGIO", C(0x514132), C(0xD9B371));
                // Boarded windows, alternating along the real building footprint.
                for (var x = room.x + 2; x < room.x + room.width - 2; x += 4)
                {
                    Rect(x, room.y - 0.75f, 1.8f, 0.5f, C(0x142D31)); Line(new Vector2(x, room.y - 0.7f), new Vector2(x + 1.8f, room.y - 0.25f), 0.14f, C(0xA47C4D));
                }
            }
            foreach (var prop in map.props) if (prop.kind == 0 || prop.kind == 3) Lamp(new Vector2(prop.x + prop.width * 0.5f, prop.y + 0.5f), C(0xF99D49), 3.5f);
        }
        private void Hospital()
        {
            var blue = C(0x358D9E, 0.8f); var green = C(0x58A184, 0.85f); var red = C(0xAD4C42, 0.9f);
            Rect(map.width / 2f - 3.2f, 2, 0.22f, map.height - 4, blue);
            Rect(map.width / 2f + 2.8f, 2, 0.22f, map.height - 4, green);
            foreach (var y in new[] { map.height / 3f, map.height * 2 / 3f })
            {
                Rect(2, y + 0.5f, map.width - 4, 0.2f, blue);
                Rect(2, y - 0.6f, map.width - 4, 0.2f, green);
                for (var x = 7; x < map.width - 7; x += 12)
                {
                    Arrow(new Vector2(x, y), Vector2.right, C(0xE6EBDA, 0.85f));
                    Cross(new Vector2(x + 3, y), 0.65f, red);
                }
            }
            for (var i = 0; i < map.rooms.Length; i++)
            {
                var room = map.rooms[i]; var accent = room.role == 2 ? red : room.role == 1 ? blue : green;
                Sign(room.x + room.width / 2f, room.y + room.height - 1, Mathf.Min(9, room.width - 1), 0.85f,
                    room.role == 0 ? "URGENCIAS / " + (i + 1).ToString("00") : room.role == 1 ? "QUIROFANO / UCI" : "CUARENTENA", accent, C(0xF4E9D1));
                var entrance = new Vector2(room.x + room.width / 2f, room.y - 0.5f);
                Rect(entrance.x - 1.5f, entrance.y, 3, 0.4f, accent);
                Cross(new Vector2(room.x + 1.5f, room.y + room.height - 2.5f), 1.0f, accent);
                Blood(entrance + Vector2.up * 1.5f, (uint)(i + map.seed), 0.9f);
                if (room.role == 2)
                {
                    for (var x = room.x; x < room.x + room.width; x++) Rect(x, room.y + room.height - 0.3f, 0.45f, 0.15f, C(0xD5B75F));
                    Lamp(new Vector2(room.x + 0.5f, room.y + room.height - 0.5f), C(0xF05449), 2.5f);
                }
            }
            foreach (var point in map.playerSpawns) Sign(point.x, point.y - 0.9f, 8, 0.8f, "HOSPITAL CENTRAL - ZONA ROJA", C(0x263F45), C(0xE7E1C5));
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
                Sign(room.x + room.width / 2f, room.y + room.height - 1, Mathf.Min(9, room.width - 1), 0.8f,
                    room.role == 0 ? "BARRACONES" : room.role == 1 ? "ARMERIA / SUMINISTROS" : "PUESTO DE MANDO", C(0x313D32), yellow);
                for (var x = room.x; x < room.x + room.width; x++) Rect(x, room.y - 1.2f, 0.45f, 0.35f, (x % 2 == 0) ? yellow : C(0x28322C));
            }
            for (var i = 0; i < map.playerSpawns.Length; i++)
            {
                var p = map.playerSpawns[i]; Sign(p.x, p.y + 4.5f, 9, 0.8f, "ZONA MILITAR - SECTOR " + (i + 1).ToString("00"), C(0x3E4432), yellow);
                Lamp(new Vector2(p.x - 4, p.y + 4), C(0xF5AE49), 3);
            }
            // Wheel ruts and vehicle bays provide direction in the open yard.
            for (var y = 5f; y < map.height - 5; y += 1.2f)
            { Rect(centre.x - 12, y, 0.5f, 0.6f, C(0x302E26, 0.3f)); Rect(centre.x - 9.5f, y, 0.5f, 0.6f, C(0x302E26, 0.3f)); }
        }
        private void Weathering()
        {
            for (var y = 3; y < map.height - 3; y += 3) for (var x = 3; x < map.width - 3; x += 3)
            {
                if (!map.Open(x, y)) continue;
                var hash = unchecked((uint)(x * 73856093 ^ y * 19349663 ^ map.seed));
                var point = new Vector2(x + (hash % 7) * 0.13f, y + (hash % 5) * 0.17f);
                if (hash % 4 == 0)
                {
                    var a = point; for (var segment = 0; segment < 4; segment++) { var b = a + new Vector2(0.35f + (hash % 4) * 0.08f, segment % 2 == 0 ? 0.3f : -0.15f); Line(a, b, 0.035f, C(0x171F1E, 0.6f)); a = b; }
                }
                if (hash % 7 == 0) for (var n = 0; n < 6; n++)
                {
                    var v = point + new Vector2(n % 3 * 0.18f, n / 3 * 0.22f); Disc(v, 0.18f + n % 2 * 0.07f, map.theme == MapTheme.Hospital ? C(0x5E4F47, 0.18f) : n % 2 == 0 ? C(0x43593B, 0.8f) : C(0x657044, 0.9f));
                }
                if (hash % 11 == 0) { Disc(point, 0.5f, C(0x172C2D, 0.3f)); Rect(point.x - 0.18f, point.y, 0.5f, 0.04f, C(0x99ACA2, 0.35f)); }
                if (hash % 13 == 0) Blood(point, hash, 0.45f);
                if (hash % 5 == 0) for (var n = 0; n < 3; n++) Rect(point.x + n * 0.3f, point.y + n % 2 * 0.15f, 0.16f, 0.11f, n % 2 == 0 ? C(0xAF9D7D, 0.8f) : C(0x4A4940, 0.8f));
            }
        }
        private void Blood(Vector2 point, uint seed, float size)
        {
            for (var n = 0; n < 6; n++) Disc(point + new Vector2(Mathf.Sin(n * 7 + seed % 13), Mathf.Cos(n * 3 + seed % 7)) * size * 0.6f, size * (0.13f + n % 3 * 0.11f), C(0x582B28, 0.65f));
        }
        private void Sign(float x, float y, float w, float h, string text, Color background, Color foreground)
        {
            Rect(x - w / 2, y - h / 2, w, h, background); Outline(x - w / 2, y - h / 2, w, h, 0.04f, foreground);
            var obj = new GameObject(text, typeof(TextMesh)); obj.transform.SetParent(transform, false); obj.transform.localPosition = new Vector3(x, y, 0);
            var label = obj.GetComponent<TextMesh>(); label.text = text; label.font = font; label.fontSize = 64; label.characterSize = 0.1f;
            label.anchor = TextAnchor.MiddleCenter; label.alignment = TextAlignment.Center; label.color = foreground;
            var renderer = obj.GetComponent<MeshRenderer>(); renderer.sharedMaterial = font.material; renderer.sortingOrder = -4;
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
        private void OnDestroy() { if (mesh != null) Destroy(mesh); if (paint != null) Destroy(paint); }
        private void Rect(float x, float y, float w, float h, Color color)
        { Quad(new Vector2(x, y), new Vector2(x + w, y), new Vector2(x + w, y + h), new Vector2(x, y + h), color); }
        private void Outline(float x, float y, float w, float h, float thickness, Color color)
        { Rect(x, y, w, thickness, color); Rect(x, y + h - thickness, w, thickness, color); Rect(x, y, thickness, h, color); Rect(x + w - thickness, y, thickness, h, color); }
        private void Line(Vector2 a, Vector2 b, float width, Color color)
        { var normal = new Vector2(-(b - a).y, (b - a).x).normalized * width / 2; Quad(a - normal, b - normal, b + normal, a + normal, color); }
        private void Quad(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color color)
        { var i = vertices.Count; vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d); var paintColor = QualitySettings.activeColorSpace == ColorSpace.Linear ? color.linear : color; for (var n = 0; n < 4; n++) colors.Add(paintColor); triangles.AddRange(new[] { i, i + 2, i + 1, i, i + 3, i + 2 }); MarkCount++; }
        private void Disc(Vector2 point, float radius, Color color)
        { for (var i = 0; i < 12; i++) { var a = i * Mathf.PI / 6; var b = (i + 1) * Mathf.PI / 6; Quad(point, point + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius, point + new Vector2(Mathf.Cos(b), Mathf.Sin(b)) * radius, point, color); } }
        private void Ring(Vector2 point, float radius, float width, Color color)
        { for (var i = 0; i < 48; i++) { var a = i * Mathf.PI / 24; var b = (i + 1) * Mathf.PI / 24; Line(point + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius, point + new Vector2(Mathf.Cos(b), Mathf.Sin(b)) * radius, width, color); } }
        private void Cross(Vector2 point, float size, Color color)
        { Rect(point.x - size / 2, point.y - size / 6, size, size / 3, color); Rect(point.x - size / 6, point.y - size / 2, size / 3, size, color); }
        private void Arrow(Vector2 point, Vector2 direction, Color color)
        { Line(point - direction, point + direction, 0.16f, color); Line(point + direction, point + new Vector2(-direction.y, direction.x) * 0.5f, 0.16f, color); Line(point + direction, point - new Vector2(-direction.y, direction.x) * 0.5f, 0.16f, color); }
    }
}
