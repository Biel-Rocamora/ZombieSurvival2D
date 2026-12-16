using UnityEngine;
using UnityEngine.InputSystem;
using ZombieSurvival.Core;
using ZombieSurvival.Weapons;

namespace ZombieSurvival.Player
{
    [RequireComponent(typeof(WeaponController), typeof(WeaponInventory))]
    public sealed class PlayerCombat : MonoBehaviour
    {
        private InputActionMap actions;
        private InputAction fire, melee, reload, primary, secondary, knife;
        private WeaponController controller;
        private WeaponInventory inventory;
        private void Awake()
        {
            controller = GetComponent<WeaponController>();
            inventory = GetComponent<WeaponInventory>();
            actions = new InputActionMap("Combat");
            fire = actions.AddAction("Fire", InputActionType.Button, "<Mouse>/leftButton");
            melee = actions.AddAction("Melee", InputActionType.Button, "<Mouse>/rightButton");
            reload = actions.AddAction("Reload", InputActionType.Button, "<Keyboard>/r");
            primary = actions.AddAction("Primary", InputActionType.Button, "<Keyboard>/1");
            secondary = actions.AddAction("Secondary", InputActionType.Button, "<Keyboard>/2");
            knife = actions.AddAction("Knife", InputActionType.Button, "<Keyboard>/3");
        }
        private void OnEnable() => actions.Enable();
        private void OnDisable() => actions.Disable();
        private void OnDestroy() => actions.Dispose();
        private void Update()
        {
            if (!Application.isFocused || !controller.HasAuthority) return;
            var manager = GameManager.Instance;
            if (manager != null && manager.State.Current != GameState.Playing) return;
            if (AccessibleInput.Primary) inventory.Select(WeaponSlot.Primary);
            if (AccessibleInput.Secondary) inventory.Select(WeaponSlot.Secondary);
            if (AccessibleInput.Knife) inventory.Select(WeaponSlot.Knife);
            if (AccessibleInput.Reload) controller.TryReload();
            if (AccessibleInput.Melee) controller.TryMelee();
            if (AccessibleInput.Fire(inventory.Current?.Data.automatic == true))
                controller.TryFire();
        }
    }
}
