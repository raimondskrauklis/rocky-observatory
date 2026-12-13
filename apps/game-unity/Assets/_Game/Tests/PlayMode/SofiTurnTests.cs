using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Observatory.Greybox.Tests
{
    /// <summary>Left/right arrows turn Sofi in place (intent.turn); they do not sidestep.</summary>
    public class SofiTurnTests
    {
        [UnityTest]
        public IEnumerator TurnRotatesWithoutMoving()
        {
            yield return SceneManager.LoadSceneAsync("Greybox", LoadSceneMode.Single);
            var sofi = Object.FindAnyObjectByType<SimpleController>();
            sofi.overrideIntent = new PlayerIntent();
            yield return new WaitForFixedUpdate();

            var startPos = sofi.transform.position;
            float startYaw = sofi.Yaw;
            sofi.overrideIntent = new PlayerIntent { turn = 1f };
            yield return new WaitForSeconds(0.5f);
            sofi.overrideIntent = new PlayerIntent();

            Assert.That(sofi.Yaw - startYaw, Is.GreaterThan(30f), "turned right");
            var moved = sofi.transform.position - startPos;
            moved.y = 0;
            Assert.That(moved.magnitude, Is.LessThan(0.05f), "turning does not move Sofi");
        }
    }
}
