using UnityEngine;

namespace GrooveCrusaders.Architecture
{
    // The one place that changes game speed. Everything on game time slows; audio and the beat clock
    // (dspTime) do not.
    public class SlowMotion : MonoBehaviour
    {
        public static SlowMotion Instance { get; private set; }

        [Tooltip("Multiplies every slow-motion duration. 0 turns the effect off.")]
        [SerializeField] float durationMultiplier = 1f;

        float baseFixedDelta, remaining;
        bool slowed;

        void Awake()
        {
            Instance = this;
            baseFixedDelta = Time.fixedDeltaTime;
        }

        // `seconds` is real time. A new request restarts the countdown.
        public void Play(float seconds, float scale)
        {
            seconds *= durationMultiplier;
            if (seconds <= 0f) return;

            remaining = seconds;
            slowed = true;
            Time.timeScale = scale;
            Time.fixedDeltaTime = baseFixedDelta * scale; // keeps physics as smooth as at full speed
        }

        void Update()
        {
            if (!slowed) return;

            remaining -= Time.unscaledDeltaTime;
            if (remaining <= 0f) Restore();
        }

        void OnDisable()
        {
            if (slowed) Restore();
        }

        void Restore()
        {
            slowed = false;
            Time.timeScale = 1f;
            Time.fixedDeltaTime = baseFixedDelta;
        }
    }
}
