using UnityEngine;
using ZombieSurvival.Gameplay;
using ZombieSurvival.Maps;
namespace ZombieSurvival.UI
{
    public static class ShopMarkers
    {
        public static void Build(Transform parent, MapDescription map, ShopCatalog catalog)
        {
            var old = parent.Find("Shop markers"); if (old != null) { old.gameObject.SetActive(false); Object.Destroy(old.gameObject); }
            if (catalog == null || catalog.marker == null || map == null) return;
            var root = new GameObject("Shop markers"); root.transform.SetParent(parent, false);
            foreach (var point in new SpawnPointManager(map).ShopPositions())
            {
                var marker = new GameObject("Tienda", typeof(SpriteRenderer)); marker.transform.SetParent(root.transform, false);
                marker.transform.position = point; marker.transform.localScale = Vector3.one * 1.4f;
                var sprite = marker.GetComponent<SpriteRenderer>(); sprite.sprite = catalog.marker; sprite.color = new Color(1, 0.5f, 0.1f); sprite.sortingOrder = -1;
            }
        }
    }
}
