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
            BuildPackage(Folder, "Documentation/STREET_BUILD_RESULTS.txt");
        }

        public static void BuildPackage(string folder, string reportPath)
        {
            var archive = folder + ".zip";
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[]
                {
                    CompleteProjectGenerator.Root + "/Scenes/MainMenu.unity",
                    CompleteProjectGenerator.Root + "/Scenes/NetworkTest.unity",
                    CompleteProjectGenerator.Root + "/Scenes/LocalTest.unity"
                },
                target = BuildTarget.StandaloneWindows64,
                locationPathName = folder + "/ZombieSurvival2D.exe",
                options = BuildOptions.Development
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Street build failed: " + report.summary.result);
            var credits=Path.Combine(folder,"Audio-Credits");Directory.CreateDirectory(credits);
            foreach(var file in Directory.GetFiles("Assets/Resources/ActionAudio","*.txt"))File.Copy(file,Path.Combine(credits,Path.GetFileName(file)),true);
            var pending = archive + ".pending";
            if (File.Exists(pending)) File.Delete(pending);
            ZipFile.CreateFromDirectory(folder, pending, System.IO.Compression.CompressionLevel.Optimal, true);
            File.Copy(pending, archive, true); File.Delete(pending);
            File.WriteAllText(reportPath,
                "STREET BUILD PASSED\n" + DateTimeOffset.Now.ToString("O") + "\n" +
                "Windows x64, Development; MainMenu, NetworkTest, LocalTest.\n" +
                "Archive: " + archive + "\nSize: " + new FileInfo(archive).Length + " bytes\n");
            Debug.Log("WINDOWS BUILD PASSED: " + Path.GetFullPath(archive));
        }
    }
}
