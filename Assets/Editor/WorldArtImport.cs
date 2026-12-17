using UnityEditor;
namespace ZombieSurvival.Editor
{
    public sealed class WorldArtImport : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (!assetPath.EndsWith("/WorldSceneryAtlas.png")) return;
            var texture = (TextureImporter)assetImporter; texture.textureType = TextureImporterType.Default;
            texture.alphaIsTransparency = true; texture.mipmapEnabled = false; texture.isReadable = false;
            texture.filterMode = UnityEngine.FilterMode.Bilinear; texture.maxTextureSize = 4096;
            texture.textureCompression = TextureImporterCompression.Uncompressed;
        }
    }
}
