using UnityEngine;
namespace ZombieSurvival.UI
{
    public interface IPlayerViewTarget
    {
        Transform ViewTransform { get; }
        int Number { get; }
        string DisplayName { get; }
        int ViewHealth { get; }
        int ViewAmmo { get; }
        int ViewReserve { get; }
        int ViewKills { get; }
        float RespawnRemaining { get; }
    }
}
