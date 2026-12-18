using System;
using System.IO;
using System.IO.Compression;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ZombieSurvival.Editor
{
    public static class StreetReleaseBuild
    {
        public const string Folder = "Builds/ZombieSurvival2D-Calles-Mejoradas-LAN";
        public const string Archive = Folder + ".zip";

        [MenuItem("Tools/Zombie Survival/Build Streets Windows and ZIP")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Sal de Play antes de crear la build.");
            StreetVisualValidation.Validate();
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[]
                {
                    CompleteProjectGenerator.Root + "/Scenes/MainMenu.unity",
                    CompleteProjectGenerator.Root + "/Scenes/NetworkTest.unity",
                    CompleteProjectGenerator.Root + "/Scenes/LocalTest.unity"
                },
                target = BuildTarget.StandaloneWindows64,
                locationPathName = Folder + "/ZombieSurvival2D.exe",
                options = BuildOptions.Development
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Street build failed: " + report.summary.result);
            var pending = Archive + ".pending";
            if (File.Exists(pending)) File.Delete(pending);
            ZipFile.CreateFromDirectory(Folder, pending, System.IO.Compression.CompressionLevel.Optimal, true);
            File.Copy(pending, Archive, true); File.Delete(pending);
            File.WriteAllText("Documentation/STREET_BUILD_RESULTS.txt",
                "STREET BUILD PASSED\n" + DateTimeOffset.Now.ToString("O") + "\n" +
                "Windows x64, Development; MainMenu, NetworkTest, LocalTest.\n" +
                "Archive: " + Archive + "\nSize: " + new FileInfo(Archive).Length + " bytes\n");
            Debug.Log("STREET BUILD PASSED: " + Path.GetFullPath(Archive));
        }
    }
}
