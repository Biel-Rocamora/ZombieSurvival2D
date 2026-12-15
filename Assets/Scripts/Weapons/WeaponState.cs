using UnityEngine;

namespace ZombieSurvival.Weapons
{
    // Per-instance ammunition; shared ScriptableObjects are never mutated in play.
    public sealed class WeaponState
    {
        public WeaponData Data { get; }
        public int Magazine { get; private set; }
        public int Reserve { get; private set; }
        public float ReloadRemaining { get; private set; }
        public bool IsReloading => ReloadRemaining > 0;
        public WeaponState(WeaponData data)
        {
            Data = data;
            Magazine = data.IsMelee ? 0 : Mathf.Max(1, data.magazineSize);
            Reserve = Mathf.Clamp(data.initialReserve, 0, Mathf.Max(0, data.maxReserve));
        }
        public bool ConsumeRound()
        {
            if (Data.IsMelee || IsReloading || Magazine <= 0) return false;
            Magazine--;
            return true;
        }
        public bool BeginReload(float multiplier = 1)
        {
            if (Data.IsMelee || IsReloading || Reserve <= 0 || Magazine >= Data.magazineSize) return false;
            ReloadRemaining = Mathf.Max(0.01f, Data.reloadSeconds * Mathf.Clamp(multiplier, 0.7f, 1));
            return true;
        }
        public void CancelReload() => ReloadRemaining = 0;
        public void ApplyReplica(int magazine, int reserve, float reload)
        {
            Magazine = Mathf.Clamp(magazine, 0, Data.magazineSize); Reserve = Mathf.Clamp(reserve, 0, Data.maxReserve); ReloadRemaining = Mathf.Max(0, reload);
        }
        public void EnsureBasicAmmo() { CancelReload(); if (!Data.IsMelee && Magazine == 0) Magazine = Mathf.Max(1, Data.magazineSize); }
        public void Tick(float seconds)
        {
            if (!IsReloading || seconds <= 0) return;
            ReloadRemaining = Mathf.Max(0, ReloadRemaining - seconds);
            if (IsReloading) return;
            var transferred = Mathf.Min(Mathf.Max(0, Data.magazineSize - Magazine), Reserve);
            Magazine += transferred;
            Reserve -= transferred;
        }
        public int AddReserve(int amount)
        {
            var added = Mathf.Clamp(amount, 0, Mathf.Max(0, Data.maxReserve - Reserve));
            Reserve += added;
            return added;
        }
    }
}
