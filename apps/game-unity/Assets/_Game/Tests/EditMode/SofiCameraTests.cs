using NUnit.Framework;
using Observatory.Greybox.EditorTools;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Observatory.Greybox.Tests
{
    /// <summary>Child-scale camera (Q6, D-027): the rig sits 1.0 m above Sofi's feet at rest.</summary>
    public class SofiCameraTests
    {
        [OneTimeSetUp]
        public void OpenScene() => EditorSceneManager.OpenScene(GreyboxSceneBuilder.ScenePath, OpenSceneMode.Single);

        [Test]
        public void CameraRigIsOneMetreAboveFeet()
        {
            var sofi = GameObject.Find("Sofi");
            var controller = sofi.GetComponent<SimpleController>();
            Assert.That(controller.CameraRig, Is.Not.Null);
            Assert.That(controller.CameraRig.position.y - sofi.transform.position.y, Is.EqualTo(1.0f).Within(0.01f));
            Assert.That(controller.CameraTransform.parent, Is.SameAs(controller.CameraRig), "bob moves only the Camera under the rig");
        }

        [Test]
        public void SofiFacesMinusZAtSpawn()
        {
            var forward = GameObject.Find("Sofi").transform.forward;
            Assert.That(Vector3.Dot(forward, Vector3.back), Is.GreaterThan(0.99f));
        }
    }
}
