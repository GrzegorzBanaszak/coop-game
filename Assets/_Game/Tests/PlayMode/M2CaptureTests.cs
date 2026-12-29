using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace Coop.Tests
{
    public sealed class M2CaptureTests : PartyFixture
    {
        [UnityTest]
        public IEnumerator ReplacingXboxWithPlayStationRestoresTargetAndRefreshesPrompts()
        {
            var first = Join();
            yield return null;
            var second = InputSystem.AddDevice<UnityEngine.InputSystem.XInput.XInputController>();
            var replacement = InputSystem.AddDevice<UnityEngine.InputSystem.DualShock.DualShockGamepad>();
            try
            {
                PressAndRelease(second.startButton);
                yield return null;
                var session = party.GetComponent<GameSession>();
                session.Ready();
                session.enabled = false;
                var owner = party.Players[1];
                var health = owner.GetComponent<Health>();
                health.TakeDamage(2);
                Assert.AreEqual("Y", TrainingHud.SlotButton(owner, 1));
                PressAndRelease(second.buttonNorth);
                yield return null;
                session.Combat.Tick(.02f);
                Assert.IsTrue(owner.Skills.Targeting);
                Vector2 locked = owner.Skills.Point;
                InputSystem.RemoveDevice(second);
                Assert.IsTrue(session.Paused);
                PressAndRelease(first.rightTrigger);
                yield return null;
                PressAndRelease(replacement.startButton);
                yield return null;
                Assert.IsFalse(session.Paused);
                Assert.AreEqual(2, party.Players.Count);
                Assert.AreSame(owner, party.Players[1]);
                Assert.AreSame(replacement, owner.GetComponent<PlayerInput>().devices[0]);
                Assert.AreEqual("△", TrainingHud.SlotButton(owner, 1));
                Assert.AreEqual(3, health.Current);
                session.Combat.Tick(.02f);
                Assert.AreEqual(locked, owner.Skills.Point);
                Assert.IsTrue(owner.Skills.Targeting);
                Assert.AreEqual(3, owner.Skills.Charges);
                InputSystem.AddDevice(second);
                PressAndRelease(second.rightTrigger);
                yield return null;
                session.Combat.Tick(.02f);
                Assert.IsTrue(owner.Skills.Targeting);
                PressAndRelease(replacement.rightTrigger);
                yield return null;
                session.Combat.Tick(.02f);
                Assert.IsTrue(owner.Skills.Casting);
                Assert.AreEqual(2, owner.Skills.Charges);
                Assert.AreEqual(3, party.Players[0].Skills.Charges);
            }
            finally
            {
                if (second.added)
                    InputSystem.RemoveDevice(second);
                if (replacement.added)
                    InputSystem.RemoveDevice(replacement);
            }
        }

        private IEnumerator Capture(string phase)
        {
            string folder = Path.GetFullPath("Builds/M2/Frames");
            Directory.CreateDirectory(folder);
            string file = Path.Combine(folder, $"{Screen.width}x{Screen.height}-{phase}.png");
            yield return null;
            if (File.Exists(file))
                file = Path.Combine(folder, $"{Screen.width}x{Screen.height}-{phase}-{System.Guid.NewGuid():N}.png");
            ScreenCapture.CaptureScreenshot(file);
            yield return new WaitUntil(() => File.Exists(file), System.TimeSpan.FromSeconds(4),
                () => Assert.Fail("Capture timeout: " + file));
            yield return null;
        }

        [UnityTest]
        public IEnumerator FourPadsOnTheTelegraph()
        {
            var pads = new Gamepad[] {
                InputSystem.AddDevice<UnityEngine.InputSystem.DualShock.DualShockGamepad>(),
                InputSystem.AddDevice<UnityEngine.InputSystem.XInput.XInputController>(),
                InputSystem.AddDevice<UnityEngine.InputSystem.DualShock.DualShockGamepad>(),
                InputSystem.AddDevice<UnityEngine.InputSystem.XInput.XInputController>()
            };
            try
            {
                foreach (var pad in pads)
                    PressAndRelease(pad.startButton);
                yield return null;
                var game = party.GetComponent<GameSession>();
                game.Ready();
                game.enabled = false;
                var combat = game.Combat;
                var directions = new[] {Vector2.left, Vector2.right, Vector2.up, Vector2.down};
                for (int i = 0; i < 4; i++)
                {
                    var body = party.Players[i].GetComponent<Rigidbody2D>();
                    body.position = directions[i] * 1.4f;
                    PressAndRelease(pads[i].buttonNorth);
                }
                yield return null;
                yield return new WaitForFixedUpdate();
                combat.Guard.position = Vector2.zero;
                combat.Tick(.02f);
                for (int i = 0; i < 4; i++)
                    Set(pads[i].rightStick, -directions[i]);
                yield return null;
                combat.Tick(.2f);
                foreach (var player in party.Players)
                    Assert.Less(player.Skills.Point.magnitude, .01f);
                Assert.IsTrue(combat.Warning);
                yield return Capture("preview");

                for (int i = 0; i < 4; i++)
                {
                    Set(pads[i].rightStick, Vector2.zero);
                    PressAndRelease(pads[i].leftShoulder);
                }
                yield return null;
                combat.Tick(.02f);
                for (int i = 0; i < 4; i++)
                    Set(pads[i].rightStick, -directions[i]);
                InputSystem.QueueDeltaStateEvent(pads[0].leftTrigger, 1f);
                InputSystem.QueueDeltaStateEvent(pads[1].leftTrigger, 1f);
                yield return null;
                PressAndRelease(pads[2].buttonWest);
                PressAndRelease(pads[3].buttonWest);
                yield return null;
                combat.Tick(.02f);
                combat.Tick(.12f);
                Assert.IsTrue(party.Players[2].Skills.Flying);
                Assert.IsTrue(party.Players[0].Guarding);
                yield return Capture("guard");
                for (int i = 0; i < 80 && combat.Warning; i++)
                    combat.Tick(.02f);
                Assert.IsTrue(combat.Telegraph.Active);
                Assert.AreEqual(4, party.Players[2].GetComponent<Health>().Current);
                Assert.AreEqual(5, party.Players[0].GetComponent<Health>().Current);
                yield return Capture("strike");
                combat.Tick(.14f);
                Assert.IsTrue(combat.Telegraph.Recovering);
                yield return Capture("recovery");

                for (int i = 0; i < 4; i++)
                    party.Players[i].GetComponent<Rigidbody2D>().position = new Vector2(i%2==0 ? -11.5f : 11.5f, i<2 ? -5.5f : 5.5f);
                combat.Guard.position = new Vector2(10.5f, -5.5f);
                yield return new WaitForFixedUpdate();
                combat.Tick(1.2f);
                combat.Tick(.02f);
                yield return Capture("corners");
            }
            finally
            {
                foreach (var pad in pads)
                    if (pad.added)
                        InputSystem.RemoveDevice(pad);
            }
        }
    }
}
