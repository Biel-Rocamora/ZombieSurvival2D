using L = ZombieSurvival.UI.GameLanguage;
using System;
using ZombieSurvival.Zombies;
namespace ZombieSurvival.Gameplay
{
    [Serializable] public sealed class WaveSnapshot
    {
        public int number, total, spawned, active;
        public bool running, resting;
        public float restRemaining;
        public string Label => !running ? "" : resting ? L.Text("Descanso: ") + Math.Ceiling(restRemaining) + L.Text("s | Siguiente oleada ") + (number + 1)
            : L.Text("Oleada ") + number + L.Text(" | Pendientes ") + (total - spawned) + L.Text(" | Vivos ") + active;
    }
    // Called only by the authority. Failed/blocked spawns do not consume the wave budget.
    public sealed class WaveDirector
    {
        public const int ActiveLimit = 25;
        public const float RestDuration = 10;
        public const float SpawnInterval = 0.5f;
        private readonly Func<int, float, bool> spawn;
        private readonly Func<int> active;
        private int number, spawned;
        private bool running, resting;
        private float remaining, spawnTimer;
        public WaveDirector(Func<int, float, bool> create, Func<int> living) { spawn = create; active = living; }
        public static int CountFor(int wave) => 8 + (Math.Max(1, wave) - 1) * 4;
        public static float HealthMultiplier(int wave) => 1 + 0.08f * (Math.Max(1, wave) - 1);
        public static ZombieKind KindFor(int wave, int index)
        {
            if (wave >= 10 && wave % 10 == 0 && index == 0) return ZombieKind.Boss;
            if (wave >= 8) return (ZombieKind)(index % 5);
            if (wave >= 7 && index % 5 == 0) return ZombieKind.Explosive;
            if (wave >= 6 && index % 4 == 0) return ZombieKind.Toxic;
            if (wave >= 5 && index % 3 == 0) return ZombieKind.Tank;
            if (wave >= 3 && index % 3 == 1) return ZombieKind.Runner;
            return ZombieKind.Normal;
        }
        public WaveSnapshot Snapshot() => new WaveSnapshot { number = number, total = number > 0 ? CountFor(number) : 0,
            spawned = spawned, active = active(), running = running, resting = resting, restRemaining = remaining };
        public void Begin() { number = 1; spawned = 0; remaining = spawnTimer = 0; resting = false; running = true; }
        public void Stop() { running = resting = false; remaining = 0; }
        public void Reset() { Stop(); number = spawned = 0; spawnTimer = 0; }
        public void Tick(float seconds)
        {
            if (!running || seconds <= 0 || float.IsNaN(seconds) || float.IsInfinity(seconds)) return;
            if (resting)
            {
                remaining = Math.Max(0, remaining - seconds);
                if (remaining <= 0.00001f) { number++; spawned = 0; remaining = spawnTimer = 0; resting = false; }
                return;
            }
            var living = active();
            if (spawned == CountFor(number) && living == 0) { resting = true; remaining = RestDuration; return; }
            spawnTimer -= seconds;
            if (spawnTimer > 0 || spawned >= CountFor(number) || living >= ActiveLimit) return;
            spawnTimer = SpawnInterval;
            if (spawn((int)KindFor(number, spawned), HealthMultiplier(number))) spawned++;
        }
    }
}
