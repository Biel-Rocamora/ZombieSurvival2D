using UnityEngine;
namespace ZombieSurvival.Player
{
    [CreateAssetMenu(menuName = "Zombie Survival/Player Movement Settings")]
    public sealed class PlayerMovementSettings : ScriptableObject
    {
        [Min(0.01f)] public float walkSpeed = 4.5f;
        [Min(0.01f)] public float runSpeed = 6.5f;
        [Min(0.01f)] public float acceleration = 45f;
        [Min(0.01f)] public float deceleration = 30f;
        [Min(0.01f)] public float dodgeDistance = 2f;
        [Min(0.01f)] public float dodgeDuration = 0.25f;
        [Min(0)] public float dodgeCooldown = 2f;
        [Min(0.001f)] public float collisionSkin = 0.02f;
        public LayerMask obstacleLayers = Physics2D.DefaultRaycastLayers;
    }
}