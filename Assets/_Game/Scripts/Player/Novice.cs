using UnityEngine;
using UnityEngine.InputSystem;

namespace Coop
{
    [RequireComponent(typeof(PlayerInput), typeof(Rigidbody2D), typeof(Health))]
    [DefaultExecutionOrder(10)]
    public sealed class Novice : MonoBehaviour
    {
        [SerializeField, Min(0)] private float speed = 4f;
        [SerializeField, Range(0, 0.9f)] private float moveDeadZone = .05f;
        [SerializeField, Range(0, 0.9f)] private float aimDeadZone = .15f;
        [SerializeField, Min(0)] private float dodgeSpeed = 9f;
        [SerializeField, Min(0.01f)] private float dodgeDuration = .2f;
        [SerializeField, Min(0)] private float dodgeCooldown = .8f;
        [SerializeField, Range(0, 360)] private float guardAngle = 120f;
        [SerializeField, Range(0, 1)] private float guardReduction = .7f;
        [SerializeField, Range(0, 1)] private float guardSpeed = .5f;

        private GameSession session;
        private Rigidbody2D body;
        private Health health;
        private InputAction move, aim, attack, dodge, guard;
        private bool attackPending, dodgePending, aimed;
        private Vector2 lastMove, dodgeDirection;
        private float dodgeRemaining, cooldownRemaining;

        internal PlayerInput Input { get; private set; }
        public int Index => Input.playerIndex;
        public Vector2 Facing { get; private set; }
        public bool Dodging => dodgeRemaining > 0;
        public bool Guarding { get; private set; }
        public float GuardAngle => guardAngle;

        internal void Initialize(GameSession owner, Vector2 spawn)
        {
            session = owner;
            body = GetComponent<Rigidbody2D>();
            health = GetComponent<Health>();
            Input = GetComponent<PlayerInput>();
            var map = Input.currentActionMap;
            move = map["Move"];
            aim = map["Aim"];
            guard = map["Guard"];
            attack = map["PrimaryAttack"];
            dodge = map["Dodge"];
            attack.performed += OnAttack;
            dodge.performed += OnDodge;
            ResetPosition(spawn);
        }

        internal void ResetPosition(Vector2 position)
        {
            body.position = position;
            body.linearVelocity = Vector2.zero;
            Facing = Vector2.down;
            aimed = Guarding = false;
            lastMove = Vector2.zero;
            dodgeRemaining = cooldownRemaining = 0;
            ClearRequests();
        }

        public static Vector2 ClampMove(Vector2 value) => Vector2.ClampMagnitude(value, 1f);

        private static Vector2 ReadStick(InputAction action, float deadZone)
        {
            Vector2 value = action.ReadValue<Vector2>();
            return value.sqrMagnitude <= deadZone * deadZone ? Vector2.zero : ClampMove(value);
        }

        private Vector2 Movement => ReadStick(move, moveDeadZone);

        private void UpdateFacing(Vector2 movement)
        {
            if (movement != Vector2.zero)
                lastMove = movement.normalized;
            Vector2 direction = ReadStick(aim, aimDeadZone);
            if (direction != Vector2.zero)
            {
                Facing = direction.normalized;
                aimed = true;
            }
            else if (!aimed && lastMove != Vector2.zero)
                Facing = lastMove;
        }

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
                if (dodgeRemaining < .00001f)
                    dodgeRemaining = 0;
                return;
            }

            var movement = Movement;
            UpdateFacing(movement);
            body.linearVelocity = movement * speed * (Guarding ? guardSpeed : 1f);
        }

        private void OnDestroy()
        {
            if (attack != null)
                attack.performed -= OnAttack;
            if (dodge != null)
                dodge.performed -= OnDodge;
        }

        private bool CanAct => session.Phase == RoundPhase.Fighting && session.CanMove &&
            health.Current > 0 && !Dodging;

        private void OnDodge(InputAction.CallbackContext context) =>
            dodgePending = CanAct && cooldownRemaining < .00001f;

        internal void ResolveDefense(bool busy)
        {
            bool requested = dodgePending;
            dodgePending = false;
            Guarding = false;
            if (!CanAct)
                return;

            UpdateFacing(Movement);
            if (busy)
                return;

            if (requested)
            {
                dodgeDirection = lastMove == Vector2.zero ? Facing : lastMove;
                dodgeRemaining = dodgeDuration;
                cooldownRemaining = Mathf.Max(dodgeCooldown, dodgeDuration);
                return;
            }
            Guarding = guard.IsPressed();
        }

        public int DamageAfterGuard(int damage, Vector2 towardSource)
        {
            float limit = Mathf.Cos(guardAngle * .5f * Mathf.Deg2Rad);
            if (!Guarding || Vector2.Dot(Facing, towardSource.normalized) + .000001f < limit)
                return damage;

            return Mathf.RoundToInt(damage * (1f - guardReduction));
        }

        internal void ClearRequests()
        {
            dodgePending = attackPending = false;
        }

        private void OnAttack(InputAction.CallbackContext context) => attackPending = CanAct;

        public bool ConsumeAttack()
        {
            bool requested = attackPending && CanAct && !Guarding;
            attackPending = false;
            return requested;
        }
    }
}
