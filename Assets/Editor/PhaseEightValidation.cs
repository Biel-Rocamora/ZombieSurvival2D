using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using ZombieSurvival.Player;
using ZombieSurvival.UI;
using Object = UnityEngine.Object;
namespace ZombieSurvival.Editor
{
    [InitializeOnLoad] public static class PhaseEightValidation
    {
        [MenuItem("Tools/Zombie Survival/Validate Phase 8")]
        public static async void Validate()
        {
            if (EditorApplication.isPlaying) { await Run(); return; }
            SessionState.SetBool("ZombieSurvival.Phase8", true); EditorApplication.EnterPlaymode();
        }
        static PhaseEightValidation()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("ZombieSurvival.Phase8", false)) return;
                SessionState.EraseBool("ZombieSurvival.Phase8");
                EditorApplication.delayCall += async () => { try { await Run(); } finally { EditorApplication.ExitPlaymode(); } };
            };
        }
        private static async Task Run()
        {
            var report = new StringBuilder(); var devices = new List<Gamepad>(); var errors = 0;
            Application.LogCallback capture = (message, stack, type) => { report.AppendLine(type + ": " + message); if (type == LogType.Error || type == LogType.Exception) errors++; };
            Application.logMessageReceived += capture;
            try
            {
                for (var count = 2; count <= 4; count++)
                {
                    var rects = SplitScreenLayout.ForCount(count);
                    Require(Mathf.Abs(rects.Sum(r => r.width * r.height) - 1) < 0.0001f, "Viewport coverage");
                    for (var i = 0; i < rects.Length; i++) for (var j = i + 1; j < rects.Length; j++) Require(!rects[i].Overlaps(rects[j]), "Viewport overlap");
                }
                Require(SplitScreenLayout.ForCount(3)[0] == new Rect(0, 0.5f, 1, 0.5f), "Three player layout"); Pass("two/three/four camera rectangles cover screen without overlap");
                var area = new Rect(320, 100, 640, 360);
                foreach (var direction in new[] { Vector2.up, Vector2.down, Vector2.left, Vector2.right, Vector2.one, -Vector2.one }) Require(area.Contains(PlayerDirectionIndicator.EdgePoint(area, direction)), "Arrow outside viewport");
                Pass("direction indicator edge positions stay within each viewport");
                for (var i = 0; i < 3; i++) devices.Add(InputSystem.AddDevice<Gamepad>());
                var operation = SceneManager.LoadSceneAsync(CompleteProjectGenerator.Root + "/Scenes/LocalTest.unity"); while (!operation.isDone) await Task.Yield(); await Wait(0.1f);
                var manager = Object.FindAnyObjectByType<LocalMultiplayerManager>();
                Require(!manager.StartLocal(4, new[] { devices[0], devices[0], devices[1] }, false), "Duplicate device accepted");
                for (var count = 2; count <= 4; count++)
                {
                    Require(manager.StartLocal(count, devices.ToArray(), false), "Local start rejected"); await Wait(0.1f);
                    Require(manager.Players.Count == count && manager.Cameras.Count == count, "Actor/camera count");
                    Require(manager.Players.Select(p => p.GetComponent<LocalPlayerInput>().AssignedDeviceId).Distinct().Count() == count, "Device pairing collision");
                    for (var i = 0; i < count; i++) Require(manager.Cameras[i].rect == SplitScreenLayout.ForCount(count)[i] && manager.Cameras[i].GetComponent<PlayerDirectionIndicator>() != null, "Missing per-player view");
                    manager.StopLocal(); await Wait(0.05f);
                }
                Pass("local sessions 2/3/4 with distinct devices, cameras, HUD/markers; duplicate devices rejected");
                manager.UseKeyboardForFirst = false;
                Require(manager.StartLocal(2, devices.ToArray(), false), "All-gamepad mode rejected");
                Require(manager.Players[0].GetComponent<LocalPlayerInput>().AssignedDeviceId == devices[0].deviceId, "First gamepad not paired");
                manager.StopLocal(); await Wait(0.05f); manager.UseKeyboardForFirst = true;
                Require(manager.StartLocal(4, devices.ToArray(), false), "Four player start"); await Wait(0.1f);
                foreach (var player in manager.Players) player.GetComponent<LocalPlayerInput>().enabled = false;
                var positions = manager.Players.Select(p => p.GetComponent<Rigidbody2D>().position).ToArray();
                InputSystem.QueueStateEvent(devices[0], new GamepadState { leftStick = Vector2.right }); InputSystem.Update();
                manager.Players[1].GetComponent<LocalPlayerInput>().SampleForValidation(); await Wait(0.25f);
                Require(Vector2.Distance(positions[1], manager.Players[1].GetComponent<Rigidbody2D>().position) > 0.15f, "Assigned pad did not move its player");
                Require(Vector2.Distance(positions[0], manager.Players[0].GetComponent<Rigidbody2D>().position) < 0.05f && Vector2.Distance(positions[2], manager.Players[2].GetComponent<Rigidbody2D>().position) < 0.05f, "Input leaked to another player");
                InputSystem.QueueStateEvent(devices[0], new GamepadState()); InputSystem.Update(); manager.Players[1].GetComponent<LocalPlayerInput>().SampleForValidation();
                InputSystem.RemoveDevice(devices[1]);
                Require(!manager.Players[2].GetComponent<LocalPlayerInput>().DeviceAvailable, "Disconnected device still active");
                manager.StopLocal(); Pass("virtual gamepad moves only assigned player; device disconnect detected; cleanup succeeds");
                Require(errors == 0, "Runtime errors logged"); report.AppendLine("PHASE 8 VERIFICATION PASSED");
            }
            catch (Exception exception) { report.AppendLine("PHASE 8 VERIFICATION FAILED: " + exception); Debug.LogException(exception); }
            finally { foreach (var device in devices) if (device.added) InputSystem.RemoveDevice(device); Application.logMessageReceived -= capture; File.WriteAllText("Temp/phase8-results.txt", report.ToString()); }
        }
        private static async Task Wait(float seconds) { var end = Time.realtimeSinceStartup + seconds; while (Time.realtimeSinceStartup < end) { Require(EditorApplication.isPlaying, "Interrupted"); await Task.Yield(); } }
        private static void Pass(string name) => Debug.Log("PASS: " + name);
        private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
    }
}
