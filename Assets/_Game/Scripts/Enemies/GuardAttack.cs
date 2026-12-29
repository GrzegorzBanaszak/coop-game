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
        [SerializeField, Min(0)] private float targetSwitchMargin = 0.25f;
        [SerializeField, Min(0)] private float radius = 2f;
        [SerializeField, Min(0.01f)] private float warningDuration = 1f;
        // The scene stores the entire delay from impact, including the active window.
        [SerializeField, Min(0)] private float recoveryDuration = 1.2f;
        [SerializeField, Min(1)] private int damage = 1;
        [SerializeField, Min(0.01f)] private float activeDuration = 0.12f;

        private readonly HashSet<Health> struck = new();
        private float warningRemaining;
        private float activeRemaining;
        private float recoveryRemaining;

        public Health Target { get; private set; }
        public Vector2 Origin { get; private set; }
        public Vector2 Direction { get; private set; }
        public float Radius => radius;
        public float WarningDuration => warningDuration;
        public float ActiveDuration => activeDuration;
        public float RecoveryAfterActive => Mathf.Max(0, recoveryDuration - activeDuration);
        public bool Warning => warningRemaining > .00001f;
        public bool Active => activeRemaining > .00001f;
        public bool Recovering => !Active && recoveryRemaining > .00001f;
        public float WarningProgress => Warning ? Mathf.Clamp01(1f - warningRemaining / warningDuration) : 0f;

        public void ConfigureTiming(float warning, float recoveryAfterActive)
        {
            warningDuration = Mathf.Max(0.01f, warning);
            recoveryDuration = activeDuration + Mathf.Max(0, recoveryAfterActive);
        }

        public void Reset()
        {
            Target = null;
            Origin = default;
            Direction = default;
            struck.Clear();
            warningRemaining = 0;
            activeRemaining = 0;
            recoveryRemaining = 0;
        }

        public void Tick(Transform guard, IReadOnlyList<Health> targets, float deltaTime)
        {
            if (deltaTime <= 0)
                return;

            if (Recovering)
            {
                recoveryRemaining -= deltaTime;
                return;
            }

            if (Warning)
            {
                warningRemaining -= deltaTime;
                if (Warning)
                    return;

                // Finish at the marked spot even if the original target left or died.
                struck.Clear();
                activeRemaining = activeDuration + warningRemaining;
                recoveryRemaining = Mathf.Max(activeDuration, recoveryDuration) + warningRemaining;
            }
            else if (Active)
            {
                activeRemaining -= deltaTime;
                recoveryRemaining -= deltaTime;
                if (!Active)
                    return;
            }
            else
            {
                Approach(guard, targets, deltaTime);
                return;
            }

            // Resolve the opening even when a long step crosses the entire active window.
            foreach (var target in targets)
            {
                if (target == null || !target.isActiveAndEnabled || target.Current <= 0)
                    continue;

                Vector2 towardSource = Origin - (Vector2)target.transform.position;
                if (towardSource.sqrMagnitude <= radius * radius && struck.Add(target))
                    target.TakeDamage(target.TryGetComponent(out Novice player)
                        ? player.DamageAfterGuard(damage, towardSource)
                        : damage);
            }
        }

        private void Approach(Transform guard, IReadOnlyList<Health> targets, float deltaTime)
        {
            Vector2 origin = guard.position;
            Health nearest = null;
            float nearestDistance = float.PositiveInfinity;
            float currentDistance = float.PositiveInfinity;
            foreach (var target in targets)
            {
                if (target == null || !target.isActiveAndEnabled || target.Current <= 0)
                    continue;

                float distance = Vector2.Distance(origin, target.transform.position);
                if (target == Target)
                    currentDistance = distance;

                // The roster is in join order, so the first player wins an exact tie.
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = target;
                }
            }

            if (nearest == null)
            {
                Target = null;
                return;
            }

            if (nearestDistance + targetSwitchMargin < currentDistance)
                Target = nearest;

            Vector2 position = Target.transform.position;
            float distanceToTarget = Vector2.Distance(origin, position);
            // A rounded MoveTowards result can stay a fraction of a pixel outside the stop range.
            if (distanceToTarget <= stoppingDistance || Mathf.Approximately(distanceToTarget, stoppingDistance))
            {
                Origin = origin;
                Direction = position == origin ? Vector2.down : (position - origin).normalized;
                warningRemaining = warningDuration;
            }
            else
            {
                guard.position = Vector2.MoveTowards(origin, position,
                    Mathf.Min(speed * deltaTime, distanceToTarget - stoppingDistance));
            }
        }
    }
}
