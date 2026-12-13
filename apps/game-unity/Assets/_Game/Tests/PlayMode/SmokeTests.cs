using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Observatory.Greybox.Tests.PlayMode
{
    /// <summary>
    /// Steering criterion 6: the unattended run beacons success, and a forced failure beacons within the step timeout.
    /// </summary>
    public class SmokeTests
    {
        const float StepBudget = 3.85f;
        readonly List<string> logs = new List<string>();

        void Capture(string message, string stack, LogType type)
        {
            lock (logs) logs.Add(message);
        }

        [SetUp]
        public void SetUp()
        {
            logs.Clear();
            Application.logMessageReceived += Capture;
            SmokeRunner.ForceEnable = true;
        }

        [TearDown]
        public void TearDown()
        {
            Application.logMessageReceived -= Capture;
            SmokeRunner.ForceEnable = false;
            SmokeRunner.DisableStep = 0;
            LogAssert.ignoreFailingMessages = false; // the forced-failure test turns it on; never leak it
        }

        /// <summary>Loads scene 0 and waits until the new run has started (it resets the shared latches).</summary>
        static IEnumerator LoadScene()
        {
            yield return SceneManager.LoadSceneAsync(0, LoadSceneMode.Single);
            var runner = Object.FindAnyObjectByType<SmokeRunner>();
            while (runner.CurrentStep == 0) yield return null;
        }

        bool Logged(string fragment)
        {
            lock (logs) return logs.Exists(l => l.Contains(fragment));
        }

        [UnityTest]
        public IEnumerator Smoke_Succeeds()
        {
            yield return LoadScene();
            var runner = Object.FindAnyObjectByType<SmokeRunner>();
            var events = runner.Events;
            float start = Time.time;
            while (Time.time - start < 40f && !events.SmokeSuccessRaised && !events.SmokeFailureRaised)
                yield return null;

            // SmokeRunner itself logs "[smoke] step <i> <name> <seconds>" for each step.
            Assert.That(events.SmokeFailureRaised, Is.False, "smoke failed at step " + runner.CurrentStep);
            Assert.That(events.SmokeSuccessRaised, Is.True, "smoke did not finish in 40 s");
            Assert.That(runner.StepSeconds.Count, Is.EqualTo(6));
            for (int i = 0; i < runner.StepSeconds.Count; i++)
                Assert.That(runner.StepSeconds[i], Is.LessThanOrEqualTo(StepBudget), $"step {i + 1} over budget");
            Assert.That(Logged("[beacon] {\"event\":\"smoke_success\""), Is.True, "success beacon logged");
        }

        [UnityTest]
        public IEnumerator Smoke_ForcedFailure_BeaconsWithinTimeout()
        {
            SmokeRunner.DisableStep = 3;
            LogAssert.ignoreFailingMessages = true;
            yield return LoadScene();
            var runner = Object.FindAnyObjectByType<SmokeRunner>();
            var events = runner.Events;

            float start = Time.time;
            while (Time.time - start < 20f && runner.CurrentStep < 3) yield return null;
            Assert.That(runner.CurrentStep, Is.EqualTo(3), "reached step 3");
            float stepStart = Time.time;
            while (Time.time - stepStart < 5.5f && !events.SmokeFailureRaised) yield return null;

            Assert.That(events.SmokeFailureRaised, Is.True, "failure within 5 s + 0.5 s of step 3 starting");
            Assert.That(events.SmokeSuccessRaised, Is.False);
            Assert.That(Logged("[beacon] {\"event\":\"smoke_failure\""), Is.True, "failure beacon logged");
            Assert.That(Logged("\"step\":3"), Is.True, "beacon carries the 1-based step");
        }
    }
}
