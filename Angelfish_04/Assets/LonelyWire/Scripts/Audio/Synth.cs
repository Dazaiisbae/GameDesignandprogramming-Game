using System;
using UnityEngine;

// Makes every sound in the game from math, so the project needs no audio files.
// If you'd rather use real recordings, drag them onto the AudioManager in the
// Inspector and these are skipped.
namespace LonelyWire
{
    public static class Synth
    {
        const int Rate = 22050;
        static readonly System.Random rng = new System.Random(7);
        static float Noise() => (float)(rng.NextDouble() * 2 - 1);
        static float Sin(float f, float t) => Mathf.Sin(2 * Mathf.PI * f * t);
        static float Tri(float x) { x -= Mathf.Floor(x + .5f); return 4 * Mathf.Abs(x) - 1; }
        static float Square(float f, float t) => Sin(f, t) >= 0 ? 1 : -1;
        static float Midi(int n) => 440f * Mathf.Pow(2f, (n - 69) / 12f);

        public static AudioClip Make(string name, float seconds, Func<float, float> wave)
        {
            int n = Mathf.CeilToInt(seconds * Rate);
            var data = new float[n];
            for (int i = 0; i < n; i++) data[i] = Mathf.Clamp(wave(i / (float)Rate), -1f, 1f);
            var clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        // Noise that's been smoothed so it sounds softer (wind, breath, rain).
        static Func<float, float> SoftNoise(float smooth)
        {
            float y = 0;
            return t => { y += (Noise() - y) * smooth; return y; };
        }

        public static AudioClip Hum() => Make("hum", 2f, t => .25f * Sin(60, t) + .12f * Sin(120, t) + .02f * Noise());

        public static AudioClip Chime() => Make("chime", .6f, t =>
            .3f * Sin(988, t) * Mathf.Exp(-t * 9) + (t > .12f ? .26f * Sin(1319, t) * Mathf.Exp(-(t - .12f) * 6) : 0));

        public static AudioClip Click() => Make("click", .04f, t => .3f * Square(1800, t) * (1 - t / .04f));

        public static AudioClip Send() => Make("send", .1f, t => .35f * Tri(660 * t) * Mathf.Exp(-t * 30));

        public static AudioClip Glitch()
        {
            var freqs = new float[8];
            for (int i = 0; i < freqs.Length; i++) freqs[i] = 200 + (float)rng.NextDouble() * 1800;
            return Make("glitch", .4f, t => .18f * Square(freqs[Mathf.Min(7, (int)(t / .05f))], t));
        }

        public static AudioClip Thump() => Make("thump", .6f, t =>
            .8f * Mathf.Sin(2 * Mathf.PI * (70 * t - 30 * t * t)) * Mathf.Exp(-t * 7) + .25f * Noise() * Mathf.Exp(-t * 30));

        public static AudioClip Knock() => Make("knock", 1.2f, t =>
        {
            float v = 0;
            foreach (var h in new[] { 0f, .35f, .7f })
                if (t > h) { float k = t - h; v += .7f * Sin(75, k) * Mathf.Exp(-k * 18) + .25f * Noise() * Mathf.Exp(-k * 45); }
            return v;
        });

        public static AudioClip Creak() => Make("creak", 1.3f, t =>
            .12f * Tri((220 - 30 * t) * t + .4f * Mathf.Sin(t * 30)) * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / 1.3f)));

        public static AudioClip Breath()
        {
            var n = SoftNoise(.05f);
            return Make("breath", 4f, t => 2.2f * n(t) * Mathf.Pow(Mathf.Sin(Mathf.PI * ((t % 2f) / 2f)), 2));
        }

        public static AudioClip Rain()
        {
            var n = SoftNoise(.5f);
            return Make("rain", 7f, t => .35f * n(t) * Mathf.Clamp01(t) * Mathf.Clamp01(7 - t) + (rng.NextDouble() < .0008 ? .4f : 0));
        }

        public static AudioClip Buzz() => Make("buzz", .7f, t => (t % .4f) < .25f ? .15f * Square(120, t) : 0);

        public static AudioClip Dialup() => Make("dialup", 3.2f, t =>
        {
            if (t < .32f) return .15f * Square(1270, t);
            if (t < .64f) return .15f * Square(2100, t);
            if (t < .9f) return .15f * Square(980, t);
            if (t < 1.3f) return .15f * Square(1650, t);
            if (t < 2.6f) return .2f * Noise() * Sin(2400, t);
            return .12f * Sin(2250, t);
        });

        public static AudioClip Boot() => Make("boot", 2.2f, t =>
        {
            float v = 0; int[] notes = { 72, 76, 79, 84 };
            for (int i = 0; i < notes.Length; i++) { float s = i * .18f; if (t > s) v += .14f * Sin(Midi(notes[i]), t) * Mathf.Exp(-(t - s) * 2); }
            return v;
        });

        // The three albums. Velvet Static's "Hollow Radio" skips, like on everyone's copy.
        public static AudioClip Album(int index)
        {
            int[][] songs =
            {
                new[] { 57, 60, 64, 69, 67, 64, 62, 60, 57, 60, 64, 71, 69, 67, 64, 62 },
                new[] { 64, 67, 71, 76, 74, 71, 69, 67, 64, 67, 71, 79, 76, 74, 71, 69 },
                new[] { 50, 53, 57, 60, 58, 57, 53, 55 }
            };
            float[] noteLength = { .42f, .32f, .6f };
            var notes = songs[index]; float nd = noteLength[index]; bool soft = index == 2;
            return Make("album" + index, notes.Length * nd * 2, t =>
            {
                int step = (int)(t / nd);
                if (index == 0 && step == 22) step = 19;               // the skip
                int idx = step % notes.Length; float k = t - step * nd; if (k < 0) k = 0;
                float f = Midi(notes[idx]);
                float v = .22f * (soft ? Sin(f, t) : Tri(f * t)) * Mathf.Exp(-k * (soft ? 2f : 4f)) * Mathf.Min(1f, k / .01f);
                if (idx % 4 == 0) v += .14f * Sin(f * .5f, t) * Mathf.Exp(-k * 1.5f);
                return v;
            });
        }
    }
}
