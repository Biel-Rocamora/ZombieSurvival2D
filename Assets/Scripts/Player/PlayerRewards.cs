using UnityEngine;
namespace ZombieSurvival.Player
{
    // Local authoritative ledger; competitive rules and purchases arrive in phases 9 and 11.
    public sealed class PlayerRewards : MonoBehaviour
    {
        public int Kills { get; private set; }
        public int Coins { get; private set; } = 500;
        public void RecordKill(int reward) { Kills++; Coins += Mathf.Max(0, reward); }
    }
}
