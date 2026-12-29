using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace Coop.Tests
{
    public class CombatTests : PartyFixture
    {
        [UnityTest]
        public IEnumerator ThreePadsDodgeAndKeepTheirSlotsAcrossThreeRounds()
        {
            var pads = new[] { Join(), Join(), Join() };
            yield return null;
            var session = party.GetComponent<GameSession>();
            var combat = session.Combat;
            var second = party.Players[1];
            for (int round = 0; round < 3; round++)
            {
                PressAndRelease(pads[0].buttonSouth);
                yield return null;
                Assert.AreEqual(3, party.Players.Count);
                Assert.AreEqual(24, combat.GuardHealth.Current);
                Assert.AreEqual(1, Object.FindObjectsByType<TrainingCombat>().Length);
                Assert.AreSame(second, party.Players[1]);
                Assert.AreSame(pads[1], second.GetComponent<PlayerInput>().devices[0]);
                yield return new WaitUntil(() => combat.Warning, System.TimeSpan.FromSeconds(6),
                    () => Assert.Fail("Guard did not reach the team"));
                if (round == 0)
                {
                    Set(pads[1].leftStick, Vector2.down);
                    yield return new WaitForSeconds(0.45f);
                    Set(pads[1].leftStick, Vector2.zero);
                    yield return new WaitForSeconds(0.65f);
                    Assert.AreEqual(5, second.GetComponent<Health>().Current);
                    Assert.Greater(Vector2.Distance(second.transform.position, combat.Guard.position), combat.Radius);
                }
                PressAndRelease(pads[0].rightTrigger);
                yield return null;
                yield return new WaitForFixedUpdate();
                Assert.AreEqual(24, combat.GuardHealth.Current);
                combat.GuardHealth.TakeDamage(24);
                yield return new WaitForFixedUpdate();
                Assert.AreEqual(RoundPhase.Victory, session.Phase);
            }
        }

        [UnityTest]
        public IEnumerator SoloVictoryAndRestart()
        {
            yield return WinRound(1);
        }

        [UnityTest]
        public IEnumerator FourPlayerVictoryAndRestart()
        {
            yield return WinRound(4);
        }

        private IEnumerator WinRound(int count)
        {
            var session = party.GetComponent<GameSession>();
            var pads = new Gamepad[count];
            for (int i = 0; i < count; i++)
            {
                pads[i] = Join();
                yield return null;
            }

            PressAndRelease(pads[0].buttonSouth);
            yield return null;
            Assert.AreEqual(RoundPhase.Fighting, session.Phase);
            var combat = session.Combat;
            int hp = 12 + 6 * (count - 1);
            Assert.AreEqual(hp, combat.GuardHealth.Current);
            foreach (var player in party.Players)
                player.GetComponent<Rigidbody2D>().position = combat.Guard.position + Vector3.up;
            yield return new WaitForFixedUpdate();

            while (hp > 0)
            {
                foreach (var pad in pads)
                    PressAndRelease(pad.rightTrigger);
                yield return null;
                yield return new WaitForFixedUpdate();
                yield return new WaitForSeconds(0.09f);
                hp = Mathf.Max(0, hp - count);
                Assert.AreEqual(hp, combat.GuardHealth.Current);
                yield return new WaitForSeconds(0.39f);
            }
            Assert.AreEqual(RoundPhase.Victory, session.Phase);
            Assert.IsFalse(combat.Warning);

            PressAndRelease(pads[0].buttonSouth);
            yield return null;
            Assert.AreEqual(RoundPhase.Fighting, session.Phase);
            Assert.AreEqual(12 + 6 * (count - 1), combat.GuardHealth.Current);
            Assert.AreEqual(count, party.Players.Count);
            foreach (var player in party.Players)
            {
                Assert.AreEqual(5, player.GetComponent<Health>().Current);
                Assert.AreSame(pads[player.Index], player.GetComponent<PlayerInput>().devices[0]);
            }
        }

        [UnityTest]
        public IEnumerator PausePreservesWarningThenDefeatAndRetryResetCombat()
        {
            var pad = Join();
            yield return null;
            var session = party.GetComponent<GameSession>();
            var combat = session.Combat;
            PressAndRelease(pad.buttonSouth);
            yield return null;
            var player = party.Players[0];
            var health = player.GetComponent<Health>();
            health.TakeDamage(4);
            player.GetComponent<Rigidbody2D>().position = combat.Guard.position + Vector3.up;
            yield return new WaitUntil(() => combat.WarningProgress >= 0.45f,
                System.TimeSpan.FromSeconds(4), () => Assert.Fail("Missing attack warning"));
            PressAndRelease(pad.startButton);
            yield return null;
            Assert.IsTrue(session.Paused);
            float progress = combat.WarningProgress;
            yield return new WaitForSecondsRealtime(2f);
            Assert.AreEqual(progress, combat.WarningProgress);
            Assert.AreEqual(1, health.Current);

            PressAndRelease(pad.startButton);
            yield return null;
            Assert.IsFalse(session.Paused);
            Assert.IsTrue(combat.Warning);
            yield return new WaitForSeconds(1.1f);
            Assert.AreEqual(0, health.Current);
            Assert.AreEqual(RoundPhase.Defeat, session.Phase);

            PressAndRelease(pad.buttonSouth);
            yield return null;
            Assert.AreEqual(RoundPhase.Fighting, session.Phase);
            Assert.IsFalse(combat.Warning);
            Assert.AreSame(player, party.Players[0]);
            Assert.AreEqual(5, health.Current);
            Assert.AreEqual(12, combat.GuardHealth.Current);
            Assert.Greater(Vector2.Distance(player.GetComponent<Rigidbody2D>().position, combat.Guard.position), combat.Radius);
        }

        [UnityTest]
        public IEnumerator DodgeLeavesTheCircleButDoesNotPreventDamageInsideIt()
        {
            var first = Join();
            yield return null;
            var second = Join();
            yield return null;
            var session = party.GetComponent<GameSession>();
            session.enabled = false;
            session.Ready();
            var combat = session.Combat;
            var a = party.Players[0];
            var b = party.Players[1];
            a.GetComponent<Rigidbody2D>().position = Vector2.down;
            b.GetComponent<Rigidbody2D>().position = Vector2.up;
            yield return new WaitForFixedUpdate();
            combat.Guard.position = Vector3.zero;
            combat.Tick(0.02f);
            Assert.IsTrue(combat.Warning);
            combat.Tick(combat.Telegraph.WarningDuration - .35f);
            PressAndRelease(first.buttonSouth);
            PressAndRelease(first.rightTrigger);
            yield return null;
            combat.Tick(0.02f);
            Assert.IsTrue(a.Dodging);
            Assert.IsFalse(b.Dodging);
            Assert.AreEqual(18, combat.GuardHealth.Current);
            yield return new WaitForSeconds(0.23f);
            Assert.That(a.transform.position.y, Is.EqualTo(-2.8f).Within(0.04f));
            Assert.IsFalse(a.Dodging);
            combat.Tick(0.25f);
            PressAndRelease(second.buttonSouth);
            PressAndRelease(first.buttonSouth);
            yield return null;
            combat.Tick(0.02f);
            Assert.IsTrue(b.Dodging);
            Assert.IsFalse(a.Dodging);
            combat.Tick(0.07f);
            Assert.AreEqual(5, a.GetComponent<Health>().Current);
            Assert.AreEqual(4, b.GetComponent<Health>().Current);
            Assert.AreEqual(18, combat.GuardHealth.Current);
        }

        [UnityTest]
        public IEnumerator DodgeFreezesOnPauseAndDeviceLossAndClearsOnRetry()
        {
            var first = Join();
            yield return null;
            var second = Join();
            yield return null;
            var session = party.GetComponent<GameSession>();
            session.Ready();
            var player = party.Players[0];
            var body = player.GetComponent<Rigidbody2D>();
            Set(first.leftStick, Vector2.one);
            yield return null;
            PressAndRelease(first.buttonSouth);
            yield return null;
            yield return new WaitForFixedUpdate();
            Assert.IsTrue(player.Dodging);
            Assert.That(body.linearVelocity.magnitude, Is.EqualTo(9f).Within(0.01f));
            Assert.That(body.linearVelocity.x, Is.EqualTo(body.linearVelocity.y).Within(0.01f));
            session.TogglePause();
            var frozen = body.position;
            yield return new WaitForSecondsRealtime(0.25f);
            Assert.AreEqual(frozen, body.position);
            Assert.IsTrue(player.Dodging);
            session.TogglePause();
            InputSystem.RemoveDevice(first);
            Assert.AreEqual(0, party.MissingIndex);
            yield return new WaitForSecondsRealtime(0.24f);
            Assert.AreEqual(frozen, body.position);
            Assert.IsTrue(player.Dodging);
            InputSystem.AddDevice(first);
            yield return null;
            Assert.IsFalse(session.Paused);
            Set(second.leftStick, Vector2.right);
            yield return null;
            yield return new WaitForFixedUpdate();
            Assert.Greater(body.position.x, frozen.x);
            Assert.Greater(party.Players[1].GetComponent<Rigidbody2D>().linearVelocity.x, 0);
            PressAndRelease(first.rightTrigger);
            PressAndRelease(first.buttonSouth);
            session.Combat.GuardHealth.TakeDamage(18);
            yield return null;
            yield return new WaitForFixedUpdate();
            Assert.AreEqual(RoundPhase.Victory, session.Phase);
            session.Ready();
            Assert.IsFalse(player.Dodging);
            Assert.IsFalse(player.ConsumeAttack());
            yield return new WaitForFixedUpdate();
            Assert.IsFalse(player.Dodging);
            PressAndRelease(first.buttonSouth);
            yield return null;
            yield return new WaitForFixedUpdate();
            Assert.IsTrue(player.Dodging);
        }

        [UnityTest]
        public IEnumerator SwordBlocksDodgeThenDodgeStopsAtCornerAndReturnsControl()
        {
            var pad = Join();
            yield return null;
            var session = party.GetComponent<GameSession>();
            session.Ready();
            var player = party.Players[0];
            var body = player.GetComponent<Rigidbody2D>();
            var feet = player.GetComponent<CircleCollider2D>();
            Vector2 corner = new Vector2(12f, 6f) - Vector2.one * feet.radius - feet.offset;
            body.position = corner - Vector2.one * 0.4f;
            PressAndRelease(pad.rightTrigger);
            yield return null;
            yield return new WaitForFixedUpdate();
            PressAndRelease(pad.buttonSouth);
            yield return null;
            yield return new WaitForFixedUpdate();
            Assert.IsFalse(player.Dodging);
            yield return new WaitForSeconds(0.2f);
            Set(pad.leftStick, Vector2.one);
            yield return null;
            PressAndRelease(pad.buttonSouth);
            yield return null;
            yield return new WaitForFixedUpdate();
            Assert.IsTrue(player.Dodging);
            Set(pad.leftStick, Vector2.left);
            yield return null;
            yield return new WaitForSeconds(0.1f);
            Assert.That(Vector2.Distance(corner, body.position), Is.LessThan(0.07f));
            yield return new WaitForSeconds(0.15f);
            Assert.IsFalse(player.Dodging);
            Assert.Less(body.linearVelocity.x, 0);
            yield return new WaitForSeconds(0.6f);
            PressAndRelease(pad.buttonSouth);
            yield return null;
            yield return new WaitForFixedUpdate();
            Assert.IsTrue(player.Dodging);
        }

        [UnityTest]
        public IEnumerator SwordLocksDirectionAndHitsOncePerActiveWindow()
        {
            var pad = Join();
            yield return null;
            var session = party.GetComponent<GameSession>();
            session.enabled = false;
            session.Ready();
            var combat = session.Combat;
            var player = party.Players[0];
            yield return new WaitForFixedUpdate();
            PressAndRelease(pad.rightTrigger);
            yield return null;
            Vector3 origin = player.transform.position;
            combat.Guard.position = origin + Vector3.down;
            combat.Tick(0.02f);
            Assert.AreEqual(12, combat.GuardHealth.Current);
            Set(pad.leftStick, Vector2.up);
            yield return null;
            yield return new WaitForFixedUpdate();
            Assert.Greater(player.Facing.y, 0);
            origin = player.transform.position;
            combat.Guard.position = origin + Vector3.up;
            combat.Tick(0.06f);
            Assert.AreEqual(12, combat.GuardHealth.Current);
            combat.Guard.position = origin + Vector3.down * 1.501f;
            combat.Tick(0.02f);
            Assert.AreEqual(12, combat.GuardHealth.Current);
            combat.Guard.gameObject.AddComponent<CircleCollider2D>();
            combat.Guard.gameObject.AddComponent<BoxCollider2D>();
            combat.Guard.position = origin + Vector3.down * 1.499f;
            combat.Tick(0.02f);
            Assert.AreEqual(11, combat.GuardHealth.Current);
            combat.Tick(0.02f);
            combat.Tick(0.2f);
            Assert.AreEqual(11, combat.GuardHealth.Current);
            combat.Tick(0.2f);
            PressAndRelease(pad.rightTrigger);
            yield return null;
            combat.Guard.position = player.transform.position + Vector3.up * 1.5f;
            combat.Tick(0.02f);
            combat.Tick(0.06f);
            Assert.AreEqual(10, combat.GuardHealth.Current);
        }

        [UnityTest]
        public IEnumerator GuardHitsEachTargetOnceIncludingLateEntry()
        {
            Join();
            yield return null;
            Join();
            yield return null;
            var session = party.GetComponent<GameSession>();
            session.enabled = false;
            session.Ready();
            yield return new WaitForFixedUpdate();
            var combat = session.Combat;
            var first = party.Players[0].GetComponent<Health>();
            var second = party.Players[1].GetComponent<Health>();
            combat.Guard.position = first.transform.position + Vector3.down;
            second.transform.position = combat.Guard.position + Vector3.right * 2.001f;
            combat.Tick(0.02f);
            combat.Tick(combat.Telegraph.WarningDuration - .02f);
            Assert.AreEqual(5, first.Current);
            combat.Tick(0.03f);
            Assert.AreEqual(4, first.Current);
            Assert.AreEqual(5, second.Current);
            second.transform.position = combat.Guard.position + Vector3.right * 1.999f;
            combat.Tick(0.02f);
            combat.Tick(0.02f);
            Assert.AreEqual(4, first.Current);
            Assert.AreEqual(4, second.Current);
            combat.Tick(0.2f);
            Assert.AreEqual(4, first.Current);
            Assert.AreEqual(4, second.Current);
        }

        [UnityTest]
        public IEnumerator MissCostsCooldownAndFinalBlowsResolveTogether()
        {
            var pad = Join();
            yield return null;
            // Disable automatic ticks before Ready so a slow frame cannot advance the guard.
            var session = party.GetComponent<GameSession>();
            session.enabled = false;
            session.Ready();
            yield return new WaitForFixedUpdate();
            var combat = session.Combat;
            var player = party.Players[0];
            int swings = 0;
            combat.Swung += _ => swings++;
            PressAndRelease(pad.rightTrigger);
            yield return null;
            combat.Guard.position = player.transform.position + Vector3.up;
            combat.Tick(0.02f);
            Assert.AreEqual(1, swings);
            Assert.AreEqual(12, combat.GuardHealth.Current);
            Assert.IsTrue(combat.Warning);

            PressAndRelease(pad.rightTrigger);
            yield return null;
            combat.Tick(0.1f);
            Assert.AreEqual(1, swings);
            Assert.AreEqual(12, combat.GuardHealth.Current);
            var health = player.GetComponent<Health>();
            health.TakeDamage(4);
            combat.GuardHealth.TakeDamage(11);
            PressAndRelease(pad.rightTrigger);
            yield return null;
            combat.Guard.position = player.transform.position + Vector3.down;
            Assert.AreEqual(RoundPhase.Fighting, combat.Tick(combat.Telegraph.WarningDuration - .16f));
            Assert.AreEqual(1, combat.GuardHealth.Current);
            Assert.AreEqual(RoundPhase.Victory, combat.Tick(0.07f));
            Assert.AreEqual(0, health.Current);
            Assert.AreEqual(0, combat.GuardHealth.Current);
            Assert.AreEqual(2, swings);
        }
    }
}
