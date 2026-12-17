using UnityEngine;
using ZombieSurvival.UI;
using ZombieSurvival.Weapons;
namespace ZombieSurvival.Player
{
    public sealed class LocalPlayerView : MonoBehaviour, IPlayerViewTarget
    {
        public int Number { get; private set; }
        public bool IsTraining { get; private set; }
        public string DisplayName => "Jugador " + Number;
        public Transform ViewTransform => transform;
        public int ViewHealth => GetComponent<PlayerHealth>().Health;
        public int ViewMaxHealth => GetComponent<PlayerHealth>().MaxHealth;
        public int ViewCoins => GetComponent<PlayerRewards>().Coins;
        public int ViewAmmo => GetComponent<WeaponInventory>().Current?.Magazine ?? 0;
        public int ViewReserve => GetComponent<WeaponInventory>().Current?.Reserve ?? 0;
        public int ViewKills => GetComponent<PlayerHealth>().AllowPlayerDamage ? GetComponent<PlayerRewards>().PlayerKills : GetComponent<PlayerRewards>().Kills;
        public float RespawnRemaining => GetComponent<PlayerRespawn>()?.Remaining ?? 0;
        public void Configure(int number, bool training = false)
        {
            Number = number; IsTraining = training;
            foreach (var renderer in GetComponentsInChildren<SpriteRenderer>()) if (renderer.name.StartsWith("Body")) renderer.color = PlayerPalette.ForNumber(number);
        }
    }
}
