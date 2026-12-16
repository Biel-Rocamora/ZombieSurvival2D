using UnityEngine;
using UnityEngine.InputSystem;
using ZombieSurvival.Weapons;
namespace ZombieSurvival.Player
{
    public sealed class LocalPlayerInput : MonoBehaviour
    {
        private Gamepad pad;
        private Camera view;
        private bool keyboard;
        private PlayerController2D motor;
        private WeaponController combat;
        private PlayerHealth health;
        public int AssignedDeviceId => keyboard ? Keyboard.current?.deviceId ?? -1 : pad?.deviceId ?? -1;
        public bool DeviceAvailable => keyboard ? Keyboard.current != null && Mouse.current != null : pad != null && pad.added;
        public void Configure(Camera camera, Gamepad gamepad, bool useKeyboard)
        {
            view = camera; pad = gamepad; keyboard = useKeyboard;
            motor = GetComponent<PlayerController2D>(); combat = GetComponent<WeaponController>(); health = GetComponent<PlayerHealth>();
        }
        private void Update() => ReadControls(true);
#if UNITY_EDITOR
        public void SampleForValidation() => ReadControls(false);
#endif
        private void ReadControls(bool requireFocus)
        {
            if (motor == null) return;
            if (ZombieSurvival.UI.MainMenuUI.InputBlocked || GetComponent<ZombieSurvival.UI.PlayerShopUI>()?.IsOpen == true) { motor.SetMovementInput(Vector2.zero, false); return; }
            if ((requireFocus && !Application.isFocused) || !DeviceAvailable || !health.IsAlive) { motor.SetMovementInput(Vector2.zero, false); return; }
            Vector2 move; bool sprint, dodge, fire, melee, reload;
            var inventory = combat.Inventory;
            if (keyboard)
            {
                var keys = Keyboard.current; var mouse = Mouse.current;
                move = new Vector2((keys.dKey.isPressed ? 1 : 0) - (keys.aKey.isPressed ? 1 : 0), (keys.wKey.isPressed ? 1 : 0) - (keys.sKey.isPressed ? 1 : 0));
                sprint = keys.leftShiftKey.isPressed || keys.rightShiftKey.isPressed; dodge = keys.spaceKey.wasPressedThisFrame;
                reload = keys.rKey.wasPressedThisFrame; melee = mouse.rightButton.wasPressedThisFrame;
                fire = mouse.leftButton.wasPressedThisFrame || (mouse.leftButton.isPressed && inventory.Current?.Data.automatic == true);
                if (keys.digit1Key.wasPressedThisFrame) inventory.Select(WeaponSlot.Primary); if (keys.digit2Key.wasPressedThisFrame) inventory.Select(WeaponSlot.Secondary); if (keys.digit3Key.wasPressedThisFrame) inventory.Select(WeaponSlot.Knife);
                if (view.pixelRect.Contains(mouse.position.ReadValue()))
                {
                    var ray = view.ScreenPointToRay(mouse.position.ReadValue()); var plane = new Plane(Vector3.forward, transform.position);
                    if (plane.Raycast(ray, out var distance)) motor.AimAt(ray.GetPoint(distance));
                }
            }
            else
            {
                move = pad.leftStick.ReadValue(); sprint = pad.leftStickButton.isPressed || pad.leftShoulder.isPressed; dodge = pad.buttonSouth.wasPressedThisFrame;
                reload = pad.buttonWest.wasPressedThisFrame; melee = pad.rightShoulder.wasPressedThisFrame;
                fire = pad.rightTrigger.wasPressedThisFrame || (pad.rightTrigger.isPressed && inventory.Current?.Data.automatic == true);
                var aim = pad.rightStick.ReadValue(); if (aim.sqrMagnitude > 0.04f) motor.AimAt((Vector2)transform.position + aim);
                if (pad.dpad.left.wasPressedThisFrame) inventory.Select(WeaponSlot.Primary); if (pad.dpad.down.wasPressedThisFrame) inventory.Select(WeaponSlot.Secondary); if (pad.dpad.right.wasPressedThisFrame) inventory.Select(WeaponSlot.Knife);
            }
            motor.SetMovementInput(move, sprint); if (dodge) motor.RequestDodge();
            if (reload) combat.TryReload(); if (melee) combat.TryMelee(); if (fire) combat.TryFire();
        }
    }
}
