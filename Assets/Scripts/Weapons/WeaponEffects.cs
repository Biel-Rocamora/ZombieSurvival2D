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
        private float lastPresentation = -10;
        public Vector2 VisualPosition => weaponVisual != null ? (Vector2)weaponVisual.localPosition : new Vector2(0.18f, 0.35f);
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
            if (weaponVisual != null && weaponVisual.TryGetComponent<SpriteRenderer>(out var gun)) gun.sortingOrder = 6;
            if (flash != null) { flash.enabled = false; flash.sortingOrder = 7; }
        }
        public void Shot(WeaponData data)
        {
            if (Time.time - lastPresentation < 0.02f) return; lastPresentation = Time.time;
            kick = 0.09f;
            flashRemaining = 0.045f;
            if (flash != null) { flash.enabled = !data.IsMelee; flash.color = data.color; }
            GetComponent<Presentation.ActorPresentation>()?.Trigger(Presentation.ActorPose.Fire, 0.14f);
            var family=Presentation.ActionAudio.Weapon(data);
            Presentation.PresentationSystem.Emit(gameObject, data.IsMelee ? Presentation.Cue.Attack : Presentation.Cue.Shot, transform.position + transform.up * 0.5f, transform.up, false, family);
            if (Presentation.PresentationSystem.For(gameObject.scene) == null)
            {
                var clip=data.IsMelee?data.shotSound:Presentation.ActionAudio.Pick(Presentation.Cue.Shot,family);
                if(clip!=null)audioSource.PlayOneShot(clip);
            }
        }
        public void Reload(WeaponData data)
        {
            GetComponent<Presentation.ActorPresentation>()?.Trigger(Presentation.ActorPose.Reload, data.reloadSeconds);
            Presentation.PresentationSystem.Emit(gameObject, Presentation.Cue.Reload, transform.position, replicate: false);
            if (Presentation.PresentationSystem.For(gameObject.scene) == null && data.reloadSound != null) audioSource.PlayOneShot(data.reloadSound, 0.7f);
        }
        public void Equip(WeaponData data)
        {
            var renderer = weaponVisual != null ? weaponVisual.GetComponent<SpriteRenderer>() : null;
            if (renderer != null && data != null)
            {
                renderer.sprite = Presentation.IllustratedArt.Weapon(data); renderer.color = Color.white;
                weaponVisual.localScale = Vector3.one * (data.IsMelee ? 0.7f : 0.85f);
            }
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
