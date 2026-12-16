using System;
using System.IO;
using UnityEditor;
using UnityEngine;
namespace ZombieSurvival.Editor
{
    [InitializeOnLoad] public static class PhaseFifteenSuite
    {
        private const string Stage = "ZS.Phase15Suite.Stage", Pending = "ZS.Phase15Suite.Pending";
        private static readonly string[] Reports = { "phase15-settings-results.txt", "phase15-play-results.txt", "phase4-results.txt", "phase8-results.txt", "phase13-results.txt", "phase14-network.txt" };
        private static readonly string[] Destinations = { "PHASE15_SETTINGS_RESULTS.txt", "PHASE15_PLAY_RESULTS.txt", "PHASE15_ZOMBIE_REGRESSION_RESULTS.txt", "PHASE15_LOCAL_REGRESSION_RESULTS.txt", "PHASE15_UI_REGRESSION_RESULTS.txt", "PHASE15_NETWORK_REGRESSION_RESULTS.txt" };
        private static double readyAt;
        static PhaseFifteenSuite()
        {
            readyAt = EditorApplication.timeSinceStartup + 6;
            EditorApplication.projectChanged += () => readyAt = EditorApplication.timeSinceStartup + 6;
            UnityEditor.Compilation.CompilationPipeline.compilationFinished += _ => readyAt = EditorApplication.timeSinceStartup + 6;
            EditorApplication.update += Tick;
        }
        [MenuItem("Tools/Zombie Survival/Validate Phase 15 Full Suite")]
        public static void Validate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || SessionState.GetInt(Stage, -1) >= 0) return;
            Directory.CreateDirectory("Temp"); File.WriteAllText("Temp/phase15-suite-status.txt", "STARTED " + DateTime.Now.ToString("O")); SessionState.SetInt(Stage, 0); SessionState.SetBool(Pending, false);
        }
        private static void Tick()
        {
            if (File.Exists("Temp/phase15-suite-request.txt") && EditorApplication.timeSinceStartup >= readyAt && !EditorApplication.isUpdating && !EditorApplication.isCompiling && !EditorApplication.isPlayingOrWillChangePlaymode)
            { File.Delete("Temp/phase15-suite-request.txt"); SessionState.SetInt(Stage, -1); SessionState.SetBool(Pending, false); Validate(); }
            var stage = SessionState.GetInt(Stage, -1);
            if (stage < 0 || EditorApplication.isCompiling || EditorApplication.isPlayingOrWillChangePlaymode) return;
            try
            {
                if (SessionState.GetBool(Pending, false))
                {
                    var report = Path.Combine("Temp", Reports[stage]); if (!File.Exists(report)) return;
                    var content = File.ReadAllText(report); File.Copy(report, Path.Combine("Documentation", Destinations[stage]), true);
                    if (content.Contains("FAILED")) { File.AppendAllText("Temp/phase15-suite-status.txt", "\nFAILED " + Reports[stage]); SessionState.SetInt(Stage, -1); return; }
                    File.AppendAllText("Temp/phase15-suite-status.txt", "\nPASSED " + Reports[stage]); stage++; SessionState.SetInt(Stage, stage); SessionState.SetBool(Pending, false);
                }
                if (stage >= Reports.Length) { File.AppendAllText("Temp/phase15-suite-status.txt", "\nPHASE 15 SUITE PASSED"); SessionState.SetInt(Stage, -1); return; }
                var path = Path.Combine("Temp", Reports[stage]); if (File.Exists(path)) File.Delete(path);
                SessionState.SetBool(Pending, true);
                switch (stage)
                {
                    case 0: PhaseFifteenValidation.Validate(); break;
                    case 1: PhaseFifteenPlayValidation.Validate(); break;
                    case 2: PhaseFourValidation.Validate(); break;
                    case 3: PhaseEightValidation.Validate(); break;
                    case 4: PhaseThirteenValidation.Validate(); break;
                    case 5: PhaseFourteenValidation.ValidateNetwork(); break;
                }
            }
            catch (Exception e) { SessionState.SetInt(Stage, -1); File.AppendAllText("Temp/phase15-suite-status.txt", "\nFAILED " + e); Debug.LogException(e); }
        }
    }
}
