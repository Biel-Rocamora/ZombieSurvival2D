using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using ZombieSurvival.Player;

namespace ZombieSurvival.Editor
{
    // Executable editor checks without requiring a test assembly or third-party dependency.
    [InitializeOnLoad]
    public static class PhaseTwoValidation
    {
        [MenuItem("Tools/Zombie Survival/Validate Phase 2")]
        public static void Validate()
        {
            if (EditorApplication.isPlaying)
            {
                RunPhysicalChecks();
                return;
            }
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Wait for the Play mode transition.");
            SessionState.SetBool("ZombieSurvival.PhysicsValidation", true);
            EditorApplication.EnterPlaymode();
        }

        static PhaseTwoValidation()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.EnteredPlayMode ||
                    !SessionState.GetBool("ZombieSurvival.PhysicsValidation", false)) return;
                SessionState.EraseBool("ZombieSurvival.PhysicsValidation");
                EditorApplication.delayCall += () =>
                {
                    try { RunPhysicalChecks(); }
                    catch (Exception exception) { Debug.LogException(exception); }
                    finally { EditorApplication.ExitPlaymode(); }
                };
            };
        }

        private static void RunPhysicalChecks()
        {
            var report = new StringBuilder();
            Application.LogCallback capture = (message, stack, type) => report.AppendLine(type + ": " + message);
            Application.logMessageReceived += capture;
            try
            {
                RunCases();
                report.AppendLine("PHYSICS VERIFICATION PASSED");
            }
            catch (Exception exception)
            {
                report.AppendLine("PHYSICS VERIFICATION FAILED: " + exception);
                throw;
            }
            finally
            {
                Application.logMessageReceived -= capture;
                File.WriteAllText("Temp/phase2-physics-results.txt", report.ToString());
            }
        }

        private static void RunCases()
        {
            Check("walking and normalized diagonal", (motor, body, physics) =>
            {
                motor.SetMovementInput(Vector2.right, false);
                Step(motor, physics, 25);
                Near(body.linearVelocity.magnitude, 4.5f, 0.02f, "Walk speed");
                motor.SetMovementInput(Vector2.one, false);
                Step(motor, physics, 25);
                Near(body.linearVelocity.magnitude, 4.5f, 0.02f, "Diagonal speed");
                motor.SetMovementInput(Vector2.right, true);
                Step(motor, physics, 25);
                Near(body.linearVelocity.magnitude, 6.5f, 0.02f, "Run speed");
                motor.SetMovementInput(Vector2.zero, false);
                Step(motor, physics, 25);
                Near(body.linearVelocity.magnitude, 0, 0.01f, "Deceleration");
            });
            Check("dodge distance and cooldown", (motor, body, physics) =>
            {
                motor.SetMovementInput(Vector2.right, false);
                motor.RequestDodge();
                Step(motor, physics, 13);
                Near(body.position.x, 2, 0.03f, "Dodge distance over 0.25 seconds");
                Require(!motor.IsDodging, "Dodge must end");
                Require(motor.CooldownRemaining > 1.7f, "Cooldown must remain");
                motor.RequestDodge();
                Step(motor, physics, 1);
                Require(!motor.IsDodging, "Cooldown rejects second dodge");
                motor.SetMovementInput(Vector2.zero, false);
                Step(motor, physics, 100);
                motor.SetMovementInput(Vector2.up, false);
                motor.RequestDodge();
                Step(motor, physics, 1);
                Require(motor.IsDodging, "Dodge becomes available again");
            });
            Check("thin wall blocks dodge", (motor, body, physics) =>
            {
                var wall = new GameObject("Thin wall");
                SceneManager.MoveGameObjectToScene(wall, body.gameObject.scene);
                wall.transform.position = new Vector3(1, 0);
                wall.AddComponent<BoxCollider2D>().size = new Vector2(0.2f, 4);
                Physics2D.SyncTransforms();
                motor.SetMovementInput(Vector2.right, false);
                motor.RequestDodge();
                Step(motor, physics, 20);
                Require(body.position.x <= 0.56f, "Player crossed thin wall");
                Require(body.position.x > 0.3f, "Player should approach wall");
            });
            Check("aim rotation", (motor, body, physics) =>
            {
                for (var i = 0; i < 10; i++)
                {
                    motor.AimAt(body.position + Vector2.right);
                    Step(motor, physics, 1);
                }
                Near(Mathf.DeltaAngle(body.rotation, -90), 0, 0.1f, "Aim to the right");
            });
            Check("triggers do not block dodge", (motor, body, physics) =>
            {
                var trigger = new GameObject("Trigger");
                SceneManager.MoveGameObjectToScene(trigger, body.gameObject.scene);
                trigger.transform.position = new Vector3(1, 0);
                var collider = trigger.AddComponent<BoxCollider2D>();
                collider.isTrigger = true;
                Physics2D.SyncTransforms();
                motor.SetMovementInput(Vector2.right, false);
                motor.RequestDodge();
                Step(motor, physics, 13);
                Near(body.position.x, 2, 0.03f, "Trigger must not block");
            });
            Debug.Log("Phase 2 physical validation PASSED (five cases). Camera and real input still require Play mode checks.");
        }

        [MenuItem("Tools/Zombie Survival/Validate Generator Idempotence")]
        public static void ValidateIdempotence()
        {
            CompleteProjectGenerator.Generate();
            var before = Snapshot();
            CompleteProjectGenerator.Generate();
            var after = Snapshot();
            Require(before.SequenceEqual(after), "Generator changed existing resources.");
            Debug.Log("Generator idempotence PASSED: generated paths and SHA256 hashes unchanged.");
        }

        private static string[] Snapshot()
        {
            using (var hash = SHA256.Create())
                return Directory.GetFiles(CompleteProjectGenerator.Root, "*", SearchOption.AllDirectories)
                    .OrderBy(p => p, StringComparer.Ordinal)
                    .Select(p => p + ":" + Convert.ToBase64String(hash.ComputeHash(File.ReadAllBytes(p)))).ToArray();
        }
        private static void Check(string name, Action<PlayerController2D, Rigidbody2D, PhysicsScene2D> test)
        {
            var scene = SceneManager.CreateScene("Phase2 validation " + Guid.NewGuid(),
                new CreateSceneParameters(LocalPhysicsMode.Physics2D));
            var settings = ScriptableObject.CreateInstance<PlayerMovementSettings>();
            try
            {
                var obj = new GameObject("Validation Player", typeof(Rigidbody2D), typeof(CircleCollider2D));
                SceneManager.MoveGameObjectToScene(obj, scene);
                obj.GetComponent<CircleCollider2D>().radius = 0.35f;
                var motor = obj.AddComponent<PlayerController2D>();
                // Edit mode does not dispatch MonoBehaviour.Awake automatically.
                motor.SendMessage("Awake");
                motor.Configure(settings);
                test(motor, obj.GetComponent<Rigidbody2D>(), scene.GetPhysicsScene2D());
                Debug.Log("PASS: " + name);
            }
            finally
            {
                SceneManager.UnloadSceneAsync(scene);
                UnityEngine.Object.DestroyImmediate(settings);
            }
        }
        private static void Step(PlayerController2D motor, PhysicsScene2D physics, int count)
        {
            for (var i = 0; i < count; i++)
            {
                motor.Simulate(0.02f);
                physics.Simulate(0.02f);
            }
        }
        private static void Near(float actual, float expected, float tolerance, string label)
            => Require(Mathf.Abs(actual - expected) <= tolerance, label + ": actual=" + actual);
        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
    }
}