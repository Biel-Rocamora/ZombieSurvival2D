using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ZombieSurvival.Weapons
{
    [RequireComponent(typeof(WeaponInventory))]
    public sealed class WeaponController : MonoBehaviour
    {
        [SerializeField] private ProjectileWorld projectileWorld;
        private WeaponInventory inventory;
        private WeaponEffects effects;
        private Rigidbody2D body;
        private readonly System.Random spreadRandom = new System.Random(173);
        private readonly List<Collider2D> meleeHits = new List<Collider2D>(16);
        private readonly List<RaycastHit2D> sightHits = new List<RaycastHit2D>(16);
        private readonly HashSet<IDamageable> damaged = new HashSet<IDamageable>();
        private float fireCooldown;
        private float meleeCooldown;
        private float recoil;
        public bool HasAuthority { get; private set; } = true;
        public WeaponInventory Inventory => inventory;
        public float FireCooldown => fireCooldown;
        public event Action<WeaponData> Fired;

        private void Awake()
        {
            inventory = GetComponent<WeaponInventory>();
            effects = GetComponent<WeaponEffects>();
            body = GetComponent<Rigidbody2D>();
        }
        private void Start()
        {
            inventory.Changed += OnEquipped;
            OnEquipped();
        }
        private void OnDestroy() { if (inventory != null) inventory.Changed -= OnEquipped; }
        private void OnEquipped() { if (effects != null) effects.Equip(inventory.Current?.Data); }
        public void BindWorld(ProjectileWorld world) => projectileWorld = world;
        public void SetAuthority(bool value)
        {
            HasAuthority = value;
            if (!value) inventory.CancelReloads();
        }
        private void Update() => Simulate(Time.deltaTime);
        public void Simulate(float seconds)
        {
            if (seconds <= 0) return;
            inventory.Tick(seconds);
            fireCooldown = Mathf.Max(0, fireCooldown - seconds);
            meleeCooldown = Mathf.Max(0, meleeCooldown - seconds);
            recoil = Mathf.MoveTowards(recoil, 0, seconds * 14);
        }
        public bool TryReload()
        {
            if (!HasAuthority || inventory.Current == null || !inventory.Current.BeginReload(GetComponent<ZombieSurvival.Player.PlayerUpgrades>()?.ReloadMultiplier ?? 1)) return false;
            if (effects != null) effects.Reload(inventory.Current.Data);
            return true;
        }
        public bool TryFire()
        {
            var state = inventory.Current;
            if (!HasAuthority || state == null) return false;
            if (state.Data.IsMelee) return TryMelee();
            var data = state.Data;
            var pellets = Mathf.Clamp(data.pellets, 1, 32);
            if (fireCooldown > 0 || state.IsReloading || state.Magazine <= 0 || projectileWorld == null ||
                !projectileWorld.HasAuthority || projectileWorld.AvailableCount < pellets) return false;
            if (!state.ConsumeRound()) return false;
            // Start the sweep at the player centre, so a muzzle beyond a thin wall cannot shoot through it.
            var origin = body != null ? body.position : (Vector2)transform.position;
            var forward = Forward;
            for (var i = 0; i < pellets; i++)
            {
                var angle = ((float)spreadRandom.NextDouble() - 0.5f) * (data.spreadDegrees + recoil);
                projectileWorld.Spawn(gameObject, data, origin, Quaternion.Euler(0, 0, angle) * forward);
            }
            recoil = Mathf.Min(20, recoil + data.recoilDegrees);
            GetComponent<ZombieSurvival.Player.PlayerRewards>()?.RecordShot(pellets);
            fireCooldown = data.ShotInterval;
            if (effects != null) effects.Shot(data);
            Fired?.Invoke(data);
            return true;
        }
        public bool TryMelee()
        {
            var knife = inventory.Knife;
            if (!HasAuthority || knife == null || meleeCooldown > 0 || fireCooldown > 0 ||
                projectileWorld == null || !projectileWorld.HasAuthority) return false;
            inventory.Current?.CancelReload();
            var data = knife.Data;
            meleeCooldown = data.ShotInterval;
            fireCooldown = Mathf.Max(fireCooldown, meleeCooldown);
            var origin = body != null ? body.position : (Vector2)transform.position;
            var physics = gameObject.scene.GetPhysicsScene2D();
            var filter = new ContactFilter2D();
            filter.SetLayerMask(projectileWorld.HitLayers);
            filter.useTriggers = false;
            physics.OverlapCircle(origin, Mathf.Max(0.1f, data.meleeRange), filter, meleeHits);
            damaged.Clear();
            foreach (var collider in meleeHits)
            {
                if (WeaponProjectile.Ignore(collider, gameObject)) continue;
                var target = collider.GetComponentInParent<IDamageable>();
                if (target == null || damaged.Contains(target)) continue;
                var point = collider.ClosestPoint(origin);
                var direction = point - origin;
                if (direction.sqrMagnitude > 0.001f && Vector2.Dot(Forward, direction.normalized) < 0.5f) continue;
                physics.Raycast(origin, direction.normalized, direction.magnitude + 0.01f, filter, sightHits);
                var blocked = false;
                foreach (var hit in sightHits)
                {
                    if (WeaponProjectile.Ignore(hit.collider, gameObject)) continue;
                    if (hit.collider.GetComponentInParent<IDamageable>() != target) blocked = true;
                    break;
                }
                if (blocked) continue;
                damaged.Add(target);
                target.ReceiveDamage(new DamageInfo(gameObject, Mathf.Max(1, Mathf.RoundToInt(data.damage * (GetComponent<ZombieSurvival.Player.PlayerUpgrades>()?.DamageMultiplier ?? 1))), point, direction.normalized));
                projectileWorld.Impact(point);
            }
            if (effects != null) effects.Shot(data);
            Fired?.Invoke(data);
            return true;
        }
        private void OnDisable() { if (inventory != null) inventory.CancelReloads(); }
        private Vector2 Forward => body != null
            ? (Vector2)(Quaternion.Euler(0, 0, body.rotation) * Vector3.up) : (Vector2)transform.up;
    }
}
