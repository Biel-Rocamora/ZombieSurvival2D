using System;
using UnityEngine;
namespace ZombieSurvival.Player
{
    // Authoritative per-round wallet and combat ledger.
    public sealed class PlayerRewards : MonoBehaviour
    {
        public int PlayerKills { get; private set; }
        public int Kills { get; private set; }
        public int Deaths { get; private set; }
        private void OnEnable() { var hp = GetComponent<PlayerHealth>(); if (hp != null) hp.Died += RecordDeath; }
        private void OnDisable() { var hp = GetComponent<PlayerHealth>(); if (hp != null) hp.Died -= RecordDeath; }
        private void RecordDeath() { if (!Locked) Deaths++; }
        public int Coins { get; private set; } = 500;
        public int DamageDealt { get; private set; }
        public int Shots { get; private set; }
        public int Projectiles { get; private set; }
        public int Hits { get; private set; }
        public bool Locked { get; set; }
        public event Action KillRecorded;
        public bool TrySpend(int amount) { if (Locked || amount < 0 || Coins < amount) return false; Coins -= amount; return true; }
        public void GrantCoins(int amount) { if (!Locked && amount > 0) Coins = (int)Math.Min(int.MaxValue, (long)Coins + amount); }
        public void RecordKill(int reward) { if (Locked) return; Kills++; Coins += Mathf.Max(0, reward); KillRecorded?.Invoke(); }
        public void RecordPlayerKill(int reward) { if (Locked) return; PlayerKills++; Coins += Mathf.Max(0, reward); KillRecorded?.Invoke(); }
        public void RecordDamage(int amount, bool projectile) { if (Locked) return; DamageDealt += Mathf.Max(0, amount); if (projectile && amount > 0) Hits++; }
        public void RecordShot(int count) { if (Locked) return; Shots++; Projectiles += Mathf.Max(1, count); }
        public void ResetRound() { PlayerKills = Kills = Deaths = DamageDealt = Shots = Projectiles = Hits = 0; Coins = 500; Locked = false; }
    }
}
