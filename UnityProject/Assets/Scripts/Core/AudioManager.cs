using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SchoolEscape
{
    /// <summary>完全程序化生成的所有音效与环境声，无需任何音频文件。</summary>
    public class AudioManager : MonoBehaviour
    {
        private AudioSource sfx;
        private AudioSource ambience;
        private readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();
        public float masterSfx = 0.85f;
        public float ambienceVolume = 0.22f;

        public void Init()
        {
            sfx = gameObject.AddComponent<AudioSource>();
            sfx.playOnAwake = false;
            sfx.spatialBlend = 0f;
            sfx.volume = masterSfx;

            ambience = gameObject.AddComponent<AudioSource>();
            ambience.playOnAwake = false;
            ambience.loop = true;
            ambience.spatialBlend = 0f;
            ambience.volume = ambienceVolume;
            ambience.clip = BuildAmbience();
            ambience.Play();
        }

        public void PlayUiClick()
        {
            PlayClip(MakeTone("ui", 880f, 0.045f, 0.22f), 0.5f);
        }

        public void PlayError()
        {
            PlayClip(MakeError(), 0.55f);
        }

        public void PlayDoor()
        {
            PlayClip(MakeDoor(), 0.7f);
        }

        public void PlayFootstep(float volume)
        {
            PlayClip(MakeFootstep(), 0.25f * Mathf.Clamp01(volume));
        }

        public void PlayKey(int index)
        {
            float f = 420f + (index % 12) * 38f;
            PlayClip(MakeTone("key" + (index % 12), f, 0.07f, 0.26f), 0.5f);
        }

        /// <summary>西蒙灯：0 红 1 黄 2 绿 3 蓝。</summary>
        public void PlaySimon(int color)
        {
            float[] freqs = { 329.63f, 392f, 493.88f, 587.33f };
            PlayClip(MakeTone("simon" + color, freqs[Mathf.Clamp(color, 0, 3)], 0.32f, 0.32f), 0.55f);
        }

        public void PlaySolveChime(Vector3 pos)
        {
            StartCoroutine(ChimeRoutine());
        }

        public void PlayVictory()
        {
            StartCoroutine(VictoryRoutine());
        }

        private IEnumerator ChimeRoutine()
        {
            float[] notes = { 523.25f, 659.25f, 783.99f, 1046.5f };
            for (int i = 0; i < notes.Length; i++)
            {
                PlayClip(MakeTone("chime" + i, notes[i], 0.28f, 0.3f), 0.55f);
                yield return new WaitForSeconds(0.085f);
            }
        }

        private IEnumerator VictoryRoutine()
        {
            float[] notes = { 523.25f, 659.25f, 783.99f, 1046.5f, 783.99f, 1046.5f, 1318.5f };
            float[] delays = { 0.0f, 0.12f, 0.24f, 0.36f, 0.52f, 0.64f, 0.78f };
            for (int i = 0; i < notes.Length; i++)
            {
                PlayClip(MakeTone("vic" + i, notes[i], 0.5f, 0.3f), 0.6f);
                yield return new WaitForSeconds(delays[i]);
            }
        }

        private void PlayClip(AudioClip clip, float volume)
        {
            if (clip == null || sfx == null) return;
            sfx.PlayOneShot(clip, Mathf.Clamp01(volume * masterSfx));
        }

        private AudioClip MakeTone(string key, float freq, float duration, float volume)
        {
            string k = key + "_" + freq.ToString("F1") + "_" + duration.ToString("F2");
            AudioClip cached;
            if (cache.TryGetValue(k, out cached)) return cached;

            int rate = 44100;
            int count = Mathf.Max(1, Mathf.RoundToInt(rate * duration));
            var data = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)rate;
                float env = Mathf.Exp(-t * 6f / Mathf.Max(0.04f, duration)) * Mathf.Min(1f, t / 0.004f);
                float s = Mathf.Sin(2f * Mathf.PI * freq * t) * 0.7f
                          + Mathf.Sin(2f * Mathf.PI * freq * 2f * t) * 0.22f
                          + Mathf.Sin(2f * Mathf.PI * freq * 3f * t) * 0.08f;
                data[i] = s * env * volume;
            }
            var clip = AudioClip.Create("SE_" + k, count, 1, rate, false);
            clip.SetData(data, 0);
            cache[k] = clip;
            return clip;
        }

        private AudioClip MakeError()
        {
            AudioClip cached;
            if (cache.TryGetValue("error", out cached)) return cached;
            int rate = 44100;
            int count = (int)(rate * 0.32f);
            var data = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)rate;
                float env = Mathf.Exp(-t * 6f) * Mathf.Min(1f, t / 0.01f);
                float s = Mathf.Sign(Mathf.Sin(2f * Mathf.PI * 130f * t)) * 0.4f
                          + Mathf.Sin(2f * Mathf.PI * 98f * t) * 0.5f;
                data[i] = s * env * 0.22f;
            }
            var clip = AudioClip.Create("SE_error", count, 1, rate, false);
            clip.SetData(data, 0);
            cache["error"] = clip;
            return clip;
        }

        private AudioClip MakeDoor()
        {
            AudioClip cached;
            if (cache.TryGetValue("door", out cached)) return cached;
            int rate = 44100;
            int count = (int)(rate * 0.9f);
            var data = new float[count];
            var rnd = new System.Random(1234);
            float filtered = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)rate;
                float noise = (float)(rnd.NextDouble() * 2.0 - 1.0);
                filtered = Mathf.Lerp(filtered, noise, 0.06f + 0.18f * Mathf.Exp(-t * 4f));
                float creak = Mathf.Sin(2f * Mathf.PI * (120f + 60f * Mathf.Sin(t * 9f)) * t) * 0.16f * Mathf.Exp(-t * 2.5f);
                float thump = Mathf.Sin(2f * Mathf.PI * 62f * t) * 0.5f * Mathf.Exp(-t * 14f);
                float env = Mathf.Min(1f, t / 0.03f) * Mathf.Clamp01((0.9f - t) / 0.2f);
                data[i] = (filtered * 0.42f + creak + thump) * env * 0.5f;
            }
            var clip = AudioClip.Create("SE_door", count, 1, rate, false);
            clip.SetData(data, 0);
            cache["door"] = clip;
            return clip;
        }

        private AudioClip MakeFootstep()
        {
            AudioClip cached;
            if (cache.TryGetValue("step", out cached)) return cached;
            int rate = 44100;
            int count = (int)(rate * 0.11f);
            var data = new float[count];
            var rnd = new System.Random(4321);
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)rate;
                float env = Mathf.Exp(-t * 42f);
                float noise = (float)(rnd.NextDouble() * 2.0 - 1.0);
                data[i] = (noise * 0.12f + Mathf.Sin(2f * Mathf.PI * 78f * t) * 0.5f) * env * 0.18f;
            }
            var clip = AudioClip.Create("SE_step", count, 1, rate, false);
            clip.SetData(data, 0);
            cache["step"] = clip;
            return clip;
        }

        private AudioClip BuildAmbience()
        {
            int rate = 22050;
            int seconds = 8;
            int count = rate * seconds;
            var data = new float[count];
            var rnd = new System.Random(2026);
            float low = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)rate;
                float noise = (float)(rnd.NextDouble() * 2.0 - 1.0);
                low = Mathf.Lerp(low, noise, 0.008f);
                // 用整数周期保证 8 秒循环无爆音
                float drone = Mathf.Sin(2f * Mathf.PI * 55f * t) * 0.18f
                              + Mathf.Sin(2f * Mathf.PI * 82.5f * t) * 0.10f
                              + Mathf.Sin(2f * Mathf.PI * 110f * t + Mathf.Sin(2f * Mathf.PI * 0.25f * t) * 0.4f) * 0.05f;
                float air = low * 0.45f + noise * 0.012f;
                float slow = 0.65f + 0.35f * Mathf.Sin(2f * Mathf.PI * 0.125f * t);
                data[i] = Mathf.Clamp((drone + air) * slow, -0.8f, 0.8f) * 0.5f;
            }
            var clip = AudioClip.Create("SE_ambience", count, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
