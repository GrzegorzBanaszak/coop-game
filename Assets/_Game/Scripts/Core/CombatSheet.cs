using System;
using UnityEngine;

namespace Coop
{
    // Each clip starts at south and turns through south-east. Only Slime has the final death row.
    internal sealed class CombatSheet : IDisposable
    {
        private const int Columns = 9;
        private const int Directions = 8;
        private readonly Texture2D texture;
        private readonly Sprite[] sprites;
        private readonly int size;

        public CombatSheet(string name)
        {
            texture = Resources.Load<Texture2D>("CombatTest/" + name);
            size = texture.width / Columns;
            sprites = new Sprite[Columns * (texture.height / size)];
        }

        public Sprite Idle(Vector2 facing) => Frame(Direction(facing), 0);

        public Sprite Cycle(int clip, Vector2 facing, float frame) =>
            Frame(clip * Directions + Direction(facing), (int)frame % Columns);

        public Sprite Attack(Vector2 facing, float progress) =>
            Frame(3 * Directions + Direction(facing), Mathf.Clamp((int)(progress * Columns), 0, Columns - 1));

        public Sprite Death(float elapsed) => Frame(4 * Directions, Mathf.Min((int)(elapsed * 12), Columns - 1));

        private static int Direction(Vector2 facing)
        {
            float angle = Mathf.Atan2(facing.x, -facing.y) * Mathf.Rad2Deg;
            return (Mathf.RoundToInt(angle / 45) + Directions) % Directions;
        }

        private Sprite Frame(int row, int column)
        {
            int index = row * Columns + column;
            if (!sprites[index])
            {
                var rect = new Rect(column * size, texture.height - (row + 1) * size, size, size);
                // Idle and motion use different transparent margins. Anchor each clip at the soles.
                int baseline = texture.name switch
                {
                    "Slime" => 16,
                    "NoviceF" when row / Directions == 2 => 7,
                    _ => row < Directions ? 7 : 1
                };
                var pivot = new Vector2(.5f, ((size - 64) / 2f + baseline) / size);
                sprites[index] = Sprite.Create(texture, rect, pivot, 32, 0, SpriteMeshType.FullRect);
                sprites[index].name = $"{texture.name}_{row}_{column}";
            }
            return sprites[index];
        }

        public void Dispose()
        {
            foreach (var sprite in sprites)
                if (sprite)
                    UnityEngine.Object.Destroy(sprite);
        }
    }
}
