using UnityEngine;
using UnityEngine.InputSystem;
using ZombieSurvival.Player;
namespace ZombieSurvival.Zombies
{
    public sealed class SurvivalDiagnostics : MonoBehaviour
    {
        [SerializeField] private PlayerHealth player;
        [SerializeField] private ZombieSpawner spawner;
        public string ExtraInfo { get; set; } = "Recinto fijo - Fase 4";
        public void Configure(PlayerHealth value, ZombieSpawner source) { player = value; spawner = source; }
        private void Update()
        {
            var keyboard = Keyboard.current;
            if (!Application.isFocused || keyboard == null || player == null) return;
            if (keyboard.hKey.wasPressedThisFrame) player.ResetHealth();
            if (spawner != null) for (var i = 0; i < 6; i++)
                if (keyboard[(Key)((int)Key.F1 + i)].wasPressedThisFrame) spawner.TrySpawnNext(i);
        }
        private void OnGUI()
        {
            if (player == null) return;
            var rewards = player.GetComponent<PlayerRewards>();
            var inventory = player.GetComponent<Weapons.WeaponInventory>(); var weapon = inventory?.Current;
            GUI.Box(new Rect(12, 12, 660, 144), ExtraInfo);
            GUI.Label(new Rect(24, 38, 630, 24), "Salud: " + player.Health + " | Bajas: " + rewards.Kills + " | Monedas: " + rewards.Coins + " | Zombis: " + spawner.ActiveCount);
            GUI.Label(new Rect(24, 62, 630, 24), weapon == null ? "Sin arma" : weapon.Data.displayName + " " + weapon.Magazine + "/" + weapon.Reserve + (weapon.IsReloading ? " RECARGANDO" : ""));
            GUI.Label(new Rect(24, 86, 630, 24), "WASD / Shift / Espacio | Clic izq disparo | R recarga | Clic der cuchillo");
            GUI.Label(new Rect(24, 110, 630, 24), "F1-F6: normal/corredor/tanque/toxico/explosivo/jefe | H: restaurar salud (prueba)");
            if (!player.IsAlive) GUI.Label(new Rect(24, 134, 630, 24), "JUGADOR MUERTO - H restaura salud para continuar probando");
        }
    }
}
