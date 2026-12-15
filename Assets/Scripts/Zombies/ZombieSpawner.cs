using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using ZombieSurvival.Player;
namespace ZombieSurvival.Zombies
{
    public sealed class ZombieSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject[] prefabs;
        [SerializeField] private ZombieNavigation navigation;
        [SerializeField] private Vector2[] spawnPoints;
        [SerializeField] private bool automatic = true;
        [SerializeField, Min(1)] private int limit = 25;
        private readonly List<ZombieAI> spawned = new List<ZombieAI>();
        private readonly List<Collider2D> overlaps = new List<Collider2D>(8);
        private float timer = 0.5f;
        private int nextPoint;
        public bool HasAuthority { get; private set; } = true;
        public int ActiveCount
        {
            get { var count = 0; foreach (var zombie in spawned) if (zombie != null && !zombie.GetComponent<ZombieHealth>().IsDead) count++; return count; }
        }
        public void Configure(GameObject[] types, ZombieNavigation nav, Vector2[] positions, bool auto = true)
        {
            prefabs = types; navigation = nav; spawnPoints = positions; automatic = auto;
        }
        public void SetAuthority(bool value)
        {
            HasAuthority = value;
            foreach (var zombie in spawned) if (zombie != null) zombie.SetAuthority(value);
        }
        public void Clear()
        {
            foreach (var zombie in spawned) if (zombie != null) { zombie.gameObject.SetActive(false); Destroy(zombie.gameObject); }
            spawned.Clear(); nextPoint = 0; timer = 0.5f;
        }
        private void Update()
        {
            spawned.RemoveAll(z => z == null);
            if (!automatic || !HasAuthority) return;
            timer -= Time.deltaTime;
            if (timer <= 0) { timer = 2; TrySpawnNext(0); }
        }
        public bool TrySpawnNext(int type, float healthMultiplier = 1)
        {
            if (spawnPoints == null || spawnPoints.Length == 0) return false;
            for (var i = 0; i < spawnPoints.Length; i++)
            {
                var point = spawnPoints[nextPoint++ % spawnPoints.Length];
                if (TrySpawn(type, point, healthMultiplier) != null) return true;
            }
            return false;
        }
        public ZombieAI TrySpawn(int type, Vector2 point, float healthMultiplier = 1)
        {
            if (!HasAuthority || ActiveCount >= limit || navigation?.Grid == null || !navigation.Grid.Walkable(point) ||
                prefabs == null || type < 0 || type >= prefabs.Length || prefabs[type] == null) return null;
            foreach (var player in PlayerHealth.Active)
                if (player != null && player.gameObject.scene == gameObject.scene && Vector2.Distance(player.transform.position, point) < 4) return null;
            var filter = new ContactFilter2D(); filter.SetLayerMask(Physics2D.DefaultRaycastLayers); filter.useTriggers = false;
            gameObject.scene.GetPhysicsScene2D().OverlapCircle(point, 0.4f, filter, overlaps);
            if (overlaps.Count > 0) return null;
            var instance = Instantiate(prefabs[type], point, Quaternion.identity, transform);
            instance.GetComponent<ZombieHealth>().Configure(instance.GetComponent<ZombieHealth>().Data, healthMultiplier);
            var ai = instance.GetComponent<ZombieAI>(); ai.Configure(navigation); ai.SetAuthority(HasAuthority);
            spawned.Add(ai); return ai;
        }
    }
}
