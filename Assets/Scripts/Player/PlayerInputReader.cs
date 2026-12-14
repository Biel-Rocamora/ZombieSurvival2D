using UnityEngine;
using UnityEngine.InputSystem;
using ZombieSurvival.Core;
namespace ZombieSurvival.Player
{
    [RequireComponent(typeof(PlayerController2D))]
    public sealed class PlayerInputReader : MonoBehaviour
    {
        [SerializeField] private Camera aimCamera;
        private PlayerController2D controller;
        private InputActionMap actions;
        private InputAction move;
        private InputAction sprint;
        private InputAction dodge;
        private InputAction pointer;
        public void Configure(Camera camera) => aimCamera = camera;

        private void Awake()
        {
            controller = GetComponent<PlayerController2D>();
            actions = new InputActionMap("Gameplay");
            move = actions.AddAction("Move", InputActionType.Value);
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
            sprint = actions.AddAction("Sprint", InputActionType.Button, "<Keyboard>/leftShift");
            sprint.AddBinding("<Keyboard>/rightShift");
            dodge = actions.AddAction("Dodge", InputActionType.Button, "<Keyboard>/space");
            pointer = actions.AddAction("Pointer", InputActionType.Value, "<Mouse>/position");
        }
        private void OnEnable() => actions.Enable();
        private void OnDisable()
        {
            actions.Disable();
            if (controller != null) controller.SetMovementInput(Vector2.zero, false);
        }
        private void OnDestroy() => actions.Dispose();

        private void Update()
        {
            var manager = GameManager.Instance;
            if (!Application.isFocused || (manager != null && manager.State.Current != GameState.Playing))
            {
                controller.SetMovementInput(Vector2.zero, false);
                return;
            }
            controller.SetMovementInput(move.ReadValue<Vector2>(), sprint.IsPressed());
            if (dodge.WasPressedThisFrame()) controller.RequestDodge();
        }
        private void FixedUpdate()
        {
            if (aimCamera == null) aimCamera = Camera.main;
            if (aimCamera == null || !Application.isFocused) return;
            var screen = pointer.ReadValue<Vector2>();
            if (!aimCamera.pixelRect.Contains(screen)) return;
            var ray = aimCamera.ScreenPointToRay(screen);
            var plane = new Plane(Vector3.forward, transform.position);
            if (plane.Raycast(ray, out var distance)) controller.AimAt(ray.GetPoint(distance));
        }
    }
}