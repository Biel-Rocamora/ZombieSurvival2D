using UnityEngine;

namespace ZombieSurvival.Weapons
{
    public readonly struct DamageInfo
    {
        public readonly GameObject Instigator;
        public readonly int Amount;
        public readonly Vector2 Point;
        public readonly Vector2 Direction;
        public DamageInfo(GameObject instigator, int amount, Vector2 point, Vector2 direction)
        {
            Instigator = instigator;
            Amount = amount;
            Point = point;
            Direction = direction;
        }
    }
    public interface IDamageable
    {
        bool IsPlayer { get; }
        void ReceiveDamage(DamageInfo damage);
    }
}
