using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using ZombieSurvival.Gameplay;
using ZombieSurvival.Weapons;
namespace ZombieSurvival.Editor
{
    public static class EconomyProjectGenerator
    {
        public static void Generate(Sprite marker)
        {
            var folder = CompleteProjectGenerator.Root + "/Resources"; Directory.CreateDirectory(folder); AssetDatabase.Refresh();
            var path = folder + "/ShopCatalog.asset";
            if (AssetDatabase.LoadAssetAtPath<ShopCatalog>(path) != null) return;
            var catalog = ScriptableObject.CreateInstance<ShopCatalog>();
            catalog.weapons = new[] { "M1911", "DesertEagle", "MP5", "Shotgun", "AK47", "M4A1", "Sniper" }
                .Select(id => AssetDatabase.LoadAssetAtPath<WeaponData>(CompleteProjectGenerator.Root + "/Data/Weapons/" + id + ".asset")).ToArray();
            if (catalog.weapons.Any(w => w == null)) throw new System.InvalidOperationException("Generate weapon data before shop catalog.");
            catalog.marker = marker; AssetDatabase.CreateAsset(catalog, path);
        }
    }
}
