using System.Collections;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.TestTools;

namespace Coop.Tests
{
    public class BalanceTrials : PartyFixture
    {
        private const float Step = 0.02f;
        private const int StepLimit = 2000;
        private static readonly Vector2 StartPoint = Vector2.down * 1.25f;

        private enum Trial { Idle, Walk, Dodge, GuardFront, GuardBack, Counter, Projectile, Area }

        private readonly List<string> rows = new();
        private TrainingCombat combat;
        private Gamepad[] pads;
        private Health[] health;
        private Rigidbody2D[] bodies;
        private RoundPhase phase;
        private int steps, attacks, hits, escapes, counters, uses, misses, cancels, invalid, cost;
        private int warningSteps, activeSteps, recoverySteps, readySteps;

        [OneTimeSetUp]
        public void StartTable()
        {
            rows.Clear();
            rows.Add("players,scenario,warning_config_s,recovery_config_s,simulated_s,result," +
                "warning_s,active_s,recovery_s,enemy_attacks,player_hits,exits,hp_lost,counter_hits," +
                "skill_uses,misses,cancels,invalid_confirms,charges_spent,ready_s,enemy_hp_lost");
        }

        [OneTimeTearDown]
        public void SaveTable()
        {
            string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Builds", "M2"));
            Directory.CreateDirectory(folder);
            File.WriteAllLines(Path.Combine(folder, "Balance.csv"), rows);
        }

        [UnityTest] public IEnumerator OnePad() => Run(1);
        [UnityTest] public IEnumerator TwoPads() => Run(2);
        [UnityTest] public IEnumerator ThreePads() => Run(3);
        [UnityTest] public IEnumerator FourPads() => Run(4);

        private IEnumerator Run(int count)
        {
            pads = new Gamepad[count];
            bodies = new Rigidbody2D[count];
            health = new Health[count];
            for (int i = 0; i < count; i++)
            {
                pads[i] = Join();
                yield return null;
                bodies[i] = party.Players[i].GetComponent<Rigidbody2D>();
                health[i] = party.Players[i].GetComponent<Health>();
            }
            var session = party.GetComponent<GameSession>();
            session.Ready();
            session.enabled = false;
            combat = session.Combat;
            Assert.That(Time.fixedDeltaTime, Is.EqualTo(Step).Within(0.00001f));
            // Change only one timing between consecutive series.
            yield return Series(1f, 1.08f);
            yield return Series(0.7f, 1.08f);
            yield return Series(0.7f, 0.6f);
            yield return Series(0.7f, 0.8f);
        }

        private IEnumerator Series(float warning, float recovery)
        {
            combat.Telegraph.ConfigureTiming(warning, recovery);
            foreach (Trial trial in System.Enum.GetValues(typeof(Trial)))
            {
                foreach (var pad in pads)
                {
                    Set(pad.leftStick, Vector2.zero);
                    Set(pad.rightStick, Vector2.zero);
                    InputSystem.QueueDeltaStateEvent(pad.leftTrigger, 0f);
                }
                yield return null;
                party.ResetPositions();
                combat.Begin(party.Players);
                combat.Guard.position = Vector3.zero;
                foreach (var body in bodies)
                    body.position = StartPoint;
                yield return new WaitForFixedUpdate();
                ResetMetrics();
                if (trial == Trial.Projectile || trial == Trial.Area)
                    yield return Skills(trial);
                else if (trial == Trial.Idle || trial == Trial.Counter)
                    yield return Fight(trial == Trial.Counter);
                else
                    yield return Defend(trial);

                int lost = 0;
                foreach (var target in health)
                    lost += target.Maximum - target.Current;
                int enemyLoss = combat.GuardHealth.Maximum - combat.GuardHealth.Current;
                rows.Add(System.FormattableString.Invariant(
                    $"{pads.Length},{trial},{warning:F2},{recovery:F2},{steps * Step:F2},{phase},{warningSteps * Step:F2},{activeSteps * Step:F2},{recoverySteps * Step:F2},{attacks},{hits},{escapes},{lost},{counters},{uses},{misses},{cancels},{invalid},{cost},{readySteps * Step:F2},{enemyLoss}"));
            }
        }

        private void ResetMetrics()
        {
            phase = RoundPhase.Fighting;
            steps = attacks = hits = escapes = counters = uses = misses = cancels = invalid = cost = 0;
            warningSteps = activeSteps = recoverySteps = readySteps = 0;
        }

        private void Tick()
        {
            Assert.Less(steps, StepLimit, "The trial failed to reach its next phase within 40 simulated seconds.");
            var attack = combat.Telegraph;
            bool warning = attack.Warning;
            bool active = attack.Active;
            bool recovery = attack.Recovering;
            if (attacks == 0 && warning)
                warningSteps++;
            if (attacks == 1 && active)
                activeSteps++;
            if (attacks == 1 && recovery)
                recoverySteps++;

            int previous = combat.GuardHealth.Current;
            int playerHp = 0;
            foreach (var target in health)
                playerHp += target.Current;
            phase = combat.Tick(Step);
            steps++;
            if (recovery)
                counters += previous - combat.GuardHealth.Current;
            if (warning && (attack.Active || phase == RoundPhase.Defeat))
                attacks++;
            foreach (var target in health)
                playerHp -= target.Current;
            // Each training strike normally costs 1 HP. Blocking a strike costs 0.
            hits += playerHp;
        }

