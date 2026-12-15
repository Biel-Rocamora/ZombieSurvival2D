using UnityEngine;
namespace ZombieSurvival.Player
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
    public sealed class PlayerController2D : MonoBehaviour
    {
        [SerializeField] private PlayerMovementSettings settings;
        private Rigidbody2D body;
        private readonly RaycastHit2D[] hits = new RaycastHit2D[32];
        private Vector2 movement;
        private Vector2 dodgeDirection;
        private bool running;
        private bool dodgeRequested;
        private float dodgeRemaining;
        public bool IsDodging => dodgeRemaining > 0;
        public float CooldownRemaining { get; private set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            body.gravityScale = 0;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        public void Configure(PlayerMovementSettings value) => settings = value;
        public void SetMovementInput(Vector2 direction, bool sprint)
        {
            movement = Vector2.ClampMagnitude(direction, 1);
            running = sprint;
        }
        public void RequestDodge() => dodgeRequested = true;
        public void AimAt(Vector2 worldPosition)
        {
            var direction = worldPosition - body.position;
            if (direction.sqrMagnitude > 0.0001f)
                body.MoveRotation(Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90);
        }
        private void FixedUpdate() => Simulate(Time.fixedDeltaTime);

        // A single simulation step, independent of local input and future transport.
        public void Simulate(float deltaTime)
        {
            if (settings == null || deltaTime <= 0) return;
            CooldownRemaining = Mathf.Max(0, CooldownRemaining - deltaTime);
            if (dodgeRequested && !IsDodging && CooldownRemaining <= 0 && movement.sqrMagnitude > 0.001f)
            {
                dodgeDirection = movement.normalized;
                dodgeRemaining = Mathf.Max(0.01f, settings.dodgeDuration);
                CooldownRemaining = settings.dodgeCooldown;
            }
            dodgeRequested = false;
            if (IsDodging)
            {
                var stepTime = Mathf.Min(deltaTime, dodgeRemaining);
                var distance = settings.dodgeDistance / Mathf.Max(0.01f, settings.dodgeDuration) * stepTime;
                var filter = new ContactFilter2D();
                filter.SetLayerMask(settings.obstacleLayers);
                filter.useTriggers = false;
                var count = body.Cast(dodgeDirection, filter, hits, distance + settings.collisionSkin);
                var allowed = distance;
                for (var i = 0; i < count; i++)
                {
                    if (Vector2.Dot(hits[i].normal, dodgeDirection) < -0.001f)
                        allowed = Mathf.Min(allowed, Mathf.Max(0, hits[i].distance - settings.collisionSkin));
                }
                // Velocity is bounded by the collider sweep; physics still resolves contact.
                body.linearVelocity = dodgeDirection * (allowed / deltaTime);
                dodgeRemaining = allowed < distance ? 0 : Mathf.Max(0, dodgeRemaining - stepTime);
                return;
            }
            var target = movement * (running ? settings.runSpeed : settings.walkSpeed) * (GetComponent<PlayerUpgrades>()?.SpeedMultiplier ?? 1);
            var rate = movement.sqrMagnitude > 0 ? settings.acceleration : settings.deceleration;
            body.linearVelocity = Vector2.MoveTowards(body.linearVelocity, target, rate * deltaTime);
        }

        private void OnDisable()
        {
            if (body != null) body.linearVelocity = Vector2.zero;
            movement = Vector2.zero;
            running = dodgeRequested = false;
            dodgeRemaining = 0;
        }
    }
}
