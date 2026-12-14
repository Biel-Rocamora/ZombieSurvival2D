using System;
using UnityEngine;
namespace ZombieSurvival.Core
{
    public enum GameState { Boot, Loading, Playing, Paused }
    public sealed class GameStateManager : MonoBehaviour
    {
        public GameState Current { get; private set; } = GameState.Boot;
        public event Action<GameState> Changed;
        public void SetState(GameState next)
        {
            if (Current == next) return;
            Current = next;
            Changed?.Invoke(next);
        }
    }
}