        private IEnumerator Fight(bool counter)
        {
            foreach (var pad in pads)
                Set(pad.rightStick, Vector2.up);
            yield return null;
            int nextAttack = 0;
            while (phase == RoundPhase.Fighting)
            {
                if (counter && combat.Telegraph.Recovering && steps >= nextAttack)
                {
                    foreach (var pad in pads)
                        PressAndRelease(pad.rightTrigger);
                    yield return null;
                    nextAttack = steps + Mathf.CeilToInt(0.45f / Step);
                }
                Tick();
            }
            Assert.Greater(attacks, 0);
            if (counter)
                Assert.Greater(counters, 0);
            else
                Assert.AreEqual(RoundPhase.Defeat, phase);
        }

        private IEnumerator Defend(Trial trial)
        {
            bool mobile = trial == Trial.Walk || trial == Trial.Dodge;
            foreach (var pad in pads)
            {
                if (mobile)
                    Set(pad.leftStick, Vector2.down);
                else
                {
                    Set(pad.rightStick, trial == Trial.GuardFront ? Vector2.up : Vector2.down);
                    InputSystem.QueueDeltaStateEvent(pad.leftTrigger, 1f);
                }
            }
            yield return null;
            if (trial == Trial.Dodge)
            {
                foreach (var pad in pads)
                    PressAndRelease(pad.buttonSouth);
                yield return null;
            }

            // Place everyone after device events. Rendering can run several physics steps per frame.
            yield return new WaitForFixedUpdate();
            foreach (var body in bodies)
                body.position = StartPoint;
            Tick();
            Assert.IsTrue(combat.Warning);
            if (trial == Trial.Dodge)
                foreach (var player in party.Players)
                    Assert.IsTrue(player.Dodging);

            if (trial == Trial.Dodge)
                foreach (var pad in pads)
                    Set(pad.leftStick, Vector2.zero);

            while (combat.Warning || combat.Telegraph.Active)
            {
                if (mobile)
                    yield return new WaitForFixedUpdate();
                Tick();
            }
            Assert.IsTrue(combat.Telegraph.Recovering);
            foreach (var body in bodies)
                if (Vector2.Distance(body.position, combat.Telegraph.Origin) > combat.Radius)
                    escapes++;
            if (mobile)
                Assert.AreEqual(pads.Length, escapes);
            Assert.AreEqual(trial == Trial.GuardBack ? pads.Length : 0, hits);
            while (combat.Telegraph.Recovering)
                Tick();
        }

        private IEnumerator TapAll(System.Func<Gamepad, ButtonControl> button)
        {
            foreach (var pad in pads)
                PressAndRelease(button(pad));
            yield return null;
            Tick();
        }

        private IEnumerator InvalidPreview()
        {
            foreach (var body in bodies)
                body.position = Vector2.right * 11f;
            yield return new WaitForFixedUpdate();
            yield return TapAll(pad => pad.buttonNorth);
            foreach (var pad in pads)
                Set(pad.rightStick, Vector2.right);
            yield return null;
            for (int i = 0; i < 10; i++)
                Tick();
            yield return TapAll(pad => pad.rightTrigger);
            foreach (var player in party.Players)
            {
                Assert.IsTrue(player.Skills.Targeting);
                Assert.IsFalse(player.Skills.Valid);
                Assert.AreEqual(0f, player.Skills.Remaining(1));
                invalid++;
            }
            yield return TapAll(pad => pad.leftShoulder);
            foreach (var player in party.Players)
            {
                Assert.IsFalse(player.Skills.Targeting);
                Assert.AreEqual(3, player.Skills.Charges);
                cancels++;
            }
            foreach (var body in bodies)
                body.position = StartPoint;
            combat.Guard.position = Vector3.zero;
            yield return new WaitForFixedUpdate();
        }

        private IEnumerator Skills(Trial trial)
        {
            int slot = trial == Trial.Projectile ? 0 : 1;
            if (slot == 1)
                yield return InvalidPreview();
            foreach (var pad in pads)
                Set(pad.rightStick, Vector2.up);
            yield return null;
            if (slot == 0)
                yield return TapAll(pad => pad.buttonWest);
            else
            {
                yield return TapAll(pad => pad.buttonNorth);
                for (int i = 0; i < 9; i++)
                    Tick();
                yield return TapAll(pad => pad.rightTrigger);
            }
            int started = steps;
            foreach (var player in party.Players)
            {
                Assert.IsTrue(player.Skills.Casting);
                uses++;
                cost += 3 - player.Skills.Charges;
            }
            foreach (var player in party.Players)
            {
                while (player.Skills.Remaining(slot) > 0)
                    Tick();
                Assert.IsNull(player.Skills.BlockReason(slot));
            }
            readySteps = steps - started;
            int dealt = combat.GuardHealth.Maximum - combat.GuardHealth.Current;
            misses = uses - dealt / combat.Loadout[slot].Power;
            Assert.AreEqual(0, misses);
            Assert.AreEqual(slot == 1 ? pads.Length : 0, cost);
            Assert.That(readySteps * Step, Is.EqualTo(combat.Loadout[slot].Cooldown).Within(Step + .00001f));
        }
    }
}
