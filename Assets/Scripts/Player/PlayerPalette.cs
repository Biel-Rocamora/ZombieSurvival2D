using UnityEngine;
namespace ZombieSurvival.Player
{
    public static class PlayerPalette
    {
        public static Color ForNumber(int number)
        {
            switch (number) { case 1: return Color.cyan; case 2: return new Color(1, 0.2f, 0.3f); case 3: return Color.green; default: return Color.yellow; }
        }
    }
}
