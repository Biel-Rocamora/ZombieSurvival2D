using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using ZombieSurvival.Player;

namespace ZombieSurvival.Zombies
{
    [DefaultExecutionOrder(-100)]
    public sealed class ZombieNavigation : MonoBehaviour
    {
        [SerializeField] private Rect bounds = new Rect(-16, -12, 32, 24);
        private readonly List<Collider2D> hits = new List<Collider2D>(8);
        private readonly List<RaycastHit2D> rayHits = new List<RaycastHit2D>(8);
        public NavigationGrid Grid { get; private set; }
        public void UseGrid(NavigationGrid grid) => Grid = grid;
        private void Start() { if (Grid == null) Rebuild(); }
        public void Rebuild()
        {
            Physics2D.SyncTransforms();
            Grid = new NavigationGrid(Mathf.RoundToInt(bounds.width), Mathf.RoundToInt(bounds.height), bounds.min);
            var physics = gameObject.scene.GetPhysicsScene2D();
            var filter = new ContactFilter2D(); filter.SetLayerMask(Physics2D.DefaultRaycastLayers); filter.useTriggers = false;
            for (var y = 0; y < Grid.Height; y++) for (var x = 0; x < Grid.Width; x++)
            {
                physics.OverlapCircle(Grid.Centre(x, y), 0.4f, filter, hits);
                var blocked = false;
                foreach (var hit in hits)
                    if (hit.GetComponentInParent<ZombieAI>() == null && hit.GetComponentInParent<PlayerHealth>() == null &&
                        hit.GetComponentInParent<PlayerController2D>() == null) { blocked = true; break; }
                Grid.Set(x, y, !blocked);
            }
        }
        public bool ClearLine(Vector2 from, Vector2 to)
        {
            var filter = new ContactFilter2D(); filter.SetLayerMask(Physics2D.DefaultRaycastLayers); filter.useTriggers = false;
            gameObject.scene.GetPhysicsScene2D().Raycast(from, (to - from).normalized, Vector2.Distance(from, to), filter, rayHits);
            foreach (var hit in rayHits)
                if (hit.collider.GetComponentInParent<ZombieAI>() == null && hit.collider.GetComponentInParent<PlayerHealth>() == null &&
                    hit.collider.GetComponentInParent<PlayerController2D>() == null) return false;
            return true;
        }
    }
}
