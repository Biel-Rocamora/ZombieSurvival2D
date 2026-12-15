using UnityEngine;

namespace ZombieSurvival.Weapons
{
    // Stationary instrumented dummy; not a zombie or the future player health system.
    public sealed class PracticeTarget : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1)] private int maxHealth = 500;
        [SerializeField] private bool playerTeam;
        private SpriteRenderer sprite;
        public int Health { get; private set; }
        public int HitCount { get; private set; }
        public int DamageReceived { get; private set; }
        public bool IsPlayer => playerTeam;
        public void Configure(int health, bool friendly = false)
        {
            maxHealth = Mathf.Max(1, health);
            playerTeam = friendly;
            ResetTarget();
        }
        private void Awake() { sprite = GetComponent<SpriteRenderer>(); ResetTarget(); }
        public void ResetTarget()
        {
            Health = maxHealth;
            HitCount = DamageReceived = 0;
            if (sprite != null) sprite.color = playerTeam ? Color.cyan : new Color(1, 0.45f, 0.2f);
        }
        public void ReceiveDamage(DamageInfo damage)
        {
            if (IsPlayer || damage.Amount <= 0 || Health <= 0) return;
            DamageReceived += damage.Amount;
            Health = Mathf.Max(0, Health - damage.Amount);
            HitCount++;
            if (sprite != null) sprite.color = Health > 0 ? new Color(1, 0.2f, 0.2f) : Color.gray;
        }
    }
}
