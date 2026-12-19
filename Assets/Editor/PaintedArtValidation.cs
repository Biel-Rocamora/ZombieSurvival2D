using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using ZombieSurvival.Maps;
using ZombieSurvival.Presentation;
using ZombieSurvival.Zombies;

namespace ZombieSurvival.Editor
{
    public static class PaintedArtValidation
    {
        [MenuItem("Tools/Zombie Survival/Validate Painted Art")]
        public static void Validate()
        {
            var report = new System.Text.StringBuilder();
            if (!PaintedWorldArt.HasMaterials) throw new Exception("Missing painted terrain");
            foreach (ZombieKind kind in Enum.GetValues(typeof(ZombieKind)))
                foreach (ActorPose pose in Enum.GetValues(typeof(ActorPose)))
                    for (var frame = 0; frame < 8; frame++)
                        if (PaintedWorldArt.Actor(true, pose, frame, kind) == null || PaintedWorldArt.Actor(false, pose, frame) == null)
                            throw new Exception("Missing actor sprite");
            report.AppendLine("PASS: survivor and all six zombie kinds, every pose and stride frame resolve.");
            foreach (MapTheme theme in Enum.GetValues(typeof(MapTheme)))
            {
                IllustratedArt.PrepareTiles(theme);
                for (var surface = 0; surface < 5; surface++)
                    for (var y = 0; y < 4; y++) for (var x = 0; x < 4; x++)
                        if (IllustratedArt.Floor(theme, surface, x, y).sprite == null) throw new Exception("Missing floor");
                for (var mask = 0; mask < 16; mask++)
                    if (IllustratedArt.Wall(theme, mask).sprite == null) throw new Exception("Missing wall");
                for (var seed = 0; seed < 100; seed++) MapValidator.Validate(MapLayoutGenerator.Generate(seed, theme: theme));
                report.AppendLine("PASS: " + theme + ": all floor phases, 16 wall masks and 100 map layouts.");
            }
            Directory.CreateDirectory("Documentation");
            File.WriteAllText("Documentation/PAINTED_ART_RESULTS.txt", DateTime.Now.ToString("O") + "\n" + report);
            Debug.Log(report.ToString());
        }
    }
}
