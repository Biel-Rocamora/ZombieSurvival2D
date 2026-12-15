using UnityEngine;

namespace ZombieSurvival.Weapons
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class WeaponEffects : MonoBehaviour
    {
        [SerializeField] private Transform weaponVisual;
        [SerializeField] private SpriteRenderer flash;
        private AudioSource audioSource;
        private Vector3 restPosition;
        private float kick;
        private float flashRemaining;
        public void Configure(Transform visual, SpriteRenderer muzzle)
        {
            weaponVisual = visual;
            flash = muzzle;
        }
        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0;
            audioSource.volume = 0.3f;
            if (weaponVisual != null) restPosition = weaponVisual.localPosition;
            if (flash != null) flash.enabled = false;
        }
        public void Shot(WeaponData data)
        {
            kick = 0.09f;
            flashRemaining = 0.045f;
            if (flash != null) { flash.enabled = !data.IsMelee; flash.color = data.color; }
            if (data.shotSound != null) audioSource.PlayOneShot(data.shotSound);
        }
        public void Reload(WeaponData data)
        {
            if (data.reloadSound != null) audioSource.PlayOneShot(data.reloadSound, 0.7f);
        }
        public void Equip(WeaponData data)
        {
            var renderer = weaponVisual != null ? weaponVisual.GetComponent<SpriteRenderer>() : null;
            if (renderer != null && data != null) renderer.color = data.color;
        }
        private void Update()
        {
            kick = Mathf.MoveTowards(kick, 0, Time.deltaTime * 0.7f);
            if (weaponVisual != null) weaponVisual.localPosition = restPosition - Vector3.up * kick;
            flashRemaining -= Time.deltaTime;
            if (flash != null && flashRemaining <= 0) flash.enabled = false;
        }
    }
}
