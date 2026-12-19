using UnityEditor;
using UnityEngine;
using System.IO;
using ZombieSurvival.Presentation;
namespace ZombieSurvival.Editor
{
    [InitializeOnLoad] public sealed class WorldArtImport : AssetPostprocessor
    {
        private const string Source = "Assets/Generated/Resources/WorldSceneryAtlas.png", Bounds = "Assets/Generated/Resources/WorldSceneryBounds.json";
        static WorldArtImport() => EditorApplication.delayCall += GenerateBounds;
        private void OnPostprocessTexture(Texture2D texture)
        { if (assetPath == Source) EditorApplication.delayCall += GenerateBounds; }
        [MenuItem("Tools/Zombie Survival/Refresh Scenery Alpha Bounds")]
        public static void GenerateBounds()
        {
            if (AssetDatabase.IsAssetImportWorkerProcess()) return;
            if (!File.Exists(Source)) return;
            var image = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                if (!image.LoadImage(File.ReadAllBytes(Source), false)) return;
                var pixels = image.GetPixels32();
                var data = new SceneryAtlas.RegionSet { width = image.width, height = image.height, regions = new SceneryAtlas.Region[18] };
                for (var index = 0; index < 18; index++)
                {
                    var cell = SceneryAtlas.Cell(image.width, image.height, index); var cellW = (int)cell.width; var cellH = (int)cell.height;
                    var originX = (int)cell.x; var originY = (int)cell.y;
                    var minX = cellW; var minY = cellH; var maxX = -1; var maxY = -1;
                    for (var y = 0; y < cellH; y++) for (var x = 0; x < cellW; x++)
                    {
                        if (pixels[(originY + y) * image.width + originX + x].a < 32) continue;
                        minX = Mathf.Min(minX, x); maxX = Mathf.Max(maxX, x); minY = Mathf.Min(minY, y); maxY = Mathf.Max(maxY, y);
                    }
                    if (maxX < minX || maxY < minY) throw new System.InvalidOperationException("Empty scenery atlas region " + index);
                    minX = Mathf.Max(0, minX - 2); minY = Mathf.Max(0, minY - 2); maxX = Mathf.Min(cellW - 1, maxX + 2); maxY = Mathf.Min(cellH - 1, maxY + 2);
                    data.regions[index] = new SceneryAtlas.Region { x = originX + minX, y = originY + minY, width = maxX - minX + 1, height = maxY - minY + 1 };
                }
                var json = JsonUtility.ToJson(data, true);
                if (File.Exists(Bounds) && File.ReadAllText(Bounds).Trim() == json.Trim()) return;
                File.WriteAllText(Bounds, json); AssetDatabase.ImportAsset(Bounds); SceneryAtlas.ResetCache();
            }
            finally { Object.DestroyImmediate(image); }
        }
        private void OnPreprocessTexture()
        {
            var terrain = assetPath.EndsWith("/PaintedTerrain.png");
            var modernActors = assetPath.EndsWith("/ModernActors.png");
            if (!terrain && !modernActors && !assetPath.EndsWith("/PaintedActors.png") && !assetPath.EndsWith("/WorldSceneryAtlas.png")) return;
            var texture = (TextureImporter)assetImporter; texture.textureType = TextureImporterType.Default;
            texture.alphaIsTransparency = !terrain; texture.mipmapEnabled = false; texture.isReadable = terrain || modernActors;
            texture.npotScale = TextureImporterNPOTScale.None;
            texture.filterMode = UnityEngine.FilterMode.Bilinear; texture.maxTextureSize = 4096;
            texture.textureCompression = TextureImporterCompression.Uncompressed;
        }
    }
}
