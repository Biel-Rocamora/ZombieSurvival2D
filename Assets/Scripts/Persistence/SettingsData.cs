using System;
using UnityEngine;
namespace ZombieSurvival.Persistence
{
    [Serializable] public sealed class SettingsData
    {
        public int version = 1;
        public float volume = 0.8f;
        public bool fullscreen = true, indicators = true, distances = true;
        public string playerName = "Jugador", address = "127.0.0.1";
        public int port = 7777;
        public void Validate()
        {
            if (float.IsNaN(volume) || float.IsInfinity(volume)) volume = 0.8f;
            volume = Mathf.Clamp01(volume); port = Mathf.Clamp(port, 1, 65535);
            playerName = string.IsNullOrWhiteSpace(playerName) ? "Jugador" : playerName.Trim().Substring(0, Mathf.Min(20, playerName.Trim().Length));
            address = string.IsNullOrWhiteSpace(address) ? "127.0.0.1" : address.Trim().Substring(0, Mathf.Min(64, address.Trim().Length));
        }
    }
}
