using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.TestTools;

namespace Coop.Tests
{
    public class SkillTests : PartyFixture
    {
        private GameSession session;
        private TrainingCombat combat;
        private Gamepad[] pads;
        private Novice caster;
        private int swings;

        private IEnumerator JoinParty(int count = 1)
        {
            pads = new Gamepad[count];
            for (int i = 0; i < count; i++)
            {
                pads[i] = Join();
                yield return null;
            }
            session = party.GetComponent<GameSession>();
            combat = session.Combat;
            swings = 0;
            combat.Swung += _ => swings++;
            caster = party.Players[0];
        }

        private IEnumerator Begin(int count = 1)
        {
            yield return JoinParty(count);
            session.Ready();
            // Step combat explicitly to control windups, contacts and cooldowns.
            session.enabled = false;
            yield return new WaitForFixedUpdate();
        }

        private IEnumerator Tap(ButtonControl button)
        {
            PressAndRelease(button);
            yield return null;
            combat.Tick(0.02f);
        }

        private void Advance(int steps)
        {
            for (int i = 0; i < steps; i++)
                combat.Tick(0.02f);
        }

        private static void AssertFreeCancellation(Novice player)
        {
            Assert.AreEqual(-1, player.Skills.Selected);
            Assert.AreEqual(3, player.Skills.Charges);
            Assert.AreEqual(0f, player.Skills.Remaining(1));
            Assert.IsFalse(player.Skills.Casting);
        }

        [UnityTest]
        public IEnumerator FourOverlappingPreviewsSeparateAndResolveOnlyForTheirOwners()
        {
            yield return Begin(4);
            var directions = new[] { Vector2.right, Vector2.left, Vector2.up, Vector2.down };
            combat.Guard.position = Vector3.right;
            foreach (var player in party.Players)
                player.GetComponent<Rigidbody2D>().position = Vector2.zero;
            yield return new WaitForFixedUpdate();
            foreach (var pad in pads)
                PressAndRelease(pad.buttonNorth);
            yield return null;
            combat.Tick(0.02f);
            Assert.IsTrue(combat.Warning);
            foreach (var player in party.Players)
            {
                Assert.AreEqual(1, player.Skills.Selected);
                Assert.IsTrue(player.Skills.Valid);
                Assert.That(player.Skills.Point.magnitude, Is.LessThan(0.001f));
                Set(pads[player.Index].rightStick, directions[player.Index]);
            }
            yield return null;
            Advance(10);
            foreach (var pad in pads)
                Set(pad.rightStick, Vector2.zero);
            yield return null;
            var points = new Vector2[4];
            for (int i = 0; i < 4; i++)
            {
                points[i] = party.Players[i].Skills.Point;
                Assert.That(Vector2.Distance(points[i], directions[i] * 1.4f), Is.LessThan(0.001f));
            }

            PressAndRelease(pads[0].rightTrigger);
            PressAndRelease(pads[1].leftShoulder);
            yield return null;
            combat.Tick(0.02f);
            Assert.IsTrue(caster.Skills.Casting);
            Assert.AreEqual(-1, caster.Skills.Selected);
            Assert.AreEqual(2, caster.Skills.Charges);
            Assert.That(caster.Skills.Remaining(1), Is.EqualTo(2f).Within(0.021f));
            AssertFreeCancellation(party.Players[1]);
            Advance(12);
            Assert.AreEqual(27, combat.GuardHealth.Current);
            for (int i = 2; i < 4; i++)
            {
                var state = party.Players[i].Skills;
                Assert.AreEqual(1, state.Selected);
                Assert.AreEqual(points[i], state.Point);
                Assert.AreEqual(3, state.Charges);
                Assert.AreEqual(0f, state.Remaining(1));
            }
            party.Players[2].GetComponent<Health>().TakeDamage(5);
            combat.Tick(0.02f);
            Assert.AreEqual(-1, party.Players[2].Skills.Selected);
            Assert.AreEqual(1, party.Players[3].Skills.Selected);
            Assert.AreEqual(0, swings);
        }

