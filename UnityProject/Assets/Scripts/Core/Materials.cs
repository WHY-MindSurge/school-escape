using System.Collections.Generic;
using UnityEngine;

namespace SchoolEscape
{
    /// <summary>运行时材质库：所有材质都来自 Resources 下的自定义 Shader，保证打包后不丢。</summary>
    public static class MatBank
    {
        public static Shader LitShader;
        public static Shader GlowShader;
        public static Shader SkyShader;
        private static readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();
        private static bool initialized;

        public static void Init()
        {
            if (initialized) return;
            initialized = true;
            LitShader = Resources.Load<Shader>("SchoolEscape/Shaders/SchoolLit");
            if (LitShader == null) LitShader = Shader.Find("SchoolEscape/Lit");
            GlowShader = Resources.Load<Shader>("SchoolEscape/Shaders/SchoolGlow");
            if (GlowShader == null) GlowShader = Shader.Find("SchoolEscape/Glow");
            SkyShader = Resources.Load<Shader>("SchoolEscape/Shaders/SchoolSky");
            if (SkyShader == null) SkyShader = Shader.Find("SchoolEscape/Sky");
        }

        public static Material NewLit(Color color, float smoothness = 0.25f, float metallic = 0f, Color? emission = null, Texture2D tex = null, Vector2? tiling = null, string name = "Lit")
        {
            Init();
            var m = new Material(LitShader);
            m.name = name;
            m.SetColor("_Color", color);
            m.SetFloat("_Glossiness", smoothness);
            m.SetFloat("_Metallic", metallic);
            m.SetColor("_EmissionColor", emission ?? Color.black);
            if (tex != null) { m.mainTexture = tex; m.mainTextureScale = tiling ?? Vector2.one; }
            return m;
        }

        public static Material Lit(string key, Color color, float smoothness = 0.25f, float metallic = 0f, Color? emission = null, Texture2D tex = null, Vector2? tiling = null)
        {
            Material m;
            if (cache.TryGetValue(key, out m) && m != null) return m;
            m = NewLit(color, smoothness, metallic, emission, tex, tiling, key);
            cache[key] = m;
            return m;
        }

