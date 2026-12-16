using UnityEngine;
using ZombieSurvival.Player;
using ZombieSurvival.UI;
namespace ZombieSurvival.Presentation
{
    public sealed class PresentationPreviewControls : MonoBehaviour
    {
        private PlayerHealth player;
        private void Start() => player = UnityEngine.Object.FindAnyObjectByType<PlayerHealth>();
        private void OnGUI()
        {
            if (player == null) return;
            using (NeonUI.Use())
            {
                GUILayout.BeginArea(new Rect(Screen.width - 300, 10, 290, 190), GUI.skin.box); GUILayout.Label("PRUEBA AUDIO / EFECTOS", NeonUI.Subtitle);
                if (NeonUI.Button("DESTELLO / CASQUILLO")) PresentationSystem.Emit(gameObject, Cue.Shot, player.transform.position, Vector2.up);
                if (NeonUI.Button("DAÑO / SANGRE")) PresentationSystem.Emit(gameObject, Cue.Hurt, player.transform.position);
                if (NeonUI.Button("CURACIÓN")) PresentationSystem.Emit(gameObject, Cue.Heal, player.transform.position);
                if (NeonUI.Button("EXPLOSIÓN / HUMO")) PresentationSystem.Emit(gameObject, Cue.Explosion, player.transform.position + Vector3.up * 2);
                GUILayout.EndArea();
            }
        }
    }
}
