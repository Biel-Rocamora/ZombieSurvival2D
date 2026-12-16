using UnityEngine;
using ZombieSurvival.Player;
using ZombieSurvival.Weapons;
using ZombieSurvival.Zombies;
namespace ZombieSurvival.Presentation
{
    public sealed class ActorPresentation : MonoBehaviour
    {
        private PresentationLibrary library;
        private SpriteRenderer body;
        private PlayerHealth player;
        private ZombieHealth zombie;
        private WeaponInventory inventory;
        private Vector2 last;
        private float time, step, growl, timer = 0.45f;
        private ActorPose triggered = ActorPose.Spawn;
        private bool wasDead;
        private Color tint;
        public ActorPose Pose { get; private set; }
        public void Trigger(ActorPose pose, float seconds) { triggered = pose; timer = seconds; }
        private void Awake()
        {
            library = Resources.Load<PresentationLibrary>("PresentationLibrary"); player = GetComponent<PlayerHealth>(); zombie = GetComponent<ZombieHealth>(); inventory = GetComponent<WeaponInventory>();
            foreach (var renderer in GetComponentsInChildren<SpriteRenderer>())
            {
                if (renderer.name.StartsWith("Body") || renderer.name == "Zombie visual") body = renderer;
                if (renderer.name == "Head" || renderer.name == "Aim marker") renderer.enabled = false;
            }
            if (body != null) { body.transform.localScale = Vector3.one; tint = body.color; }
            last = transform.position; growl = 1 + GetEntityId().GetHashCode() % 5;
        }
        public void Simulate(float seconds)
        {
            if (body == null || library == null || seconds <= 0) return;
            var current = (Vector2)transform.position; var speed = Vector2.Distance(current, last) / seconds; last = current;
            var dead = player != null ? !player.IsAlive : zombie != null && zombie.IsDead;
            if (wasDead && !dead) { Trigger(ActorPose.Spawn, 0.5f); PresentationSystem.Emit(gameObject, Cue.Spawn, current, replicate: false); }
            wasDead = dead; timer = Mathf.Max(0, timer - seconds); time += seconds;
            Pose = dead ? ActorPose.Dead : timer > 0 ? triggered : GetComponent<PlayerController2D>()?.IsDodging == true ? ActorPose.Dodge : inventory?.Current?.IsReloading == true ? ActorPose.Reload : speed > 5 ? ActorPose.Run : speed > 0.15f ? ActorPose.Walk : inventory != null ? ActorPose.Aim : ActorPose.Idle;
            var frames = player != null || zombie == null ? library.playerFrames : library.zombieFrames;
            var frame = (int)(time * (Pose == ActorPose.Run ? 14 : Pose == ActorPose.Walk ? 9 : 4)) % 2;
            body.sprite = frames[(int)Pose * 2 + frame];
            var number = GetComponent<LocalPlayerView>()?.Number ?? GetComponent<Networking.NetworkPlayer>()?.Number ?? 0;
            if (number > 0) tint = PlayerPalette.ForNumber(number); else if (zombie != null) tint = zombie.Data.color;
            body.color = Pose == ActorPose.Hurt ? Color.white : dead ? new Color(0.4f, 0.18f, 0.25f) : tint;
            if (speed > 0.2f && speed < 12 && !dead)
            {
                step -= seconds; if (step <= 0) { step = speed > 5 ? 0.23f : 0.38f; PresentationSystem.Emit(gameObject, Cue.Step, current, replicate: false); }
            }
            if (zombie != null && !dead) { growl -= seconds; if (growl <= 0) { growl = 3 + Mathf.Abs(GetEntityId().GetHashCode() % 4); PresentationSystem.Emit(gameObject, Cue.Growl, current, replicate: false); } }
        }
        private void LateUpdate() => Simulate(Time.deltaTime);
    }
}
