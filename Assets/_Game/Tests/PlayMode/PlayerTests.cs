using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Coop.Tests
{
    public abstract class PartyFixture
    {
        protected LocalParty party;
        private readonly List<Gamepad> devices = new();

        [UnitySetUp]
        public IEnumerator LoadPrototype()
        {
            yield return SceneManager.LoadSceneAsync("Prototype");
            // Let the first input update after the scene load finish before queuing Start.
            yield return null;
            party = Object.FindAnyObjectByType<LocalParty>();
            Assert.That(party, Is.Not.Null);
        }

        [UnityTearDown]
        public IEnumerator UnloadPrototype()
        {
            SceneManager.CreateScene("Empty");
            yield return SceneManager.UnloadSceneAsync("Prototype");
            foreach (var device in devices)
                if (device.added)
                    InputSystem.RemoveDevice(device);
            devices.Clear();
        }

        protected Gamepad Join()
        {
            var pad = InputSystem.AddDevice<Gamepad>();
            devices.Add(pad);
            PressAndRelease(pad.startButton);
            return pad;
        }

        protected static void Set(StickControl stick, Vector2 value)
        {
            InputSystem.QueueDeltaStateEvent(stick, value);
        }

        protected static void PressAndRelease(ButtonControl button)
        {
            // Preserve the analog state while tapping a button in one input update.
            using (StateEvent.From(button.device, out var state))
            {
                button.WriteValueIntoEvent(1f, state);
                InputSystem.QueueEvent(state);
                button.WriteValueIntoEvent(0f, state);
                InputSystem.QueueEvent(state);
            }
        }
    }

    public class PlayerTests : PartyFixture
    {
        [UnityTest]
        public IEnumerator WalkAndRunFollowVelocityInEightDirectionsWhileAiming()
        {
            var pad = Join();
            yield return null;
            var player = party.Players[0];
            var body = player.transform.Find("Body").GetComponent<SpriteRenderer>();
            var directions = new[] { Vector2.down, Vector2.right + Vector2.down, Vector2.right,
                Vector2.right + Vector2.up, Vector2.up, Vector2.left + Vector2.up,
                Vector2.left, Vector2.left + Vector2.down };

            Set(pad.rightStick, Vector2.left);
            for (int clip = 1; clip <= 2; clip++)
            {
                for (int i = 0; i < directions.Length; i++)
                {
                    Set(pad.leftStick, directions[i].normalized * (clip == 1 ? .6f : 1f));
                    yield return null;
                    yield return new WaitForFixedUpdate();
                    yield return new WaitForEndOfFrame();
                    Assert.AreEqual(Vector2.left, player.Facing);
                    StringAssert.StartsWith($"Novice_{clip * 8 + i}_", body.sprite.name);
                }
            }
            Set(pad.leftStick, Vector2.zero);
            yield return null;
            yield return new WaitForFixedUpdate();
            yield return new WaitForEndOfFrame();
            Assert.AreEqual("Novice_6_0", body.sprite.name);
        }

        [UnityTest]
        public IEnumerator AppearanceIsLocalToEachPadAndSlimePlaysDeath()
        {
            var first = Join();
            Join();
            yield return null;
            yield return new WaitForEndOfFrame();
            var one = party.Players[0].transform.Find("Body").GetComponent<SpriteRenderer>();
            var two = party.Players[1].transform.Find("Body").GetComponent<SpriteRenderer>();
            Assert.AreEqual("Novice", one.sprite.texture.name);
            Assert.AreEqual("NoviceF", two.sprite.texture.name);
            Assert.IsFalse(party.Players[0].transform.Find("Sword").GetComponent<SpriteRenderer>().enabled);

            PressAndRelease(first.buttonNorth);
            yield return null;
            yield return new WaitForEndOfFrame();
            Assert.AreEqual("NoviceF", one.sprite.texture.name);
            Assert.AreEqual("NoviceF", two.sprite.texture.name);

            var game = party.GetComponent<GameSession>();
            game.Ready();
            yield return null;
            yield return new WaitForEndOfFrame();
            var slime = game.Combat.Guard.GetComponentInChildren<SpriteRenderer>();
            Assert.AreEqual("Slime", slime.sprite.texture.name);
            game.Combat.GuardHealth.TakeDamage(game.Combat.GuardHealth.Current);
            yield return new WaitForSeconds(.8f);
            Assert.AreEqual("Slime_32_8", slime.sprite.name);
            game.Ready();
            yield return null;
            yield return new WaitForEndOfFrame();
            Assert.IsFalse(slime.sprite.name.StartsWith("Slime_32_"));
        }

        [UnityTest]
        public IEnumerator SimultaneousJoinsAndCrossingDoNotSwapInputs()
        {
            var first = Join();
            var second = Join();
            yield return null;
            Assert.That(party.Players.Count, Is.EqualTo(2));
            var left = party.Players[0].GetComponent<Rigidbody2D>();
            var right = party.Players[1].GetComponent<Rigidbody2D>();
            left.position = Vector2.left * 0.5f;
            right.position = Vector2.right * 0.5f;
            Set(first.leftStick, Vector2.right);
            Set(second.leftStick, Vector2.left);
            yield return null;
            yield return new WaitForSeconds(0.25f);
            Assert.That(left.position.x, Is.Positive);
            Assert.That(right.position.x, Is.Negative);
        }

        [UnityTest]
        public IEnumerator FourPadsControlOnlyTheirOwnNovices()
        {
            var session = party.GetComponent<GameSession>();
            var pads = new Gamepad[4];
            for (int i = 0; i < pads.Length; i++)
            {
                pads[i] = Join();
                yield return null;
                Assert.That(party.Players.Count, Is.EqualTo(i + 1));
                Assert.That(session.Paused, Is.False);
                var player = party.Players[i];
                Assert.That(player.Index, Is.EqualTo(i));
                Assert.That(player.GetComponent<PlayerInput>().devices, Is.EquivalentTo(new[] { pads[i] }));
            }

            Join();
            yield return null;
            Assert.That(party.Players.Count, Is.EqualTo(4));
            session.Ready();
            var attackers = new List<Novice>();
            session.Combat.Swung += attackers.Add;

            for (int i = 0; i < pads.Length; i++)
            {
                attackers.Clear();
                Set(pads[i].leftStick, Vector2.up);
                yield return null;
                PressAndRelease(pads[i].rightTrigger);
                yield return null;
                yield return new WaitForFixedUpdate();
                foreach (var player in party.Players)
                {
                    bool active = player.Index == i;
                    var velocity = player.GetComponent<Rigidbody2D>().linearVelocity;
                    Assert.That(velocity.y, Is.EqualTo(active ? 4f : 0f).Within(0.01f));
                }
                Assert.That(attackers, Is.EqualTo(new[] { party.Players[i] }));
                Set(pads[i].leftStick, Vector2.zero);
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator AnalogDeadZonePartialSpeedDiagonalAndPause()
        {
            var pad = Join();
            yield return null;
            var body = party.Players[0].GetComponent<Rigidbody2D>();
            Set(pad.leftStick, Vector2.right * 0.05f);
            yield return null;
            yield return new WaitForFixedUpdate();
            Assert.That(body.linearVelocity, Is.EqualTo(Vector2.zero));

            Set(pad.leftStick, Vector2.right * 0.5f);
            yield return null;
            yield return new WaitForFixedUpdate();
            Assert.That(body.linearVelocity.x, Is.InRange(0.1f, 3.9f));

            Set(pad.leftStick, Vector2.one);
            yield return null;
            yield return new WaitForFixedUpdate();
            Assert.That(body.linearVelocity.magnitude, Is.EqualTo(4f).Within(0.01f));
            Assert.That(body.linearVelocity.x, Is.EqualTo(body.linearVelocity.y).Within(0.01f));

            PressAndRelease(pad.rightTrigger);
            PressAndRelease(pad.startButton);
            yield return null;
            Assert.That(party.Players.Count, Is.EqualTo(1));
            Assert.That(party.GetComponent<GameSession>().Paused, Is.True);
            var stopped = body.position;
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            Assert.That(body.position, Is.EqualTo(stopped));

            PressAndRelease(pad.startButton);
            yield return null;
            yield return new WaitForFixedUpdate();
            Assert.That(body.linearVelocity.x, Is.GreaterThan(0));
            Assert.That(party.Players[0].ConsumeAttack(), Is.False);
        }

        [UnityTest]
        public IEnumerator LostPadKeepsItsSlotAndCanBeReplacedDuringCombat()
        {
            var first = Join();
            yield return null;
            var second = Join();
            yield return null;
            PressAndRelease(first.buttonSouth);
            yield return null;
            Assert.That(party.GetComponent<GameSession>().CanJoin, Is.False);
            var spare = Join();
            yield return null;
            Assert.That(party.Players.Count, Is.EqualTo(2));

            var player = party.Players[1];
            var health = player.GetComponent<Health>();
            health.TakeDamage(2);
            Set(second.leftStick, Vector2.up);
            Set(second.rightStick, Vector2.left);
            yield return null;
            yield return new WaitForFixedUpdate();
            var body = player.GetComponent<Rigidbody2D>();
            Assert.That(body.linearVelocity.y, Is.Positive);
            InputSystem.RemoveDevice(second);
            Assert.That(party.MissingIndex, Is.EqualTo(1));
            var position = body.position;
            yield return new WaitForFixedUpdate();
            Assert.That(body.position, Is.EqualTo(position));

            InputSystem.AddDevice(second);
            yield return null;
            Assert.That(party.MissingIndex, Is.EqualTo(-1));
            Assert.That(player.GetComponent<PlayerInput>().devices[0], Is.SameAs(second));

            InputSystem.RemoveDevice(second);
            PressAndRelease(spare.startButton);
            yield return null;
            InputSystem.AddDevice(second);
            yield return null;
            Assert.That(party.MissingIndex, Is.EqualTo(-1));
            Assert.That(party.Players[1], Is.SameAs(player));
            Assert.That(player.GetComponent<PlayerInput>().devices, Is.EquivalentTo(new[] { spare }));
            Assert.That(health.Current, Is.EqualTo(3));
            Assert.AreEqual(Vector2.left, player.Facing);
        }

        [UnityTest]
        public IEnumerator RemainingPadCanLeaveWhenPartnerDisconnects()
        {
            var first = Join();
            yield return null;
            var second = Join();
            yield return null;
            InputSystem.RemoveDevice(second);
            PressAndRelease(first.buttonEast);
            yield return null;
            Assert.That(party.Players, Is.Empty);
            Assert.That(party.MissingIndex, Is.EqualTo(-1));
            PressAndRelease(first.startButton);
            yield return null;
            Assert.That(party.Players.Count, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator NoviceSlidesIntoAndOutOfAllFourCorners()
        {
            var pad = Join();
            yield return null;
            var player = party.Players[0];
            var body = player.GetComponent<Rigidbody2D>();
            var feet = player.GetComponent<CircleCollider2D>();
            var limit = new Vector2(12f, 6f) - Vector2.one * feet.radius;
            foreach (var corner in new[] { Vector2.one, new Vector2(-1, 1), -Vector2.one, new Vector2(1, -1) })
            {
                var target = Vector2.Scale(limit, corner) - feet.offset;
                body.position = target - corner * 0.25f;
                Set(pad.leftStick, corner);
                yield return null;
                yield return new WaitForSeconds(0.2f);
                Assert.That(Vector2.Distance(body.position, target), Is.LessThan(0.06f));

                Set(pad.leftStick, new Vector2(corner.x, -corner.y));
                yield return null;
                yield return new WaitForSeconds(0.2f);
                Assert.That(body.position.x, Is.EqualTo(target.x).Within(0.06f));
                Assert.That((target.y - body.position.y) * corner.y, Is.GreaterThan(0.2f));

                body.position = target;
                Set(pad.leftStick, new Vector2(-corner.x, corner.y));
                yield return null;
                yield return new WaitForSeconds(0.2f);
                Assert.That(body.position.y, Is.EqualTo(target.y).Within(0.06f));
                Assert.That((target.x - body.position.x) * corner.x, Is.GreaterThan(0.2f));
            }
        }
    }
}
