using System;
using UnityEngine;
namespace ZombieSurvival.Player
{
    public static class SplitScreenLayout
    {
        public static Rect[] ForCount(int count)
        {
            switch (count)
            {
                case 1: return new[] { new Rect(0, 0, 1, 1) };
                case 2: return new[] { new Rect(0, 0, 0.5f, 1), new Rect(0.5f, 0, 0.5f, 1) };
                case 3: return new[] { new Rect(0, 0.5f, 1, 0.5f), new Rect(0, 0, 0.5f, 0.5f), new Rect(0.5f, 0, 0.5f, 0.5f) };
                case 4: return new[] { new Rect(0, 0.5f, 0.5f, 0.5f), new Rect(0.5f, 0.5f, 0.5f, 0.5f), new Rect(0, 0, 0.5f, 0.5f), new Rect(0.5f, 0, 0.5f, 0.5f) };
                default: throw new ArgumentOutOfRangeException(nameof(count));
            }
        }
    }
}