        [UnityTest]
        public IEnumerator ProjectileFiresAgainstMovementAndKeepsItsDirectionAfterTurning()
        {
            yield return Begin();
            var pad = pads[0];
            var body = caster.GetComponent<Rigidbody2D>();
            body.position = Vector2.zero;
            combat.Guard.position = Vector3.right * 5f;
            Set(pad.leftStick, Vector2.left);
            Set(pad.rightStick, Vector2.right);
            yield return null;
            yield return new WaitForFixedUpdate();
            Assert.Less(body.linearVelocity.x, 0f);
            yield return Tap(pad.buttonWest);
            Assert.IsTrue(caster.Skills.Casting);
            Set(pad.rightStick, Vector2.up);
            Set(pad.leftStick, Vector2.zero);
            yield return null;
            Advance(5);
            Assert.IsTrue(caster.Skills.Flying);
            var position = caster.Skills.ProjectilePosition;
            Advance(5);
            var displacement = caster.Skills.ProjectilePosition - position;
            Assert.That(displacement.x, Is.EqualTo(0.8f).Within(0.01f));
            Assert.That(displacement.y, Is.EqualTo(0f).Within(0.01f));
            Assert.AreEqual(Vector2.up, caster.Facing);
            Advance(32);
            Assert.IsFalse(caster.Skills.Flying);
            Assert.AreEqual(10, combat.GuardHealth.Current);
            Assert.Greater(caster.Skills.Remaining(0), 0f);
            yield return Tap(pad.buttonWest);
            Assert.IsFalse(caster.Skills.Casting);
            Assert.IsFalse(caster.Skills.Flying);
            Advance(30);
            Assert.AreEqual(0f, caster.Skills.Remaining(0));
            yield return Tap(pad.buttonWest);
            Assert.IsTrue(caster.Skills.Casting);
            Advance(58);
            Assert.IsFalse(caster.Skills.Flying);
            Assert.AreEqual(10, combat.GuardHealth.Current);
        }

        [UnityTest]
        public IEnumerator MeleeDamagesOnlyTheEnemyAndSelfCastHealsOnlyItsOwner()
        {
            yield return Begin(2);
            var ally = party.Players[1].GetComponent<Health>();
            var owner = caster.GetComponent<Health>();
            ally.TakeDamage(2);
            owner.TakeDamage(2);
            combat.Guard.position = caster.transform.position + Vector3.down;
            yield return Tap(pads[0].buttonEast);
            Assert.AreEqual(2, party.Players.Count);
            Assert.AreEqual(18, combat.GuardHealth.Current);
            Advance(7);
            Assert.AreEqual(16, combat.GuardHealth.Current);
            Assert.Greater(caster.Skills.Remaining(2), 0f);
            Assert.AreEqual(3, ally.Current);
            Assert.AreEqual(3, owner.Current);
            yield return Tap(pads[0].rightShoulder);
            Advance(12);
            Assert.AreEqual(4, owner.Current);
            Assert.AreEqual(3, ally.Current);
            Assert.AreEqual(0f, party.Players[1].Skills.Remaining(3));
            Assert.Greater(caster.Skills.Remaining(3), 0f);
            Assert.AreEqual(0, swings);
        }

