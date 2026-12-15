using UnityEngine;
namespace ZombieSurvival.Zombies
{
    public enum ZombieKind { Normal, Runner, Tank, Toxic, Explosive, Boss }
    [CreateAssetMenu(menuName = "Zombie Survival/Zombie")]
    public sealed class ZombieData : ScriptableObject
    {
        public ZombieKind kind;
        [Min(1)] public int health = 100;
        [Min(0.1f)] public float speed = 2.5f;
        [Min(1)] public int damage = 10;
        [Min(0)] public int reward = 100;
        [Min(0.1f)] public float attackInterval = 1;
        [Min(0.1f)] public float attackRange = 1;
        [Min(1)] public float detectionRange = 40;
        public int poisonPerSecond = 4;
        public float poisonDuration = 3;
        public int explosionDamage = 35;
        public float explosionRadius = 3;
        public Color color = new Color(0.4f, 0.8f, 0.3f);
    }
}
