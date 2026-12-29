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
        private Color tint;
        private GameSession session;

        private void Awake()
        {
            group = GetComponent<SortingGroup>();
            session = FindAnyObjectByType<GameSession>();
            novice = GetComponent<Novice>();
            health = GetComponent<Health>();
            health.Damaged += Flash;
        }

        private void Start() => tint = novice ? TrainingHud.PlayerColor(novice.Index) : body.color;

        private void Flash() => flash = 0.13f;
        private Vector2 swingDirection;

        public void Swing()
        {
            swingDirection = novice.Facing;
            swing = 0.16f;
        }

        public void ResetEffects()
        {
            flash = 0;
            swing = 0;
        }

        private void LateUpdate()
        {
            if (!session || !session.Paused)
            {
                flash = Mathf.Max(0, flash - Time.deltaTime);
                swing = Mathf.Max(0, swing - Time.deltaTime);
            }
            group.sortingOrder = 200 - Mathf.RoundToInt(transform.position.y * 16);
            body.color = flash > 0 ? Color.white : health.Current == 0 ? Color.gray : tint;
            if (!novice)
                return;

            sword.enabled = health.Current > 0;
            Vector2 aim = swing > 0 ? swingDirection : novice.Facing;
            sword.transform.localPosition = Vector2.up * 0.45f + aim * (swing > 0 ? 0.9f : 0.54f);
            sword.transform.up = aim;
            sword.color = swing > 0 ? Color.yellow : novice.Guarding ? Color.cyan : Color.white;
        }
    }
}
