using System;
using UnityEngine;
using ZombieSurvival.Player;
using ZombieSurvival.Weapons;
namespace ZombieSurvival.Zombies
{
    public sealed class ZombieHealth : MonoBehaviour, IDamageable
    {
        [SerializeField] private ZombieData data;
        public ZombieData Data => data;
        public int Health { get; private set; }
        public int MaxHealth { get; private set; }
        public bool IsDead { get; private set; }
        public bool IsPlayer => false;
        public bool HasAuthority { get; private set; } = true;
        public event Action<ZombieHealth, DamageInfo> Died;
        private void Awake() { if (data != null) Configure(data); }
        public void Configure(ZombieData value, float multiplier = 1) { data = value; MaxHealth = Mathf.Max(1, Mathf.RoundToInt(value.health * Mathf.Max(1, multiplier))); Health = MaxHealth; IsDead = false; }
        public void SetAuthority(bool value) => HasAuthority = value;
        public void ReceiveDamage(DamageInfo damage)
        {
            if (!HasAuthority || IsDead || data == null || damage.Amount <= 0) return;
            if (damage.Instigator != null) damage.Instigator.GetComponentInParent<PlayerRewards>()?.RecordDamage(Mathf.Min(Health, damage.Amount), damage.IsProjectile);
            Health = Mathf.Max(0, Health - damage.Amount);
            Presentation.PresentationSystem.Emit(gameObject, Presentation.Cue.Hurt, transform.position);
            if (Health > 0) return;
            IsDead = true;
            Presentation.PresentationSystem.Emit(gameObject, Presentation.Cue.Death, transform.position);
            if (damage.Instigator != null) damage.Instigator.GetComponentInParent<PlayerRewards>()?.RecordKill(data.reward);
            Died?.Invoke(this, damage);
        }
    }
}
