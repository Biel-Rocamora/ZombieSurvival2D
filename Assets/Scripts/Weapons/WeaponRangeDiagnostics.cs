using UnityEngine;
using UnityEngine.InputSystem;

namespace ZombieSurvival.Weapons
{
    // Debug controls exist only in the weapon range, never in the combat player prefab.
    public sealed class WeaponRangeDiagnostics : MonoBehaviour
    {
        [SerializeField] private WeaponController player;
        [SerializeField] private WeaponData[] catalog;
        [SerializeField] private PracticeTarget[] targets;
        public void Configure(WeaponController controller, WeaponData[] weapons, PracticeTarget[] dummies)
        {
            player = controller;
            catalog = weapons;
            targets = dummies;
        }
        private void Update()
        {
            if (!Application.isFocused || Keyboard.current == null || player == null) return;
            for (var i = 0; i < Mathf.Min(7, catalog.Length); i++)
                if (Keyboard.current[(Key)((int)Key.F1 + i)].wasPressedThisFrame) player.Inventory.Grant(catalog[i]);
            if (Keyboard.current.tKey.wasPressedThisFrame)
                foreach (var target in targets) if (target != null) target.ResetTarget();
        }
        private void OnGUI()
        {
            if (player == null) return;
            var state = player.Inventory.Current;
            var text = state == null ? "Sin arma" : state.Data.displayName + (state.Data.IsMelee ? "" :
                "  " + state.Magazine + "/" + state.Data.magazineSize + "  Reserva: " + state.Reserve +
                (state.IsReloading ? "  RECARGANDO " + state.ReloadRemaining.ToString("0.0") + "s" : ""));
            GUI.Box(new Rect(12, 12, 650, 132), "CAMPO DE TIRO - FASE 3");
            GUI.Label(new Rect(24, 38, 630, 26), text);
            GUI.Label(new Rect(24, 64, 630, 25), "Clic izq: disparar | R: recargar | Clic der: cuchillo | 1/2/3: ranuras");
            GUI.Label(new Rect(24, 88, 630, 25), "F1 M1911 | F2 Desert Eagle | F3 MP5 | F4 Escopeta | F5 AK | F6 M4 | F7 Francotirador");
            GUI.Label(new Rect(24, 112, 630, 25), "T: reiniciar dianas | Estas teclas F solo existen en esta escena de pruebas.");
            var camera = Camera.main;
            if (camera == null || targets == null) return;
            foreach (var target in targets)
            {
                if (target == null) continue;
                var point = camera.WorldToScreenPoint(target.transform.position + Vector3.up * 0.85f);
                if (point.z > 0) GUI.Label(new Rect(point.x - 55, Screen.height - point.y, 160, 25),
                    target.Health + " HP | " + target.HitCount + " impactos");
            }
        }
    }
}
