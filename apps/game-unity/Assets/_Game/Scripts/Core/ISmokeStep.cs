using System.Collections;

namespace Observatory.Greybox
{
    /// <summary>One step of the ?smoke=1 run. SmokeRunner times each step out.</summary>
    public interface ISmokeStep
    {
        string Name { get; }
        IEnumerator RunSmokeStep();
    }
}
