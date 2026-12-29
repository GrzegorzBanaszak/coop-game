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

        private readonly List<Novice> roster = new(4);
        private readonly List<Health> targets = new(4);
        private readonly float[] cooldowns = new float[4];
        private RoundPhase phase;

        public Transform Guard => guard;
        public Health GuardHealth => guard.GetComponent<Health>();
        public bool Warning => guardAttack.Warning;
        public float Radius => guardAttack.Radius;
        public float WarningProgress => guardAttack.WarningProgress;
        public event Action<Novice> Swung;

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
                cooldowns[i] = 0;
                roster[i].ConsumeAttack();
            }
        }

        public RoundPhase Tick(float deltaTime)
        {
            if (phase != RoundPhase.Fighting || deltaTime <= 0)
                return phase;

            Health enemy = GuardHealth;
            for (int i = 0; i < roster.Count; i++)
            {
                var player = roster[i];
                cooldowns[i] -= deltaTime;
                if (!player.ConsumeAttack() || targets[i].Current == 0 || cooldowns[i] > 0)
                    continue;

                cooldowns[i] = cooldown;
                Swung?.Invoke(player);
                Vector2 offset = guard.position - player.transform.position;
                float distance = offset.magnitude;
                bool withinReach = distance <= reach || Mathf.Approximately(distance, reach);
                if (withinReach && (distance == 0 || Vector2.Dot(player.Facing, offset) > 0))
                    enemy.TakeDamage(damage);
            }

            // A strike already due this step lands even if the swords just killed the guard.
            guardAttack.Tick(guard, targets, deltaTime);
            phase = ResolvePhase(enemy.Current, targets.Exists(target => target.Current > 0));
            if (phase != RoundPhase.Fighting)
                guardAttack.Reset();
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
