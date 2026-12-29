using NUnit.Framework;
using UnityEngine;

namespace Coop.Tests
{
    public class MovementTests
    {
        [TestCase(0f, 0f)]
        [TestCase(0.25f, -0.5f)]
        [TestCase(-0.4f, 0.1f)]
        public void PartialStickRetainsDirectionAndMagnitude(float x, float y)
        {
            var value = new Vector2(x, y);
            Assert.That(Novice.ClampMove(value), Is.EqualTo(value));
        }

        [Test]
        public void FullStickGivesUnitSpeedInAllEightDirections()
        {
            for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
            {
                var direction = new Vector2(x, y);
                if (direction == Vector2.zero)
                    continue;

                var value = Novice.ClampMove(direction);
                Assert.That(value.magnitude, Is.EqualTo(1f).Within(0.0001f));
                Assert.That(Vector2.Dot(value, direction.normalized), Is.EqualTo(1f).Within(0.0001f));
            }
        }
    }
}
