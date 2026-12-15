using UnityEngine;
using ZombieSurvival.Player;
using ZombieSurvival.Weapons;
namespace ZombieSurvival.Networking
{
    // Transport-independent actor replica. Only the server enables physical movement/damage.
    public sealed class NetworkPlayer : MonoBehaviour, ZombieSurvival.UI.IPlayerViewTarget
    {
        public ulong OwnerId { get; private set; }
        public PlayerSnapshot State { get; private set; }
        public bool Authoritative { get; private set; }
        public float LastInput { get; set; }
        private Rigidbody2D body;
        public Transform ViewTransform => transform;
        public int Number => State.number;
        public string DisplayName => State.name;
        public int ViewHealth => State.health;
        public int ViewAmmo => State.ammo;
        public int ViewReserve => State.reserve;
        public int ViewKills => State.kills;
        public float RespawnRemaining => State.respawn;
        public void Configure(ulong id, int number, string name, string session, bool server, ProjectileWorld world)
        {
            OwnerId = id; Authoritative = server; body = GetComponent<Rigidbody2D>();
            State = new PlayerSnapshot { id = id, number = number, name = name, sessionId = session, health = 100, coins = 500 };
            GetComponent<PlayerInputReader>().enabled = false; GetComponent<PlayerCombat>().enabled = false;
            GetComponent<PlayerController2D>().enabled = server;
            GetComponent<PlayerHealth>().SetAuthority(server);
            GetComponent<WeaponController>().BindWorld(world); GetComponent<WeaponController>().SetAuthority(server);
            body.simulated = server;
            foreach (var renderer in GetComponentsInChildren<SpriteRenderer>())
                if (renderer.name.StartsWith("Body")) renderer.color = PlayerPalette.ForNumber(number);
        }
        public PlayerSnapshot Capture()
        {
            var weapon = GetComponent<WeaponInventory>().Current; var rewards = GetComponent<PlayerRewards>();
            State.position = body.position; State.angle = body.rotation; State.health = GetComponent<PlayerHealth>().Health;
            State.ammo = weapon?.Magazine ?? 0; State.reserve = weapon?.Reserve ?? 0;
            State.reload = weapon?.ReloadRemaining ?? 0; State.slot = (int)GetComponent<WeaponInventory>().SelectedSlot;
            State.respawn = GetComponent<PlayerRespawn>()?.Remaining ?? 0;
            State.kills = rewards.Kills; State.coins = rewards.Coins; return State;
        }
        public void Apply(PlayerSnapshot state, bool first)
        {
            State = state;
            GetComponent<WeaponInventory>().Select((WeaponSlot)state.slot);
            if (first || Vector2.Distance(transform.position, state.position) > 5) transform.SetPositionAndRotation(state.position, Quaternion.Euler(0, 0, state.angle));
        }
        private void LateUpdate()
        {
            if (Authoritative || State == null) return;
            var weight = 1 - Mathf.Exp(-Time.deltaTime * 20);
            transform.position = Vector3.Lerp(transform.position, State.position, weight);
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, 0, State.angle), weight);
        }
    }
}
