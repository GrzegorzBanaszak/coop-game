using NUnit.Framework;
using UnityEngine;

namespace Coop.Tests
{
    public class HealthTests
    {
        private GameObject guard;
        private Health player;

        [SetUp]
        public void SetUp()
        {
            guard = new GameObject("Guard");
            player = new GameObject("Player").AddComponent<Health>();
            player.ResetHealth(5);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(player.gameObject);
            Object.DestroyImmediate(guard);
        }

        [Test]
        public void DamageStopsAtZeroAndDefeatFiresOncePerLife()
        {
            int hits = 0;
            int defeats = 0;
            player.Damaged += () => hits++;
            player.Defeated += () => defeats++;
            player.TakeDamage(-1);
            player.TakeDamage(0);
            player.TakeDamage(2);
            Assert.AreEqual(3, player.Current);
            player.TakeDamage(10);
            player.TakeDamage(1);
            Assert.AreEqual(0, player.Current);
            Assert.AreEqual(2, hits);
            Assert.AreEqual(1, defeats);
            player.ResetHealth(8);
            Assert.AreEqual(8, player.Current);
            Assert.AreEqual(8, player.Maximum);
            player.TakeDamage(8);
            Assert.AreEqual(2, defeats);
        }

        [TestCase(0, false, RoundPhase.Victory)]
        [TestCase(0, true, RoundPhase.Victory)]
        [TestCase(1, false, RoundPhase.Defeat)]
        [TestCase(1, true, RoundPhase.Fighting)]
        public void SimultaneousKnockoutFavorsPlayers(int guardHp, bool alive, RoundPhase expected)
        {
            Assert.AreEqual(expected, TrainingCombat.ResolvePhase(guardHp, alive));
        }

        [Test]
        public void GuardStopsWarnsAndChecksDistanceOnlyAtImpact()
        {
            var attack = new GuardAttack();
            var targets = new[] { player };
            player.transform.position = Vector2.right * 2.5f;
            attack.Tick(guard.transform, targets, 0.5f);
            Assert.AreEqual(Vector3.right, guard.transform.position);
            attack.Tick(guard.transform, targets, 0.02f);
            Assert.IsTrue(attack.Warning);
            attack.Tick(guard.transform, targets, 0.5f);
            Assert.AreEqual(0.5f, attack.WarningProgress);
            player.transform.position = Vector2.right * 4f;
            attack.Tick(guard.transform, targets, 0.5f);
            Assert.AreEqual(5, player.Current);
            Assert.AreEqual(Vector3.right, guard.transform.position);
            Assert.IsFalse(attack.Warning);
            player.transform.position = Vector2.right * 2f;
            attack.Tick(guard.transform, targets, 1.2f);
            Assert.IsFalse(attack.Warning);
            attack.Tick(guard.transform, targets, 0.02f);
            Assert.IsTrue(attack.Warning);
            attack.Tick(guard.transform, targets, 1f);
            attack.Tick(guard.transform, targets, 0.5f);
            Assert.AreEqual(4, player.Current);
        }
    }
}
