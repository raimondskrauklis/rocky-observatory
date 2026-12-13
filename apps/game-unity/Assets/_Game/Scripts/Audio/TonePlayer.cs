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

        AudioSource source;
        AudioClip clip;          // reused while freq/dur/rate/ramp are unchanged
        float clipFreq, clipDur, clipRamp;
        int clipRate;

        void Awake() => source = GetComponent<AudioSource>();

        void OnEnable()
        {
            if (events != null) events.StairLightsOn += OnStairLightsOn;
        }

        void OnDisable()
        {
            if (events != null) events.StairLightsOn -= OnStairLightsOn;
        }

        void OnDestroy()
        {
            if (clip == null) return;
            if (source != null && source.isPlaying) source.Stop();   // never pull a clip out from under the source
            Destroy(clip);
        }

        void OnStairLightsOn() => PlayTone(frequency, duration);

        public void PlayTone(float freq, float dur)
        {
            if (events != null) events.RaiseTonePlayed();
            // Guard first: at WebGL exception level "explicitly thrown only", a native audio failure
            // may not reach the catch below, so skip audio when there is nothing to play into.
            if (source == null) source = GetComponent<AudioSource>();   // EditMode tests call PlayTone without Awake
            if (source == null || !source.isActiveAndEnabled || freq <= 0f || dur <= 0f) return;
            try
            {
                int rate = AudioSettings.outputSampleRate > 0 ? AudioSettings.outputSampleRate : 48000;
                if (clip == null || clipFreq != freq || clipDur != dur || clipRate != rate || clipRamp != ramp)
                {
                    var samples = BuildSamples(freq, dur, rate, ramp);
                    if (samples.Length == 0) return;
                    var fresh = AudioClip.Create("Tone", samples.Length, 1, rate, false);
                    if (fresh == null) { Debug.LogWarning("[tone] could not create clip"); return; }
                    fresh.SetData(samples, 0);
                    if (clip != null) Destroy(clip, clipDur + 2f); // margin: an earlier one-shot may still play
                    clip = fresh;
                    clipFreq = freq; clipDur = dur; clipRate = rate; clipRamp = ramp;
                }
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
