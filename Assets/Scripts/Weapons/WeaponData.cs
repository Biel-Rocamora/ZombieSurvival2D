using UnityEngine;

namespace ZombieSurvival.Weapons
{
    public enum WeaponSlot { Primary, Secondary, Knife }

    [CreateAssetMenu(menuName = "Zombie Survival/Weapon")]
    public sealed class WeaponData : ScriptableObject
    {
        public string displayName = "M1911";
        public WeaponSlot slot = WeaponSlot.Secondary;
        [Min(1)] public int damage = 25;
        [Min(1)] public int magazineSize = 12;
        [Min(0)] public int initialReserve = 60;
        [Min(0)] public int maxReserve = 120;
        [Min(1)] public float roundsPerMinute = 300;
        [Min(0.01f)] public float reloadSeconds = 1.5f;
        [Min(1)] public int pellets = 1;
        [Min(0)] public int price;
        public bool automatic;
        [Min(0.1f)] public float projectileSpeed = 35;
        [Min(0.1f)] public float range = 22;
        [Range(0, 60)] public float spreadDegrees = 2;
        [Range(0, 20)] public float recoilDegrees = 2;
        [Min(0.1f)] public float meleeRange = 1.4f;
        public Color color = Color.white;
        public AudioClip shotSound;
        public AudioClip reloadSound;
        public bool IsMelee => slot == WeaponSlot.Knife;
        public float ShotInterval => 60f / Mathf.Max(1, roundsPerMinute);
    }
}
