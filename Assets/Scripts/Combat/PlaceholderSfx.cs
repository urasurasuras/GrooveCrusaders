using UnityEngine;

namespace GrooveCrusaders.Combat
{
    // PLACEHOLDER audio generated in code until real sound files exist.
    public static class PlaceholderSfx
    {
        // A short run of notes, one after another.
        public static AudioClip Create(string name, float noteSeconds, params float[] frequencies)
        {
            int rate = AudioSettings.outputSampleRate;
            int noteSamples = Mathf.Max(1, Mathf.RoundToInt(rate * noteSeconds));
            var data = new float[noteSamples * frequencies.Length];

            for (int n = 0; n < frequencies.Length; n++)
            {
                for (int i = 0; i < noteSamples; i++)
                {
                    float fade = 1f - (float)i / noteSamples;
                    // Square-ish wave: harsher than the metronome's sine blips, so hits stand out.
                    float wave = Mathf.Clamp(Mathf.Sin(2f * Mathf.PI * frequencies[n] * i / rate) * 3f, -1f, 1f);
                    data[n * noteSamples + i] = wave * fade * 0.25f;
                }
            }

            var clip = AudioClip.Create("PLACEHOLDER_" + name, data.Length, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
