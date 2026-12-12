using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace Observatory.Greybox.Tests
{
    /// <summary>LightGroup listens to SwitchFlipped while enabled, and only then.</summary>
    public class LightGroupTests
    {
        GameEvents events;
        GameObject root;
        LightGroup group;
        Light light;

        // Edit mode does not run OnEnable/OnDisable for plain MonoBehaviours, so the test calls them as Unity would.
        static void Lifecycle(MonoBehaviour target, string method) =>
            target.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(target, null);

        [SetUp]
        public void SetUp()
        {
            events = ScriptableObject.CreateInstance<GameEvents>();
            root = new GameObject("LightGroupTest");
            light = new GameObject("Light").AddComponent<Light>();
            light.enabled = false;
            group = root.AddComponent<LightGroup>();
            group.Events = events;
            group.Lights.Add(light);
            Lifecycle(group, "OnEnable");
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(light.gameObject);
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(events);
        }

        [Test]
        public void SwitchFlippedTurnsLightsOn()
        {
            events.RaiseSwitchFlipped();
            Assert.That(light.enabled, Is.True);
            Assert.That(events.SwitchFlippedRaised, Is.True);
        }

        [Test]
        public void DisabledGroupIgnoresSwitchFlipped()
        {
            Lifecycle(group, "OnDisable");
            events.RaiseSwitchFlipped();
            Assert.That(light.enabled, Is.False);
        }

        [Test]
        public void ResetLatchesClearsFlags()
        {
            events.RaiseSwitchFlipped();
            events.ResetLatches();
            Assert.That(events.SwitchFlippedRaised, Is.False);
        }
    }
}
