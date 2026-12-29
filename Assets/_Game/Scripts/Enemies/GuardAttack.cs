using System;
using System.Collections.Generic;
using UnityEngine;

namespace Coop
{
    [Serializable]
    public sealed class GuardAttack
    {
        [SerializeField, Min(0)] private float speed = 2f;
        [SerializeField, Min(0)] private float stoppingDistance = 1.5f;
        [SerializeField, Min(0)] private float radius = 2f;
        [SerializeField, Min(0.01f)] private float warningDuration = 1f;
        [SerializeField, Min(0)] private float recoveryDuration = 1.2f;
        [SerializeField, Min(1)] private int damage = 1;

        [SerializeField, Min(0.01f)] private float activeDuration = 0.12f;

        private float activeRemaining;
        private readonly HashSet<Health> struck = new();
        private float warningRemaining;
        private float recoveryRemaining;

        public float Radius => radius;
        public bool Warning => warningRemaining > 0;
        public float WarningProgress => Warning ? Mathf.Clamp01(1f - warningRemaining / warningDuration) : 0f;

        public void Reset()
        {
            activeRemaining = 0;
            struck.Clear();
            warningRemaining = 0;
            recoveryRemaining = 0;
        }

        public void Tick(Transform guard, IReadOnlyList<Health> targets, float deltaTime)
        {
            if (recoveryRemaining > 0 && activeRemaining <= 0)
            {
                recoveryRemaining -= deltaTime;
                return;
            }

            Vector2 origin = guard.position;
            bool opening = Warning;
            if (opening)
            {
                warningRemaining -= deltaTime;
                if (Warning)
                    return;

                struck.Clear();
                activeRemaining = activeDuration + warningRemaining;
                recoveryRemaining = recoveryDuration + warningRemaining;
            }
            else if (activeRemaining > 0)
            {
                activeRemaining -= deltaTime;
                recoveryRemaining -= deltaTime;
            }
            else
            {
                Approach(guard, targets, origin, deltaTime);
                return;
            }

            // Resolve the opening even when a long step crosses the entire active window.
            if (opening || activeRemaining > 0)
            {
                foreach (var target in targets)
                {
                    if (target.Current > 0 && Vector2.Distance(origin, target.transform.position) <= radius &&
                        struck.Add(target))
                        target.TakeDamage(target.TryGetComponent(out Novice player)
                            ? player.DamageAfterGuard(damage, origin - (Vector2)target.transform.position)
                            : damage);
                }
            }
        }

        private void Approach(Transform guard, IReadOnlyList<Health> targets, Vector2 origin, float deltaTime)
        {
            var nearestDistance = float.PositiveInfinity;
            Vector2 nearest = origin;
            foreach (var target in targets)
            {
                if (target.Current == 0)
                    continue;

                Vector2 position = target.transform.position;
                float distance = Vector2.Distance(origin, position);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = position;
                }
            }

            // A rounded MoveTowards result can stay a fraction of a pixel outside the stop range.
            if (nearestDistance <= stoppingDistance || Mathf.Approximately(nearestDistance, stoppingDistance))
                warningRemaining = warningDuration;
            else
                guard.position = Vector2.MoveTowards(origin, nearest,
                    Mathf.Min(speed * deltaTime, nearestDistance - stoppingDistance));
        }
    }
}