        [UnityTest]
        public IEnumerator PreviewStaysInWorldSpaceUntilTheMovingCasterExceedsRange()
        {
            yield return Begin();
            var body = caster.GetComponent<Rigidbody2D>();
            var pad = pads[0];
            body.position = Vector2.zero;
            yield return new WaitForFixedUpdate();
            yield return Tap(pad.buttonNorth);
            Assert.AreEqual(Vector2.zero, caster.Skills.Point);
            Set(pad.rightStick, Vector2.right);
            yield return null;
            Advance(10);
            var point = caster.Skills.Point;
            Assert.That(point.x, Is.EqualTo(1.4f).Within(0.001f));
            Set(pad.rightStick, Vector2.zero);
            Set(pad.leftStick, Vector2.left);
            yield return null;
            yield return new WaitForFixedUpdate();
            combat.Tick(0.02f);
            Assert.Less(body.linearVelocity.x, 0f);
            Assert.AreEqual(point, caster.Skills.Point);
            Set(pad.leftStick, Vector2.zero);
            yield return null;
            body.position = Vector2.left * 6f;
            yield return new WaitForFixedUpdate();
            combat.Tick(0.02f);
            Assert.That(Vector2.Distance(body.position, caster.Skills.Point), Is.EqualTo(5f).Within(0.001f));
            Assert.AreEqual(Vector2.right, (caster.Skills.Point - body.position).normalized);
        }

        [UnityTest]
        public IEnumerator InvalidAreaRetainsPreviewAndHeldConfirmationPaysOnceAtTheLockedPoint()
        {
            yield return Begin();
            var pad = pads[0];
            caster.GetComponent<Rigidbody2D>().position = Vector2.right * 11f;
            yield return new WaitForFixedUpdate();
            yield return Tap(pad.buttonNorth);
            Set(pad.rightStick, Vector2.right);
            yield return null;
            Advance(12);
            Assert.IsFalse(caster.Skills.Valid);
            yield return Tap(pad.rightTrigger);
            Assert.AreEqual(1, caster.Skills.Selected);
            Assert.AreEqual(3, caster.Skills.Charges);
            Assert.AreEqual(0f, caster.Skills.Remaining(1));
            Set(pad.rightStick, Vector2.left);
            yield return null;
            Advance(20);
            Set(pad.rightStick, Vector2.zero);
            yield return null;
            Assert.IsTrue(caster.Skills.Valid);
            var point = caster.Skills.Point;
            InputSystem.QueueDeltaStateEvent(pad.rightTrigger, 1f);
            yield return null;
            combat.Tick(0.02f);
            Assert.IsTrue(caster.Skills.Casting);
            Assert.AreEqual(2, caster.Skills.Charges);
            caster.GetComponent<Rigidbody2D>().position = point + Vector2.left * 4f;
            yield return new WaitForFixedUpdate();
            Advance(7);
            Assert.AreEqual(12, combat.GuardHealth.Current);
            combat.Guard.position = point + Vector2.right * 1.49f;
            Advance(5);
            Assert.AreEqual(9, combat.GuardHealth.Current);
            Assert.AreEqual(point, caster.Skills.ImpactPoint);
            Assert.AreEqual(1.5f, caster.Skills.ImpactRadius);
            yield return Tap(pad.buttonNorth);
            Assert.AreEqual(-1, caster.Skills.Selected);
            Assert.AreEqual(2, caster.Skills.Charges);
            Assert.Greater(caster.Skills.Remaining(1), 0f);
            Assert.AreEqual(0, swings);
            InputSystem.QueueDeltaStateEvent(pad.rightTrigger, 0f);
            yield return null;
            yield return Tap(pad.rightTrigger);
            Assert.AreEqual(1, swings);
        }

