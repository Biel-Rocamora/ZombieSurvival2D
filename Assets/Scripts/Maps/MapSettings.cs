using UnityEngine;
namespace ZombieSurvival.Maps
{
    [CreateAssetMenu(menuName = "Zombie Survival/Map Settings")]
    public sealed class MapSettings : ScriptableObject
    {
        [Range(48, 128)] public int width = 80;
        [Range(48, 128)] public int height = 80;
    }
}
