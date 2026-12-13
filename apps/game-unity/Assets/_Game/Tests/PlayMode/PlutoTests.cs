using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Observatory.Greybox.Tests
{
    /// <summary>Pluto in the real scene: idles until called, follows, and bridges the gap after the switch.</summary>
    public class PlutoTests
    {
        static readonly Vector3 IdlePoint = new Vector3(-3.5f, 0.8f, 3.5f);

        PlutoFollower pluto;
        PlutoStretch stretch;
        SimpleController sofi;
        GameEvents events;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            yield return SceneManager.LoadSceneAsync("Greybox", LoadSceneMode.Single);
            pluto = Object.FindAnyObjectByType<PlutoFollower>();
            stretch = pluto.GetComponent<PlutoStretch>();
            sofi = Object.FindAnyObjectByType<SimpleController>();
            sofi.overrideIntent = new PlayerIntent();
            events = stretch.Events;
            events.ResetLatches();
            yield return null;
        }

        [UnityTest]
        public IEnumerator PlutoIdlesUntilCalledThenFollows()
        {
            yield return new WaitForSeconds(1f);
            Assert.That(pluto.IsAwake, Is.False, "Sofi starts more than 2 m away");
            Assert.That(Vector3.Distance(pluto.transform.position, IdlePoint), Is.LessThan(0.01f));

            pluto.Call();
            float start = Time.time;
            while (Time.time - start < 5f && Vector3.Distance(pluto.transform.position, pluto.FollowPoint) > 0.2f)
                yield return null;
            Assert.That(Vector3.Distance(pluto.transform.position, pluto.FollowPoint), Is.LessThan(0.2f), "Pluto reached its follow point");
        }

        [UnityTest]
        public IEnumerator PlutoTrailsWhileWalkingThenPeeksWhenStill()
        {
            var cam = Camera.main;
            pluto.Call();
            sofi.overrideIntent = new PlayerIntent { move = new Vector2(0, 1f) };
            yield return new WaitForSeconds(1.2f);
            Assert.That(pluto.Peek, Is.EqualTo(0f), "no peek while Sofi walks");
            Assert.That(InView(cam, pluto.transform.position), Is.False, "Pluto stays out of the view while walking");

            sofi.overrideIntent = new PlayerIntent();
            yield return new WaitForSeconds(pluto.SettleDelay * 0.5f);
            Assert.That(pluto.Peek, Is.EqualTo(0f), "a short pause is not enough");

            yield return new WaitForSeconds(pluto.SettleDelay + 1.5f);
            Assert.That(pluto.Peek, Is.EqualTo(1f));
            var vp = cam.WorldToViewportPoint(pluto.transform.position);
            Assert.That(InView(cam, pluto.transform.position), Is.True, "Pluto drifts into view once Sofi stands still");
            Assert.That(vp.x, Is.GreaterThan(0.5f), "right side of the view");
            Assert.That(vp.y, Is.LessThan(0.5f), "lower half of the view");
        }

        [UnityTest]
        public IEnumerator PlutoHoldsThroughSmallMovesThenCatchesUp()
        {
            var body = sofi.GetComponent<Rigidbody>();
            pluto.Call();
            yield return new WaitForSeconds(pluto.SettleDelay + 2.5f);
            Assert.That(pluto.Peek, Is.EqualTo(1f), "settled and peeking");
            Assert.That(pluto.CatchingUp, Is.False);

            var held = pluto.transform.position;
            body.position += new Vector3(0.2f, 0, 0);               // a shuffle, inside the hold radius
            yield return new WaitForSeconds(0.5f);
            Assert.That(Vector3.Distance(pluto.transform.position, held), Is.LessThan(0.01f), "no micro-adjustment");
            Assert.That(pluto.Peek, Is.EqualTo(1f), "a shuffle does not end the peek");

            body.position += new Vector3(1.5f, 0, 0);               // a real move
            yield return new WaitForSeconds(0.3f);
            Assert.That(pluto.Peek, Is.LessThan(1f), "a real move ends the peek");
            Assert.That(Vector3.Distance(pluto.transform.position, held), Is.GreaterThan(0.1f), "Pluto catches up");
        }

        static bool InView(Camera cam, Vector3 p)
        {
            var vp = cam.WorldToViewportPoint(p);
            return vp.z > 0 && vp.x > 0 && vp.x < 1 && vp.y > 0 && vp.y < 1;
        }

        [UnityTest]
        public IEnumerator StretchClosesCircuitThenStairLightsClimb()
        {
            Assert.That(stretch.GapSegment.enabled, Is.False);
            events.RaiseSwitchFlipped();
            Assert.That(stretch.Armed, Is.True);

            sofi.GetComponent<Rigidbody>().position = new Vector3(-1.0f, 0, -8.0f);
            pluto.Call();
            float start = Time.time;
            while (Time.time - start < 10f && !events.StairLightsOnRaised)
                yield return null;

            Assert.That(events.CircuitClosedRaised, Is.True, "Pluto bridged the gap");
            Assert.That(stretch.GapSegment.enabled, Is.True, "the cable line is joined");
            Assert.That(events.StairLightsOnRaised, Is.True, "stair lights finished");
        }

        [UnityTest]
        public IEnumerator StretchWaitsUntilSofiFacesTheGap()
        {
            events.RaiseSwitchFlipped();
            var body = sofi.GetComponent<Rigidbody>();
            body.position = new Vector3(-1.0f, 0, -8.0f);
            sofi.overrideIntent = new PlayerIntent { turn = 1f };   // turn away from the gap (start facing -z)
            yield return new WaitForSeconds(1.5f);                  // ~180 degrees
            sofi.overrideIntent = new PlayerIntent();
            pluto.Call();
            yield return new WaitForSeconds(2f);
            Assert.That(events.CircuitClosedRaised, Is.False, "no bridge while Sofi has her back to the gap");

            sofi.overrideIntent = new PlayerIntent { turn = 1f };   // turn back to face it
            yield return new WaitForSeconds(1.5f);
            sofi.overrideIntent = new PlayerIntent();
            float start = Time.time;
            while (Time.time - start < 5f && !events.CircuitClosedRaised) yield return null;
            Assert.That(events.CircuitClosedRaised, Is.True, "bridges once Sofi faces the gap");
        }
    }
}
