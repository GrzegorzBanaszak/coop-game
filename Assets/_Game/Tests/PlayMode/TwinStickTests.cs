using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace Coop.Tests
{
    public class TwinStickTests : PartyFixture
    {
        private GameSession session;
        private TrainingCombat combat;
        private Gamepad pad;
        private Novice player;
        private Rigidbody2D body;
        private int swings;

        private IEnumerator StartRound()
        {
            pad = Join();
            yield return null;
            session = party.GetComponent<GameSession>();
            session.Ready();
            // Step combat explicitly so exact attack phases are independent of frame rate.
            session.enabled = false;
            combat = session.Combat;
            player = party.Players[0];
            body = player.GetComponent<Rigidbody2D>();
            swings = 0;
            combat.Swung += _ => swings++;
            yield return new WaitForFixedUpdate();
        }

        [UnityTest]
        public IEnumerator FourPadsKeepIndependentAimAndReadyDoesNotDodge()
        {
            var pads = new[] { Join(), Join(), Join(), Join() };
            yield return null;
            var game = party.GetComponent<GameSession>();
            Assert.IsFalse(game.Paused);
            PressAndRelease(pads[0].buttonSouth);
            yield return null;
            yield return new WaitForFixedUpdate();
            Assert.AreEqual(RoundPhase.Fighting, game.Phase);
            var aims = new[] { Vector2.right, Vector2.left, Vector2.up, new Vector2(0.6f, -0.8f) };
            for (int i = 0; i < pads.Length; i++)
            {
                Assert.IsFalse(party.Players[i].Dodging);
                Assert.AreEqual(Vector2.down, party.Players[i].Facing);
                Set(pads[i].rightStick, aims[i]);
            }
            yield return null;
            yield return new WaitForFixedUpdate();
            foreach (var device in pads)
            {
                Set(device.rightStick, Vector2.zero);
                Set(device.leftStick, Vector2.down);
            }
            yield return null;
            yield return new WaitForFixedUpdate();
            foreach (var novice in party.Players)
                Assert.That(Vector2.Distance(aims[novice.Index], novice.Facing), Is.LessThan(0.001f));
        }

        [UnityTest]
        public IEnumerator AimFollowsMovementUntilFirstIntentionalTurnAndResetsOnRetry()
        {
            yield return StartRound();
            Assert.AreEqual(Vector2.down, player.Facing);
            Set(pad.rightStick, Vector2.right * 0.03f);
            Set(pad.leftStick, Vector2.left);
            yield return null;
            combat.Tick(0.02f);
            yield return new WaitForFixedUpdate();
            Assert.AreEqual(Vector2.left, player.Facing);

            Set(pad.leftStick, Vector2.one * 0.02f);
            for (int angle = 0; angle < 360; angle += 15)
            {
                Vector2 direction = Quaternion.Euler(0, 0, angle) * Vector3.right;
                Set(pad.rightStick, direction);
                yield return null;
                combat.Tick(0.02f);
                yield return new WaitForFixedUpdate();
                Assert.That(Vector2.Distance(player.Facing, direction), Is.LessThan(0.001f), $"Aim at {angle}°");
                Assert.AreEqual(Vector2.zero, body.linearVelocity);
            }
            Set(pad.rightStick, Vector2.zero);
            Set(pad.leftStick, Vector2.zero);
            yield return null;
            session.enabled = true;
            combat.GuardHealth.TakeDamage(combat.GuardHealth.Current);
            yield return new WaitForFixedUpdate();
            Assert.AreEqual(RoundPhase.Victory, session.Phase);
            session.Ready();
            Assert.AreEqual(Vector2.down, player.Facing);
            Set(pad.leftStick, Vector2.up);
            yield return null;
            yield return new WaitForFixedUpdate();
            Assert.AreEqual(Vector2.up, player.Facing);
        }

        [UnityTest]
        public IEnumerator AttackLocksAimAcrossTurnAndHeldTriggerDoesNotRepeat()
        {
            yield return StartRound();
            Set(pad.leftStick, Vector2.left);
            Set(pad.rightStick, Vector2.right);
            InputSystem.QueueDeltaStateEvent(pad.rightTrigger, 1f);
            yield return null;
            combat.Tick(0.02f);
            Assert.AreEqual(1, swings);
            Set(pad.rightStick, Vector2.left);
            Set(pad.leftStick, new Vector2(-1, 1));
            yield return null;
            yield return new WaitForFixedUpdate();
            Assert.Less(body.linearVelocity.x, 0);
            Assert.Greater(body.linearVelocity.y, 0);
            combat.Guard.position = player.transform.position + Vector3.right;
            combat.Tick(0.07f);
            Assert.AreEqual(11, combat.GuardHealth.Current);
            combat.Tick(0.5f);
            Assert.AreEqual(1, swings);

            InputSystem.QueueDeltaStateEvent(pad.rightTrigger, 0f);
            Set(pad.rightStick, Vector2.zero);
            Set(pad.leftStick, Vector2.right);
            yield return null;
            yield return new WaitForFixedUpdate();
            PressAndRelease(pad.rightTrigger);
            yield return null;
            combat.Tick(0.02f);
            combat.Guard.position = player.transform.position + Vector3.left;
            combat.Tick(0.07f);
            Assert.AreEqual(2, swings);
            Assert.AreEqual(10, combat.GuardHealth.Current);
        }

        [UnityTest]
        public IEnumerator NeutralDodgeUsesLastMovementThenFacingWhenNoHistoryExists()
        {
            var first = Join();
            var second = Join();
            yield return null;
            var game = party.GetComponent<GameSession>();
            game.Ready();
            Set(first.leftStick, Vector2.left);
            Set(first.rightStick, Vector2.up);
            Set(second.rightStick, Vector2.right);
            yield return null;
            yield return new WaitForFixedUpdate();
            Set(first.leftStick, Vector2.zero);
            yield return null;
            yield return new WaitForFixedUpdate();
            PressAndRelease(first.buttonSouth);
            PressAndRelease(second.buttonSouth);
            yield return null;
            yield return new WaitForFixedUpdate();
            Assert.AreEqual(Vector2.up, party.Players[0].Facing);
            Assert.That(party.Players[0].GetComponent<Rigidbody2D>().linearVelocity.x, Is.EqualTo(-9f).Within(0.01f));
            Assert.That(party.Players[1].GetComponent<Rigidbody2D>().linearVelocity.x, Is.EqualTo(9f).Within(0.01f));
        }

        [UnityTest]
        public IEnumerator SwordBlocksDodgeDuringWindupAndActiveFramesOnly()
        {
            yield return StartRound();
            PressAndRelease(pad.rightTrigger);
            yield return null;
            combat.Tick(0.02f);
            foreach (float step in new[] { 0.02f, 0.06f })
            {
                PressAndRelease(pad.buttonSouth);
                yield return null;
                combat.Tick(step);
                Assert.IsFalse(player.Dodging);
            }
            combat.Tick(0.1f);
            Assert.IsFalse(player.Dodging);
            PressAndRelease(pad.buttonSouth);
            yield return null;
            combat.Tick(0.02f);
            Assert.IsTrue(player.Dodging);
            PressAndRelease(pad.rightTrigger);
            yield return null;
            combat.Tick(0.5f);
            Assert.AreEqual(1, swings);
        }

        [UnityTest]
        public IEnumerator MovingGuardRotatesAndIncludesBothEdgesOfTheSector()
        {
            yield return StartRound();
            Set(pad.leftStick, Vector2.left);
            Set(pad.rightStick, Vector2.right);
            InputSystem.QueueDeltaStateEvent(pad.leftTrigger, 1f);
            InputSystem.QueueDeltaStateEvent(pad.rightTrigger, 1f);
            yield return null;
            combat.Tick(0.02f);
            yield return new WaitForFixedUpdate();
            Assert.IsTrue(player.Guarding);
            Assert.AreEqual(0, swings);
            Assert.That(body.linearVelocity.x, Is.InRange(-3.99f, -0.01f));
            Assert.AreEqual(3, player.DamageAfterGuard(10, Vector2.right));
            Assert.AreEqual(0, player.DamageAfterGuard(1, Vector2.right));
            Assert.AreEqual(10, player.DamageAfterGuard(10, Vector2.left));
            foreach (int side in new[] { -1, 1 })
            {
                Vector2 edge = Quaternion.Euler(0, 0, side * 60f) * Vector3.right;
                Vector2 outside = Quaternion.Euler(0, 0, side * 60.1f) * Vector3.right;
                Assert.AreEqual(3, player.DamageAfterGuard(10, edge));
                Assert.AreEqual(10, player.DamageAfterGuard(10, outside));
            }

            Set(pad.rightStick, Vector2.up);
            yield return null;
            combat.Tick(0.02f);
            Assert.AreEqual(10, player.DamageAfterGuard(10, Vector2.right));
            Assert.AreEqual(3, player.DamageAfterGuard(10, Vector2.up));
            InputSystem.QueueDeltaStateEvent(pad.leftTrigger, 0f);
            yield return null;
            combat.Tick(0.02f);
            Assert.IsFalse(player.Guarding);
            Assert.AreEqual(10, player.DamageAfterGuard(10, Vector2.up));
            Assert.AreEqual(0, swings);
        }

        [UnityTest]
        public IEnumerator EnemyChecksProtectionAtImpactAndDodgeInterruptsGuard()
        {
            yield return StartRound();
            combat.Guard.position = player.transform.position + Vector3.right;
            combat.Tick(0.02f);
            Assert.IsTrue(combat.Warning);
            combat.Tick(combat.Telegraph.WarningDuration - .05f);
            Set(pad.rightStick, Vector2.right);
            InputSystem.QueueDeltaStateEvent(pad.leftTrigger, 1f);
            yield return null;
            combat.Tick(0.06f);
            Assert.IsTrue(player.Guarding);
            Assert.AreEqual(5, player.GetComponent<Health>().Current);
            PressAndRelease(pad.buttonSouth);
            yield return null;
            combat.Tick(0.02f);
            Assert.IsTrue(player.Dodging);
            Assert.IsFalse(player.Guarding);
            Assert.AreEqual(10, player.DamageAfterGuard(10, Vector2.right));
        }

        [UnityTest]
        public IEnumerator SkillButtonsAreBoundAndDoNotTriggerPrimaryDodgeOrLeave()
        {
            yield return StartRound();
            var map = player.GetComponent<PlayerInput>().currentActionMap;
            var buttons = new[] { pad.buttonWest, pad.buttonNorth, pad.buttonEast, pad.rightShoulder, pad.leftShoulder };
            for (int i = 0; i < buttons.Length; i++)
            {
                string name = i < 4 ? $"SkillSlot{i + 1}" : "CancelTargeting";
                var action = map[name];
                Assert.AreEqual(InputActionType.Button, action.type);
                Assert.That(action.controls, Is.EquivalentTo(new[] { buttons[i] }));
                PressAndRelease(buttons[i]);
                yield return null;
                combat.Tick(0.02f);
                Assert.IsFalse(player.Dodging);
                Assert.IsFalse(player.Guarding);
                Assert.AreEqual(0, swings);
                Assert.AreEqual(1, party.Players.Count);
                Assert.AreEqual(RoundPhase.Fighting, session.Phase);
            }
        }
    }
}
