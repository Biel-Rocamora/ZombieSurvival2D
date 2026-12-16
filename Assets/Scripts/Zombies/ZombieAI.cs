using System.Collections.Generic;
using UnityEngine;
using ZombieSurvival.Player;
using ZombieSurvival.Weapons;
namespace ZombieSurvival.Zombies
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(ZombieHealth))]
    public sealed class ZombieAI : MonoBehaviour
    {
        private Rigidbody2D body;
        private ZombieHealth health;
        private ZombieNavigation navigation;
        private List<Vector2> path = new List<Vector2>();
        private int waypoint, scheduleSlot;
        private static int nextSchedule;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void ResetSchedule() => nextSchedule = 0;
        private float repath, attackCooldown, corpseTime = 0.4f;
        public bool HasAuthority { get; private set; } = true;
        public PlayerHealth Target { get; private set; }
        private readonly List<RaycastHit2D> sweep = new List<RaycastHit2D>(8);
        private void Awake()
        {
            scheduleSlot = nextSchedule++ % 5;
            body = GetComponent<Rigidbody2D>(); health = GetComponent<ZombieHealth>();
            body.gravityScale = 0; body.constraints = RigidbodyConstraints2D.FreezeRotation;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous; body.interpolation = RigidbodyInterpolation2D.Interpolate;
            health.Died += OnKilled;
        }
        private void OnDestroy() { if (health != null) health.Died -= OnKilled; }
        public void Configure(ZombieNavigation value) => navigation = value;
        public void SetAuthority(bool value)
        {
            HasAuthority = value; health.SetAuthority(value); body.linearVelocity = Vector2.zero;
        }
        private void FixedUpdate() => Simulate(Time.fixedDeltaTime);
        public void Simulate(float seconds)
        {
            if (!HasAuthority || seconds <= 0) return;
            if (health.IsDead)
            {
                corpseTime -= seconds; if (corpseTime <= 0) Destroy(gameObject); return;
            }
            if (health.Data == null || navigation?.Grid == null) { body.linearVelocity = Vector2.zero; return; }
            var data = health.Data; attackCooldown = Mathf.Max(0, attackCooldown - seconds); repath -= seconds;
            PlayerHealth nearest = null; var best = data.detectionRange * data.detectionRange;
            foreach (var player in PlayerHealth.Active)
            {
                if (player == null || !player.IsAlive || player.gameObject.scene != gameObject.scene) continue;
                var distance = ((Vector2)player.transform.position - body.position).sqrMagnitude;
                if (distance < best) { best = distance; nearest = player; }
            }
            if (nearest != Target) { Target = nearest; path.Clear(); waypoint = 0; repath = scheduleSlot * 0.02f; }
            if (Target == null) { body.linearVelocity = Vector2.zero; return; }
            var targetPosition = Target.GetComponent<Rigidbody2D>() != null ? Target.GetComponent<Rigidbody2D>().position : (Vector2)Target.transform.position;
            if (Vector2.Distance(body.position, targetPosition) <= data.attackRange && navigation.ClearLine(body.position, targetPosition))
            {
                body.linearVelocity = Vector2.zero;
                if (attackCooldown > 0) return;
                attackCooldown = Mathf.Max(0.1f, data.attackInterval);
                Presentation.PresentationSystem.Emit(gameObject, Presentation.Cue.Attack, transform.position);
                if (data.kind == ZombieKind.Explosive) health.ReceiveDamage(new DamageInfo(null, int.MaxValue, body.position, Vector2.zero));
                else
                {
                    Target.ReceiveDamage(new DamageInfo(gameObject, data.damage, targetPosition, (targetPosition - body.position).normalized));
                    if (data.kind == ZombieKind.Toxic) Target.ApplyPoison(gameObject, data.poisonPerSecond, data.poisonDuration);
                }
                return;
            }
            if (repath <= 0)
            {
                path = navigation.Grid.FindPath(body.position, targetPosition, path); waypoint = 0; repath = 0.5f;
            }
            while (waypoint < path.Count && Vector2.Distance(body.position, path[waypoint]) < 0.12f) waypoint++;
            var sameCell = navigation.Grid.Cell(body.position) == navigation.Grid.Cell(targetPosition);
            if (waypoint >= path.Count && !sameCell) { body.linearVelocity = Vector2.zero; return; }
            var heading = ((sameCell ? targetPosition : path[waypoint]) - body.position).normalized;
            var destination = sameCell ? targetPosition : path[waypoint];
            var distanceStep = Mathf.Min(data.speed * seconds, Vector2.Distance(body.position, destination));
            var filter = new ContactFilter2D(); filter.SetLayerMask(Physics2D.DefaultRaycastLayers); filter.useTriggers = false;
            body.Cast(heading, filter, sweep, distanceStep + 0.02f);
            foreach (var hit in sweep)
                if (Vector2.Dot(hit.normal, heading) < -0.001f) distanceStep = Mathf.Min(distanceStep, Mathf.Max(0, hit.distance - 0.02f));
            body.linearVelocity = heading * (distanceStep / seconds);
            if (heading.sqrMagnitude > 0) body.MoveRotation(Mathf.Atan2(heading.y, heading.x) * Mathf.Rad2Deg - 90);
        }
        private void OnKilled(ZombieHealth zombie, DamageInfo info)
        {
            body.linearVelocity = Vector2.zero; body.simulated = false; GetComponent<CircleCollider2D>().enabled = false;
            var renderer = GetComponentInChildren<SpriteRenderer>(); if (renderer != null) renderer.color = Color.gray;
            if (health.Data.kind != ZombieKind.Explosive || navigation == null) return;
            Presentation.PresentationSystem.Emit(gameObject, Presentation.Cue.Explosion, transform.position);
            foreach (var player in PlayerHealth.Active)
                if (player != null && player.IsAlive && player.gameObject.scene == gameObject.scene &&
                    Vector2.Distance(body.position, player.transform.position) <= health.Data.explosionRadius &&
                    navigation.ClearLine(body.position, player.transform.position))
                    player.ReceiveDamage(new DamageInfo(gameObject, health.Data.explosionDamage, player.transform.position, Vector2.zero));
        }
    }
}
