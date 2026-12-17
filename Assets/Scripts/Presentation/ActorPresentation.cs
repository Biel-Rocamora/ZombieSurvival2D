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
        private PlayerController2D motor;
        private Vector2 last;
        private float time, step, growl, timer = 0.45f;
        private ActorPose triggered = ActorPose.Spawn;
        private bool wasDead;
        private Color tint;
        public ActorPose Pose { get; private set; }
        public void Trigger(ActorPose pose, float seconds) { triggered = pose; timer = seconds; }
        private void Awake()
        {
            library = Resources.Load<PresentationLibrary>("PresentationLibrary"); player = GetComponent<PlayerHealth>(); zombie = GetComponent<ZombieHealth>(); inventory = GetComponent<WeaponInventory>(); motor = GetComponent<PlayerController2D>();
            foreach (var renderer in GetComponentsInChildren<SpriteRenderer>())
            {
                if (renderer.name.StartsWith("Body") || renderer.name == "Zombie visual") body = renderer;
                if (renderer.name == "Head" || renderer.name == "Aim marker") renderer.enabled = false;
            }
            if (body != null) { body.transform.localScale = Vector3.one; body.sortingOrder = 5; tint = body.color; body.sprite = IllustratedArt.Actor(zombie != null, ActorPose.Spawn, 0); }
            if (library != null && library.glow != null)
            {
                var shadow = new GameObject("Soft actor shadow", typeof(SpriteRenderer)); shadow.transform.SetParent(transform, false);
                shadow.transform.localPosition = new Vector3(0, -0.07f, 0); shadow.transform.localScale = new Vector3(1.05f, 0.8f, 1);
                var renderer = shadow.GetComponent<SpriteRenderer>(); renderer.sprite = library.glow; renderer.sharedMaterial = library.material;
                renderer.color = new Color(0.02f, 0.03f, 0.03f, 0.45f); renderer.sortingOrder = -1;
            }
            last = transform.position; growl = 1 + GetEntityId().GetHashCode() % 5;
        }
        public void Simulate(float seconds)
        {
            if (body == null || library == null || seconds <= 0) return;
            var current = (Vector2)transform.position; var speed = Vector2.Distance(current, last) / seconds; last = current;
            var dead = player != null ? !player.IsAlive : zombie != null && zombie.IsDead;
            if (wasDead && !dead) { Trigger(ActorPose.Spawn, 0.5f); PresentationSystem.Emit(gameObject, Cue.Spawn, current, replicate: false); }
            wasDead = dead; timer = Mathf.Max(0, timer - seconds); time += seconds;
            Pose = dead ? ActorPose.Dead : timer > 0 ? triggered : motor?.IsDodging == true ? ActorPose.Dodge : inventory?.Current?.IsReloading == true ? ActorPose.Reload : speed > 5 ? ActorPose.Run : speed > 0.15f ? ActorPose.Walk : inventory != null ? ActorPose.Aim : ActorPose.Idle;
            var moving = Pose == ActorPose.Run || Pose == ActorPose.Walk;
            var cycle = time * (Pose == ActorPose.Run ? 2.6f : 1.7f) * Mathf.PI * 2;
            var frame = moving ? (int)(time * (Pose == ActorPose.Run ? 21 : 14)) % IllustratedArt.FramesPerPose : 0;
            body.sprite = IllustratedArt.Actor(zombie != null, Pose, frame);
            var reduced = UI.SettingsUI.Data?.reducedEffects == true;
            var bounce = !reduced && moving ? Mathf.Sin(cycle * 2) * 0.025f : 0;
            var squash = Pose == ActorPose.Dodge ? -0.18f : Pose == ActorPose.Fire ? -0.06f * Mathf.Clamp01(timer / 0.12f) : 0;
            var targetScale = new Vector3(1 + bounce - squash * 0.4f, 1 - bounce + squash, 1);
            body.transform.localScale = Vector3.Lerp(body.transform.localScale, targetScale, 1 - Mathf.Exp(-seconds * 22));
            body.transform.localRotation = Quaternion.Euler(0, 0, !reduced && moving ? Mathf.Sin(cycle) * (zombie != null ? 5 : 2) : 0);
            var number = GetComponent<LocalPlayerView>()?.Number ?? GetComponent<Networking.NetworkPlayer>()?.Number ?? 0;
            if (number > 0) tint = PlayerPalette.ForNumber(number); else if (zombie != null) tint = zombie.Data.color;
            body.color = Pose == ActorPose.Hurt ? new Color(1, 0.6f, 0.5f) : dead ? new Color(0.55f, 0.45f, 0.42f) : Color.Lerp(Color.white, tint, zombie != null ? 0.15f : 0.38f);
            if (speed > 0.2f && speed < 12 && !dead)
            {
                step -= seconds; if (step <= 0) { step = speed > 5 ? 0.23f : 0.38f; PresentationSystem.Emit(gameObject, Cue.Step, current, replicate: false); }
            }
            if (zombie != null && !dead) { growl -= seconds; if (growl <= 0) { growl = 3 + Mathf.Abs(GetEntityId().GetHashCode() % 4); PresentationSystem.Emit(gameObject, Cue.Growl, current, replicate: false); } }
        }
        private void LateUpdate() => Simulate(Time.deltaTime);
    }
}
