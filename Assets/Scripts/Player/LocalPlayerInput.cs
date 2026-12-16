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
                move = AccessibleInput.Move;
                sprint = AccessibleInput.Sprint; dodge = AccessibleInput.Dodge;
                reload = AccessibleInput.Reload; melee = AccessibleInput.Melee;
                fire = AccessibleInput.Fire(inventory.Current?.Data.automatic == true);
                if (AccessibleInput.Primary) inventory.Select(WeaponSlot.Primary); if (AccessibleInput.Secondary) inventory.Select(WeaponSlot.Secondary); if (AccessibleInput.Knife) inventory.Select(WeaponSlot.Knife);
                if (view.pixelRect.Contains(mouse.position.ReadValue()))
                {
                    var ray = view.ScreenPointToRay(mouse.position.ReadValue()); var plane = new Plane(Vector3.forward, transform.position);
                    if (plane.Raycast(ray, out var distance)) motor.AimAt(ray.GetPoint(distance));
                }
            }
            else
            {
                move = pad.leftStick.ReadValue(); sprint = AccessibleInput.Pad(pad, ZombieSurvival.UI.SettingsUI.Data?.padSprint, "leftShoulder").isPressed; dodge = AccessibleInput.Pad(pad, ZombieSurvival.UI.SettingsUI.Data?.padDodge, "buttonSouth").wasPressedThisFrame;
                reload = AccessibleInput.Pad(pad, ZombieSurvival.UI.SettingsUI.Data?.padReload, "buttonWest").wasPressedThisFrame; melee = AccessibleInput.Pad(pad, ZombieSurvival.UI.SettingsUI.Data?.padMelee, "rightShoulder").wasPressedThisFrame;
                fire = AccessibleInput.Pad(pad, ZombieSurvival.UI.SettingsUI.Data?.padFire, "rightTrigger").wasPressedThisFrame || (AccessibleInput.Pad(pad, ZombieSurvival.UI.SettingsUI.Data?.padFire, "rightTrigger").isPressed && inventory.Current?.Data.automatic == true);
                var aim = pad.rightStick.ReadValue(); if (aim.sqrMagnitude > 0.04f) motor.AimAt((Vector2)transform.position + AccessibleInput.Aim(transform.up, aim, Time.unscaledDeltaTime));
                if (pad.dpad.left.wasPressedThisFrame) inventory.Select(WeaponSlot.Primary); if (pad.dpad.down.wasPressedThisFrame) inventory.Select(WeaponSlot.Secondary); if (pad.dpad.right.wasPressedThisFrame) inventory.Select(WeaponSlot.Knife);
            }
            motor.SetMovementInput(move, sprint); if (dodge) motor.RequestDodge();
            if (reload) combat.TryReload(); if (melee) combat.TryMelee(); if (fire) combat.TryFire();
        }
    }
}
