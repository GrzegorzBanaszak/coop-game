using UnityEngine;
using UnityEngine.InputSystem;

namespace Coop
{
    [RequireComponent(typeof(PlayerInput), typeof(Rigidbody2D), typeof(Health))]
    // Apply movement after GameSession resolves action requests for this physics step.
    [DefaultExecutionOrder(10)]
    public sealed class Novice : MonoBehaviour
    {
        [SerializeField, Min(0)] private float speed = 4f;

        [SerializeField, Min(0)] private float dodgeSpeed = 9f;
        [SerializeField, Min(0.01f)] private float dodgeDuration = 0.2f;
        [SerializeField, Min(0)] private float dodgeCooldown = 0.8f;

        private InputAction dodge;
        private bool dodgePending;
        private Vector2 dodgeDirection;
        private float dodgeRemaining;
        private float cooldownRemaining;

        public bool Dodging => dodgeRemaining > 0;
        private GameSession session;
        private Rigidbody2D body;
        private Health health;
        private InputAction move;
        private InputAction attack;
        private bool attackPending;

        internal PlayerInput Input { get; private set; }
        public int Index => Input.playerIndex;
        public Vector2 Facing { get; private set; }

        internal void Initialize(GameSession owner, Vector2 spawn)
        {
            session = owner;
            body = GetComponent<Rigidbody2D>();
            health = GetComponent<Health>();
            Input = GetComponent<PlayerInput>();
            move = Input.currentActionMap["Move"];
            attack = Input.currentActionMap["Attack"];
            attack.performed += OnAttack;
            dodge = Input.currentActionMap["Dodge"];
            dodge.performed += OnDodge;
            ResetPosition(spawn);
        }

        internal void ResetPosition(Vector2 position)
        {
            body.position = position;
            body.linearVelocity = Vector2.zero;
            Facing = Vector2.down;
            dodgeRemaining = 0;
            cooldownRemaining = 0;
            dodgePending = false;
            attackPending = false;
        }

        public static Vector2 ClampMove(Vector2 value) => Vector2.ClampMagnitude(value, 1f);

        private void FixedUpdate()
        {
            if (!session.CanMove || health.Current == 0)
            {
                body.linearVelocity = Vector2.zero;
                return;
            }

            cooldownRemaining = Mathf.Max(0, cooldownRemaining - Time.fixedDeltaTime);
            if (Dodging)
            {
                body.linearVelocity = dodgeDirection * dodgeSpeed;
                dodgeRemaining -= Time.fixedDeltaTime;
                if (dodgeRemaining < 0.00001f)
                    dodgeRemaining = 0;
                return;
            }

            var direction = ClampMove(move.ReadValue<Vector2>());
            if (direction != Vector2.zero)
                Facing = direction.normalized;
            body.linearVelocity = direction * speed;
        }

        private void OnDestroy()
        {
            if (attack != null)
                attack.performed -= OnAttack;
            if (dodge != null)
                dodge.performed -= OnDodge;
        }

        private void OnDodge(InputAction.CallbackContext context)
        {
            dodgePending = session.Phase == RoundPhase.Fighting && session.CanMove &&
                health.Current > 0 && !Dodging && cooldownRemaining < 0.00001f;
        }

        internal void TryDodge(bool swordActive)
        {
            bool requested = dodgePending;
            dodgePending = false;
            if (!requested || swordActive || !session.CanMove || health.Current == 0)
                return;

            Vector2 direction = move.ReadValue<Vector2>();
            dodgeDirection = direction == Vector2.zero ? Facing : direction.normalized;
            Facing = dodgeDirection;
            dodgeRemaining = dodgeDuration;
            cooldownRemaining = Mathf.Max(dodgeCooldown, dodgeDuration);
        }

        internal void ClearRequests()
        {
            dodgePending = false;
            attackPending = false;
        }

        private void OnAttack(InputAction.CallbackContext context)
        {
            attackPending = session.CanMove && health.Current > 0 && !Dodging;
        }

        public bool ConsumeAttack()
        {
            bool requested = attackPending && session.CanMove && health.Current > 0 && !Dodging;
            attackPending = false;
            return requested;
        }
    }
}
