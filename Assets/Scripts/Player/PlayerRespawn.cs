using System;
using System.Linq;
using UnityEngine;
using ZombieSurvival.Zombies;
namespace ZombieSurvival.Player
{
    [RequireComponent(typeof(PlayerHealth), typeof(Rigidbody2D))]
    public sealed class PlayerRespawn : MonoBehaviour
    {
        private PlayerHealth health;
        private Func<bool> allowed;
        private Func<Vector2[]> points;
        private Action restored;
        public float Remaining { get; private set; }
        public void Cancel() => Remaining = 0;
        private void Awake() { health = GetComponent<PlayerHealth>(); health.Died += OnDeath; }
        private void OnDestroy() { if (health != null) health.Died -= OnDeath; }
        public void Configure(Func<bool> enabled, Func<Vector2[]> candidates, Action callback) { allowed = enabled; points = candidates; restored = callback; }
        private void OnDeath() { if (allowed != null && allowed()) Remaining = 5; }
        private void Update() => Simulate(Time.deltaTime);
        public void Simulate(float seconds)
        {
            if (Remaining <= 0 || seconds <= 0) return;
            if (allowed == null || !allowed()) { Remaining = 0; return; }
            Remaining = Mathf.Max(0, Remaining - seconds); if (Remaining > 0) return;
            var candidates = points(); if (candidates == null || candidates.Length == 0) return;
            var enemies = UnityEngine.Object.FindObjectsByType<ZombieHealth>().Where(z => !z.IsDead && z.gameObject.scene == gameObject.scene).ToArray();
            var opponents = PlayerHealth.Active.Where(p => p != health && p.IsAlive && p.gameObject.scene == gameObject.scene && health.AllowPlayerDamage && p.AllowPlayerDamage).ToArray();
            var position = candidates.OrderByDescending(p => Mathf.Min(enemies.Length == 0 ? 1000 : enemies.Min(z => Vector2.Distance(z.transform.position, p)),
                opponents.Length == 0 ? 1000 : opponents.Min(other => Vector2.Distance(other.transform.position, p)))).First();
            var body = GetComponent<Rigidbody2D>(); body.position = position; body.linearVelocity = Vector2.zero;
            health.SetAuthority(true); health.ResetHealth(true); health.Protect(2);
            GetComponent<ZombieSurvival.Weapons.WeaponInventory>()?.EnsureRespawnAmmo(); restored?.Invoke();
        }
    }
}
