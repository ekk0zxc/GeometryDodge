using UnityEngine;

namespace GeometryDodge
{
    /// <summary>
    /// Generates retro sound effects and a looping chiptune in code,
    /// so the game needs no audio files. To use your own sounds instead,
    /// see AudioManager.
    /// </summary>
    public static class SoundSynth
    {
        const int SfxRate = 44100;
        const int MusicRate = 22050;

        enum Wave { Square, Triangle, Sine, Noise }

        static readonly System.Random noise = new System.Random(1234);

        static float Oscillator(Wave wave, double phase)
        {
            float p = (float)(phase - System.Math.Floor(phase));
            switch (wave)
            {
                case Wave.Square: return p < 0.5f ? 1f : -1f;
                case Wave.Triangle: return 4f * Mathf.Abs(p - 0.5f) - 1f;
                case Wave.Sine: return Mathf.Sin(p * 2f * Mathf.PI);
                default: return (float)(noise.NextDouble() * 2.0 - 1.0);
            }
        }

        /// <summary>Adds one note (with a frequency slide and a soft envelope) into a buffer.</summary>
        static void AddTone(float[] buffer, int rate, float start, float duration, float freqStart, float freqEnd,
                            Wave wave, float volume, float attack = 0.005f, float release = 0.04f)
        {
            int first = (int)(start * rate);
            int count = (int)(duration * rate);
            double phase = 0.0;
            for (int i = 0; i < count; i++)
            {
                int index = first + i;
                if (index >= buffer.Length) break;
                float t = i / (float)rate;
                float freq = Mathf.Lerp(freqStart, freqEnd, t / duration);
                phase += freq / rate;
                float envelope = Mathf.Min(1f, t / attack) * Mathf.Clamp01((duration - t) / release);
                buffer[index] += Oscillator(wave, phase) * volume * envelope;
            }
        }

        static AudioClip MakeClip(string name, float[] data, int rate)
        {
            for (int i = 0; i < data.Length; i++) data[i] = Mathf.Clamp(data[i], -1f, 1f);
            AudioClip clip = AudioClip.Create(name, data.Length, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static float[] Buffer(float seconds, int rate) { return new float[(int)(seconds * rate)]; }

        public static AudioClip Coin()
        {
            float[] b = Buffer(0.3f, SfxRate);
            AddTone(b, SfxRate, 0f, 0.07f, 988f, 988f, Wave.Square, 0.22f);
            AddTone(b, SfxRate, 0.07f, 0.22f, 1319f, 1319f, Wave.Square, 0.22f, 0.003f, 0.2f);
            return MakeClip("Coin", b, SfxRate);
        }

        public static AudioClip Death()
        {
            float[] b = Buffer(0.45f, SfxRate);
            AddTone(b, SfxRate, 0f, 0.4f, 420f, 60f, Wave.Square, 0.25f, 0.003f, 0.25f);
            AddTone(b, SfxRate, 0f, 0.2f, 0f, 0f, Wave.Noise, 0.18f, 0.002f, 0.18f);
            return MakeClip("Death", b, SfxRate);
        }

        public static AudioClip LevelComplete()
        {
            float[] b = Buffer(0.95f, SfxRate);
            float[] notes = { 523.25f, 659.25f, 783.99f, 1046.5f };
            for (int i = 0; i < notes.Length; i++)
            {
                bool last = i == notes.Length - 1;
                float duration = last ? 0.5f : 0.12f;
                AddTone(b, SfxRate, i * 0.11f, duration, notes[i], notes[i], Wave.Square, 0.16f, 0.004f, last ? 0.4f : 0.04f);
                AddTone(b, SfxRate, i * 0.11f, duration, notes[i] / 2f, notes[i] / 2f, Wave.Triangle, 0.25f, 0.004f, last ? 0.4f : 0.04f);
            }
            return MakeClip("LevelComplete", b, SfxRate);
        }

        public static AudioClip Checkpoint()
        {
            float[] b = Buffer(0.4f, SfxRate);
            AddTone(b, SfxRate, 0f, 0.09f, 784f, 784f, Wave.Triangle, 0.4f);
            AddTone(b, SfxRate, 0.09f, 0.28f, 1175f, 1175f, Wave.Triangle, 0.4f, 0.003f, 0.25f);
            return MakeClip("Checkpoint", b, SfxRate);
        }

        public static AudioClip Click()
        {
            float[] b = Buffer(0.06f, SfxRate);
            AddTone(b, SfxRate, 0f, 0.05f, 1500f, 900f, Wave.Triangle, 0.35f, 0.002f, 0.04f);
            return MakeClip("Click", b, SfxRate);
        }

        /// <summary>A short, calm looping tune: Am - F - C - G, played twice.</summary>
        public static AudioClip Music()
        {
            const float bpm = 126f;
            float beat = 60f / bpm;
            float eighth = beat / 2f;
            const int bars = 8;
            float[] b = Buffer(bars * 4 * beat, MusicRate);

            float[] bass = { 110f, 87.31f, 130.81f, 98f };
            float[][] chords =
            {
                new[] { 440f, 523.25f, 659.25f },
                new[] { 349.23f, 440f, 523.25f },
                new[] { 392f, 523.25f, 659.25f },
                new[] { 392f, 493.88f, 587.33f },
            };
            int[] patternA = { 0, 1, 2, 1, 0, 1, 2, 1 };
            int[] patternB = { 0, 2, 1, 2, 0, 2, 1, 2 };

            for (int bar = 0; bar < bars; bar++)
            {
                int chord = bar % 4;
                float barStart = bar * 4 * beat;

                // Bass on every beat
                for (int k = 0; k < 4; k++)
                    AddTone(b, MusicRate, barStart + k * beat, beat * 0.85f, bass[chord], bass[chord], Wave.Triangle, 0.32f, 0.005f, 0.08f);

                // Arpeggio on eighth notes (second half goes up an octave on the last notes)
                int[] pattern = bar < 4 ? patternA : patternB;
                for (int k = 0; k < 8; k++)
                {
                    float f = chords[chord][pattern[k]];
                    if (bar >= 4 && k >= 6) f *= 2f;
                    AddTone(b, MusicRate, barStart + k * eighth, eighth * 0.8f, f, f, Wave.Square, 0.055f, 0.004f, 0.06f);
                }

                // Soft hi-hat on off-beats
                for (int k = 0; k < 4; k++)
                    AddTone(b, MusicRate, barStart + k * beat + eighth, 0.03f, 0f, 0f, Wave.Noise, 0.04f, 0.001f, 0.025f);
            }
            return MakeClip("Music", b, MusicRate);
        }
    }
}
