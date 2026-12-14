using UnityEngine;
namespace ZombieSurvival.Core
{
    [RequireComponent(typeof(GameStateManager), typeof(SceneLoader))]
    public sealed class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        public GameStateManager State { get; private set; }
        public SceneLoader Scenes { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Instance = null;
        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            State = GetComponent<GameStateManager>();
            Scenes = GetComponent<SceneLoader>();
            DontDestroyOnLoad(gameObject);
        }
        private void OnDestroy() { if (Instance == this) Instance = null; }
    }
}