using UnityEngine;
namespace ZombieSurvival.Core
{
    [CreateAssetMenu(menuName = "Zombie Survival/Game Settings")]
    public sealed class GameSettings : ScriptableObject
    {
        public string testScene = "MovementTest";
        public Color backgroundColor = new Color(0.063f, 0.071f, 0.106f);
    }
}