        [UnityTest]
        public IEnumerator LowestSlotWinsAndAreaOutsideTheRadiusMissesEvenAfterReentry()
        {
            yield return Begin();
            var pad = pads[0];
            PressAndRelease(pad.rightShoulder);
            PressAndRelease(pad.buttonNorth);
            PressAndRelease(pad.rightTrigger);
            yield return null;
            combat.Tick(0.02f);
            Assert.AreEqual(1, caster.Skills.Selected);
            Assert.AreEqual(0f, caster.Skills.Remaining(3));
            yield return Tap(pad.buttonWest);
            Assert.AreEqual(1, caster.Skills.Selected);
            Assert.AreEqual(0f, caster.Skills.Remaining(0));
            var point = caster.Skills.Point;
            yield return Tap(pad.rightTrigger);
            yield return Tap(pad.buttonSouth);
            Assert.IsFalse(caster.Dodging);
            Advance(8);
            combat.Guard.position = point + Vector2.right * 1.501f;
            combat.Tick(0.02f);
            Assert.IsFalse(caster.Skills.Casting);
            Assert.AreEqual(12, combat.GuardHealth.Current);
            combat.Guard.position = point;
            Advance(3);
            Assert.AreEqual(12, combat.GuardHealth.Current);
            Assert.AreEqual(0, swings);
        }

        [UnityTest]
        public IEnumerator CancelGuardAndDodgeAreFreeAndBlockedDodgeKeepsThePreview()
        {
            yield return Begin();
            var pad = pads[0];
            yield return Tap(pad.buttonNorth);
            PressAndRelease(pad.rightTrigger);
            PressAndRelease(pad.leftShoulder);
            yield return null;
            combat.Tick(0.02f);
            AssertFreeCancellation(caster);
            Assert.AreEqual(0, swings);

            yield return Tap(pad.buttonNorth);
            InputSystem.QueueDeltaStateEvent(pad.leftTrigger, 1f);
            yield return null;
            combat.Tick(0.02f);
            AssertFreeCancellation(caster);
            Assert.IsTrue(caster.Guarding);
            InputSystem.QueueDeltaStateEvent(pad.leftTrigger, 0f);
            yield return null;
            combat.Tick(0.02f);

            yield return Tap(pad.buttonNorth);
            yield return Tap(pad.buttonSouth);
            Assert.IsTrue(caster.Dodging);
            AssertFreeCancellation(caster);
            yield return new WaitForSeconds(0.24f);
            Assert.IsFalse(caster.Dodging);
            yield return Tap(pad.buttonNorth);
            Assert.AreEqual(1, caster.Skills.Selected);
            yield return Tap(pad.buttonSouth);
            Assert.IsFalse(caster.Dodging);
            Assert.AreEqual(1, caster.Skills.Selected);
            yield return Tap(pad.leftShoulder);
            AssertFreeCancellation(caster);
        }

        [UnityTest]
        public IEnumerator ManualPauseAndTwoMissingPadsFreezePreviewProjectileAndCooldown()
        {
            yield return Begin(3);
            combat.Guard.position = Vector3.right * 9f;
            PressAndRelease(pads[0].buttonNorth);
            PressAndRelease(pads[1].buttonNorth);
            PressAndRelease(pads[2].buttonWest);
            yield return null;
            Advance(7);
            var shot = party.Players[2].Skills;
            Assert.IsTrue(shot.Flying);
            var position = shot.ProjectilePosition;
            float remaining = shot.Remaining(0);
            var first = caster.Skills.Point;
            var second = party.Players[1].Skills.Point;
            session.TogglePause();
            InputSystem.RemoveDevice(pads[1]);
            InputSystem.RemoveDevice(pads[2]);
            Set(pads[0].rightStick, Vector2.right);
            yield return null;
            PressAndRelease(pads[0].rightTrigger);
            yield return null;
            Advance(15);
            InputSystem.AddDevice(pads[1]);
            yield return null;
            Assert.IsTrue(session.Paused);
            Advance(15);
            InputSystem.AddDevice(pads[2]);
            yield return null;
            Assert.IsTrue(session.Paused);
            Advance(15);
            Assert.AreEqual(position, shot.ProjectilePosition);
            Assert.AreEqual(remaining, shot.Remaining(0));
            Assert.AreEqual(first, caster.Skills.Point);
            Assert.AreEqual(second, party.Players[1].Skills.Point);
            Set(pads[0].rightStick, Vector2.zero);
            yield return null;
            session.TogglePause();
            Assert.IsFalse(session.Paused);
            combat.Tick(0.02f);
            Assert.AreEqual(1, caster.Skills.Selected);
            Assert.AreEqual(1, party.Players[1].Skills.Selected);
            Assert.AreEqual(3, caster.Skills.Charges);
            Assert.Less(shot.Remaining(0), remaining);
            Assert.AreNotEqual(position, shot.ProjectilePosition);
            Assert.AreEqual(0, swings);
        }

