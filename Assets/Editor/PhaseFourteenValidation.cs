using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using ZombieSurvival.Persistence;
using ZombieSurvival.Player;
using ZombieSurvival.Presentation;
using ZombieSurvival.UI;
using ZombieSurvival.Weapons;
using ZombieSurvival.Zombies;
using Object = UnityEngine.Object;
namespace ZombieSurvival.Editor
{
    [InitializeOnLoad] public static class PhaseFourteenValidation
    {
        [MenuItem("Tools/Zombie Survival/Validate Phase 14 Presentation")]
        public static void Validate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            CompleteProjectGenerator.Generate(); var identity = Identity(); CompleteProjectGenerator.Generate();
            if (identity != Identity()) throw new InvalidOperationException("Presentation generation changed GUIDs");
            EditorApplication.ExecuteMenuItem("Window/General/Game"); SessionState.SetBool("ZombieSurvival.Phase14", true); EditorApplication.EnterPlaymode();
        }
        private static string Identity() => string.Join("|", AssetDatabase.FindAssets("", new[] { CompleteProjectGenerator.Root + "/Presentation" }).OrderBy(x => x)) + AssetDatabase.AssetPathToGUID(CompleteProjectGenerator.Root + "/Resources/PresentationLibrary.asset");
        static PhaseFourteenValidation()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("ZombieSurvival.Phase14", false)) return;
                SessionState.EraseBool("ZombieSurvival.Phase14"); EditorApplication.delayCall += async () => { try { await Run(); } finally { EditorApplication.ExitPlaymode(); } };
            };
        }
        private static async Task Run()
        {
            var report = new StringBuilder(); var errors = 0; var volume = AudioListener.volume;
            Application.LogCallback capture = (message, stack, type) => { if (type == LogType.Error || type == LogType.Exception) { errors++; report.AppendLine(type + ": " + message); } }; Application.logMessageReceived += capture;
            try
            {
                var library = Resources.Load<PresentationLibrary>("PresentationLibrary"); Require(library != null && library.sounds.Length == Enum.GetValues(typeof(Cue)).Length, "Library completeness");
                foreach (var clip in library.sounds.Concat(new[] { library.menuMusic, library.combatMusic }))
                {
                    Require(clip != null && clip.channels == 1 && clip.length > 0.05f, "Audio clip metadata"); clip.LoadAudioData(); var samples = new float[clip.samples]; Require(clip.GetData(samples, 0), "Audio samples unavailable");
                    Require(samples.All(v => !float.IsNaN(v) && !float.IsInfinity(v) && Mathf.Abs(v) < 0.97f) && samples.Sum(v => (double)v * v) / samples.Length > 0.00001, "Silent, non-finite or clipped audio: " + clip.name);
                }
                Require(library.menuMusic.length >= 7.9f && library.combatMusic.length >= 7.9f, "Music loop length");
                foreach (var frames in new[] { library.playerFrames, library.zombieFrames }) { Require(frames.Length == 20 && frames.All(s => s != null && s.rect.size == new Vector2(32, 32)), "Animation frames"); }
                foreach (var name in new[] { "Player", "CombatPlayer", "SurvivalPlayer", "ZombieNormal", "ZombieRunner", "ZombieTank", "ZombieToxic", "ZombieExplosive", "ZombieBoss" }) Require(AssetDatabase.LoadAssetAtPath<GameObject>(CompleteProjectGenerator.Root + "/Prefabs/" + name + ".prefab").GetComponent<ActorPresentation>() != null, "Missing actor animation " + name);
                report.AppendLine("PASS: idempotent GUIDs, 17 original mono WAVs, finite/non-silent/unclipped samples, two 8s loops, 40 animation frames and all nine character prefabs");
                SaveManager.ValidationRoot = Path.GetFullPath("Temp/AudioProfile-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(SaveManager.Root);
                File.WriteAllText(Path.Combine(SaveManager.Root, "settings.json"), "{\"version\":1,\"volume\":0.4}"); SettingsUI.Load();
                Require(SettingsUI.Data.version == 2 && Mathf.Approximately(SettingsUI.Data.musicVolume, 0.6f) && Mathf.Approximately(SettingsUI.Data.effectsVolume, 0.8f), "Audio settings migration");
                SettingsUI.Data.musicVolume = 0.1f; SettingsUI.Data.effectsVolume = 0; Require(SettingsUI.Save(), "Audio settings save"); SettingsUI.Load(); Require(SettingsUI.Data.effectsVolume == 0 && Mathf.Approximately(SettingsUI.Data.musicVolume, 0.1f), "Independent gains lost");
                var op = EditorSceneManager.LoadSceneAsyncInPlayMode(CompleteProjectGenerator.Root + "/Scenes/PresentationTest.unity", new LoadSceneParameters(LoadSceneMode.Single)); while (!op.isDone) await Task.Yield(); await Wait(0.2f);
                var system = PresentationSystem.For(SceneManager.GetActiveScene()); var actor = Object.FindAnyObjectByType<PlayerHealth>(); var spawner = Object.FindAnyObjectByType<ZombieSpawner>(); spawner.SetAuthority(false); spawner.Clear();
                Require(system != null && system.ParticleCapacity == 192 && system.VoiceCapacity == 24, "Pool configuration"); var objects = system.transform.childCount;
                foreach (Cue cue in Enum.GetValues(typeof(Cue))) system.Play(new VisualEvent { cue = cue, position = actor.transform.position });
                for (var i = 0; i < 1000; i++) system.Play(new VisualEvent { cue = Cue.Explosion, position = actor.transform.position });
                Require(system.transform.childCount == objects && system.ActiveParticles <= 192, "Effect pool grew"); system.Tick(2); Require(system.ActiveParticles == 0, "Pool lifetime/reuse");
                var invalid = system.RemoteEventCount; system.Receive(new VisualEvent { cue = Cue.Hurt, position = new Vector2(float.NaN, 0) }); Require(system.RemoteEventCount == invalid, "Invalid cosmetic payload accepted");
                var animation = actor.GetComponent<ActorPresentation>(); foreach (ActorPose pose in Enum.GetValues(typeof(ActorPose))) { animation.Trigger(pose, 1); animation.Simulate(0.02f); Require(animation.Pose == pose, "Animation pose " + pose); }
                animation.Trigger(ActorPose.Idle, 0.01f); var before = system.EventCount;
                actor.ReceiveDamage(new DamageInfo(null, 30, actor.transform.position, Vector2.zero)); actor.Heal(20); Require(system.EventCount >= before + 2 && actor.Health == 90, "Damage/heal event integration");
                var weapon = actor.GetComponent<WeaponController>(); Require(weapon.TryFire() && weapon.TryReload(), "Weapon cues fire/reload");
                report.AppendLine("PASS: migrated/persisted independent gains; 1000 explosions reuse 192 particles and 24 voices; expiry and invalid-payload guard; all ten poses; real damage/heal/fire/reload hooks");
                Directory.CreateDirectory("Documentation/PresentationPreviews");
                SettingsUI.Data.effectsVolume = 0.2f; system.Play(new VisualEvent { cue = Cue.Explosion, position = actor.transform.position + Vector3.up * 1.2f });
                await Wait(0.05f); ScreenCapture.CaptureScreenshot(Path.GetFullPath("Documentation/PresentationPreviews/Effects.png")); await Wait(0.3f);
                Require(Object.FindObjectsByType<AudioSource>().Any(a => a.isPlaying), "No audio source playback");
                Require(errors == 0, "Runtime errors logged"); report.AppendLine("PHASE 14 PRESENTATION PASSED");
            }
            catch (Exception e) { report.AppendLine("PHASE 14 PRESENTATION FAILED: " + e); Debug.LogException(e); }
            finally { SaveManager.ValidationRoot = null; SettingsUI.Load(); AudioListener.volume = volume; Application.logMessageReceived -= capture; File.WriteAllText("Temp/phase14-results.txt", report.ToString()); }
        }
        [MenuItem("Tools/Zombie Survival/Validate Phase 14 Network FX (four processes)")]
        public static async void ValidateNetwork()
        {
            var report = new StringBuilder();
            try
            {
                await PhaseTwelveValidation.RunNetwork(); var previous = File.ReadAllText("Temp/phase12-network.txt"); report.Append(previous);
                Require(previous.Contains("PHASE 12 NETWORK PASSED"), "Combat/theme regression failed");
                var folder = previous.Split('\n').Single(line => line.StartsWith("Evidence folder: ")).Substring("Evidence folder: ".Length).Trim();
                foreach (var role in new[] { "host", "client1", "client2", "client3" })
                {
                    var item = JsonUtility.FromJson<EffectsReport>(File.ReadAllText(Path.Combine(folder, role + ".json")));
                    Require(item.localEffects > 0 && (role == "host" || item.renderedRemoteEffects > 0 && item.renderedRemoteEffects == item.visualEvents), "Missing processed FX: " + role);
                    report.AppendLine(role + ": localEffects=" + item.localEffects + ", server FX processed=" + item.renderedRemoteEffects + ", messages received=" + item.visualEvents);
                }
                report.AppendLine("PHASE 14 NETWORK FX PASSED");
            }
            catch (Exception e) { report.AppendLine("PHASE 14 NETWORK FX FAILED: " + e); Debug.LogException(e); }
            finally { File.WriteAllText("Temp/phase14-network.txt", report.ToString()); }
        }
        [Serializable] private sealed class EffectsReport { public int localEffects, visualEvents, renderedRemoteEffects; }
        private static async Task Wait(float seconds) { var end = Time.realtimeSinceStartup + seconds; while (Time.realtimeSinceStartup < end) { Require(EditorApplication.isPlaying, "Validation interrupted"); await Task.Yield(); } }
        private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
    }
}
