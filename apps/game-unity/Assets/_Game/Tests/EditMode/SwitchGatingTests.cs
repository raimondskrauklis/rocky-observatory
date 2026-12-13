using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Observatory.Greybox.Tests
{
    /// <summary>
    /// Steering criterion 5, through Interactor: the switch is in reach from the stand point,
    /// does nothing without Pluto, and starts Pluto's assist with Pluto near.
    /// </summary>
    public class SwitchGatingTests
    {
        static readonly Vector3 StandPoint = new Vector3(2.5f, 0, -4.2f);
        static readonly Vector3 SwitchPosition = new Vector3(2.5f, 1.6f, -4.9f);

        GameEvents events;
        Interactor interactor;
        Switch sw;
        PlutoFollower pluto;
        PlutoAssist assist;

        [SetUp]
        public void SetUp()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            events = ScriptableObject.CreateInstance<GameEvents>();

            var switchGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            switchGo.transform.position = SwitchPosition;
            switchGo.transform.localScale = new Vector3(0.2f, 0.3f, 0.1f);
            sw = switchGo.AddComponent<Switch>();
            sw.RequiresPluto = true;
            // The scene uses a persistent listener (Runtime Only, so it does not fire in EditMode);
            // GreyboxLayoutTests checks that wiring. Here a runtime listener stands in for it.
            sw.OnFlipped.AddListener(events.RaiseSwitchFlipped);

            var plutoGo = new GameObject("Pluto");
            pluto = plutoGo.AddComponent<PlutoFollower>();
            assist = plutoGo.AddComponent<PlutoAssist>();
            assist.Follower = pluto;
            sw.Pluto = pluto;
            sw.Assist = assist;

            var sofi = new GameObject("Sofi");
            sofi.transform.position = StandPoint;
            interactor = sofi.AddComponent<Interactor>();
        }

        [TearDown]
        public void TearDown()
        {
            // Destroy explicitly (not only via the next NewScene) so Switch.OnDisable leaves the
            // static Interactables registry clean for whatever test runs next.
            if (sw != null) Object.DestroyImmediate(sw.gameObject);
            if (pluto != null) Object.DestroyImmediate(pluto.gameObject);
            if (interactor != null) Object.DestroyImmediate(interactor.gameObject);
            Object.DestroyImmediate(events);
            Assert.That(Interactables.All.Count, Is.EqualTo(0), "registry is clean");
        }

        void Place(Vector3 sofiFeet, Vector3 plutoPosition)
        {
            interactor.transform.position = sofiFeet;
            pluto.transform.position = plutoPosition;
            Physics.SyncTransforms();
        }

        [Test]
        public void InteractorFindsSwitchFromStandPoint()
        {
            Place(StandPoint, new Vector3(-3.5f, 0.8f, 3.5f));
            Assert.That(interactor.FindTarget(), Is.SameAs(sw));
        }

        [Test]
        public void WithoutPlutoNothingHappens()
        {
            Place(StandPoint, StandPoint + new Vector3(0, 0.8f, 5f));
            Assert.That(interactor.TryInteract(), Is.True, "the switch is the target");
            Assert.That(events.SwitchFlippedRaised, Is.False);
            Assert.That(assist.IsAssisting, Is.False);
            Assert.That(sw.Flipped, Is.False);
        }

        [Test]
        public void WithPlutoNearTheAssistStarts()
        {
            Place(StandPoint, SwitchPosition + new Vector3(0.5f, -0.8f, 0.6f));
            Assert.That(interactor.TryInteract(), Is.True);
            Assert.That(assist.IsAssisting, Is.True);
        }

        [Test]
        public void FromSpawnNothingIsInReach()
        {
            Place(Vector3.zero, new Vector3(-3.5f, 0.8f, 3.5f));
            Assert.That(interactor.FindTarget(), Is.Null);
        }

        /// <summary>Revy 4901418822: the all-layers query must never pick Sofi's own collider.</summary>
        class SelfInteractable : MonoBehaviour, IInteractable
        {
            public void Interact(GameObject actor) { }
        }

        [Test]
        public void NeverTargetsSofiHerself()
        {
            var sofi = interactor.gameObject;
            var capsule = sofi.AddComponent<CapsuleCollider>();
            capsule.height = 1.2f;
            capsule.center = new Vector3(0, 0.6f, 0);
            sofi.AddComponent<SelfInteractable>();
            Place(StandPoint, new Vector3(-3.5f, 0.8f, 3.5f));
            Assert.That(interactor.FindTarget(), Is.SameAs(sw), "the switch, not Sofi");
            Place(Vector3.zero, new Vector3(-3.5f, 0.8f, 3.5f));
            Assert.That(interactor.FindTarget(), Is.Null, "nothing else in reach, and never herself");
        }

        [Test]
        public void WithoutRequiresPlutoTheSwitchFlipsDirectly()
        {
            sw.RequiresPluto = false;
            Place(StandPoint, StandPoint + new Vector3(0, 0.8f, 5f));
            interactor.TryInteract();
            Assert.That(sw.Flipped, Is.True);
            Assert.That(events.SwitchFlippedRaised, Is.True);
        }
    }
}
