using System.Collections;
using UnityEngine;

namespace Observatory.Greybox
{
    /// <summary>Pluto rises to the switch, flips it, and floats back to Sofi.</summary>
    public class PlutoAssist : MonoBehaviour
    {
        [SerializeField] PlutoFollower follower;
        [SerializeField] float riseTime = 0.5f;
        [SerializeField] float returnTime = 0.5f;
        [SerializeField] float standOff = 0.3f;

        public PlutoFollower Follower { get => follower; set => follower = value; }
        public bool IsAssisting { get; private set; }

        public void Assist(Switch target)
        {
            if (IsAssisting || target == null) return;
            IsAssisting = true;
            StartCoroutine(Run(target));
        }

        IEnumerator Run(Switch target)
        {
            if (follower != null) follower.Paused = true;
            var start = transform.position;
            var top = target.transform.position + target.transform.forward * standOff;
            for (float t = 0; t < riseTime; t += Time.deltaTime)
            {
                transform.position = Vector3.Lerp(start, top, Smooth(t / riseTime));
                yield return null;
            }
            transform.position = top;
            target.Flip();

            for (float t = 0; t < returnTime; t += Time.deltaTime)
            {
                var home = follower != null ? follower.FollowPoint : start;
                transform.position = Vector3.Lerp(top, home, Smooth(t / returnTime));
                yield return null;
            }
            if (follower != null) follower.Paused = false;
            IsAssisting = false;
        }

        static float Smooth(float x) => Mathf.SmoothStep(0f, 1f, x);
    }
}
