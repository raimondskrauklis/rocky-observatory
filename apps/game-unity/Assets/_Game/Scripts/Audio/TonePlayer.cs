using UnityEngine;

namespace Observatory.Greybox
{
    /// <summary>
    /// Plays a short sine tone when the stair lights finish. The clip is built with AudioClip.Create
    /// (WebGL does not run OnAudioFilterRead). TonePlayed is raised first so audio trouble never blocks smoke.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class TonePlayer : MonoBehaviour
    {
        [SerializeField] GameEvents events;
        [SerializeField] float frequency = 440f;
        [SerializeField] float duration = 0.5f;
        [SerializeField] float ramp = 0.02f;
        [SerializeField, Range(0f, 1f)] float volume = 0.4f;

        public GameEvents Events { get => events; set => events = value; }

        void OnEnable()
        {
            if (events != null) events.StairLightsOn += OnStairLightsOn;
        }

        void OnDisable()
        {
            if (events != null) events.StairLightsOn -= OnStairLightsOn;
        }

        void OnStairLightsOn() => PlayTone(frequency, duration);

        public void PlayTone(float freq, float dur)
        {
            if (events != null) events.RaiseTonePlayed();
            try
            {
                int rate = AudioSettings.outputSampleRate > 0 ? AudioSettings.outputSampleRate : 48000;
                var samples = BuildSamples(freq, dur, rate, ramp);
                var clip = AudioClip.Create("Tone", samples.Length, 1, rate, false);
                clip.SetData(samples, 0);
                var source = GetComponent<AudioSource>();
                source.PlayOneShot(clip, volume);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[tone] could not play: " + e.Message);
            }
        }

        /// <summary>Sine samples with a linear attack and release of <paramref name="rampSeconds"/>.</summary>
        public static float[] BuildSamples(float freq, float dur, int rate, float rampSeconds)
        {
            int n = Mathf.RoundToInt(dur * rate);
            int rampSamples = Mathf.Max(1, Mathf.RoundToInt(rampSeconds * rate));
            var samples = new float[n];
            for (int i = 0; i < n; i++)
            {
                float envelope = Mathf.Min(1f, Mathf.Min(i, n - 1 - i) / (float)rampSamples);
                samples[i] = Mathf.Sin(2f * Mathf.PI * freq * i / rate) * envelope;
            }
            return samples;
        }
    }
}
