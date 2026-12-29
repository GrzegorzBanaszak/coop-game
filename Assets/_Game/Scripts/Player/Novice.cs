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

        [SerializeField, Min(.01f)] private float cursorSpeed = 7f;
        private GameSession session;
        private readonly InputAction[] skillButtons = new InputAction[4];
        private InputAction cancel;
        private int pendingSlot = -1;
        private bool cancelPending;
        public SkillState Skills { get; } = new();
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
        public bool Alive => health.Current > 0;
        public float DodgeCooldown => cooldownRemaining;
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
            cancel = map["CancelTargeting"];
            cancel.performed += OnCancel;
            for (int i = 0; i < skillButtons.Length; i++)
            {
                skillButtons[i] = map[$"SkillSlot{i + 1}"];
                skillButtons[i].performed += OnSkill;
            }
            health.Defeated += OnDefeat;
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
            if (!Skills.Targeting)
                UpdateFacing(movement);
            else if (movement != Vector2.zero)
                lastMove = movement.normalized;
            body.linearVelocity = movement * speed * (Guarding ? guardSpeed : 1f);
        }

        private void OnDestroy()
        {
            if (health)
                health.Defeated -= OnDefeat;
            if (cancel != null)
                cancel.performed -= OnCancel;
            foreach (var button in skillButtons)
                if (button != null)
                    button.performed -= OnSkill;
            if (attack != null)
                attack.performed -= OnAttack;
            if (dodge != null)
                dodge.performed -= OnDodge;
        }

        private bool CanAct => session.Phase == RoundPhase.Fighting && session.CanMove &&
            health.Current > 0 && !Dodging;

        private void OnDodge(InputAction.CallbackContext context) =>
            dodgePending = CanAct && cooldownRemaining < .00001f;

        private void OnDefeat()
        {
            Skills.Stop();
            Guarding = false;
            dodgeRemaining = 0;
            ClearRequests();
        }

        private void OnSkill(InputAction.CallbackContext context)
        {
            if (!CanAct || Skills.Casting || Skills.Targeting)
                return;
            int slot = System.Array.IndexOf(skillButtons, context.action);
            if (pendingSlot < 0 || slot < pendingSlot)
                pendingSlot = slot;
        }

        private void OnCancel(InputAction.CallbackContext context) => cancelPending = CanAct;

        internal bool ResolveActions(bool busy, float dt)
        {
            bool confirm = ConsumeAttack();
            bool cancelTarget = cancelPending;
            int slot = pendingSlot;
            attackPending = cancelPending = false;
            pendingSlot = -1;
            bool wasTargeting = Skills.Targeting;
            if (wasTargeting)
            {
                if (cancelTarget)
                {
                    ClearRequests();
                    Skills.Cancel();
                    return false;
                }
                Skills.MoveTarget(transform.position, ReadStick(aim, aimDeadZone), cursorSpeed * dt);
            }

            ResolveDefense(busy);
            if (!CanAct || Guarding)
            {
                Skills.Cancel();
                return false;
            }
            if (busy)
                return false;

            if (wasTargeting)
            {
                if (confirm)
                    Skills.Confirm(transform.position, Facing);
                return false;
            }

            if (slot >= 0)
            {
                Skills.Select(slot, transform.position, Facing);
                return false;
            }
            return confirm;
        }

        private void ResolveDefense(bool busy)
        {
            bool requested = dodgePending;
            dodgePending = false;
            Guarding = false;
            if (!CanAct)
                return;

            if (!Skills.Targeting)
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
            dodgePending = attackPending = cancelPending = false;
            pendingSlot = -1;
        }

        private void OnAttack(InputAction.CallbackContext context) => attackPending = CanAct && !Skills.Casting;

        public bool ConsumeAttack()
        {
            bool requested = attackPending && CanAct;
            attackPending = false;
            return requested;
        }
    }
}
