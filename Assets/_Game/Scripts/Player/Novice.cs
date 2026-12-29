using UnityEngine;
using UnityEngine.InputSystem;

namespace Coop
{
    [RequireComponent(typeof(PlayerInput), typeof(Rigidbody2D), typeof(Health))]
    public sealed class Novice : MonoBehaviour
    {
        [SerializeField, Min(0)] private float speed = 4f;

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
            ResetPosition(spawn);
        }

        internal void ResetPosition(Vector2 position)
        {
            body.position = position;
            body.linearVelocity = Vector2.zero;
            Facing = Vector2.down;
            attackPending = false;
        }

        public static Vector2 ClampMove(Vector2 value) => Vector2.ClampMagnitude(value, 1f);

        private void FixedUpdate()
        {
            var direction = session.CanMove && health.Current > 0
                ? ClampMove(move.ReadValue<Vector2>())
                : Vector2.zero;
            if (direction != Vector2.zero)
                Facing = direction.normalized;
            body.linearVelocity = direction * speed;
        }

        private void OnDestroy()
        {
            if (attack != null)
                attack.performed -= OnAttack;
        }

        private void OnAttack(InputAction.CallbackContext context)
        {
            attackPending = session.CanMove && health.Current > 0;
        }

        public bool ConsumeAttack()
        {
            bool requested = attackPending && session.CanMove && health.Current > 0;
            attackPending = false;
            return requested;
        }
    }
}
