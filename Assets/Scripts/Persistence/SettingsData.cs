using System;
using UnityEngine;
namespace ZombieSurvival.Persistence
{
    [Serializable] public sealed class SettingsData
    {
        public int version = 2;
        public float volume = 0.8f;
        public float musicVolume = 0.6f, effectsVolume = 0.8f;
        public bool fullscreen = true, indicators = true, distances = true;
        public string playerName = "Jugador", address = "127.0.0.1";
        public int port = 7777;
        public void Validate()
        {
            if (version < 2) { musicVolume = 0.6f; effectsVolume = 0.8f; version = 2; }
            musicVolume = float.IsNaN(musicVolume) || float.IsInfinity(musicVolume) ? 0.6f : Mathf.Clamp01(musicVolume);
            effectsVolume = float.IsNaN(effectsVolume) || float.IsInfinity(effectsVolume) ? 0.8f : Mathf.Clamp01(effectsVolume);
            if (float.IsNaN(volume) || float.IsInfinity(volume)) volume = 0.8f;
            volume = Mathf.Clamp01(volume); port = Mathf.Clamp(port, 1, 65535);
            playerName = string.IsNullOrWhiteSpace(playerName) ? "Jugador" : playerName.Trim().Substring(0, Mathf.Min(20, playerName.Trim().Length));
            address = string.IsNullOrWhiteSpace(address) ? "127.0.0.1" : address.Trim().Substring(0, Mathf.Min(64, address.Trim().Length));
        }
    }
}