        public static Material NewGlow(Color color, bool additive = true, string name = "Glow")
        {
            Init();
            var m = new Material(GlowShader);
            m.name = name;
            m.SetColor("_Color", color);
            m.SetFloat("_SrcBlend", additive ? (float)UnityEngine.Rendering.BlendMode.SrcAlpha : (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", additive ? (float)UnityEngine.Rendering.BlendMode.One : (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            return m;
        }

        public static Material Glow(string key, Color color, bool additive = true)
        {
            Material m;
            if (cache.TryGetValue(key, out m) && m != null) return m;
            m = NewGlow(color, additive, key);
            cache[key] = m;
            return m;
        }

        // ---------- 程序化纹理 ----------

        public static Texture2D MakeTiles(Color baseColor, Color grout, int seed)
        {
            int size = 128;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
            tex.name = "SE_Tiles";
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Bilinear;
            var rnd = new System.Random(seed);
            var px = new Color[size * size];
            int cell = 32;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int cx = x / cell, cy = y / cell;
                    bool line = (x % cell) < 2 || (y % cell) < 2;
                    float n = (float)rnd.NextDouble();
                    float v = 0.94f + ((cx * 7 + cy * 13 + seed) % 5) * 0.018f + (n - 0.5f) * 0.05f;
                    Color c = line ? grout : baseColor * v;
                    c.a = 1f;
                    px[y * size + x] = c;
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            return tex;
        }

        public static Texture2D MakePlanks(Color baseColor, Color seam, int seed)
        {
            int size = 128;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
            tex.name = "SE_Planks";
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Bilinear;
            var rnd = new System.Random(seed);
            var px = new Color[size * size];
            int row = 32;
            float[] offsets = { 0.15f, 0.55f, 0.32f, 0.78f };
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int r = y / row;
                    bool seamH = (y % row) < 2;
                    int shift = (int)(offsets[r % 4] * row * 2f);
                    bool seamV = ((x + shift) % (row * 2)) < 2;
                    float grain = (float)rnd.NextDouble();
                    float wave = Mathf.Sin((x * 0.22f + y * 0.07f) + seed) * 0.03f;
                    float v = 0.93f + grain * 0.08f + wave + (r % 3) * 0.018f;
                    Color c = (seamH || seamV) ? seam : baseColor * v;
                    c.a = 1f;
                    px[y * size + x] = c;
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            return tex;
        }

        public static Texture2D MakeNoise(Color baseColor, float variation, int seed)
        {
            int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
            tex.name = "SE_Noise";
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Bilinear;
            var rnd = new System.Random(seed);
            var px = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float v = 1f + ((float)rnd.NextDouble() - 0.5f) * variation;
                    Color c = baseColor * v; c.a = 1f;
                    px[y * size + x] = c;
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            return tex;
        }

        public static Texture2D MakeChalkboard()
        {
            int w = 128, h = 64;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
            tex.name = "SE_Chalk";
            tex.wrapMode = TextureWrapMode.Clamp;
            var rnd = new System.Random(77);
            var px = new Color[w * h];
            Color baseC = GameUtil.Hex("1B3A32");
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float v = 1f + ((float)rnd.NextDouble() - 0.5f) * 0.18f;
                    float streak = Mathf.Sin(x * 0.3f + y * 0.12f) * 0.03f;
                    Color c = baseC * (v + streak);
                    // 没擦干净的粉笔灰
                    if (rnd.NextDouble() < 0.012) c = Color.Lerp(c, Color.white, 0.16f);
                    c.a = 1f;
                    px[y * w + x] = c;
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            return tex;
        }

        public static Texture2D MakeScreen()
        {
            int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
            tex.name = "SE_Screen";
            tex.wrapMode = TextureWrapMode.Clamp;
            var px = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool line = (x % 8 == 0) || (y % 8 == 0);
                    float scan = (y % 3 == 0) ? 0.7f : 1f;
                    Color c = line ? GameUtil.Hex("1B4C6B") : GameUtil.Hex("081826");
                    px[y * size + x] = c * scan;
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            return tex;
        }

        public static Texture2D MakeStarMap()
        {
            int size = 128;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
            tex.name = "SE_StarMap";
            tex.wrapMode = TextureWrapMode.Clamp;
            var rnd = new System.Random(909);
            var px = new Color[size * size];
            Color bg = GameUtil.Hex("0B1638");
            for (int i = 0; i < px.Length; i++) px[i] = bg;
            for (int s = 0; s < 90; s++)
            {
                int x = rnd.Next(size), y = rnd.Next(size);
                Color c = Color.Lerp(GameUtil.Hex("9CC8FF"), Color.white, (float)rnd.NextDouble());
                px[y * size + x] = c;
                if (rnd.NextDouble() < 0.3 && x + 1 < size) px[y * size + x + 1] = c * 0.7f;
            }
            tex.SetPixels(px);
            tex.Apply();
            tex.filterMode = FilterMode.Bilinear;
            return tex;
        }

        public static Texture2D MakeCanvas(Color baseColor, Color paintA, Color paintB, int seed)
        {
            int w = 64, h = 64;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true);
            tex.name = "SE_Canvas";
            var rnd = new System.Random(seed);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.06f + seed, y * 0.06f + seed * 0.3f);
                    Color c = Color.Lerp(baseColor, paintA, Mathf.SmoothStep(0.35f, 0.75f, n));
                    c = Color.Lerp(c, paintB, Mathf.SmoothStep(0.55f, 0.9f, Mathf.PerlinNoise(x * 0.12f + 20f, y * 0.12f + seed)));
                    c *= 0.9f + (float)rnd.NextDouble() * 0.2f;
                    c.a = 1f;
                    px[y * w + x] = c;
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            return tex;
        }
    }
}
