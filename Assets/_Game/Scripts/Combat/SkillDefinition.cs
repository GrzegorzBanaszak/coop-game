using System;
using UnityEngine;

namespace Coop
{
    public enum SkillType { Melee, Projectile, TargetedArea, SelfCast }

    [Serializable]
    public sealed class SkillDefinition
    {
        public bool Enabled = true;
        public SkillType Type;
        [Min(0)] public int Power;
        [Min(0)] public int Cost;
        [Min(0)] public float Range;
        [Min(0)] public float Radius;
        [Min(0)] public float Preparation;
        [Min(0)] public float Cooldown;
        [Min(.01f)] public float Speed = 8f;

        public static SkillDefinition[] TrainingSet() => new[]
        {
            new SkillDefinition { Type = SkillType.Projectile, Power = 2, Range = 8, Radius = .4f,
                Preparation = .08f, Cooldown = 1.4f },
            new SkillDefinition { Type = SkillType.TargetedArea, Power = 3, Cost = 1, Range = 5, Radius = 1.5f,
                Preparation = .2f, Cooldown = 2f },
            new SkillDefinition { Type = SkillType.Melee, Power = 2, Range = 2,
                Preparation = .1f, Cooldown = 1.2f },
            new SkillDefinition { Type = SkillType.SelfCast, Power = 1, Preparation = .15f, Cooldown = 4f }
        };
    }
}
