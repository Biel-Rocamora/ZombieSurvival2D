using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using ZombieSurvival.Presentation;
namespace ZombieSurvival.Editor
{
    public static class PresentationProjectGenerator
    {
        private const string Root = CompleteProjectGenerator.Root + "/Presentation";
        public static void Generate()
        {
            Directory.CreateDirectory(Root + "/Audio"); Directory.CreateDirectory(Root + "/Sprites"); AssetDatabase.Refresh();
            var path = CompleteProjectGenerator.Root + "/Resources/PresentationLibrary.asset";
            if (AssetDatabase.LoadAssetAtPath<PresentationLibrary>(path) == null)
            {
                var library = ScriptableObject.CreateInstance<PresentationLibrary>(); library.sounds = Enum.GetValues(typeof(Cue)).Cast<Cue>().Select(c => Audio(c.ToString(), (int)c, false)).ToArray();
                library.menuMusic = Audio("MenuMusic", 0, true); library.combatMusic = Audio("CombatMusic", 1, true);
                library.playerFrames = Frames(false); library.zombieFrames = Frames(true);
                library.particle = Sprite("Particle", (x, y) => x >= 4 && x < 28 && y >= 4 && y < 28 ? Color.white : Color.clear);
                library.glow = Sprite("Glow", (x, y) => new Color(1, 1, 1, Mathf.Pow(Mathf.Clamp01(1 - Vector2.Distance(new Vector2(x, y), new Vector2(15.5f, 15.5f)) / 16), 2)));
                library.material = AssetDatabase.LoadAssetAtPath<Material>(CompleteProjectGenerator.Root + "/Materials/BaseSprite.mat");
                AssetDatabase.CreateAsset(library, path);
            }
            var repaired = false;
            foreach (var image in Directory.GetFiles(Root + "/Sprites", "*.png"))
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(image);
                if (importer.spriteImportMode == SpriteImportMode.Single) continue;
                importer.spriteImportMode = SpriteImportMode.Single; importer.SaveAndReimport(); repaired = true;
            }
            if (repaired)
            {
                var library = AssetDatabase.LoadAssetAtPath<PresentationLibrary>(path); library.playerFrames = Frames(false); library.zombieFrames = Frames(true);
                library.particle = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Sprites/Particle.png"); library.glow = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/Sprites/Glow.png"); EditorUtility.SetDirty(library);
            }
            foreach (var name in new[] { "Player", "CombatPlayer", "SurvivalPlayer", "ZombieNormal", "ZombieRunner", "ZombieTank", "ZombieToxic", "ZombieExplosive", "ZombieBoss" })
            {
                var prefabPath = CompleteProjectGenerator.Root + "/Prefabs/" + name + ".prefab"; var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                if (prefab == null || prefab.GetComponent<ActorPresentation>() != null) continue;
                var contents = PrefabUtility.LoadPrefabContents(prefabPath);
                try { contents.AddComponent<ActorPresentation>(); PrefabUtility.SaveAsPrefabAsset(contents, prefabPath); }
                finally { PrefabUtility.UnloadPrefabContents(contents); }
            }
            AssetDatabase.SaveAssets();
            var preview = CompleteProjectGenerator.Root + "/Scenes/PresentationTest.unity";
            if (!File.Exists(preview))
            {
                var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(CompleteProjectGenerator.Root + "/Scenes/EnvironmentTest.unity");
                new GameObject("Presentation preview").AddComponent<PresentationPreviewControls>(); UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene, preview);
            }
            SurvivalProjectGenerator.Register("PresentationTest");
        }
        private static Sprite[] Frames(bool zombie)
        {
            return Enum.GetValues(typeof(ActorPose)).Cast<ActorPose>().SelectMany(p => Enumerable.Range(0, 2).Select(frame => Sprite((zombie ? "Zombie" : "Player") + p + frame, (x, y) => Pixel(x, y, p, frame, zombie)))).ToArray();
        }
        private static Color Pixel(int x, int y, ActorPose pose, int frame, bool zombie)
        {
            var c = Color.clear; var moving = pose == ActorPose.Walk || pose == ActorPose.Run || pose == ActorPose.Dodge;
            var offset = moving ? (frame == 0 ? -2 : 2) : frame;
            bool Rect(int a, int b, int w, int h) => x >= a && x < a + w && y >= b && y < b + h;
            if (pose == ActorPose.Dodge) return Rect(5 + frame, 8, 21, 12) ? Color.white : Rect(11 + frame, 20, 10, 7) ? new Color(0.9f, 0.78f, 0.64f) : Color.clear;
            if (pose == ActorPose.Dead) return Rect(5, 10 + frame, 22, 8) ? (x < 11 ? new Color(0.85f, 0.7f, 0.58f) : Color.white) : Color.clear;
            if (Rect(8, 3 + offset, 6, 9) || Rect(18, 3 - offset, 6, 9)) c = new Color(0.2f, 0.24f, 0.3f);
            if (Rect(7, 10, 18, 13)) c = zombie ? new Color(0.72f, 0.82f, 0.65f) : Color.white;
            if (Rect(13, 11, 6, 10)) c = new Color(0.34f, 0.4f, 0.47f);
            var aim = pose == ActorPose.Aim || pose == ActorPose.Fire; var reach = pose == ActorPose.Fire ? 3 : 0;
            if (Rect(4, aim ? 18 + reach : 11 + offset, 4, aim ? 9 : 8) || Rect(24, pose == ActorPose.Reload ? 18 : aim ? 18 : 11 - offset, 4, aim ? 9 : 8)) c = new Color(0.88f, 0.78f, 0.64f);
            if (Rect(10, 20 + frame % 2, 12, 9)) c = zombie ? new Color(0.72f, 0.85f, 0.65f) : new Color(0.92f, 0.79f, 0.65f);
            if (Rect(10, 26 + frame % 2, 12, 4)) c = new Color(0.17f, 0.2f, 0.27f);
            if (zombie && (Rect(11, 22, 2, 2) || Rect(19, 22, 2, 2))) c = new Color(1, 0.15f, 0.12f);
            if (pose == ActorPose.Hurt && c.a > 0 && (x + y + frame) % 4 == 0) c = Color.white;
            if (pose == ActorPose.Spawn && c.a > 0) c.a = frame == 0 ? 0.45f : 0.8f;
            return c;
        }
        private static Sprite Sprite(string name, Func<int, int, Color> pixel)
        {
            var path = Root + "/Sprites/" + name + ".png";
            if (!File.Exists(path))
            {
                var texture = new Texture2D(32, 32); var pixels = new Color[1024];
                for (var y = 0; y < 32; y++) for (var x = 0; x < 32; x++) pixels[y * 32 + x] = pixel(x, y);
                texture.SetPixels(pixels); texture.Apply(); File.WriteAllBytes(path, texture.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(texture); AssetDatabase.ImportAsset(path);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path); importer.textureType = TextureImporterType.Sprite; importer.spriteImportMode = SpriteImportMode.Single; importer.spritePixelsPerUnit = 32; importer.filterMode = FilterMode.Point; importer.mipmapEnabled = false; importer.textureCompression = TextureImporterCompression.Uncompressed; importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
        private static AudioClip Audio(string name, int kind, bool music)
        {
            var path = Root + "/Audio/" + name + ".wav";
            if (!File.Exists(path))
            {
                const int rate = 22050; var seconds = music ? 8f : kind == (int)Cue.Explosion ? 1.1f : kind == (int)Cue.Growl ? 0.65f : kind == (int)Cue.Reload ? 0.6f : kind == (int)Cue.Victory || kind == (int)Cue.Defeat ? 0.9f : 0.23f;
                var count = (int)(rate * seconds); var random = new System.Random(1400 + kind); var notes = new[] { 110f, 130.81f, 164.81f, 146.83f, 110f, 164.81f, 196f, 130.81f };
                using (var stream = File.Create(path)) using (var writer = new BinaryWriter(stream))
                {
                    writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); writer.Write(36 + count * 2); writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt ")); writer.Write(16); writer.Write((short)1); writer.Write((short)1); writer.Write(rate); writer.Write(rate * 2); writer.Write((short)2); writer.Write((short)16); writer.Write(System.Text.Encoding.ASCII.GetBytes("data")); writer.Write(count * 2);
                    for (var i = 0; i < count; i++)
                    {
                        var t = (double)i / rate; var noise = random.NextDouble() * 2 - 1; double sample;
                        if (music)
                        {
                            var beat = (int)(t * 2); var part = t % 0.5; var note = notes[beat % notes.Length];
                            sample = Math.Sin(t * note * Math.PI * 2) * 0.16 + Math.Sin(t * note * 4 * Math.PI) * Math.Exp(-part * 8) * 0.12;
                            if (kind == 1) sample += Math.Sin(2 * Math.PI * (55 * part + 20 * (1 - Math.Exp(-part * 25)))) * Math.Exp(-part * 20) * 0.38 + noise * Math.Exp(-(t % 0.25) * 80) * 0.13;
                            sample *= Math.Min(1, Math.Min(t * 40, (seconds - t) * 40));
                        }
                        else
                        {
                            var frequency = kind == (int)Cue.Growl ? 65 : kind == (int)Cue.Explosion ? 38 : 180 + kind * 67;
                            var envelope = Math.Sin(Math.PI * Math.Min(1, t / seconds)) * Math.Exp(-t * (kind == (int)Cue.Explosion ? 3 : 10));
                            sample = (Math.Sin(2 * Math.PI * (frequency * t + (kind % 2 == 0 ? 160 : -60) * t * t)) * 0.6 + noise * (kind <= 5 || kind == (int)Cue.Impact ? 0.65 : 0.08)) * envelope * 0.7;
                            if (kind == (int)Cue.Victory || kind == (int)Cue.Defeat) sample = Math.Sin(2 * Math.PI * (kind == (int)Cue.Victory ? 330 + (int)(t * 4) * 110 : 330 - (int)(t * 4) * 60) * t) * Math.Sin(Math.PI * t / seconds) * 0.4;
                        }
                        writer.Write((short)(Math.Max(-0.95, Math.Min(0.95, sample)) * short.MaxValue));
                    }
                }
                AssetDatabase.ImportAsset(path); var importer = (AudioImporter)AssetImporter.GetAtPath(path); importer.forceToMono = true;
                var settings = importer.defaultSampleSettings; settings.preloadAudioData = true; settings.loadType = AudioClipLoadType.DecompressOnLoad; settings.compressionFormat = AudioCompressionFormat.PCM; importer.defaultSampleSettings = settings; importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }
    }
}
