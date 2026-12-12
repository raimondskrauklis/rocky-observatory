using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Observatory.Greybox.Tests
{
    /// <summary>LightSequence turns lights on in order, 0.5 s apart, then raises StairLightsOn.</summary>
    public class LightSequenceTests
    {
        [UnityTest]
        public IEnumerator LightsTurnOnInOrderThenStairLightsOn()
        {
            var events = ScriptableObject.CreateInstance<GameEvents>();
            var root = new GameObject("LightSequenceTest");
            root.SetActive(false);
            var sequence = root.AddComponent<LightSequence>();
            sequence.Events = events;
            var lights = new Light[3];
            for (int i = 0; i < lights.Length; i++)
            {
                lights[i] = new GameObject("Light_" + i).AddComponent<Light>();
                lights[i].enabled = false;
                sequence.Lights.Add(lights[i]);
            }
            root.SetActive(true);

            events.RaiseCircuitClosed();
            float start = Time.time;
            var onAt = new float[3] { -1, -1, -1 };
            while (!events.StairLightsOnRaised && Time.time - start < 3f)
            {
                for (int i = 0; i < lights.Length; i++)
                    if (onAt[i] < 0 && lights[i].enabled) onAt[i] = Time.time;
                yield return null;
            }
            for (int i = 0; i < lights.Length; i++)
                if (onAt[i] < 0 && lights[i].enabled) onAt[i] = Time.time;

            Assert.That(events.StairLightsOnRaised, Is.True, "StairLightsOn was not raised within 3 s");
            Assert.That(onAt[0], Is.EqualTo(start).Within(0.1f), "first light at +0.0 s");
            for (int i = 1; i < lights.Length; i++)
                Assert.That(onAt[i] - onAt[i - 1], Is.EqualTo(0.5f).Within(0.1f), $"gap before light {i}");

            Object.Destroy(root);
            foreach (var l in lights) Object.Destroy(l.gameObject);
            Object.Destroy(events);
        }
    }
}
