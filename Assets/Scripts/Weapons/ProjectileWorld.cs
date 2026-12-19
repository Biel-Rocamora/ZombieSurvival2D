using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ZombieSurvival.Weapons
{
    public sealed class ProjectileWorld : MonoBehaviour
    {
        [SerializeField] private WeaponProjectile projectilePrefab;
        [SerializeField] private Sprite impactSprite;
        [SerializeField] private Material spriteMaterial;
        [SerializeField, Min(8)] private int capacity = 192;
        [SerializeField] private LayerMask hitLayers = Physics2D.DefaultRaycastLayers;
        private readonly List<WeaponProjectile> pool = new List<WeaponProjectile>();
        private readonly SpriteRenderer[] impacts = new SpriteRenderer[24];
        private readonly float[] impactTimes = new float[24];
        private int impactIndex;
        public bool HasAuthority { get; private set; } = true;
        public LayerMask HitLayers => hitLayers;
        public int SpawnedCount { get; private set; }
        public IReadOnlyList<WeaponProjectile> Projectiles => pool;
        public int PoolSize => pool.Count;
        public event System.Action<GameObject, WeaponData, Vector2, Vector2> Launched;
        public int AvailableCount
        {
            get
            {
                var available = Mathf.Max(0, capacity - pool.Count);
                foreach (var projectile in pool) if (!projectile.InFlight) available++;
                return available;
            }
        }
        public void Configure(WeaponProjectile prefab, Sprite sprite, Material material)
        {
            projectilePrefab = prefab;
            impactSprite = sprite;
            spriteMaterial = material;
        }
        public void SetAuthority(bool value)
        {
            HasAuthority = value;
            if (!value) foreach (var projectile in pool) projectile.Finish();
        }
        public bool Spawn(GameObject shooter, WeaponData weapon, Vector2 origin, Vector2 direction)
            => SpawnInternal(shooter, weapon, origin, direction, false);
        public bool SpawnCosmetic(GameObject shooter, WeaponData weapon, Vector2 origin, Vector2 direction)
            => SpawnInternal(shooter, weapon, origin, direction, true);
        private bool SpawnInternal(GameObject shooter, WeaponData weapon, Vector2 origin, Vector2 direction, bool cosmetic)
        {
            if ((!HasAuthority && !cosmetic) || AvailableCount <= 0) return false;
            WeaponProjectile projectile = null;
            foreach (var candidate in pool) if (!candidate.InFlight) { projectile = candidate; break; }
            if (projectile == null)
            {
                if (projectilePrefab != null) projectile = Instantiate(projectilePrefab, transform);
                else
                {
                    var obj = new GameObject("Pooled projectile", typeof(SpriteRenderer));
                    SceneManager.MoveGameObjectToScene(obj, gameObject.scene);
                    obj.transform.SetParent(transform);
                    var renderer = obj.GetComponent<SpriteRenderer>();
                    renderer.sprite = impactSprite;
                    renderer.sharedMaterial = spriteMaterial;
                    obj.transform.localScale = new Vector3(0.07f, 0.22f, 1);
                    projectile = obj.AddComponent<WeaponProjectile>();
                }
                pool.Add(projectile);
            }
            projectile.Launch(this, shooter, weapon, origin, direction, cosmetic);
            SpawnedCount++;
            if (!cosmetic) Launched?.Invoke(shooter, weapon, origin, direction);
            return true;
        }
        private void FixedUpdate() => Simulate(Time.fixedDeltaTime);
        public void Simulate(float deltaTime)
        {
            foreach (var projectile in pool) if (projectile.InFlight) projectile.Step(deltaTime);
            for (var i = 0; i < impacts.Length; i++)
            {
                if (impacts[i] == null || !impacts[i].gameObject.activeSelf) continue;
                impactTimes[i] -= deltaTime;
                if (impactTimes[i] <= 0) impacts[i].gameObject.SetActive(false);
            }
        }
        public void Impact(Vector2 point, bool flesh = false)
        {
            Presentation.PresentationSystem.Emit(gameObject, Presentation.Cue.Impact, point, replicate: false, audioFamily: flesh ? Presentation.AudioFamily.Flesh : Presentation.AudioFamily.Default);
            if (impactSprite == null) return;
            var index = impactIndex++ % impacts.Length;
            if (impacts[index] == null)
            {
                var obj = new GameObject("Pooled impact", typeof(SpriteRenderer));
                SceneManager.MoveGameObjectToScene(obj, gameObject.scene);
                obj.transform.SetParent(transform);
                var renderer = obj.GetComponent<SpriteRenderer>();
                renderer.sprite = impactSprite;
                renderer.sharedMaterial = spriteMaterial;
                renderer.color = new Color(1, 0.6f, 0.2f);
                renderer.sortingOrder = 6;
                obj.transform.localScale = Vector3.one * 0.18f;
                impacts[index] = renderer;
            }
            impacts[index].transform.position = point;
            impacts[index].gameObject.SetActive(true);
            impactTimes[index] = 0.12f;
        }
    }
}
