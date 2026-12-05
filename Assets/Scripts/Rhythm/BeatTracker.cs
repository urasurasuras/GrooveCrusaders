using System;
using UnityEngine;

namespace GrooveCrusaders.Rhythm
{
    // The game's beat clock. Everything is derived from AudioSettings.dspTime, never Time.deltaTime,
    // so it cannot drift from the audio and is unaffected by Time.timeScale.
    [RequireComponent(typeof(AudioSource))]
    public class BeatTracker : MonoBehaviour
    {
        const double ScheduleDelay = 0.2; // seconds of lead so PlayScheduled starts exactly on time

        [SerializeField] float bpm = 120f;
        [Tooltip("Seconds into the audio where the first beat falls.")]
        [SerializeField] float startOffset;

        double dspStart;
        bool running;

        // Index of the current beat, starting at 0. -1 until the first beat.
        public int BeatIndex { get; private set; } = -1;

        // 0 on a beat, approaching 1 just before the next one.
        public float BeatProgress => running ? (float)Fraction(BeatPosition) : 0f;

        public double SecondsPerBeat => 60.0 / bpm;

        public double TimeToNextBeat => (1.0 - Fraction(BeatPosition)) * SecondsPerBeat;

        public event Action<int> OnBeat;

        // Seconds since the first beat (negative before it).
        public double SongTime => AudioSettings.dspTime - dspStart - startOffset;

        double BeatPosition => SongTime / SecondsPerBeat;

        // AudioSettings.dspTime of the beat closest to the given SongTime, for scheduling sounds onto it.
        public double NearestBeatDspTime(double songTime) => dspStart + startOffset + NearestBeat(songTime);

        double NearestBeat(double songTime) => Math.Round(songTime / SecondsPerBeat) * SecondsPerBeat;

        // True if the given SongTime is within `window` seconds of a beat, early or late.
        public bool IsOnBeat(double songTime, double window)
        {
            if (!running || songTime < -window) return false;

            return Math.Abs(songTime - NearestBeat(songTime)) <= window;
        }

        void Start()
        {
            var source = GetComponent<AudioSource>();
            if (!source.clip)
            {
                source.clip = CreatePlaceholderClickTrack(bpm);
                source.loop = true;
                startOffset = 0f; // the generated clip starts on its first beat
            }

            dspStart = AudioSettings.dspTime + ScheduleDelay;
            source.PlayScheduled(dspStart);
            running = true;
        }

        void Update()
        {
            if (!running || SongTime < 0) return;

            // Fires every beat exactly once, even if a long frame skipped past more than one.
            int current = (int)Math.Floor(BeatPosition);
            while (BeatIndex < current)
            {
                BeatIndex++;
                OnBeat?.Invoke(BeatIndex);
            }
        }

        void OnValidate()
        {
            bpm = Mathf.Max(1f, bpm);
        }

        static double Fraction(double value) => value - Math.Floor(value);

        // PLACEHOLDER audio: a one-bar loop of sine blips, higher on the downbeat.
        // Used only while the AudioSource has no clip.
        static AudioClip CreatePlaceholderClickTrack(float bpm)
        {
            const int beatsPerBar = 4;
            const float blipSeconds = 0.05f;

            int rate = AudioSettings.outputSampleRate;
            int barSamples = Mathf.RoundToInt(rate * beatsPerBar * 60f / bpm);
            var data = new float[barSamples];

            for (int beat = 0; beat < beatsPerBar; beat++)
            {
                int start = barSamples * beat / beatsPerBar;
                int length = Mathf.Min((int)(rate * blipSeconds), barSamples - start);
                float frequency = beat == 0 ? 1320f : 880f;

                for (int i = 0; i < length; i++)
                {
                    float fade = 1f - (float)i / length;
                    data[start + i] = Mathf.Sin(2f * Mathf.PI * frequency * i / rate) * fade * 0.5f;
                }
            }

            var clip = AudioClip.Create("PLACEHOLDER_ClickTrack", barSamples, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
