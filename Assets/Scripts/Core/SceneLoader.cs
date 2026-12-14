using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace ZombieSurvival.Core
{
    [RequireComponent(typeof(GameStateManager))]
    public sealed class SceneLoader : MonoBehaviour
    {
        public bool IsLoading { get; private set; }
        public void Load(string sceneName)
        {
            if (IsLoading) return;
            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError("Scene is not registered: " + sceneName, this);
                return;
            }
            StartCoroutine(LoadRoutine(sceneName));
        }
        private IEnumerator LoadRoutine(string sceneName)
        {
            IsLoading = true;
            var state = GetComponent<GameStateManager>();
            state.SetState(GameState.Loading);
            yield return SceneManager.LoadSceneAsync(sceneName);
            IsLoading = false;
            state.SetState(GameState.Playing);
        }
    }
}