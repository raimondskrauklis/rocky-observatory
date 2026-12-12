using System.Linq;
using NUnit.Framework;
using Observatory.Greybox.EditorTools;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Observatory.Greybox.Tests
{
    /// <summary>The generated scene matches the general plan Layout (Q7) table.</summary>
    public class GreyboxLayoutTests
    {
        const float Tol = 0.01f;

        [OneTimeSetUp]
        public void OpenScene() => EditorSceneManager.OpenScene(GreyboxSceneBuilder.ScenePath, OpenSceneMode.Single);

        static GameObject Find(string path) =>
            GameObject.Find(path) ?? throw new AssertionException("Missing object: " + path);

        static void AssertNear(Vector3 expected, Vector3 actual, string what) =>
            Assert.That(Vector3.Distance(expected, actual), Is.LessThan(Tol), $"{what}: expected {expected}, got {actual}");

        static void AssertFloor(string path, float x0, float x1, float z0, float z1)
        {
            var t = Find(path).transform;
            Vector3 c = t.position, s = t.lossyScale;
            Assert.That(c.x - s.x / 2, Is.EqualTo(x0).Within(Tol), path + " x min");
            Assert.That(c.x + s.x / 2, Is.EqualTo(x1).Within(Tol), path + " x max");
            Assert.That(c.z - s.z / 2, Is.EqualTo(z0).Within(Tol), path + " z min");
            Assert.That(c.z + s.z / 2, Is.EqualTo(z1).Within(Tol), path + " z max");
            Assert.That(c.y + s.y / 2, Is.EqualTo(0f).Within(Tol), path + " top");
        }

        [Test]
        public void NamedObjectsExist()
        {
            foreach (var name in new[]
                     {
                         "TowerBase", "GeneratorRoom", "Stairwell", "MainLight", "StairLight_0", "StairLight_1",
                         "StairLight_2", "Switch", "GeneratorBox", "CableLine", "CableGap", "Sofi", "Pluto",
                         "Managers", "Managers/LightGroup_Main", "Managers/LightSequence_Stair",
                         "Managers/VersionDisplay", "Sofi/CameraRig/Camera", "CableLine/Segment_Gap",
                     })
                Find(name);
        }

        [Test]
        public void PositionsMatchLayout()
        {
            AssertNear(Vector3.zero, Find("Sofi").transform.position, "Sofi spawn");
            AssertNear(new Vector3(0, 3.5f, 0), Find("MainLight").transform.position, "MainLight");
            AssertNear(new Vector3(-4.5f, 1.0f, -8.5f), Find("StairLight_0").transform.position, "StairLight_0");
            AssertNear(new Vector3(-4.5f, 2.5f, -8.5f), Find("StairLight_1").transform.position, "StairLight_1");
            AssertNear(new Vector3(-4.5f, 4.0f, -8.5f), Find("StairLight_2").transform.position, "StairLight_2");
            AssertNear(new Vector3(2.5f, 1.6f, -4.9f), Find("Switch").transform.position, "Switch");
            AssertNear(new Vector3(1.5f, 0.5f, -9f), Find("GeneratorBox").transform.position, "GeneratorBox centre");
            AssertNear(new Vector3(2f, 1f, 1f), Find("GeneratorBox").transform.lossyScale, "GeneratorBox size");
            AssertNear(new Vector3(-1.0f, 0.02f, -9f), Find("CableGap").transform.position, "CableGap");
        }

        [Test]
        public void FloorBoundsMatchLayout()
        {
            AssertFloor("TowerBase/Floor", -5, 5, -5, 5);
            AssertFloor("GeneratorRoom/Floor", -3, 3, -11, -5);
            AssertFloor("Stairwell/Floor", -6, -3, -10, -7);
        }

        [Test]
        public void EveryLightStartsOff()
        {
            var lights = Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Assert.That(lights.Length, Is.EqualTo(4));
            foreach (var l in lights) Assert.That(l.enabled, Is.False, l.name + " must start off");
        }

        [Test]
        public void ManagersAreWired()
        {
            var events = AssetDatabase.LoadAssetAtPath<GameEvents>(GreyboxSceneBuilder.GameEventsPath);
            Assert.That(events, Is.Not.Null);

            var group = Find("Managers/LightGroup_Main").GetComponent<LightGroup>();
            Assert.That(group.Events, Is.SameAs(events));
            Assert.That(group.Lights.Select(l => l.name), Is.EqualTo(new[] { "MainLight" }));

            var sequence = Find("Managers/LightSequence_Stair").GetComponent<LightSequence>();
            Assert.That(sequence.Events, Is.SameAs(events));
            Assert.That(sequence.Lights.Select(l => l.name), Is.EqualTo(new[] { "StairLight_0", "StairLight_1", "StairLight_2" }));
            Assert.That(sequence.Delay, Is.EqualTo(0.5f));

            Assert.That(Find("Managers/VersionDisplay").GetComponent<VersionDisplay>(), Is.Not.Null);

            var tone = Find("Managers/TonePlayer");
            Assert.That(tone.GetComponent<TonePlayer>().Events, Is.SameAs(events));
            Assert.That(tone.GetComponent<AudioSource>().playOnAwake, Is.False);

            var beacon = Find("Managers/Beacon").GetComponent<Beacon>();
            Assert.That(beacon.Endpoint, Is.Empty, "no endpoint: offline play makes no network call");
            var smoke = Find("Managers/SmokeRunner").GetComponent<SmokeRunner>();
            Assert.That(smoke.Events, Is.SameAs(events));
            Assert.That(smoke.Sofi, Is.SameAs(Find("Sofi").GetComponent<SimpleController>()));
            Assert.That(smoke.Pluto, Is.SameAs(Find("Pluto").GetComponent<PlutoFollower>()));
            Assert.That(smoke.LightSwitch, Is.SameAs(Find("Switch").GetComponent<Switch>()));
            Assert.That(smoke.Beacon, Is.SameAs(beacon));
        }

        [Test]
        public void SofiAndPlutoAreWired()
        {
            var events = AssetDatabase.LoadAssetAtPath<GameEvents>(GreyboxSceneBuilder.GameEventsPath);
            var sofi = Find("Sofi");
            Assert.That(sofi.GetComponent<SimpleController>(), Is.Not.Null);
            Assert.That(sofi.GetComponent<Interactor>().Controller, Is.SameAs(sofi.GetComponent<SimpleController>()));
            var capsule = sofi.GetComponent<CapsuleCollider>();
            Assert.That(capsule.height, Is.EqualTo(1.2f).Within(Tol));
            Assert.That(capsule.center.y, Is.EqualTo(0.6f).Within(Tol));
            Assert.That(Object.FindObjectsByType<Camera>(FindObjectsSortMode.None).Length, Is.EqualTo(1), "one camera, under Sofi");

            var pluto = Find("Pluto");
            AssertNear(new Vector3(-3.5f, 0.8f, 3.5f), pluto.transform.position, "Pluto idle point");
            Assert.That(pluto.GetComponent<SphereCollider>().isTrigger, Is.True);
            Assert.That(pluto.GetComponent<Rigidbody>().isKinematic, Is.True);
            var follower = pluto.GetComponent<PlutoFollower>();
            Assert.That(follower.Sofi, Is.SameAs(sofi.transform));
            Assert.That(follower.CableGap, Is.SameAs(Find("CableGap").transform));
            Assert.That(pluto.GetComponent<PlutoAssist>().Follower, Is.SameAs(follower));
            var stretch = pluto.GetComponent<PlutoStretch>();
            Assert.That(stretch.Events, Is.SameAs(events));
            Assert.That(stretch.GapSegment, Is.SameAs(Find("CableLine/Segment_Gap").GetComponent<LineRenderer>()));
            Assert.That(stretch.GapSegment.enabled, Is.False, "the gap starts open");

            var sw = Find("Switch").GetComponent<Switch>();
            Assert.That(sw.RequiresPluto, Is.True);
            Assert.That(sw.Pluto, Is.SameAs(follower));
            Assert.That(sw.Assist, Is.SameAs(pluto.GetComponent<PlutoAssist>()));
            Assert.That(sw.OnFlipped.GetPersistentEventCount(), Is.EqualTo(1));
            Assert.That(sw.OnFlipped.GetPersistentTarget(0), Is.SameAs(events));
            Assert.That(sw.OnFlipped.GetPersistentMethodName(0), Is.EqualTo(nameof(GameEvents.RaiseSwitchFlipped)));
        }

        [Test]
        public void SceneIsBuildSettingsIndexZero()
        {
            Assert.That(EditorBuildSettings.scenes.Length, Is.GreaterThan(0));
            Assert.That(EditorBuildSettings.scenes[0].path, Is.EqualTo(GreyboxSceneBuilder.ScenePath));
            Assert.That(EditorBuildSettings.scenes[0].enabled, Is.True);
        }
    }
}
