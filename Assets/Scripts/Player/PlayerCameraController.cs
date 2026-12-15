using UnityEngine;
namespace ZombieSurvival.Player
{
    [RequireComponent(typeof(Camera))]
    public sealed class PlayerCameraController : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField, Min(0.01f)] private float smoothTime = 0.12f;
        [SerializeField] private Rect mapBounds = new Rect(-16, -12, 32, 24);
        private Camera view;
        private Vector3 velocity;
        public void Configure(Transform player, Rect bounds)
        {
            target = player;
            mapBounds = bounds;
        }
        private void Awake()
        {
            view = GetComponent<Camera>();
            view.orthographic = true;
        }
        private void Start()
        {
            if (target != null) transform.position = Clamp(new Vector3(target.position.x, target.position.y, -10));
        }
        public void SnapToTarget()
        {
            if (target == null) return;
            velocity = Vector3.zero; transform.position = Clamp(new Vector3(target.position.x, target.position.y, -10));
        }
        private void LateUpdate()
        {
            if (target == null) return;
            var desired = Clamp(new Vector3(target.position.x, target.position.y, -10));
            transform.position = Clamp(Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime));
        }
        private Vector3 Clamp(Vector3 position)
        {
            var halfHeight = view.orthographicSize;
            var halfWidth = halfHeight * view.aspect;
            position.x = mapBounds.width <= halfWidth * 2 ? mapBounds.center.x
                : Mathf.Clamp(position.x, mapBounds.xMin + halfWidth, mapBounds.xMax - halfWidth);
            position.y = mapBounds.height <= halfHeight * 2 ? mapBounds.center.y
                : Mathf.Clamp(position.y, mapBounds.yMin + halfHeight, mapBounds.yMax - halfHeight);
            return position;
        }
    }
}
