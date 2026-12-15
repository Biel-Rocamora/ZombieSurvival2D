using System;
using UnityEngine;
namespace ZombieSurvival.Player
{
    public enum UpgradeKind { Health, Speed, Damage, Reload, Resistance }
    [Serializable] public sealed class UpgradeLevels
    {
        public int health, speed, damage, reload, resistance;
        public int Get(UpgradeKind kind) => kind == UpgradeKind.Health ? health : kind == UpgradeKind.Speed ? speed : kind == UpgradeKind.Damage ? damage : kind == UpgradeKind.Reload ? reload : resistance;
        public void Set(UpgradeKind kind, int value)
        {
            value = Mathf.Clamp(value, 0, 3);
            switch (kind) { case UpgradeKind.Health: health = value; break; case UpgradeKind.Speed: speed = value; break; case UpgradeKind.Damage: damage = value; break; case UpgradeKind.Reload: reload = value; break; case UpgradeKind.Resistance: resistance = value; break; }
        }
        public UpgradeLevels Copy() => new UpgradeLevels { health = health, speed = speed, damage = damage, reload = reload, resistance = resistance };
    }
    public sealed class PlayerUpgrades : MonoBehaviour
    {
        private UpgradeLevels levels = new UpgradeLevels();
        public UpgradeLevels Levels => levels.Copy();
        public int MaxHealth => levels.health == 0 ? 100 : levels.health == 1 ? 120 : levels.health == 2 ? 150 : 200;
        public float SpeedMultiplier => 1 + levels.speed * 0.1f;
        public float DamageMultiplier => levels.damage == 3 ? 1.35f : 1 + levels.damage * 0.1f;
        public float ReloadMultiplier => 1 - levels.reload * 0.1f;
        public float Resistance => levels.resistance * 0.1f;
        public void ResetRound() => levels = new UpgradeLevels();
        public bool Advance(UpgradeKind kind)
        {
            var oldMax = MaxHealth; var level = levels.Get(kind); if (level >= 3) return false;
            levels.Set(kind, level + 1); if (kind == UpgradeKind.Health) GetComponent<PlayerHealth>()?.Heal(MaxHealth - oldMax); return true;
        }
        public void ApplyReplica(UpgradeLevels value)
        {
            if (value == null) return;
            foreach (UpgradeKind kind in Enum.GetValues(typeof(UpgradeKind))) levels.Set(kind, value.Get(kind));
        }
    }
}
