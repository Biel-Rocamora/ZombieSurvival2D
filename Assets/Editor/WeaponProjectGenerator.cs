using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using ZombieSurvival.Core;
using ZombieSurvival.Player;
using ZombieSurvival.Weapons;
using Object = UnityEngine.Object;

namespace ZombieSurvival.Editor
{
    public static class WeaponProjectGenerator
    {
        private const string Root = CompleteProjectGenerator.Root;
        public static void Generate(GameObject basePlayer, GameObject wall, Sprite sprite, Material material, GameSettings settings)
        {
            Directory.CreateDirectory(Root + "/Data/Weapons");
            Directory.CreateDirectory(Root + "/Audio");
            AssetDatabase.Refresh();
            var catalog = CreateCatalog();
            var knife = CreateWeapon("Knife", "Cuchillo", WeaponSlot.Knife, 40, 1, 120, 0, 1, false, 0, 7);
            var projectile = CreatePrefab("WeaponProjectile", obj =>
            {
                var renderer = obj.AddComponent<SpriteRenderer>();
                renderer.sprite = sprite;
                renderer.sharedMaterial = material;
                renderer.sortingOrder = 5;
                obj.transform.localScale = new Vector3(0.07f, 0.22f, 1);
                obj.AddComponent<WeaponProjectile>();
            });
            var target = CreatePrefab("PracticeTarget", obj =>
            {
                var renderer = obj.AddComponent<SpriteRenderer>();
                renderer.sprite = sprite;
                renderer.sharedMaterial = material;
                renderer.color = new Color(1, 0.45f, 0.2f);
                renderer.sortingOrder = 1;
                obj.AddComponent<BoxCollider2D>();
                obj.AddComponent<PracticeTarget>();
            });
            var combatPlayer = CreateCombatPlayer(basePlayer, catalog[0], knife, sprite, material);
            var combatInventory = new SerializedObject(combatPlayer.GetComponent<WeaponInventory>());
            if (combatPlayer.GetComponent<PlayerCombat>() == null || combatPlayer.GetComponent<WeaponController>() == null ||
                combatInventory.FindProperty("initialSecondary").objectReferenceValue == null ||
                combatInventory.FindProperty("knife").objectReferenceValue == null ||
                projectile.GetComponent<WeaponProjectile>() == null || target.GetComponent<PracticeTarget>() == null)
                throw new InvalidOperationException("Preserved weapon prefab has missing components/references; review manually.");
            CreateRange(combatPlayer, wall, projectile.GetComponent<WeaponProjectile>(), target, catalog, sprite, material, settings);
            var scenes = EditorBuildSettings.scenes.ToList();
            var path = Root + "/Scenes/WeaponsTest.unity";
            if (scenes.All(s => s.path != path)) scenes.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        private static WeaponData[] CreateCatalog() => new[]
        {
            CreateWeapon("M1911", "M1911", WeaponSlot.Secondary, 25, 12, 300, 0, 1, false, 2, 0),
            CreateWeapon("DesertEagle", "Desert Eagle", WeaponSlot.Secondary, 60, 7, 180, 1500, 1, false, 2.5f, 1),
            CreateWeapon("MP5", "MP5", WeaponSlot.Primary, 20, 30, 800, 2000, 1, true, 4, 2),
            CreateWeapon("Shotgun", "Escopeta", WeaponSlot.Primary, 15, 8, 75, 2500, 8, false, 24, 3),
            CreateWeapon("AK47", "AK-47", WeaponSlot.Primary, 35, 30, 600, 3000, 1, true, 4, 4),
            CreateWeapon("M4A1", "M4A1", WeaponSlot.Primary, 30, 30, 750, 3500, 1, true, 2.5f, 5),
            CreateWeapon("Sniper", "Francotirador", WeaponSlot.Primary, 120, 5, 50, 5000, 1, false, 0, 6)
        };
        private static WeaponData CreateWeapon(string id, string name, WeaponSlot slot, int damage, int magazine,
            float rpm, int price, int pellets, bool automatic, float spread, int index)
        {
            var path = Root + "/Data/Weapons/" + id + ".asset";
            var data = AssetDatabase.LoadAssetAtPath<WeaponData>(path);
            if (data != null) return data;
            RequireNew(path);
            data = ScriptableObject.CreateInstance<WeaponData>();
            data.displayName = name;
            data.slot = slot;
            data.damage = damage;
            data.magazineSize = magazine;
            data.roundsPerMinute = rpm;
            data.price = price;
            data.pellets = pellets;
            data.automatic = automatic;
            data.spreadDegrees = spread;
            data.recoilDegrees = index == 6 ? 6 : index == 3 ? 5 : 2;
            data.initialReserve = magazine * 5;
            data.maxReserve = magazine * 10;
            data.reloadSeconds = index == 3 ? 2.8f : index == 6 ? 2.5f : 1.5f;
            data.projectileSpeed = index == 6 ? 65 : 35;
            data.range = index == 3 ? 12 : index == 6 ? 35 : 22;
            data.color = Color.HSVToRGB(index / 10f, 0.35f, 1);
            data.shotSound = CreateSound(id + "_Shot", 120 + index * 63, 0.09f + index * 0.015f, index + 10);
            data.reloadSound = CreateSound(id + "_Reload", 650 + index * 25, 0.16f, index + 40);
            AssetDatabase.CreateAsset(data, path);
            return data;
        }
        private static AudioClip CreateSound(string id, float frequency, float seconds, int seed)
        {
            var path = Root + "/Audio/" + id + ".wav";
            if (!File.Exists(path))
            {
                const int rate = 22050;
                var count = Mathf.RoundToInt(rate * seconds);
                var random = new System.Random(seed);
                using (var file = new BinaryWriter(File.Create(path)))
                {
                    file.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); file.Write(36 + count * 2);
                    file.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt ")); file.Write(16);
                    file.Write((short)1); file.Write((short)1); file.Write(rate); file.Write(rate * 2);
                    file.Write((short)2); file.Write((short)16);
                    file.Write(System.Text.Encoding.ASCII.GetBytes("data")); file.Write(count * 2);
                    for (var i = 0; i < count; i++)
                    {
                        var time = i / (float)rate;
                        var envelope = Mathf.Exp(-time / seconds * 7);
                        var sample = (Mathf.Sin(time * frequency * 2 * Mathf.PI) * 0.4f +
                            ((float)random.NextDouble() * 2 - 1) * 0.6f) * envelope * 0.45f;
                        file.Write((short)(sample * short.MaxValue));
                    }
                }
                AssetDatabase.ImportAsset(path);
            }
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (clip == null) throw new InvalidOperationException("Invalid existing audio preserved: " + path);
            return clip;
        }
        internal static GameObject CreatePrefab(string name, Action<GameObject> build)
        {
            var path = Root + "/Prefabs/" + name + ".prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;
            RequireNew(path);
            var preview = EditorSceneManager.NewPreviewScene();
            try
            {
                var obj = new GameObject(name);
                UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(obj, preview);
                build(obj);
                return PrefabUtility.SaveAsPrefabAsset(obj, path);
            }
            finally { EditorSceneManager.ClosePreviewScene(preview); }
        }
        private static GameObject CreateCombatPlayer(GameObject basePlayer, WeaponData pistol, WeaponData knife, Sprite sprite, Material material)
        {
            var path = Root + "/Prefabs/CombatPlayer.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;
            RequireNew(path);
            var preview = EditorSceneManager.NewPreviewScene();
            try
            {
                var obj = (GameObject)PrefabUtility.InstantiatePrefab(basePlayer, preview);
                obj.name = "CombatPlayer";
                obj.AddComponent<WeaponInventory>().Configure(null, pistol, knife);
                var gun = new GameObject("Weapon visual", typeof(SpriteRenderer));
                gun.transform.SetParent(obj.transform, false);
                gun.transform.localPosition = new Vector3(0.18f, 0.35f);
                gun.transform.localScale = new Vector3(0.12f, 0.5f, 1);
                var renderer = gun.GetComponent<SpriteRenderer>();
                renderer.sprite = sprite; renderer.sharedMaterial = material; renderer.sortingOrder = 3;
                var flash = new GameObject("Muzzle flash", typeof(SpriteRenderer));
                flash.transform.SetParent(obj.transform, false);
                flash.transform.localPosition = new Vector3(0.18f, 0.75f);
                flash.transform.localScale = new Vector3(0.22f, 0.22f, 1);
                var muzzle = flash.GetComponent<SpriteRenderer>();
                muzzle.sprite = sprite; muzzle.sharedMaterial = material; muzzle.sortingOrder = 4; muzzle.enabled = false;
                obj.AddComponent<AudioSource>().playOnAwake = false;
                obj.AddComponent<WeaponEffects>().Configure(gun.transform, muzzle);
                obj.AddComponent<WeaponController>();
                obj.AddComponent<PlayerCombat>();
                return PrefabUtility.SaveAsPrefabAsset(obj, path);
            }
            finally { EditorSceneManager.ClosePreviewScene(preview); }
        }
        private static void CreateRange(GameObject playerPrefab, GameObject wall, WeaponProjectile projectile, GameObject targetPrefab,
            WeaponData[] catalog, Sprite sprite, Material material, GameSettings settings)
        {
            var path = Root + "/Scenes/WeaponsTest.unity";
            if (File.Exists(path)) { Debug.Log("Preserved existing scene: " + path); return; }
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var bootstrap = new GameObject("Bootstrap").AddComponent<GameBootstrap>();
            bootstrap.settings = settings; bootstrap.loadTestScene = false;
            var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera"; cameraObject.transform.position = new Vector3(0, -3, -10);
            var view = cameraObject.GetComponent<Camera>();
            view.orthographic = true; view.orthographicSize = 7; view.backgroundColor = settings.backgroundColor;
            view.clearFlags = CameraClearFlags.SolidColor;
            var world = new GameObject("Projectile World").AddComponent<ProjectileWorld>();
            world.Configure(projectile, sprite, material);
            var player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            player.transform.position = new Vector3(0, -4);
            player.GetComponent<PlayerInputReader>().Configure(view);
            player.GetComponent<WeaponController>().BindWorld(world);
            cameraObject.AddComponent<PlayerCameraController>().Configure(player.transform, new Rect(-16, -12, 32, 24));
            var floor = new GameObject("Range floor", typeof(SpriteRenderer));
            floor.transform.localScale = new Vector3(32, 24, 1);
            var floorRenderer = floor.GetComponent<SpriteRenderer>();
            floorRenderer.sprite = sprite; floorRenderer.sharedMaterial = material;
            floorRenderer.color = new Color(0.188f, 0.204f, 0.247f); floorRenderer.sortingOrder = -10;
            Wall(wall, new Vector2(0, 12.5f), new Vector2(34, 1));
            Wall(wall, new Vector2(0, -12.5f), new Vector2(34, 1));
            Wall(wall, new Vector2(-16.5f, 0), new Vector2(1, 24));
            Wall(wall, new Vector2(16.5f, 0), new Vector2(1, 24));
            Wall(wall, new Vector2(4, 2), new Vector2(0.2f, 5));
            var positions = new[] { new Vector2(0, 3), new Vector2(-5, 2), new Vector2(6, 2), new Vector2(0, -1) };
            var targets = new PracticeTarget[positions.Length];
            for (var i = 0; i < positions.Length; i++)
            {
                var obj = (GameObject)PrefabUtility.InstantiatePrefab(targetPrefab);
                obj.name = "Practice Target " + (i + 1); obj.transform.position = positions[i];
                targets[i] = obj.GetComponent<PracticeTarget>();
            }
            new GameObject("Range diagnostics").AddComponent<WeaponRangeDiagnostics>()
                .Configure(player.GetComponent<WeaponController>(), catalog, targets);
            EditorSceneManager.SaveScene(scene, path);
            Debug.Log("Created WeaponsTest. Phase 2 scenes and player prefab preserved.");
        }
        private static void Wall(GameObject prefab, Vector2 position, Vector2 size)
        {
            var obj = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            obj.transform.position = position; obj.transform.localScale = size;
        }
        private static void RequireNew(string path)
        {
            if (File.Exists(path)) throw new InvalidOperationException("Incompatible existing asset preserved: " + path);
        }
    }
}
