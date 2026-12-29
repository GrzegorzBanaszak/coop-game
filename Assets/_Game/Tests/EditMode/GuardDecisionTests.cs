using NUnit.Framework;
using UnityEngine;

namespace Coop.Tests
{
    public class GuardDecisionTests
    {
        private GameObject guard;
        private GuardAttack attack;
        private Health[] players;

        [SetUp]
        public void SetUp()
        {
            guard = new GameObject("Guard");
            attack = new GuardAttack();
            players = new Health[4];
            for (int i = 0; i < players.Length; i++)
            {
                players[i] = new GameObject($"P{i + 1}").AddComponent<Health>();
                players[i].ResetHealth(5);
                players[i].transform.position = Vector3.up * 8f;
            }
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var player in players)
                Object.DestroyImmediate(player.gameObject);
            Object.DestroyImmediate(guard);
        }

        private void Step(float seconds = 0.02f) => attack.Tick(guard.transform, players, seconds);

        [Test]
        public void NearestLivingTargetPersistsAcrossSmallDifferencesButYieldsToAClearLead()
        {
            players[0].transform.position = Vector3.up;
            players[0].TakeDamage(5);
            players[1].transform.position = Vector3.right * 4f;
            players[2].transform.position = Vector3.left * 3f;
            Step();
            Assert.AreSame(players[2], attack.Target);
            Assert.Less(guard.transform.position.x, 0f);

            players[1].transform.position = guard.transform.position + Vector3.right * 2.94f;
            Step();
            Assert.AreSame(players[2], attack.Target);
            players[1].transform.position = guard.transform.position + Vector3.right * 1.8f;
            Step();
            Assert.AreSame(players[1], attack.Target);
            players[1].TakeDamage(5);
            Step();
            Assert.AreSame(players[2], attack.Target);
        }

        [Test]
        public void FourNearlyEquidistantPlayersKeepOneTargetUntilImpactAndResetBreaksTiesConsistently()
        {
            var positions = new[] { Vector3.right, Vector3.up, Vector3.left, Vector3.down };
            for (int round = 0; round < 2; round++)
            {
                attack.Reset();
                for (int i = 0; i < players.Length; i++)
                    players[i].transform.position = positions[i];
                Step();
                Assert.AreSame(players[0], attack.Target);
                Assert.IsTrue(attack.Warning);
                for (int i = 0; i < 10; i++)
                {
                    players[1].transform.position = Vector3.up * (i % 2 == 0 ? 0.99f : 1.01f);
                    Step(0.09f);
                    Assert.IsTrue(attack.Warning);
                    Assert.AreSame(players[0], attack.Target);
                }
                Step(0.11f);
                Assert.IsTrue(attack.Active);
                Step(0.13f);
                Assert.IsTrue(attack.Recovering);
                foreach (var player in players)
                    Assert.AreEqual(4 - round, player.Current);
            }
        }

        [Test]
        public void SwappingPlayersCannotRedirectTheMarkedStrike()
        {
            guard.transform.position = new Vector3(3f, -2f);
            var origin = (Vector2)guard.transform.position;
            players[0].transform.position = origin + Vector2.right;
            players[1].transform.position = origin + Vector2.left * 3f;
            Step();
            Assert.AreEqual(origin, attack.Origin);
            Assert.AreEqual(Vector2.right, attack.Direction);
            Step(0.5f);
            Step(0f);
            Assert.AreEqual(0.5f, attack.WarningProgress);
            players[0].transform.position = origin + Vector2.left * 3f;
            players[1].transform.position = origin + Vector2.right;
            Step(0.5f);
            Assert.AreEqual(origin, attack.Origin);
            Assert.AreEqual(Vector2.right, attack.Direction);
            Assert.AreEqual(5, players[0].Current);
            Assert.AreEqual(4, players[1].Current);
            Step(1.2f);
            Step();
            Assert.AreSame(players[1], attack.Target);
            Assert.IsTrue(attack.Warning);
        }

        [Test]
        public void LostTargetLeavesTheMarkedAreaLiveForLateEntrantsOnlyUntilTheWindowCloses()
        {
            players[0].transform.position = Vector3.right;
            players[1].transform.position = Vector3.left * 2.001f;
            Step();
            players[0].TakeDamage(5);
            Step(0.5f);
            Assert.IsTrue(attack.Warning);
            Assert.AreEqual(Vector2.right, attack.Direction);
            Step(0.5f);
            Assert.IsTrue(attack.Active);
            Assert.AreEqual(5, players[1].Current);
            players[1].transform.position = Vector3.left * 2f;
            Step(0.04f);
            Step(0.04f);
            Assert.AreEqual(4, players[1].Current);
            Step(0.05f);
            players[2].transform.position = Vector3.down;
            Step();
            Assert.IsFalse(attack.Active);
            Assert.AreEqual(5, players[2].Current);
            Assert.AreEqual(0, players[0].Current);
        }

        [Test]
        public void MissLeavesTimeToReenterForACounterBeforeTheNextWarning()
        {
            players[0].transform.position = Vector3.down;
            Step();
            players[0].transform.position = Vector3.down * 2.01f;
            Step(1f);
            Step(0.13f);
            Assert.IsTrue(attack.Recovering);
            players[0].transform.position = Vector3.down;
            Step(1.06f);
            Assert.IsTrue(attack.Recovering);
            Assert.IsFalse(attack.Warning);
            Assert.AreEqual(5, players[0].Current);
            Assert.AreEqual(Vector3.zero, guard.transform.position);
            Step(0.02f);
            Step();
            Assert.IsTrue(attack.Warning);
        }

        [TestCase(0.5f)]
        [TestCase(1f)]
        [TestCase(1.3f)]
        public void ResetClearsEachPhaseAndEmptyOrDefeatedPartyStaysIdle(float elapsed)
        {
            players[0].transform.position = Vector3.left;
            Step();
            Step(elapsed);
            Assert.IsTrue(attack.Warning || attack.Active || attack.Recovering);
            attack.Reset();
            Assert.IsNull(attack.Target);
            Assert.IsFalse(attack.Warning);
            Assert.IsFalse(attack.Active);
            Assert.IsFalse(attack.Recovering);
            attack.Tick(guard.transform, System.Array.Empty<Health>(), 0.5f);
            foreach (var player in players)
                player.TakeDamage(5);
            Step(2f);
            Assert.IsNull(attack.Target);
            Assert.IsFalse(attack.Warning);
            Assert.AreEqual(Vector3.zero, guard.transform.position);
            players[1].ResetHealth(5);
            players[1].transform.position = Vector3.up;
            Step();
            Assert.IsTrue(attack.Warning);
            Assert.AreSame(players[1], attack.Target);
            Assert.AreEqual(Vector2.up, attack.Direction);
        }
    }
}
