using UnityEngine;
namespace ZombieSurvival.Core
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        public GameSettings settings;
        public bool loadTestScene = true;
        private void Start()
        {
            if (GameManager.Instance == null) new GameObject("GameServices", typeof(GameManager));
            var manager = GameManager.Instance;
            if (loadTestScene && settings != null) manager.Scenes.Load(settings.testScene);
            else manager.State.SetState(GameState.Playing);
        }
    }
}