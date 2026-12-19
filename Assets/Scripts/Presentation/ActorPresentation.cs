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
        private WeaponEffects effects;
        private PlayerController2D motor;
        private Vector2 last;
        private float step, growl, timer = 0.45f, actionDuration = 0.45f;
        private ModernActorRig rig;
        private LocalPlayerView localView;
        private Networking.NetworkPlayer networkView;
        private ActorPose triggered = ActorPose.Spawn;
        private bool wasDead;
        public ActorPose Pose { get; private set; }
        public void Trigger(ActorPose pose, float seconds) { triggered = pose; timer = actionDuration = Mathf.Max(0.01f, seconds); }
        private void Awake()
        {
            library = Resources.Load<PresentationLibrary>("PresentationLibrary"); player = GetComponent<PlayerHealth>(); zombie = GetComponent<ZombieHealth>(); inventory = GetComponent<WeaponInventory>(); effects = GetComponent<WeaponEffects>(); motor = GetComponent<PlayerController2D>();
            foreach (var renderer in GetComponentsInChildren<SpriteRenderer>())
            {
                if (renderer.name.StartsWith("Body") || renderer.name == "Zombie visual") body = renderer;
                if (renderer.name == "Head" || renderer.name == "Aim marker") renderer.enabled = false;
            }
            if (body != null)
            {
                body.transform.localScale = Vector3.one; body.sortingOrder = 5;
                if (library != null)
                {
                    var skin = new GameObject("Articulated overhead body"); skin.transform.SetParent(transform, false);
                    rig = skin.AddComponent<ModernActorRig>(); rig.Configure(library.material, zombie != null, zombie?.Data?.kind ?? ZombieKind.Normal, 1);
                    body.sprite = rig.Source; body.enabled = false;
                }
            }
            if (library != null && library.glow != null)
            {
                var shadow = new GameObject("Soft actor shadow", typeof(SpriteRenderer)); shadow.transform.SetParent(transform, false);
                shadow.transform.localPosition = new Vector3(0.025f, -0.09f, 0); shadow.transform.localScale = new Vector3(0.85f, 1.0f, 1);
                var renderer = shadow.GetComponent<SpriteRenderer>(); renderer.sprite = library.glow; renderer.sharedMaterial = library.material;
                renderer.color = new Color(0.02f, 0.03f, 0.03f, 0.45f); renderer.sortingOrder = -1;
            }
            last = transform.position; growl = 1 + GetEntityId().GetHashCode() % 5;
        }
        public void Simulate(float seconds)
        {
            if (body == null || library == null || seconds <= 0) return;
            var current = (Vector2)transform.position; var delta = current - last; var distance = delta.magnitude;
            var speed = distance < 1 ? distance / seconds : 0; last = current;
            var dead = player != null ? !player.IsAlive : zombie != null && zombie.IsDead;
            if (wasDead && !dead) { Trigger(ActorPose.Spawn, 0.5f); PresentationSystem.Emit(gameObject, Cue.Spawn, current, replicate: false); }
            wasDead = dead; timer = Mathf.Max(0, timer - seconds);
            Pose = dead ? ActorPose.Dead : timer > 0 ? triggered : motor?.IsDodging == true ? ActorPose.Dodge : inventory?.Current?.IsReloading == true ? ActorPose.Reload : speed > 5 ? ActorPose.Run : speed > 0.15f ? ActorPose.Walk : inventory != null ? ActorPose.Aim : ActorPose.Idle;
            var reduced = UI.SettingsUI.Data?.reducedEffects == true;
            if (zombie == null && localView == null && networkView == null) { localView = GetComponent<LocalPlayerView>(); networkView = GetComponent<Networking.NetworkPlayer>(); }
            var number = localView != null ? localView.Number : networkView != null ? networkView.Number : 0;
            body.color = Pose == ActorPose.Hurt ? new Color(1, 0.66f, 0.59f) : Color.white;
            if (rig != null)
            {
                rig.Configure(library.material, zombie != null, zombie?.Data?.kind ?? ZombieKind.Normal, number);
                body.sprite = rig.Source;
                if (effects != null)
                {
                    var weaponPosition = effects.VisualPosition;
                    var isMelee = inventory?.Current?.Data?.IsMelee == true;
                    var primary = inventory?.Current?.Data?.slot == WeaponSlot.Primary;
                    rig.SetWeaponAnchors(weaponPosition + new Vector2(0, -0.17f),
                        weaponPosition + (primary ? new Vector2(-0.06f, -0.03f) : new Vector2(-0.06f, -0.12f)), isMelee);
                }
                var localVelocity = (Vector2)transform.InverseTransformDirection(distance < 1 ? (Vector3)(delta / seconds) : Vector3.zero);
                rig.Animate(seconds, localVelocity, distance, Pose, timer / actionDuration, zombie != null,
                    zombie?.Data?.kind ?? ZombieKind.Normal, reduced, body.color);
            }
            if (speed > 0.2f && speed < 12 && !dead)
            {
                step -= seconds; if (step <= 0) { step = speed > 5 ? 0.23f : 0.38f; PresentationSystem.Emit(gameObject, Cue.Step, current, replicate: false); }
            }
            if (zombie != null && !dead) { growl -= seconds; if (growl <= 0) { growl = 3 + Mathf.Abs(GetEntityId().GetHashCode() % 4); PresentationSystem.Emit(gameObject, Cue.Growl, current, replicate: false); } }
        }
        private void LateUpdate() => Simulate(Time.deltaTime);
    }
}
