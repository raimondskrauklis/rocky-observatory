using System.Collections;
using UnityEngine;

// Six smoke steps in one file (approved extra, general plan D10). Waypoints are (x, z) from the
// general plan "Smoke waypoints and budget" table. Each step must plan <= 3.85 s.
namespace Observatory.Greybox
{
    /// <summary>1: (0, 0) to the stand point under the switch, 4.9 m.</summary>
    public class WalkToSwitchStep : ISmokeStep
    {
        readonly SmokeRunner r;
        public WalkToSwitchStep(SmokeRunner runner) => r = runner;
        public string Name => "WalkToSwitch";
        public IEnumerator RunSmokeStep() => r.WalkTo(new Vector2(2.5f, -4.2f));
    }

    /// <summary>2: call Pluto and wait until it is within 2.0 m of the switch.</summary>
    public class PlutoToSwitchStep : ISmokeStep
    {
        readonly SmokeRunner r;
        public PlutoToSwitchStep(SmokeRunner runner) => r = runner;
        public string Name => "PlutoToSwitch";

        public IEnumerator RunSmokeStep()
        {
            if (r.ActionEnabled) r.Pluto.Call();
            return r.WaitFor(() => r.Pluto.isNear(r.LightSwitch, 2.0f));
        }
    }

    /// <summary>3: press interact; wait for SwitchFlipped (Pluto's assist rise is 0.5 s).</summary>
    public class InteractStep : ISmokeStep
    {
        readonly SmokeRunner r;
        public InteractStep(SmokeRunner runner) => r = runner;
        public string Name => "Interact";

        public IEnumerator RunSmokeStep()
        {
            yield return r.PressInteract();
            yield return r.WaitFor(() => r.Events.SwitchFlippedRaised);
        }
    }

    /// <summary>4: through the south doorway to beside the cable gap, 6.3 m.</summary>
    public class WalkToGapStep : ISmokeStep
    {
        readonly SmokeRunner r;
        public WalkToGapStep(SmokeRunner runner) => r = runner;
        public string Name => "WalkToGap";

        public IEnumerator RunSmokeStep() =>
            r.WalkTo(new Vector2(0f, -4.4f), new Vector2(0f, -5.0f), new Vector2(-1.0f, -8.0f));
    }

    /// <summary>5: wait for Pluto to bridge the gap (move 0.4 s + stretch 0.8 s).</summary>
    public class CircuitStep : ISmokeStep
    {
        readonly SmokeRunner r;
        public CircuitStep(SmokeRunner runner) => r = runner;
        public string Name => "Circuit";
        public IEnumerator RunSmokeStep() => r.WaitFor(() => r.Events.CircuitClosedRaised);
    }

    /// <summary>6: through the west doorway to the stairwell centre, 3.6 m; wait for the tone.</summary>
    public class WalkToStairwellStep : ISmokeStep
    {
        readonly SmokeRunner r;
        public WalkToStairwellStep(SmokeRunner runner) => r = runner;
        public string Name => "WalkToStairwell";

        public IEnumerator RunSmokeStep()
        {
            yield return r.WalkTo(new Vector2(-3.0f, -8.5f), new Vector2(-4.5f, -8.5f));
            yield return r.WaitFor(() => r.Events.TonePlayedRaised);
        }
    }
}
