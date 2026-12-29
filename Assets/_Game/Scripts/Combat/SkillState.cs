using UnityEngine;

namespace Coop
{
    // One instance per novice. Only the definitions are shared by the party.
    public sealed class SkillState
    {
        private readonly float[] cooldowns = new float[4];
        private SkillDefinition[] slots;
        private SkillDefinition cast, projectile;
        private Vector2 castPoint, castDirection, flightDirection;
        private float preparation, flightLeft;

        public int Charges { get; private set; }
        public int Selected { get; private set; } = -1;
        public bool Targeting => Selected >= 0;
        public Vector2 Point { get; private set; }
        public bool Valid => OnFloor(Point);
        public bool Casting => cast != null;
        public bool PreparingArea => cast?.Type == SkillType.TargetedArea;
        public Vector2 CastPoint => castPoint;
        public float CastRadius => cast?.Radius ?? 0;
        public Vector2 CastDirection => castDirection;
        public SkillType? CastingType => cast?.Type;
        public bool Flying => projectile != null;
        public Vector2 ProjectilePosition { get; private set; }
        public Vector2 ProjectileDirection => flightDirection;
        public float ProjectileRadius => projectile?.Radius ?? 0;
        public float ImpactTime { get; private set; }
        public Vector2 ImpactPoint { get; private set; }
        public float ImpactRadius { get; private set; }
        public float Remaining(int slot) => cooldowns[slot];
        public SkillDefinition Definition(int slot) => slots[slot];

        internal void Reset(SkillDefinition[] definitions, int charges)
        {
            slots = definitions;
            Charges = charges;
            System.Array.Clear(cooldowns, 0, cooldowns.Length);
            Stop();
        }

        internal void Stop()
        {
            Selected = -1;
            Point = default;
            projectile = cast = null;
            ImpactTime = 0;
        }

        public string BlockReason(int slot)
        {
            var skill = slots[slot];
            if (skill == null)
                return "–";
            if (!skill.Enabled)
                return "OFF";
            if (cooldowns[slot] > 0)
                return "CD";
            if (skill.Cost > Charges)
                return "0 ?";
            if (skill.Type == SkillType.Projectile && Flying)
                return "LOT";
            if (Casting || (Targeting && Selected != slot))
                return "...";
            return null;
        }

        internal void Cancel() => Selected = -1;

        internal void MoveTarget(Vector2 feet, Vector2 stick, float step)
        {
            var range = slots[Selected].Range;
            Vector2 next = Point + stick * step;
            Point = (next - feet).sqrMagnitude <= range * range
                ? next
                : feet + (next - feet).normalized * range;
        }

        // The inside faces of the four walls in Prototype, in world units.
        private static bool OnFloor(Vector2 point) => Mathf.Abs(point.x) <= 12 && Mathf.Abs(point.y) <= 6;

        internal void Select(int slot, Vector2 feet, Vector2 facing)
        {
            if (BlockReason(slot) != null)
                return;

            if (slots[slot].Type == SkillType.TargetedArea)
            {
                Selected = slot;
                Point = feet;
                return;
            }

            StartCast(slot, feet, facing);
        }

        internal void Confirm(Vector2 feet, Vector2 facing)
        {
            if (!Targeting || !Valid || BlockReason(Selected) != null ||
                Vector2.Distance(Point, feet) > slots[Selected].Range + .00001f)
                return;

            StartCast(Selected, Point, facing);
        }

        private void StartCast(int slot, Vector2 point, Vector2 facing)
        {
            cast = slots[slot];
            castPoint = point;
            castDirection = facing;
            preparation = cast.Preparation;
            Charges -= cast.Cost;
            cooldowns[slot] = cast.Cooldown;
            Cancel();
        }

        internal void Advance(float dt, Health owner, Health enemy)
        {
            for (int i = 0; i < cooldowns.Length; i++)
                cooldowns[i] = Mathf.Max(0, cooldowns[i] - dt);
            ImpactTime = Mathf.Max(0, ImpactTime - dt);
            if (Flying)
                Fly(dt, enemy);
            if (!Casting)
                return;

            preparation -= dt;
            if (preparation > .00001f)
                return;

            Vector2 feet = owner.transform.position;
            Vector2 offset = enemy.transform.position - owner.transform.position;
            switch (cast.Type)
            {
                case SkillType.Projectile:
                    projectile = cast;
                    ProjectilePosition = feet;
                    flightDirection = castDirection;
                    flightLeft = cast.Range;
                    Fly(Mathf.Max(0, -preparation), enemy);
                    break;
                case SkillType.TargetedArea:
                    ShowEffect(castPoint, cast.Radius);
                    if (Vector2.Distance(enemy.transform.position, castPoint) <= cast.Radius)
                        enemy.TakeDamage(cast.Power);
                    break;
                case SkillType.Melee:
                    if (offset.magnitude <= cast.Range && (offset == Vector2.zero ||
                        Vector2.Dot(castDirection, offset) > 0))
                    {
                        enemy.TakeDamage(cast.Power);
                        ShowEffect(enemy.transform.position, .5f);
                    }
                    break;
                case SkillType.SelfCast:
                    owner.Heal(cast.Power);
                    ShowEffect(feet, .65f);
                    break;
            }
            cast = null;
        }

        private void Fly(float dt, Health enemy)
        {
            float step = Mathf.Min(flightLeft, projectile.Speed * dt);
            Vector2 toEnemy = (Vector2)enemy.transform.position - ProjectilePosition;
            // Sweep the entire segment so a slow frame cannot tunnel through the guard.
            float along = Mathf.Clamp(Vector2.Dot(toEnemy, flightDirection), 0, step);
            Vector2 nearest = ProjectilePosition + flightDirection * along;
            if (Vector2.Distance(nearest, enemy.transform.position) <= projectile.Radius)
            {
                enemy.TakeDamage(projectile.Power);
                ShowEffect(nearest, projectile.Radius);
                projectile = null;
                return;
            }

            ProjectilePosition += flightDirection * step;
            flightLeft -= step;
            if (flightLeft <= 0 || !OnFloor(ProjectilePosition))
                projectile = null;
        }

        private void ShowEffect(Vector2 point, float radius)
        {
            ImpactTime = .16f;
            ImpactPoint = point;
            ImpactRadius = radius;
        }
    }
}
