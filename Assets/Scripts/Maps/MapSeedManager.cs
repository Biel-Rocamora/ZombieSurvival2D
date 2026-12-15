using System;
using UnityEngine;
namespace ZombieSurvival.Maps
{
    public static class MapSeedManager
    {
        public static int NewSeed() => Guid.NewGuid().GetHashCode();
        public static MapDescription Reconstruct(int seed, int width, int height, string expectedHash, string correctionJson = null, MapTheme theme = MapTheme.City)
        {
            var generated = MapLayoutGenerator.Generate(seed, width, height, theme);
            if (generated.Checksum() == expectedHash) return generated;
            if (string.IsNullOrEmpty(correctionJson) || correctionJson.Length > 2 * 1024 * 1024)
                throw new InvalidOperationException("Map checksum mismatch; authoritative description required.");
            var corrected = JsonUtility.FromJson<MapDescription>(correctionJson); MapValidator.Validate(corrected);
            if (corrected.theme != theme || corrected.seed != seed || corrected.width != width || corrected.height != height || corrected.Checksum() != expectedHash)
                throw new InvalidOperationException("Invalid authoritative map correction.");
            return corrected;
        }
    }
}