        [UnityTest]
        public IEnumerator EmptyAndDisabledSlotsRejectInputAndChargesRunOutAfterThreeConfirmations()
        {
            yield return JoinParty();
            combat.Loadout[0] = null;
            combat.Loadout[2].Enabled = false;
            session.Ready();
            session.enabled = false;
            var skills = caster.Skills;
            Assert.IsNotEmpty(skills.BlockReason(0));
            Assert.IsNotEmpty(skills.BlockReason(2));
            yield return Tap(pads[0].buttonWest);
            yield return Tap(pads[0].buttonEast);
            Assert.IsFalse(skills.Casting);
            Assert.IsFalse(skills.Flying);
            Assert.AreEqual(0f, skills.Remaining(0));
            Assert.AreEqual(0f, skills.Remaining(2));
            for (int i = 0; i < 3; i++)
            {
                combat.Guard.position = Vector3.right * 9f;
                yield return Tap(pads[0].buttonNorth);
                Assert.AreEqual(1, skills.Selected);
                yield return Tap(pads[0].rightTrigger);
                Assert.AreEqual(2 - i, skills.Charges);
                Advance(102);
                Assert.AreEqual(0f, skills.Remaining(1));
            }
            Assert.IsNotEmpty(skills.BlockReason(1));
            yield return Tap(pads[0].buttonNorth);
            Assert.AreEqual(-1, skills.Selected);
            Assert.AreEqual(0, skills.Charges);
            Assert.AreEqual(0, swings);
        }

        [UnityTest]
        public IEnumerator RetryClearsAllSkillPhasesAndKeepsDeviceAssignments()
        {
            yield return Begin(4);
            PressAndRelease(pads[0].buttonWest);
            PressAndRelease(pads[1].buttonNorth);
            PressAndRelease(pads[2].buttonNorth);
            InputSystem.QueueDeltaStateEvent(pads[3].leftTrigger, 1f);
            yield return null;
            Advance(6);
            yield return Tap(pads[1].rightTrigger);
            Assert.IsTrue(caster.Skills.Flying);
            Assert.IsTrue(party.Players[1].Skills.Casting);
            Assert.AreEqual(1, party.Players[2].Skills.Selected);
            Assert.IsTrue(party.Players[3].Guarding);
            combat.GuardHealth.TakeDamage(combat.GuardHealth.Current);
            session.enabled = true;
            yield return new WaitForFixedUpdate();
            Assert.AreEqual(RoundPhase.Victory, session.Phase);
            InputSystem.QueueDeltaStateEvent(pads[3].leftTrigger, 0f);
            yield return null;
            PressAndRelease(pads[0].buttonSouth);
            yield return null;
            yield return new WaitForFixedUpdate();
            Assert.AreEqual(RoundPhase.Fighting, session.Phase);
            Assert.AreEqual(4, party.Players.Count);
            for (int i = 0; i < 4; i++)
            {
                var player = party.Players[i];
                Assert.AreEqual(i, player.Index);
                Assert.AreSame(pads[i], player.GetComponent<PlayerInput>().devices[0]);
                Assert.IsFalse(player.Guarding);
                Assert.IsFalse(player.Dodging);
                Assert.IsFalse(player.Skills.Flying);
                AssertFreeCancellation(player);
                for (int slot = 0; slot < 4; slot++)
                    Assert.AreEqual(0f, player.Skills.Remaining(slot));
            }
            Assert.AreEqual(0, swings);
        }
    }
}
