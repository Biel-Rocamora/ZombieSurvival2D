using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using ZombieSurvival.Player;

namespace ZombieSurvival.Weapons
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class WeaponProjectile : MonoBehaviour
    {
        private readonly List<RaycastHit2D> hits = new List<RaycastHit2D>(16);
        private ProjectileWorld world;
        private GameObject instigator;
        private WeaponData weapon;
        private Vector2 direction;
        private Vector2 position;
        private float remaining;
        private bool cosmetic;
        private int damage;
        public bool InFlight { get; private set; }
        public Vector2 Direction => direction;

        public void Launch(ProjectileWorld owner, GameObject shooter, WeaponData data, Vector2 origin, Vector2 heading, bool visualOnly = false)
        {
            world = owner;
            cosmetic = visualOnly;
            instigator = shooter;
            weapon = data;
            damage = Mathf.Max(1, Mathf.RoundToInt(data.damage * (shooter != null ? shooter.GetComponent<PlayerUpgrades>()?.DamageMultiplier ?? 1 : 1)));
            direction = heading.normalized;
            position = origin;
            remaining = Mathf.Max(0.1f, data.range);
            InFlight = true;
            transform.SetPositionAndRotation(origin, Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90));
            gameObject.SetActive(true);
            GetComponent<SpriteRenderer>().color = data.color;
        }
        public void Step(float deltaTime)
        {
            if (!InFlight || deltaTime <= 0) return;
            if (!world.HasAuthority && !cosmetic) { Finish(); return; }
            var distance = Mathf.Min(remaining, Mathf.Max(0.1f, weapon.projectileSpeed) * deltaTime);
            var filter = new ContactFilter2D();
            filter.SetLayerMask(world.HitLayers);
            filter.useTriggers = false;
            var physics = gameObject.scene.GetPhysicsScene2D();
            physics.CircleCast(position, 0.035f, direction, distance, filter, hits);
            foreach (var hit in hits)
            {
                if (Ignore(hit.collider, instigator)) continue;
                var target=hit.collider.GetComponentInParent<IDamageable>();
                if (!cosmetic) target?.ReceiveDamage(
                    new DamageInfo(instigator, damage, hit.point, direction, true));
                world.Impact(hit.point, target != null);
                Finish();
                return;
            }
            position += direction * distance;
            transform.position = position;
            remaining -= distance;
            if (remaining <= 0) Finish();
        }
        public static bool Ignore(Collider2D collider, GameObject shooter)
        {
            if (collider == null) return true;
            if (shooter != null && (collider.transform == shooter.transform || collider.transform.IsChildOf(shooter.transform))) return true;
            var target = collider.GetComponentInParent<PlayerHealth>();
            if (target != null) return shooter == null || shooter.GetComponent<PlayerHealth>()?.AllowPlayerDamage != true || !target.AllowPlayerDamage;
            return collider.GetComponentInParent<PlayerController2D>() != null || collider.GetComponentInParent<IDamageable>()?.IsPlayer == true;
        }
        public void Finish()
        {
            InFlight = false;
            gameObject.SetActive(false);
        }
    }
}
