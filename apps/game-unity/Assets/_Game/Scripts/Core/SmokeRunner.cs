using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Observatory.Greybox
{
    /// <summary>
    /// ?smoke=1 (or -smoke, or ForceEnable): plays the slice unattended through the real controller,
    /// times each step out after 5 s, and beacons success or failure. Steps are 1-based everywhere.
    /// </summary>
    public class SmokeRunner : MonoBehaviour
    {
        /// <summary>Tests: run smoke without a URL or command-line flag.</summary>
        public static bool ForceEnable;
        /// <summary>Tests: skip the action of this 1-based step so the run times out (0 = none).</summary>
        public static int DisableStep;

        /// <summary>Reset the test hooks on every play start, even with domain reload disabled.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            ForceEnable = false;
            DisableStep = 0;
        }

        [SerializeField] GameEvents events;
        [SerializeField] SimpleController sofi;
        [SerializeField] PlutoFollower pluto;
        [SerializeField] Switch lightSwitch;
        [SerializeField] Beacon beacon;
        [SerializeField] float stepTimeout = 5f;
        [SerializeField] float arriveDistance = 0.15f;

        public GameEvents Events { get => events; set => events = value; }
        public SimpleController Sofi { get => sofi; set => sofi = value; }
        public PlutoFollower Pluto { get => pluto; set => pluto = value; }
        public Switch LightSwitch { get => lightSwitch; set => lightSwitch = value; }
        public Beacon Beacon { get => beacon; set => beacon = value; }

        public int CurrentStep { get; private set; }
        public bool Running { get; private set; }
        public List<float> StepSeconds { get; } = new List<float>();

        /// <summary>False when the current step's action is disabled for a forced-failure run.</summary>
        public bool ActionEnabled => DisableStep != CurrentStep;

        public static bool RequestedByEnvironment()
        {
            if (ForceEnable) return true;
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-smoke") >= 0) return true;
            var url = Application.absoluteURL ?? "";
            int q = url.IndexOf('?');
            if (q < 0) return false;
            foreach (var part in url.Substring(q + 1).Split('&', '#'))
                if (part == "smoke=1") return true;
            return false;
        }

        void Start()
        {
            if (RequestedByEnvironment()) StartCoroutine(Run());
        }

        IEnumerator Run()
        {
            Running = true;
            StepSeconds.Clear();   // each run reports only its own timings
            events.ResetLatches();
            sofi.overrideIntent = new PlayerIntent(); // also bypasses pointer lock
            // Invariant: the watchdog runs on game time, so smoke needs timeScale 1.
            if (!Mathf.Approximately(Time.timeScale, 1f))
            {
                Debug.LogWarning($"[smoke] Time.timeScale was {Time.timeScale}; forcing 1 for the run.");
                Time.timeScale = 1f;
            }
            // Game time on purpose: a throttled background tab runs slow frames (deltaTime is clamped),
            // so a real-time watchdog would fail steps that are fine. Nothing in the slice changes timeScale.
            float runStart = Time.time;
            var steps = new ISmokeStep[]
            {
                new WalkToSwitchStep(this), new PlutoToSwitchStep(this), new InteractStep(this),
                new WalkToGapStep(this), new CircuitStep(this), new WalkToStairwellStep(this),
            };

            for (int i = 0; i < steps.Length; i++)
            {
                CurrentStep = i + 1;
                float stepStart = Time.time;
                var routine = Flatten(steps[i].RunSmokeStep());
                bool done = false;
                while (Time.time - stepStart <= stepTimeout)
                {
                    if (!routine.MoveNext()) { done = true; break; }
                    yield return routine.Current;
                }
                float seconds = Time.time - stepStart;
                if (!done)
                {
                    sofi.overrideIntent = null;
                    Debug.LogWarning($"[smoke] step {CurrentStep} {steps[i].Name} timed out after {seconds:F2} s; Sofi at {sofi.transform.position}, Pluto at {pluto.transform.position}");
                    events.RaiseSmokeFailure();
                    if (beacon != null) beacon.Send("smoke_failure", CurrentStep, ElapsedMs(runStart));
                    Running = false;
                    yield break;
                }
                StepSeconds.Add(seconds);
                Debug.Log($"[smoke] step {CurrentStep} {steps[i].Name} {seconds:F2}");
            }

            // Step 7: report.
            CurrentStep = steps.Length + 1;
            sofi.overrideIntent = null;
            events.RaiseSmokeSuccess();
            if (beacon != null) beacon.Send("smoke_success", CurrentStep, ElapsedMs(runStart));
            Running = false;
        }

        /// <summary>
        /// Runs nested IEnumerators here, frame by frame, instead of handing them to Unity,
        /// so the step timeout also covers time spent inside them. Steps must yield null or an
        /// IEnumerator; any other yield (WaitForSeconds, ...) would be scheduled by Unity outside the
        /// timeout loop, so it is downgraded to a single frame and logged as an error.
        /// </summary>
        static IEnumerator Flatten(IEnumerator root)
        {
            var stack = new Stack<IEnumerator>();
            stack.Push(root);
            while (stack.Count > 0)
            {
                var top = stack.Peek();
                if (!top.MoveNext()) { stack.Pop(); continue; }
                if (top.Current is IEnumerator nested) { stack.Push(nested); continue; }
                if (top.Current != null)
                    // LogError, not a warning: the PlayMode smoke test fails on it, so a future step cannot pass by accident.
                    Debug.LogError($"[smoke] step yielded {top.Current.GetType().Name}; not supported (treated as one frame). Use WaitFor(...) instead.");
                yield return null;
            }
        }

        static long ElapsedMs(float since) => (long)((Time.time - since) * 1000f);

        // ---- Helpers the steps share.

        /// <summary>Steers Sofi through the waypoints (x, z) with collisions on, then stops.</summary>
        public IEnumerator WalkTo(params Vector2[] waypoints)
        {
            foreach (var target in waypoints)
            {
                while (true)
                {
                    var feet = sofi.transform.position;
                    var toTarget = new Vector3(target.x - feet.x, 0, target.y - feet.z); // target is (x, z)
                    if (toTarget.magnitude <= arriveDistance) break;
                    if (ActionEnabled)
                    {
                        var local = Quaternion.Inverse(Quaternion.Euler(0, sofi.Yaw, 0)) * toTarget.normalized;
                        sofi.overrideIntent = new PlayerIntent { move = new Vector2(local.x, local.z) };
                    }
                    yield return null;
                }
            }
            sofi.overrideIntent = new PlayerIntent();
        }

        public IEnumerator WaitFor(Func<bool> condition)
        {
            while (!condition()) yield return null;
        }

        /// <summary>Presses interact for two frames (Interactor acts on the press edge).</summary>
        public IEnumerator PressInteract()
        {
            if (!ActionEnabled) yield break;
            sofi.overrideIntent = new PlayerIntent { interact = true };
            yield return null;
            yield return null;
            sofi.overrideIntent = new PlayerIntent();
        }
    }
}
