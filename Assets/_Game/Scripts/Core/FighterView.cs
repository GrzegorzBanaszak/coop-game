using UnityEngine;
using UnityEngine.Rendering;

namespace Coop
{
    [RequireComponent(typeof(SortingGroup), typeof(Health))]
    public sealed class FighterView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer body;
        [SerializeField] private SpriteRenderer sword;

        private SortingGroup group;
        private Health health;
        private Novice novice;
        private float flash;
        private float swing;
        private GameSession session;
        private CombatSheet sheet;
        private bool female;
        private Rigidbody2D movement;
        private float clock;
        private float defeat;
        private float impactTime;
        private Vector2 swingDirection;

        private void Awake()
        {
            group = GetComponent<SortingGroup>();
            session = FindAnyObjectByType<GameSession>();
            novice = GetComponent<Novice>();
            health = GetComponent<Health>();
            health.Damaged += Flash;
        }

        private void Start()
        {
            if (novice)
            {
                movement = GetComponent<Rigidbody2D>();
                sword.enabled = false;
                female = novice.Index % 2 == 1;
            }
            body.transform.localPosition = Vector3.zero;
            LoadAppearance();
        }

        private void LoadAppearance()
        {
            sheet?.Dispose();
            sheet = new CombatSheet(novice ? (female ? "NoviceF" : "Novice") : "Slime");
        }

        public void SwitchAppearance()
        {
            female = !female;
            LoadAppearance();
        }

        private void OnDestroy()
        {
            health.Damaged -= Flash;
            sheet?.Dispose();
        }

        private void Flash() => flash = 0.13f;

        public void Swing()
        {
            swingDirection = novice.Facing;
            swing = session.Combat.SwingDuration;
        }

        public void ResetEffects()
        {
            flash = 0;
            swing = 0;
            defeat = clock = 0;
        }

        private void LateUpdate()
        {
            if (!session)
                return;
            if (!session.Paused)
            {
                flash = Mathf.Max(0, flash - Time.deltaTime);
                swing = Mathf.Max(0, swing - Time.deltaTime);
                clock += Time.deltaTime;
                if (health.Current == 0)
                    defeat += Time.deltaTime;
            }
            group.sortingOrder = 200 - Mathf.RoundToInt(transform.position.y * 16);
            body.color = health.Current == 0 && novice ? Color.gray :
                flash > 0 ? new Color(1f, .55f, .55f) : Color.white;
            body.sprite = novice ? PlayerFrame() : SlimeFrame();
        }

        private Sprite PlayerFrame()
        {
            if (!novice.Alive)
                return sheet.Idle(novice.Facing);
            if (swing > 0)
                return sheet.Attack(swingDirection, session.Combat.SwingProgress(swing));

            Vector2 velocity = movement.linearVelocity;
            float speed = velocity.magnitude;
            if (speed < .05f)
                return sheet.Idle(novice.Skills.Casting ? novice.Skills.CastDirection : novice.Facing);
            return sheet.Cycle(novice.Dodging || speed >= 3.4f ? 2 : 1, velocity, clock * 12);
        }

        private Sprite SlimeFrame()
        {
            var attack = session.Combat.Telegraph;
            if (health.Current == 0)
                return sheet.Death(defeat);
            if (attack.Warning)
            {
                impactTime = clock;
                return sheet.Attack(attack.Direction, attack.WarningProgress * .55f);
            }
            if (attack.Active || (attack.Recovering && clock - impactTime < .32f))
                return sheet.Attack(attack.Direction, .55f + .45f *
                    Mathf.Clamp01((clock - impactTime) / .32f));

            if (!attack.Target)
                return sheet.Idle(Vector2.down);
            Vector2 facing = attack.Target.transform.position - transform.position;
            if (flash > 0)
                return sheet.Cycle(2, facing, (1 - flash / .13f) * 9);
            return attack.Recovering ? sheet.Idle(attack.Direction) : sheet.Cycle(1, facing, clock * 10);
        }
    }
}
