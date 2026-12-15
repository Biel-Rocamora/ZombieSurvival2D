using System;
using UnityEngine;
namespace ZombieSurvival.Player
{
    // Local authoritative ledger; competitive rules and purchases arrive in phases 9 and 11.
    public sealed class PlayerRewards : MonoBehaviour
    {
        public int Kills { get; private set; }
        public int Coins { get; private set; } = 500;
        public int DamageDealt { get; private set; }
        public int Shots { get; private set; }
        public int Projectiles { get; private set; }
        public int Hits { get; private set; }
        public bool Locked { get; set; }
        public event Action KillRecorded;
        public void RecordKill(int reward) { if (Locked) return; Kills++; Coins += Mathf.Max(0, reward); KillRecorded?.Invoke(); }
        public void RecordDamage(int amount, bool projectile) { if (Locked) return; DamageDealt += Mathf.Max(0, amount); if (projectile && amount > 0) Hits++; }
        public void RecordShot(int count) { if (Locked) return; Shots++; Projectiles += Mathf.Max(1, count); }
        public void ResetRound() { Kills = DamageDealt = Shots = Projectiles = Hits = 0; Coins = 500; Locked = false; }
    }
}
