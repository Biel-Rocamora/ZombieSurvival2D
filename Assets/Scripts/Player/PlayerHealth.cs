using System;
using System.Collections.Generic;
using UnityEngine;
using ZombieSurvival.Weapons;

namespace ZombieSurvival.Player
{
    public sealed class PlayerHealth : MonoBehaviour, IDamageable
    {
        public static readonly HashSet<PlayerHealth> Active = new HashSet<PlayerHealth>();
        [SerializeField, Min(1)] private int maxHealth = 100;
        private float poisonTime, poisonFraction;
        private int poisonRate;
        private GameObject poisonSource;
        private float protection;
        public bool AllowPlayerDamage { get; set; }
        public bool IsProtected => protection > 0;
        public void Protect(float seconds) => protection = Mathf.Max(0, seconds);
        public int Health { get; private set; }
        public int MaxHealth => GetComponent<PlayerUpgrades>()?.MaxHealth ?? maxHealth;
        public void ApplyReplica(int value) { if (!HasAuthority) Health = Mathf.Clamp(value, 0, MaxHealth); }
        public int Heal(int amount) { if (!HasAuthority || !IsAlive || amount <= 0) return 0; var added = Mathf.Min(amount, Mathf.Max(0, MaxHealth - Health)); Health += added; if (added > 0) Presentation.PresentationSystem.Emit(gameObject, Presentation.Cue.Heal, transform.position); return added; }
        public bool IsAlive => Health > 0;
        public bool IsPlayer => true;
        public bool HasAuthority { get; private set; } = true;
        public event Action Died;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetRegistry() => Active.Clear();
        private void Awake() => Health = maxHealth;
        private void OnEnable() => Active.Add(this);
        private void OnDisable() => Active.Remove(this);
        public void SetAuthority(bool value)
        {
            HasAuthority = value;
            if (!value) poisonTime = poisonFraction = 0;
        }
        public void ReceiveDamage(DamageInfo damage)
        {
            if (!HasAuthority || !IsAlive || IsProtected || damage.Amount <= 0) return;
            var attacker = damage.Instigator != null ? damage.Instigator.GetComponentInParent<PlayerHealth>() : null;
            if (attacker != null && (attacker == this || !AllowPlayerDamage || !attacker.AllowPlayerDamage || attacker.gameObject.scene != gameObject.scene)) return;
            var resisted = Mathf.Max(1, Mathf.RoundToInt(damage.Amount * (1 - (GetComponent<PlayerUpgrades>()?.Resistance ?? 0))));
            attacker?.GetComponent<PlayerRewards>()?.RecordDamage(Mathf.Min(Health, resisted), damage.IsProjectile);
            Health = Mathf.Max(0, Health - resisted);
            Presentation.PresentationSystem.Emit(gameObject, Presentation.Cue.Hurt, transform.position);
            if (IsAlive) return;
            poisonTime = poisonFraction = 0;
            SetControls(false); Died?.Invoke();
            attacker?.GetComponent<PlayerRewards>()?.RecordPlayerKill(300);
        }
        public void ApplyPoison(GameObject source, int perSecond, float duration)
        {
            if (!HasAuthority || !IsAlive || IsProtected) return;
            poisonSource = source; poisonRate = Mathf.Max(0, perSecond);
            poisonTime = Mathf.Max(poisonTime, duration);
        }
        private void Update() => Simulate(Time.deltaTime);
        public void Simulate(float seconds)
        {
            if (!HasAuthority || !IsAlive || seconds <= 0) return;
            protection = Mathf.Max(0, protection - seconds);
            if (poisonTime <= 0) return;
            var step = Mathf.Min(seconds, poisonTime); poisonTime -= step; poisonFraction += step * poisonRate;
            var amount = Mathf.FloorToInt(poisonFraction + 0.0001f); poisonFraction -= amount;
            if (amount > 0) ReceiveDamage(new DamageInfo(poisonSource, amount, transform.position, Vector2.zero));
        }
        public void ResetHealth(bool respawn = false)
        {
            Health = respawn ? Mathf.Min(100, MaxHealth) : MaxHealth; poisonTime = poisonFraction = protection = 0; SetControls(true);
        }
        private void SetControls(bool value)
        {
            var motor = GetComponent<PlayerController2D>(); if (motor != null) motor.enabled = value;
            var input = GetComponent<PlayerInputReader>(); if (input != null) input.enabled = value;
            var combat = GetComponent<PlayerCombat>(); if (combat != null) combat.enabled = value;
            var weapons = GetComponent<WeaponController>(); if (weapons != null) weapons.enabled = value;
        }
    }
}
