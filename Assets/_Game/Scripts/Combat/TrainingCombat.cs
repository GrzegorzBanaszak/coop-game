using System;
using System.Collections.Generic;
using UnityEngine;

namespace Coop
{
    public sealed class TrainingCombat : MonoBehaviour
    {
        [SerializeField] private Transform guard;
        [SerializeField, Min(1)] private int soloHealth = 12;
        [SerializeField, Min(0)] private int additionalHealth = 6;
        [SerializeField] private GuardAttack guardAttack = new();

        [Header("Novice")]
        [SerializeField, Min(1)] private int playerHealth = 5;
        [SerializeField, Min(0)] private float reach = 1.5f;
        [SerializeField, Min(0)] private float cooldown = 0.45f;
        [SerializeField, Min(1)] private int damage = 1;

        [SerializeField, Min(0)] private float windup = 0.06f;
        [SerializeField, Min(0.01f)] private float activeDuration = 0.1f;

        [SerializeField] private SkillDefinition[] loadout = SkillDefinition.TrainingSet();
        [SerializeField, Min(0)] private int startingCharges = 3;
        public SkillDefinition[] Loadout => loadout;

        private struct Swing
        {
            public float Remaining;
            public Vector2 Direction;
            public float Reach;
            public bool Hit;
        }

        private readonly List<Novice> roster = new(4);
        private readonly List<Health> targets = new(4);
        private readonly Swing[] swings = new Swing[4];
        private RoundPhase phase;
        private GameSession session;

        private void Awake()
        {
            session = GetComponent<GameSession>();
            if (loadout == null || loadout.Length == 0)
                loadout = SkillDefinition.TrainingSet();
            else if (loadout.Length != 4)
                Array.Resize(ref loadout, 4);
        }

        public Transform Guard => guard;
        public Health GuardHealth => guard.GetComponent<Health>();
        public GuardAttack Telegraph => guardAttack;
        public bool Warning => guardAttack.Warning;
        public float Radius => guardAttack.Radius;
        public float WarningProgress => guardAttack.WarningProgress;
        public event Action<Novice> Swung;
        public float SwingDuration => windup + activeDuration;
        public float SwingProgress(float remaining)
        {
            // The sixth frame shows the blade crossing the target.
            const float contact = 5f / 9;
            return remaining > activeDuration
                ? contact * Mathf.Clamp01((SwingDuration - remaining) / windup)
                : Mathf.Lerp(contact, 1, 1 - remaining / activeDuration);
        }

        public void Begin(IReadOnlyList<Novice> players)
        {
            roster.Clear();
            targets.Clear();
            foreach (var player in players)
            {
                roster.Add(player);
                targets.Add(player.GetComponent<Health>());
            }

            ResetRound();
            phase = RoundPhase.Fighting;
        }

        public void ResetLobby()
        {
            ResetRound();
            roster.Clear();
            targets.Clear();
            phase = RoundPhase.Lobby;
        }

        private void ResetRound()
        {
            GuardHealth.ResetHealth(soloHealth + additionalHealth * Mathf.Max(0, roster.Count - 1));
            guardAttack.Reset();
            for (int i = 0; i < roster.Count; i++)
            {
                targets[i].ResetHealth(playerHealth);
                swings[i] = default;
                roster[i].Skills.Reset(loadout, startingCharges);
                roster[i].ClearRequests();
            }
        }

        public RoundPhase Tick(float deltaTime)
        {
            if (phase != RoundPhase.Fighting || deltaTime <= 0 || session.Paused)
                return phase;

            Health enemy = GuardHealth;
            float period = Mathf.Max(cooldown, windup + activeDuration);
            for (int i = 0; i < roster.Count; i++)
            {
                var player = roster[i];
                ref Swing swing = ref swings[i];
                swing.Remaining = Mathf.Max(0, swing.Remaining - deltaTime);
                var skills = player.Skills;
                bool casting = skills.Casting;
                if (targets[i].Current > 0)
                    skills.Advance(deltaTime, targets[i], enemy);
                bool requested = player.ResolveActions(casting || swing.Remaining > period - windup - activeDuration, deltaTime);
                if (targets[i].Current == 0)
                    continue;

                if (requested && swing.Remaining == 0)
                {
                    swing = new Swing
                    {
                        Remaining = period,
                        Direction = player.Facing,
                        Reach = reach
                    };
                    Swung?.Invoke(player);
                }

                // The arc follows the wielder's feet. Turning cannot redirect a swing.
                float elapsed = period - swing.Remaining;
                if (swing.Hit || swing.Remaining <= 0 || elapsed + 0.00001f < windup ||
                    elapsed + 0.00001f >= windup + activeDuration)
                    continue;

                Vector2 offset = guard.position - player.transform.position;
                float distance = offset.magnitude;
                if ((distance <= swing.Reach || Mathf.Approximately(distance, swing.Reach)) &&
                    (distance == 0 || Vector2.Dot(swing.Direction, offset) > 0))
                {
                    swing.Hit = true;
                    enemy.TakeDamage(damage);
                }
            }

            // A strike already due this step lands even if the swords just killed the guard.
            guardAttack.Tick(guard, targets, deltaTime);
            phase = ResolvePhase(enemy.Current, targets.Exists(target => target.Current > 0));
            if (phase != RoundPhase.Fighting)
            {
                guardAttack.Reset();
                foreach (var player in roster)
                    player.Skills.Stop();
            }
            return phase;
        }

        public static RoundPhase ResolvePhase(int guardHealth, bool anyPlayerAlive)
        {
            if (guardHealth <= 0)
                return RoundPhase.Victory;
            return anyPlayerAlive ? RoundPhase.Fighting : RoundPhase.Defeat;
        }
    }
}
