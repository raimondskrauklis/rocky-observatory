using System.Collections;

namespace Observatory.Greybox
{
    /// <summary>
    /// One step of the ?smoke=1 run. SmokeRunner times each step out.
    /// RunSmokeStep may yield only null (one frame) or a nested IEnumerator (e.g. WaitFor(...)).
    /// WaitForSeconds and other YieldInstructions are NOT honoured: the runner treats them as one
    /// frame and logs an error (failing the PlayMode smoke test), so the 5 s step timeout always ticks.
    /// </summary>
    public interface ISmokeStep
    {
        string Name { get; }
        IEnumerator RunSmokeStep();
    }
}
