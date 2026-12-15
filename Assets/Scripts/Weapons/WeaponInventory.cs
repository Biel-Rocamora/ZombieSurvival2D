using System;
using UnityEngine;

namespace ZombieSurvival.Weapons
{
    public sealed class WeaponInventory : MonoBehaviour
    {
        [SerializeField] private WeaponData initialPrimary;
        [SerializeField] private WeaponData initialSecondary;
        [SerializeField] private WeaponData knife;
        private readonly WeaponState[] slots = new WeaponState[3];
        public WeaponSlot SelectedSlot { get; private set; } = WeaponSlot.Secondary;
        public WeaponState Current => slots[(int)SelectedSlot];
        public WeaponState Knife => slots[(int)WeaponSlot.Knife];
        public WeaponState At(WeaponSlot slot) => slots[(int)slot];
        public void ApplyReplica(string primary, string secondary, ZombieSurvival.Gameplay.ShopCatalog catalog)
        {
            if (catalog == null) return;
            var ids = new[] { primary, secondary }; var changed = false;
            for (var i = 0; i < ids.Length; i++)
            {
                var data = catalog.Weapon(ids[i]); if (slots[i]?.Data == data) continue;
                slots[i] = data != null ? new WeaponState(data) : null; changed = true;
            }
            if (changed) Changed?.Invoke();
        }
        public event Action Changed;

        public void Configure(WeaponData primary, WeaponData secondary, WeaponData melee)
        {
            initialPrimary = primary;
            initialSecondary = secondary;
            knife = melee;
            if (Application.isPlaying) Initialize();
        }
        private void Awake() => Initialize();
        public void ResetLoadout() => Initialize();
        public void EnsureRespawnAmmo() { foreach (var state in slots) state?.EnsureBasicAmmo(); }
        private void Initialize()
        {
            slots[0] = initialPrimary != null ? new WeaponState(initialPrimary) : null;
            slots[1] = initialSecondary != null ? new WeaponState(initialSecondary) : null;
            slots[2] = knife != null ? new WeaponState(knife) : null;
            SelectedSlot = slots[1] != null ? WeaponSlot.Secondary : slots[0] != null ? WeaponSlot.Primary : WeaponSlot.Knife;
            Changed?.Invoke();
        }
        public bool Select(WeaponSlot slot)
        {
            var index = (int)slot;
            if (index < 0 || index >= slots.Length || slots[index] == null) return false;
            if (slot == SelectedSlot) return true;
            Current?.CancelReload();
            SelectedSlot = slot;
            Changed?.Invoke();
            return true;
        }
        public void Grant(WeaponData data)
        {
            if (data == null) return;
            var index = (int)data.slot;
            if (slots[index]?.Data == data) { Select(data.slot); return; }
            Current?.CancelReload();
            slots[index] = new WeaponState(data);
            SelectedSlot = data.slot;
            Changed?.Invoke();
        }
        public void Tick(float deltaTime)
        {
            foreach (var state in slots) state?.Tick(deltaTime);
        }
        public void CancelReloads()
        {
            foreach (var state in slots) state?.CancelReload();
        }
    }
}
