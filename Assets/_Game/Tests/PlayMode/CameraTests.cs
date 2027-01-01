using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Coop.Tests
{
    public sealed class CameraTests : PartyFixture
    {
        [UnityTest]
        public IEnumerator SmallPreviewAndFullHdKeepTheRoomAndRestoreNativeSpritePixels()
        {
            var camera = Camera.main;
            var original = camera.targetTexture;
            var preview = new RenderTexture(900, 506, 24);
            var fullHd = new RenderTexture(1920, 1080, 24);
            try
            {
                camera.targetTexture = preview;
                yield return new WaitForEndOfFrame();
                var frame = new TrainingFrame(camera);
                Assert.That(frame.Width, Is.GreaterThanOrEqualTo(479.99f));
                Assert.That(frame.Height, Is.GreaterThanOrEqualTo(269.99f));

                camera.targetTexture = fullHd;
                yield return new WaitForEndOfFrame();
                float pixelsPerUnit = camera.pixelHeight / (2 * camera.orthographicSize);
                Assert.That(pixelsPerUnit, Is.EqualTo(64).Within(.001f));
                Assert.That(new TrainingFrame(camera).Scale, Is.EqualTo(4).Within(.001f));
            }
            finally
            {
                camera.targetTexture = original;
                Object.Destroy(preview);
                Object.Destroy(fullHd);
            }
        }

        [UnityTest]
        public IEnumerator CornersAndCrossingKeepAllFourMarkersAboveTheHud()
        {
            Camera camera = Camera.main;
            Assert.That(camera.orthographic, Is.True);
            var hud = camera.GetComponent<TrainingHud>();
            Assert.That(hud, Is.Not.Null);
            for (int i = 0; i < 4; i++)
            {
                Join();
                yield return null;
            }
            Assert.That(party.Players.Count, Is.EqualTo(4));

            for (int i = 0; i < 4; i++)
            {
                var corner = new Vector2(i % 2 == 0 ? -11.5f : 11.5f, i < 2 ? -5.5f : 5.5f);
                party.Players[i].GetComponent<Rigidbody2D>().position = corner;
            }
            yield return new WaitForFixedUpdate();
            yield return null;
            CheckFrame(camera, hud);

            var session = party.GetComponent<GameSession>();
            session.Ready();
            var combat = session.Combat;
            combat.Guard.position = new Vector3(11.5f, -5.5f);
            var target = party.Players[0];
            target.GetComponent<Rigidbody2D>().position = combat.Guard.position + Vector3.left;
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            Assert.IsTrue(combat.Warning);
            var frame = new TrainingFrame(camera);
            Assert.LessOrEqual(frame.Project(combat.Guard.position + Vector3.down * combat.Radius).y, frame.HudTop);
            Assert.LessOrEqual(frame.Project(combat.Guard.position + Vector3.right * combat.Radius).x, frame.Width);

            foreach (var player in party.Players)
                player.GetComponent<Rigidbody2D>().position = Vector2.zero;
            yield return new WaitForFixedUpdate();
            yield return null;
            CheckFrame(camera, hud);
        }

        private void CheckFrame(Camera camera, TrainingHud hud)
        {
            var frame = new TrainingFrame(camera);
            Vector2 upperLeft = frame.Project(new Vector3(-13, 7));
            Vector2 lowerRight = frame.Project(new Vector3(13, -7));
            Assert.That(upperLeft.x, Is.GreaterThanOrEqualTo(0));
            Assert.That(upperLeft.y, Is.GreaterThanOrEqualTo(0));
            Assert.That(lowerRight.x, Is.LessThanOrEqualTo(frame.Width));
            Assert.That(lowerRight.y, Is.LessThanOrEqualTo(frame.HudTop));

            hud.LayoutMarkers();
            foreach (var player in party.Players)
            {
                int index = player.Index;
                Rect marker = hud.Marker(index);
                Vector2 feet = frame.Project(player.transform.position);
                Assert.That(feet.y, Is.LessThan(frame.HudTop));
                Assert.That(marker.width, Is.Positive);
                Assert.That(marker.xMin, Is.GreaterThanOrEqualTo(0));
                Assert.That(marker.xMax, Is.LessThanOrEqualTo(frame.Width));
                Assert.That(marker.yMin, Is.GreaterThanOrEqualTo(0));
                Assert.That(marker.yMax, Is.LessThanOrEqualTo(feet.y - 22));
                for (int other = 0; other < index; other++)
                {
                    Assert.That(marker.Overlaps(hud.Marker(other)), Is.False);
                    Assert.That(TrainingHud.PlayerColor(index), Is.Not.EqualTo(TrainingHud.PlayerColor(other)));
                }
            }
        }
    }
}
