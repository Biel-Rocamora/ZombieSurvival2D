using L = ZombieSurvival.UI.GameLanguage;
using System;
using UnityEngine;
using UnityEngine.Tilemaps;
namespace ZombieSurvival.Maps
{
    [Serializable] public sealed class MapThemeVisuals
    {
        public MapTheme theme;
        public string displayName;
        public TileBase[] floors, walls;
        public Sprite[] props;
        public string[] propNames;
    }
    [CreateAssetMenu(menuName = "Zombie Survival/Map Themes")]
    public sealed class MapThemeLibrary : ScriptableObject
    {
        public MapThemeVisuals[] themes;
        public TileBase propCollider;
        public static string Name(MapTheme theme) => theme == MapTheme.City ? L.Text("Ciudad abandonada") : theme == MapTheme.Hospital ? L.Text("Hospital infectado") : L.Text("Base militar");
        public MapThemeVisuals Get(MapTheme theme) => Array.Find(themes, t => t.theme == theme);
    }
}
