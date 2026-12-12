using NUnit.Framework;
using UnityEngine;

namespace Observatory.Greybox.Tests
{
    /// <summary>The tone samples: 440 Hz, 0.5 s, 48 kHz, 20 ms ramps. No audio device needed.</summary>
    public class ToneTests
    {
        const int Rate = 48000;
        float[] samples;

        [SetUp]
        public void Build() => samples = TonePlayer.BuildSamples(440f, 0.5f, Rate, 0.02f);

        [Test]
        public void LengthMatchesDuration() => Assert.That(samples.Length, Is.EqualTo(Rate / 2));

        [Test]
        public void NeverClips()
        {
            foreach (var s in samples) Assert.That(Mathf.Abs(s), Is.LessThanOrEqualTo(1f));
        }

        [Test]
        public void StartsAndEndsSilent()
        {
            Assert.That(Mathf.Abs(samples[0]), Is.LessThanOrEqualTo(0.01f));
            Assert.That(Mathf.Abs(samples[samples.Length - 1]), Is.LessThanOrEqualTo(0.01f));
        }

        [Test]
        public void SteadyMiddleIs440Hz()
        {
            int from = (int)(0.05f * Rate), to = (int)(0.45f * Rate);
            int crossings = 0;
            for (int i = from + 1; i < to; i++)
                if ((samples[i - 1] < 0) != (samples[i] < 0)) crossings++;
            float hz = crossings / 2f / ((to - from) / (float)Rate);
            Assert.That(hz, Is.EqualTo(440f).Within(440f * 0.01f));
        }
    }
}
