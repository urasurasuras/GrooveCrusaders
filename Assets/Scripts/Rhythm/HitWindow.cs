using UnityEngine;

namespace GrooveCrusaders.Rhythm
{
    public enum HitTiming { OffBeat, OnBeat }

    // Judges whether an input made right now lands on the beat.
    public class HitWindow : MonoBehaviour
    {
        [SerializeField] BeatTracker tracker;
        [Tooltip("Seconds either side of a beat that count as on-beat.")]
        [SerializeField] float window = 0.1f;
        [Tooltip("Seconds subtracted from input time to compensate for audio and input latency.")]
        [SerializeField] float latencyOffset;

        // `beatDspTime` is when the beat being aimed at plays; it may be slightly before or after now.
        public HitTiming Classify(out double beatDspTime)
        {
            beatDspTime = 0;
            if (!tracker) return HitTiming.OffBeat;

            double inputTime = tracker.SongTime - latencyOffset;
            beatDspTime = tracker.NearestBeatDspTime(inputTime);
            return tracker.IsOnBeat(inputTime, window) ? HitTiming.OnBeat : HitTiming.OffBeat;
        }
    }
}
