using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using ZombieSurvival.Core;
using ZombieSurvival.Player;
using ZombieSurvival.Weapons;
using Object = UnityEngine.Object;

namespace ZombieSurvival.Editor
{
    [InitializeOnLoad]
    public static class PhaseThreeValidation
    {
        private static bool running;
        [MenuItem("Tools/Zombie Survival/Validate Phase 3")]
        public static async void Validate()
        {
            if (running) return;
            if (EditorApplication.isPlaying) { await RunWithReport(); return; }
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            SessionState.SetBool("ZombieSurvival.WeaponValidation", true);
            EditorApplication.EnterPlaymode();
        }
        static PhaseThreeValidation()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.EnteredPlayMode ||
                    !SessionState.GetBool("ZombieSurvival.WeaponValidation", false)) return;
                SessionState.EraseBool("ZombieSurvival.WeaponValidation");
                EditorApplication.delayCall += async () =>
                {
                    try { await RunWithReport(); }
                    finally { EditorApplication.ExitPlaymode(); }
                };
            };
        }
        private static async Task RunWithReport()
        {
            running = true;
            var report = new StringBuilder();
            var errors = 0;
            Application.LogCallback capture = (message, stack, type) =>
            {
                report.AppendLine(type + ": " + message);
                if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) errors++;
            };
            Application.logMessageReceived += capture;
            try
            {
                ValidateCatalog();
                Cases();
                await SceneSmokeTest();
                Require(errors == 0, "Unity logged runtime errors during validation");
                report.AppendLine("PHASE 3 VERIFICATION PASSED");
            }
            catch (Exception exception)
            {
                report.AppendLine("PHASE 3 VERIFICATION FAILED: " + exception);
                Debug.LogException(exception);
            }
            finally
            {
                Application.logMessageReceived -= capture;
                Directory.CreateDirectory("Temp");
                File.WriteAllText("Temp/phase3-results.txt", report.ToString());
                running = false;
            }
        }
        private static void ValidateCatalog()
        {
            var ids = new[] { "M1911", "DesertEagle", "MP5", "Shotgun", "AK47", "M4A1", "Sniper" };
            var damage = new[] { 25, 60, 20, 15, 35, 30, 120 };
            var magazine = new[] { 12, 7, 30, 8, 30, 30, 5 };
            var rpm = new[] { 300, 180, 800, 75, 600, 750, 50 };
            var price = new[] { 0, 1500, 2000, 2500, 3000, 3500, 5000 };
            for (var i = 0; i < ids.Length; i++)
            {
                var data = Load(ids[i]);
                Require(data.damage == damage[i] && data.magazineSize == magazine[i] &&
                    Mathf.Approximately(data.roundsPerMinute, rpm[i]) && data.price == price[i], "Catalog mismatch: " + ids[i]);
                Require(data.shotSound != null && data.reloadSound != null, "Missing audio: " + ids[i]);
            }
            Require(Load("Shotgun").pellets == 8, "Shotgun pellet count");
            Debug.Log("PASS: seven weapon data assets match master table and have audio");
        }
        private static void Cases()
        {
            Check("ammo bounds, partial reload, no early refill and reserve cap", test =>
            {
                var state = test.Controller.Inventory.Current;
                for (var i = 0; i < 7; i++) Require(state.ConsumeRound(), "Consume round");
                Require(state.BeginReload(), "Reload starts");
                state.Tick(test.Pistol.reloadSeconds / 2);
                Require(state.Magazine == 5 && state.Reserve == 60, "Reload refilled early");
                Require(!state.ConsumeRound(), "Fired while reloading");
                state.Tick(test.Pistol.reloadSeconds);
                Require(state.Magazine == 12 && state.Reserve == 53, "Reload transfer mismatch");
                for (var i = 0; i < 100; i++) state.ConsumeRound();
                Require(state.Magazine == 0 && !state.ConsumeRound(), "Negative/extra ammo");
                Require(state.AddReserve(-10) == 0, "Negative pickup");
                state.AddReserve(int.MaxValue);
                Require(state.Reserve == test.Pistol.maxReserve, "Reserve exceeded cap");
            });
            Check("cadence, empty magazine and reload rejects fire", test =>
            {
                Require(test.Controller.TryFire(), "First shot rejected");
                Require(!test.Controller.TryFire(), "Cadence bypass");
                test.Controller.Simulate(0.2f);
                Require(test.Controller.TryFire(), "300 RPM timing");
                Require(test.Controller.TryReload(), "Reload rejected");
                test.Controller.Simulate(0.3f);
                Require(!test.Controller.TryFire(), "Reload allowed fire");
                test.Controller.Inventory.Current.CancelReload();
                while (test.Controller.Inventory.Current.ConsumeRound()) { }
                Require(!test.Controller.TryFire(), "Empty magazine allowed fire");
            });
            Check("switch cancels reload, preserves ammo and global cooldown", test =>
            {
                Require(test.Controller.TryFire(), "Shot");
                Require(test.Controller.TryReload(), "Reload");
                var pistol = test.Controller.Inventory.Current;
                test.Controller.Inventory.Select(WeaponSlot.Knife);
                Require(!pistol.IsReloading && pistol.Magazine == 11, "Switch/refill bug");
                test.Controller.Inventory.Select(WeaponSlot.Secondary);
                Require(!test.Controller.TryFire(), "Switch reset cadence");
                Require(!test.Controller.Inventory.Select(WeaponSlot.Primary), "Empty slot selected");
                test.Controller.Simulate(0.2f);
                Require(test.Controller.TryFire() && pistol.Magazine == 10, "Ammo not preserved");
            });
            Check("shotgun eight projectiles, one shell, 120 total damage", test =>
            {
                var shotgun = test.Clone("Shotgun");
                test.Controller.Inventory.Grant(shotgun);
                var target = test.Target(new Vector2(0, 3), new Vector2(10, 0.5f));
                Require(test.Controller.TryFire(), "Shotgun rejected");
                Require(test.World.SpawnedCount == 8 && test.Controller.Inventory.Current.Magazine == 7, "Pellet/ammo count");
                Require(test.World.Projectiles.Select(p => p.Direction).Distinct().Count() > 1, "No spread");
                test.World.Simulate(0.3f);
                Require(target.DamageReceived == 120 && target.HitCount == 8, "Shotgun total damage");
            });
            Check("fast projectile hits once and ignores shooter", test =>
            {
                test.Pistol.projectileSpeed = 200;
                var target = test.Target(new Vector2(0, 3), new Vector2(2, 0.1f));
                test.Controller.TryFire(); test.World.Simulate(0.2f); test.World.Simulate(0.2f);
                Require(target.DamageReceived == 25 && target.HitCount == 1, "Tunneling or duplicate damage");
            });
            Check("wall blocks bullet even when visual muzzle is beyond it", test =>
            {
                var target = test.Target(new Vector2(0, 3), Vector2.one);
                test.Wall(new Vector2(0, 0.5f), new Vector2(3, 0.1f));
                test.Controller.TryFire(); test.World.Simulate(0.5f);
                Require(target.HitCount == 0, "Shot through wall");
            });
            Check("friendly players receive no bullet damage", test =>
            {
                var friendly = test.Target(new Vector2(0, 1), Vector2.one, true);
                var enemy = test.Target(new Vector2(0, 3), Vector2.one);
                test.Controller.TryFire(); test.World.Simulate(0.5f);
                Require(friendly.HitCount == 0 && enemy.DamageReceived == 25, "Friendly-fire filtering");
            });
            Check("range expiry and projectile pool reuse", test =>
            {
                var target = test.Target(new Vector2(0, 30), Vector2.one);
                for (var i = 0; i < 6; i++)
                {
                    Require(test.Controller.TryFire(), "Shot rejected");
                    test.World.Simulate(1); test.Controller.Simulate(1);
                }
                Require(target.HitCount == 0 && test.World.PoolSize == 1, "Range or pool reuse");
            });
            Check("melee hits front once per target and ignores rear/friendly", test =>
            {
                var front = test.Target(new Vector2(0, 1), new Vector2(0.5f, 0.5f));
                var child = new GameObject("Second hitbox", typeof(BoxCollider2D));
                child.transform.SetParent(front.transform, false);
                child.GetComponent<BoxCollider2D>().size = Vector2.one * 0.25f;
                var rear = test.Target(new Vector2(0, -1), Vector2.one * 0.5f);
                var friendly = test.Target(new Vector2(0.7f, 0.8f), Vector2.one * 0.3f, true);
                Physics2D.SyncTransforms();
                Require(test.Controller.TryMelee(), "Melee rejected");
                Require(front.DamageReceived == 40 && front.HitCount == 1 && rear.HitCount == 0 && friendly.HitCount == 0, "Melee filtering");
                Require(!test.Controller.TryMelee(), "Melee cooldown bypass");
            });
            Check("melee cannot reach through wall", test =>
            {
                var target = test.Target(new Vector2(0, 1), Vector2.one * 0.5f);
                test.Wall(new Vector2(0, 0.5f), new Vector2(3, 0.1f));
                test.Controller.TryMelee();
                Require(target.HitCount == 0, "Melee through wall");
            });
            Check("cosmetic client projectiles cannot apply damage", test =>
            {
                var target = test.Target(new Vector2(0, 3), Vector2.one);
                test.World.SetAuthority(false);
                Require(!test.World.Spawn(test.Controller.gameObject, test.Pistol, Vector2.zero, Vector2.up), "Non-authority gameplay spawn");
                Require(test.World.SpawnCosmetic(test.Controller.gameObject, test.Pistol, Vector2.zero, Vector2.up), "Cosmetic spawn rejected");
                test.World.Simulate(0.5f);
                Require(target.DamageReceived == 0 && target.HitCount == 0, "Cosmetic projectile applied damage");
            });
            Check("authority gate rejects actions and cancels in-flight damage", test =>
            {
                var target = test.Target(new Vector2(0, 3), Vector2.one);
                Require(test.Controller.TryFire(), "Shot");
                test.Controller.SetAuthority(false);
                Require(!test.Controller.TryFire() && !test.Controller.TryReload() && !test.Controller.TryMelee(), "Non-authority action");
                test.World.SetAuthority(false); test.World.Simulate(1);
                Require(target.HitCount == 0 && !test.World.Projectiles.Any(p => p.InFlight), "Non-authority projectile");
            });
        }
        private static async Task SceneSmokeTest()
        {
            var operation = SceneManager.LoadSceneAsync(CompleteProjectGenerator.Root + "/Scenes/WeaponsTest.unity");
            await Until(() => operation.isDone, 10);
            await Wait(0.1f);
            var player = Object.FindAnyObjectByType<PlayerCombat>();
            Require(player != null && player.isActiveAndEnabled, "Combat player did not start");
            var reader = player.GetComponent<PlayerInputReader>();
            Require(reader != null && reader.isActiveAndEnabled, "Movement reader did not start");
            Require(GameManager.Instance != null && GameManager.Instance.State.Current == GameState.Playing, "Bootstrap state");
            reader.enabled = false; player.enabled = false;
            var controller = player.GetComponent<WeaponController>();
            Require(controller.Inventory.Current.Data.displayName == "M1911", "Starting weapon");
            var target = Object.FindObjectsByType<PracticeTarget>()
                .OrderBy(t => Vector2.Distance(t.transform.position, player.transform.position)).First();
            var startHealth = target.Health;
            // The real pointer may have aimed elsewhere during scene startup.
            player.GetComponent<Rigidbody2D>().rotation = 0;
            Require(controller.TryFire(), "Live scene shot rejected");
            await Wait(0.3f);
            Require(target.Health == startHealth - 25 && controller.Inventory.Current.Magazine == 11,
                "Live projectile integration: health=" + target.Health + " ammo=" + controller.Inventory.Current.Magazine);
            Require(controller.TryReload(), "Live reload rejected");
            await Wait(1.7f);
            Require(controller.Inventory.Current.Magazine == 12 && controller.Inventory.Current.Reserve == 59, "Live reload completion");
            var camera = Camera.main;
            Require(camera != null && camera.orthographic && camera.GetComponent<PlayerCameraController>() != null, "Camera missing");
            player.GetComponent<Rigidbody2D>().position = new Vector2(14, 10);
            await Wait(0.7f);
            var viewport = camera.WorldToViewportPoint(player.transform.position);
            Require(viewport.x >= 0 && viewport.x <= 1 && viewport.y >= 0 && viewport.y <= 1, "Camera lost player");
            var halfWidth = camera.orthographicSize * camera.aspect;
            if (halfWidth < 16) Require(Mathf.Abs(camera.transform.position.x) + halfWidth <= 16.02f, "Camera horizontal bounds");
            Require(Mathf.Abs(camera.transform.position.y) + camera.orthographicSize <= 12.02f, "Camera vertical bounds");
            Debug.Log("PASS: WeaponsTest bootstrap, input component lifecycle, live projectile/reload and camera tracking/bounds");
        }
        private static async Task Wait(float seconds)
        {
            var end = Time.realtimeSinceStartup + seconds;
            await Until(() => Time.realtimeSinceStartup >= end, seconds + 5);
        }
        private static async Task Until(Func<bool> ready, float timeout)
        {
            var end = Time.realtimeSinceStartup + timeout;
            while (!ready())
            {
                Require(EditorApplication.isPlaying && Time.realtimeSinceStartup < end, "Validation interrupted or timed out");
                await Task.Yield();
            }
        }
        private static WeaponData Load(string id)
        {
            var data = AssetDatabase.LoadAssetAtPath<WeaponData>(CompleteProjectGenerator.Root + "/Data/Weapons/" + id + ".asset");
            Require(data != null, "Run the project generator first: missing " + id);
            return data;
        }
        private static void Check(string name, Action<TestWorld> check)
        {
            using (var test = new TestWorld()) { check(test); Debug.Log("PASS: " + name); }
        }
        private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
        private sealed class TestWorld : IDisposable
        {
            private readonly Scene scene;
            private readonly System.Collections.Generic.List<WeaponData> clones = new System.Collections.Generic.List<WeaponData>();
            public readonly WeaponController Controller;
            public readonly ProjectileWorld World;
            public readonly WeaponData Pistol;
            public TestWorld()
            {
                scene = SceneManager.CreateScene("Weapons validation " + Guid.NewGuid(), new CreateSceneParameters(LocalPhysicsMode.Physics2D));
                World = New("Projectiles").AddComponent<ProjectileWorld>();
                var shooter = New("Shooter");
                shooter.AddComponent<CircleCollider2D>().radius = 0.35f;
                var inventory = shooter.AddComponent<WeaponInventory>();
                Pistol = Clone("M1911"); Pistol.spreadDegrees = Pistol.recoilDegrees = 0;
                inventory.Configure(null, Pistol, Clone("Knife"));
                Controller = shooter.AddComponent<WeaponController>();
                Controller.BindWorld(World);
            }
            public WeaponData Clone(string id)
            {
                var data = Object.Instantiate(Load(id)); clones.Add(data); return data;
            }
            private GameObject New(string name)
            {
                var obj = new GameObject(name); SceneManager.MoveGameObjectToScene(obj, scene); return obj;
            }
            public PracticeTarget Target(Vector2 position, Vector2 size, bool friendly = false)
            {
                var obj = New("Dummy"); obj.transform.position = position;
                obj.AddComponent<BoxCollider2D>().size = size;
                var target = obj.AddComponent<PracticeTarget>(); target.Configure(500, friendly);
                Physics2D.SyncTransforms(); return target;
            }
            public void Wall(Vector2 position, Vector2 size)
            {
                var obj = New("Wall"); obj.transform.position = position; obj.AddComponent<BoxCollider2D>().size = size;
                Physics2D.SyncTransforms();
            }
            public void Dispose()
            {
                SceneManager.UnloadSceneAsync(scene);
                foreach (var data in clones) Object.DestroyImmediate(data);
            }
        }
    }
}
