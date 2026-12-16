using System;
using System.Collections.Generic;
using System.Linq;
using ZombieSurvival.Player;
namespace ZombieSurvival.Gameplay
{
    public enum MatchMode { Survival, PlayerVersusPlayer }
    public enum MatchPhase { Lobby, Playing, Finished }
    [Serializable] public sealed class PlayerResult
    {
        public ulong id;
        public int number, kills, deaths, damage, shots, coins;
        public string name;
        public float accuracy;
        public double lastKillTime;
    }
    [Serializable] public sealed class MatchResult
    {
        public string id;
        public int round, goal = 30;
        public MatchMode mode;
        public ulong winnerId;
        public string winnerName;
        public string mapChecksum;
        public ZombieSurvival.Maps.MapTheme theme;
        public double elapsed;
        public PlayerResult[] standings;
    }
    // Server/offline authority only. Event order breaks simultaneous winning kills deterministically.
    public sealed class CompetitiveMatch
    {
        public const int TargetKills = 30;
        public MatchMode Mode { get; private set; }
        public int Goal => Mode == MatchMode.PlayerVersusPlayer ? 10 : TargetKills;
        public void SetMode(MatchMode mode) { if (Phase != MatchPhase.Lobby || !Enum.IsDefined(typeof(MatchMode), mode)) throw new InvalidOperationException("Mode can only change in lobby"); Mode = mode; }
        private int Score(Entry entry) => Mode == MatchMode.PlayerVersusPlayer ? entry.stats.PlayerKills : entry.stats.Kills;
        private sealed class Entry { public ulong id; public int number, score; public string name; public PlayerRewards stats; public Action handler; public double time = double.MaxValue; public long order = long.MaxValue; }
        private readonly Dictionary<ulong, Entry> entries = new Dictionary<ulong, Entry>();
        private readonly Func<double> clock;
        private double start;
        private long eventOrder;
        public MatchPhase Phase { get; private set; }
        public int Round { get; private set; }
        public MatchResult Result { get; private set; }
        public event Action<MatchResult> Finished;
        public CompetitiveMatch(Func<double> time) => clock = time;
        public void Register(ulong id, int number, string name, PlayerRewards stats)
        {
            Remove(id); var entry = new Entry { id = id, number = number, name = name, stats = stats };
            entry.handler = () => OnKill(entry); entries.Add(id, entry); stats.KillRecorded += entry.handler;
        }
        public void Remove(ulong id)
        {
            if (!entries.TryGetValue(id, out var entry)) return;
            if (entry.stats != null) entry.stats.KillRecorded -= entry.handler; entries.Remove(id);
        }
        public void Begin()
        {
            if (entries.Count < 2 || Phase != MatchPhase.Lobby) throw new InvalidOperationException("Match requires a lobby and at least two players.");
            foreach (var entry in entries.Values) { entry.stats.ResetRound(); entry.score = 0; entry.time = double.MaxValue; entry.order = long.MaxValue; }
            eventOrder = 0; Result = null; start = clock(); Round++; Phase = MatchPhase.Playing;
        }
        private void OnKill(Entry entry)
        {
            if (Phase != MatchPhase.Playing) return;
            var score = Score(entry); if (score <= entry.score) return; entry.score = score;
            entry.time = Math.Max(0, clock() - start); entry.order = ++eventOrder;
            if (Score(entry) < Goal) return;
            Phase = MatchPhase.Finished;
            foreach (var item in entries.Values) item.stats.Locked = true;
            Result = new MatchResult { id = Guid.NewGuid().ToString("N"), round = Round, mode = Mode, goal = Goal, winnerId = entry.id, winnerName = entry.name, elapsed = Math.Max(0, clock() - start), standings = Standings() };
            Finished?.Invoke(Result);
        }
        public PlayerResult[] Standings() => entries.Values.OrderByDescending(e => Score(e)).ThenByDescending(e => e.stats.DamageDealt)
            .ThenBy(e => e.time).ThenBy(e => e.order).ThenBy(e => e.number).Select(e => new PlayerResult {
                id = e.id, number = e.number, name = e.name, kills = Score(e), deaths = e.stats.Deaths, damage = e.stats.DamageDealt, shots = e.stats.Shots,
                coins = e.stats.Coins, accuracy = e.stats.Projectiles > 0 ? Math.Min(100, 100f * e.stats.Hits / e.stats.Projectiles) : 0,
                lastKillTime = e.time == double.MaxValue ? -1 : e.time }).ToArray();
        public void ToLobby()
        {
            Phase = MatchPhase.Lobby; foreach (var entry in entries.Values) entry.stats.Locked = true;
        }
        public void Clear() { foreach (var id in entries.Keys.ToArray()) Remove(id); Phase = MatchPhase.Lobby; Result = null; Round = 0; }
    }
}
