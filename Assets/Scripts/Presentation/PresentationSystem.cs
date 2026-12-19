using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using ZombieSurvival.Networking;
using ZombieSurvival.Player;
using ZombieSurvival.UI;
namespace ZombieSurvival.Presentation
{
    public sealed class PresentationSystem : MonoBehaviour
    {
        private static readonly Dictionary<Scene, PresentationSystem> worlds = new Dictionary<Scene, PresentationSystem>();
        private PresentationLibrary library;
        private NetworkGameManager network;
        private LocalMultiplayerManager local;
        private readonly SpriteRenderer[] particles = new SpriteRenderer[192];
        private readonly Vector2[] velocity = new Vector2[192];
        private readonly float[] life = new float[192], duration = new float[192];
        private readonly AudioSource[] voices = new AudioSource[24];
        private AudioSource music;
        private Camera[] cameraBuffer = new Camera[8];
        private int particleIndex, voiceIndex;
        private string resultId;
        public int EventCount { get; private set; }
        public int RemoteEventCount { get; private set; }
        public int PlayedSounds { get; private set; }
        public int ParticleCapacity => particles.Length;
        public int VoiceCapacity => voices.Length;
        public int ActiveParticles { get { var n = 0; foreach (var t in life) if (t > 0) n++; return n; } }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Reset() => worlds.Clear();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] private static void Register() { SceneManager.sceneLoaded -= Loaded; SceneManager.sceneLoaded += Loaded; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] private static void Initial() => Install(SceneManager.GetActiveScene());
        private static void Loaded(Scene scene, LoadSceneMode mode) { if (mode == LoadSceneMode.Single) Install(scene); }
        private static void Install(Scene scene)
        {
            if (scene.name == "MainMenu" || scene.name == "NetworkTest" || scene.name == "LocalTest" || scene.name.EndsWith("Test"))
                if (!worlds.ContainsKey(scene)) { var obj = new GameObject("Audio and visual presentation"); SceneManager.MoveGameObjectToScene(obj, scene); obj.AddComponent<PresentationSystem>(); }
        }
        public static PresentationSystem For(Scene scene) => worlds.TryGetValue(scene, out var system) ? system : null;
        private void Awake()
        {
            worlds[gameObject.scene] = this; library = Resources.Load<PresentationLibrary>("PresentationLibrary");
            network = UnityEngine.Object.FindAnyObjectByType<NetworkGameManager>(); local = UnityEngine.Object.FindAnyObjectByType<LocalMultiplayerManager>();
            if (library == null) { enabled = false; return; }
            for (var i = 0; i < particles.Length; i++)
            {
                var obj = new GameObject("Pooled cosmetic " + i, typeof(SpriteRenderer)); obj.transform.SetParent(transform, false);
                var sprite = obj.GetComponent<SpriteRenderer>(); sprite.sprite = library.particle; sprite.sharedMaterial = library.material; sprite.sortingOrder = 8; particles[i] = sprite; obj.SetActive(false);
            }
            for (var i = 0; i < voices.Length; i++) { var obj = new GameObject("Pooled voice " + i, typeof(AudioSource)); obj.transform.SetParent(transform, false); voices[i] = obj.GetComponent<AudioSource>(); voices[i].playOnAwake = false; }
            music = gameObject.AddComponent<AudioSource>(); music.playOnAwake = false; music.loop = true;
        }
        private void OnDestroy() { if (worlds.TryGetValue(gameObject.scene, out var value) && value == this) worlds.Remove(gameObject.scene); }
        public static void Emit(GameObject context, Cue cue, Vector2 position, Vector2 direction = default, bool replicate = true, AudioFamily audioFamily = AudioFamily.Default)
        {
            if (context == null) return; var system = For(context.scene); if (system == null || system.library == null) return;
            var message = new VisualEvent { cue = cue, position = position, direction = direction, audioFamily = audioFamily }; system.Play(message);
            if (replicate && system.network != null && system.network.Session.Manager.IsServer) system.network.SendVisual(message);
        }
        public void Receive(VisualEvent message)
        {
            if (message == null || !Enum.IsDefined(typeof(Cue), message.cue) || !Finite(message.position) || !Finite(message.direction)) return;
            RemoteEventCount++; Play(message);
        }
        private static bool Finite(Vector2 p) => !float.IsNaN(p.x) && !float.IsNaN(p.y) && !float.IsInfinity(p.x) && !float.IsInfinity(p.y);
        public void Play(VisualEvent message)
        {
            if (library == null) return; EventCount++; Sound(message.cue, message.position, message.audioFamily);
            if (message.cue == Cue.Hurt || message.cue == Cue.Heal || message.cue == Cue.Attack)
                foreach (var actor in UnityEngine.Object.FindObjectsByType<ActorPresentation>())
                    if (actor.gameObject.scene == gameObject.scene && Vector2.Distance(actor.transform.position, message.position) < 0.6f)
                        actor.Trigger(message.cue == Cue.Hurt ? ActorPose.Hurt : message.cue == Cue.Attack ? ActorPose.Fire : ActorPose.Spawn, 0.18f);
            if (SettingsUI.Data?.reducedEffects == true) return;
            var color = message.cue == Cue.Heal || message.cue == Cue.Spawn ? new Color(0.12f, 1, 0.65f) : message.cue == Cue.Hurt ? new Color(0.85f, 0.03f, 0.25f) : new Color(1, 0.6f, 0.12f);
            var count = message.cue == Cue.Explosion ? 28 : message.cue == Cue.Hurt ? 9 : message.cue == Cue.Impact ? 5 : message.cue == Cue.Shot ? 4 : message.cue == Cue.Heal || message.cue == Cue.Spawn ? 12 : 0;
            for (var i = 0; i < count; i++)
            {
                var angle = (i * 137.5f + EventCount * 23) * Mathf.Deg2Rad; var dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                var smoke = message.cue == Cue.Explosion && i % 3 == 0;
                Particle(message.position, dir * (smoke ? 0.5f : 1 + i % 4), smoke ? new Color(0.32f, 0.35f, 0.4f, 0.6f) : color, smoke ? 0.7f : 0.07f + i % 3 * 0.025f, smoke ? 1.1f : 0.3f + i % 4 * 0.1f, smoke);
            }
            if (message.cue == Cue.Shot || message.cue == Cue.Explosion || message.cue == Cue.Heal || message.cue == Cue.Spawn)
                Particle(message.position, Vector2.zero, new Color(color.r, color.g, color.b, 0.5f), message.cue == Cue.Explosion ? 3 : 0.7f, 0.14f, true);
            if (message.cue == Cue.Shot) Particle(message.position, (message.direction == Vector2.zero ? Vector2.right : new Vector2(message.direction.y, -message.direction.x)) * 1.4f, new Color(0.9f, 0.72f, 0.3f), 0.045f, 0.8f, false);
            // The actor now performs its own fall; do not spawn the old cartoon corpse on top.
            if (message.cue == Cue.Death) Particle(message.position, Vector2.zero, new Color(0.32f, 0.12f, 0.09f, 0.55f), 0.45f, 0.65f, false);
        }
        private void Particle(Vector2 point, Vector2 heading, Color color, float scale, float seconds, bool glow)
        {
            var i = particleIndex++ % particles.Length; particles[i].sprite = glow ? library.glow : library.particle;
            particles[i].color = color; particles[i].transform.position = point; particles[i].transform.localScale = Vector3.one * scale;
            particles[i].transform.rotation = Quaternion.Euler(0, 0, i * 47); velocity[i] = heading; life[i] = duration[i] = seconds; particles[i].gameObject.SetActive(true);
        }
        private void Sound(Cue cue, Vector2 point, AudioFamily family)
        {
            var index = (int)cue;
            var clip = ActionAudio.Pick(cue,family);
            if(clip==null)clip=index<library.sounds.Length?library.sounds[index]:null;
            if(clip==null)return;
            var settings = SettingsUI.Data; var gain = settings?.effectsVolume ?? 0.8f;
            var distance = float.MaxValue; var pan = 0f;
            if (cameraBuffer.Length < Camera.allCamerasCount) cameraBuffer = new Camera[Camera.allCamerasCount];
            var cameraCount = Camera.GetAllCameras(cameraBuffer);
            for (var c = 0; c < cameraCount; c++)
            { var camera = cameraBuffer[c]; if (camera.enabled && camera.orthographic)
            {
                var d = Vector2.Distance(camera.transform.position, point);
                if (d < distance) { distance = d; pan = Mathf.Clamp((point.x - camera.transform.position.x) / 12, -0.75f, 0.75f); }
            }
            }
            var ui = cue == Cue.Button || cue == Cue.Victory || cue == Cue.Defeat;
            var volume = gain * (ui ? 0.6f : Mathf.Clamp01(1 - distance / 24) * (cue == Cue.Step ? 0.32f : cue == Cue.Shot ? 0.72f : 0.5f));
            if (volume <= 0) return; PlayedSounds++;
            if (Application.isBatchMode) return;
            var voice = voices[voiceIndex++ % voices.Length]; voice.Stop(); voice.clip = clip; voice.volume = volume; voice.panStereo = ui ? 0 : pan; voice.pitch = cue==Cue.Step?0.97f+(EventCount%7)*0.01f:1; voice.Play();
        }
        public void Tick(float seconds)
        {
            for (var i = 0; i < particles.Length; i++) if (life[i] > 0)
            {
                life[i] -= seconds; if (life[i] <= 0) { particles[i].gameObject.SetActive(false); continue; }
                particles[i].transform.position += (Vector3)(velocity[i] * seconds); velocity[i] *= Mathf.Exp(-seconds * 4);
                var c = particles[i].color; c.a = Mathf.Min(c.a, life[i] / duration[i]); particles[i].color = c;
            }
        }
        private void Update()
        {
            if (library == null) return; Tick(Time.deltaTime);
            var playing = network != null ? network.IsPlaying : local != null && local.Running && local.Result == null;
            var clip = playing ? library.combatMusic : library.menuMusic;
            if (music.clip != clip) { music.clip = clip; if (!Application.isBatchMode) music.Play(); }
            music.volume = (SettingsUI.Data?.musicVolume ?? 0.6f) * 0.28f;
            var result = network != null ? network.Result : local != null ? local.Result : null;
            if (result != null && result.id != resultId)
            {
                resultId = result.id; var won = local != null || network.LocalPlayer?.OwnerId == result.winnerId;
                Play(new VisualEvent { cue = won ? Cue.Victory : Cue.Defeat });
            }
        }
    }
}
