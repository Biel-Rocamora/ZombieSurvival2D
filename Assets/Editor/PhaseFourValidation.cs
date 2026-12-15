using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using ZombieSurvival.Player;
using ZombieSurvival.Weapons;
using ZombieSurvival.Zombies;
using Object = UnityEngine.Object;
namespace ZombieSurvival.Editor
{
    [InitializeOnLoad]
    public static class PhaseFourValidation
    {
        [MenuItem("Tools/Zombie Survival/Validate Phase 4")]
        public static async void Validate()
        {
            if (EditorApplication.isPlaying) { await Run(); return; }
            SessionState.SetBool("ZombieSurvival.Phase4", true); EditorApplication.EnterPlaymode();
        }
        static PhaseFourValidation()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("ZombieSurvival.Phase4", false)) return;
                SessionState.EraseBool("ZombieSurvival.Phase4");
                EditorApplication.delayCall += async () => { try { await Run(); } finally { EditorApplication.ExitPlaymode(); } };
            };
        }
        private static async Task Run()
        {
            var report = new StringBuilder(); var errors = 0;
            Application.LogCallback capture = (message, stack, type) => { report.AppendLine(type + ": " + message); if (type == LogType.Error || type == LogType.Exception) errors++; };
            Application.logMessageReceived += capture;
            try
            {
                var ids = new[] { "Normal", "Runner", "Tank", "Toxic", "Explosive", "Boss" };
                var hp = new[] { 100, 70, 400, 120, 80, 1500 }; var speed = new[] { 2.5f, 4.5f, 1.5f, 2.2f, 3f, 2f };
                var damage = new[] { 10, 8, 25, 8, 35, 35 }; var reward = new[] { 100, 125, 300, 175, 200, 1000 };
                for (var i = 0; i < ids.Length; i++)
                {
                    var data = Data(ids[i]); Require(data.health == hp[i] && Mathf.Approximately(data.speed, speed[i]) && data.damage == damage[i] && data.reward == reward[i], "Zombie catalog " + ids[i]);
                }
                Pass("six zombie types match master table");
                var grid = new NavigationGrid(10, 10, Vector2.zero);
                for (var y = 0; y < 10; y++) for (var x = 0; x < 10; x++) grid.Set(x, y, x != 5 || y == 8);
                var path = grid.FindPath(grid.Centre(1, 1), grid.Centre(8, 1));
                Require(path.Count > 10 && path.All(p => grid.Walkable(p)), "A* must route around wall");
                grid.Set(5, 8, false); Require(grid.FindPath(grid.Centre(1, 1), grid.Centre(8, 1)).Count == 0, "A* disconnected");
                Pass("A* detour, walkable route and disconnected rejection");
                using (var test = new TestWorld())
                {
                    var player = test.Player(Vector2.zero);
                    var zombie = test.Zombie("Normal", new Vector2(0, 0.8f));
                    zombie.Simulate(0.02f); Require(player.Health == 90, "Melee damage");
                    zombie.Simulate(0.02f); Require(player.Health == 90, "Attack cooldown");
                    zombie.SetAuthority(false); zombie.Simulate(2); Require(player.Health == 90, "Client AI attacked");
                    Pass("attack, cooldown and authority gate");
                    var poison = test.Player(new Vector2(5, 5)); poison.ApplyPoison(zombie.gameObject, 4, 3);
                    for (var i = 0; i < 200; i++) poison.Simulate(0.02f);
                    Require(poison.Health == 88, "Poison must total 12 damage"); Pass("toxic effect four damage per second over three seconds");
                    var killer = player.gameObject.AddComponent<PlayerRewards>();
                    var health = zombie.GetComponent<ZombieHealth>(); health.SetAuthority(true);
                    health.ReceiveDamage(new DamageInfo(player.gameObject, 200, Vector2.zero, Vector2.up));
                    health.ReceiveDamage(new DamageInfo(player.gameObject, 200, Vector2.zero, Vector2.up));
                    Require(health.IsDead && killer.Kills == 1 && killer.Coins == 600, "Duplicate death reward"); Pass("death and reward awarded exactly once");
                    var explosive = test.Zombie("Explosive", new Vector2(5, 6));
                    explosive.GetComponent<ZombieHealth>().ReceiveDamage(new DamageInfo(null, 100, Vector2.zero, Vector2.zero));
                    Require(poison.Health == 53, "Explosion damage"); Pass("explosive death deals radial damage");
                }
                using (var test = new TestWorld())
                {
                    var player = test.Player(new Vector2(-5.5f, -5.5f));
                    var zombie = test.Zombie("Runner", new Vector2(5.5f, 5.5f));
                    var start = Vector2.Distance(zombie.transform.position, player.transform.position);
                    for (var i = 0; i < 100; i++) { zombie.Simulate(0.02f); test.Scene.GetPhysicsScene2D().Simulate(0.02f); }
                    Require(Vector2.Distance(zombie.transform.position, player.transform.position) < start - 3, "No pursuit");
                    Require(zombie.Target == player, "Target selection"); Pass("player detection and physical pursuit");
                    var spawner = test.New("Spawner").AddComponent<ZombieSpawner>();
                    var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CompleteProjectGenerator.Root + "/Prefabs/ZombieNormal.prefab");
                    spawner.Configure(new[] { prefab }, test.Navigation, new[] { new Vector2(7.5f, -7.5f) }, false);
                    Require(spawner.TrySpawn(0, player.transform.position) == null, "Spawn too close");
                    Require(spawner.TrySpawn(0, new Vector2(100, 100)) == null, "Spawn outside grid");
                    Require(spawner.TrySpawn(0, new Vector2(7.5f, -7.5f)) != null, "Valid spawn rejected");
                    spawner.SetAuthority(false); Require(!spawner.TrySpawnNext(0), "Non-authority spawn"); Pass("valid spawn and invalid/authority rejection");
                }
                var operation = SceneManager.LoadSceneAsync(CompleteProjectGenerator.Root + "/Scenes/ZombiesTest.unity");
                while (!operation.isDone) await Task.Yield();
                var end = Time.realtimeSinceStartup + 1.2f; while (Time.realtimeSinceStartup < end) await Task.Yield();
                var source = Object.FindAnyObjectByType<ZombieSpawner>();
                Require(source != null && source.ActiveCount > 0 && Object.FindAnyObjectByType<PlayerHealth>() != null, "Scene integration");
                Pass("ZombiesTest boots with living player and automatic zombie spawn");
                Require(errors == 0, "Runtime errors logged"); report.AppendLine("PHASE 4 VERIFICATION PASSED");
            }
            catch (Exception exception) { report.AppendLine("PHASE 4 VERIFICATION FAILED: " + exception); Debug.LogException(exception); }
            finally { Application.logMessageReceived -= capture; Directory.CreateDirectory("Temp"); File.WriteAllText("Temp/phase4-results.txt", report.ToString()); }
        }
        private static void Pass(string name) => Debug.Log("PASS: " + name);
        private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
        private static ZombieData Data(string id) => AssetDatabase.LoadAssetAtPath<ZombieData>(CompleteProjectGenerator.Root + "/Data/Zombies/" + id + ".asset");
        private sealed class TestWorld : IDisposable
        {
            public readonly Scene Scene;
            public readonly ZombieNavigation Navigation;
            public TestWorld()
            {
                Scene = SceneManager.CreateScene("Zombie validation " + Guid.NewGuid(), new CreateSceneParameters(LocalPhysicsMode.Physics2D));
                Navigation = New("Nav").AddComponent<ZombieNavigation>();
                var grid = new NavigationGrid(20, 20, new Vector2(-10, -10));
                for (var y = 0; y < 20; y++) for (var x = 0; x < 20; x++) grid.Set(x, y, true);
                Navigation.UseGrid(grid);
            }
            public GameObject New(string name) { var obj = new GameObject(name); SceneManager.MoveGameObjectToScene(obj, Scene); return obj; }
            public PlayerHealth Player(Vector2 position) { var obj = New("Player"); obj.transform.position = position; return obj.AddComponent<PlayerHealth>(); }
            public ZombieAI Zombie(string type, Vector2 position)
            {
                var obj = New("Zombie"); obj.transform.position = position;
                obj.AddComponent<Rigidbody2D>(); obj.AddComponent<CircleCollider2D>().radius = 0.35f;
                obj.AddComponent<ZombieHealth>().Configure(Data(type)); var ai = obj.AddComponent<ZombieAI>(); ai.Configure(Navigation); return ai;
            }
            public void Dispose() => SceneManager.UnloadSceneAsync(Scene);
        }
    }
}
