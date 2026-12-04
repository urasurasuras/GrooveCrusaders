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

        public HitTiming Classify()
        {
            if (!tracker) return HitTiming.OffBeat;

            return tracker.IsOnBeat(tracker.SongTime - latencyOffset, window) ? HitTiming.OnBeat : HitTiming.OffBeat;
        }
    }
}
