using UnityEngine;

namespace SchoolEscape
{
    /// <summary>
    /// Built-in 渲染管线下的电影化后处理：暗角、胶片颗粒、轻微色散、对比度/饱和度调色。
    /// 不引入 Post-Processing 包，Shader 放在 Resources 下保证打包后被包含。
    /// 不同房间用 SetMood 切换气氛（冷/暖/高饱和/低饱和）。
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CinematicPostFX : MonoBehaviour
    {
        public float vignette = 0.34f;
        public float vignetteSoft = 1.35f;
        public float grain = 0.018f;
        public float saturation = 1.08f;
        public float contrast = 1.06f;
        public Color tint = new Color(1f, 0.985f, 0.96f, 1f);

        private Material mat;
        private bool failed;
        private int moodZone = -1;
        private float baseV, baseS, baseC;
        private Color baseTint;
        private float targetV, targetS, targetC;
        private Color targetTint;
        private bool hasBase;

        public void SetMood(int zone)
        {
            if (zone == moodZone) return;
            moodZone = zone;
            if (!hasBase)
            {
                baseV = vignette; baseS = saturation; baseC = contrast; baseTint = tint; hasBase = true;
            }
            targetV = baseV; targetS = baseS; targetC = baseC; targetTint = baseTint;
            switch (zone)
            {
                case 1: targetTint = new Color(1.0f, 0.94f, 0.84f, 1f); targetV = 0.46f; break;      // 教务处 暖
                case 3: targetTint = new Color(0.90f, 0.97f, 1.02f, 1f); targetS = 1.0f; targetV = 0.50f; break; // 化学实验室 冷
                case 4: targetTint = new Color(1.0f, 0.95f, 0.86f, 1f); targetS = 1.04f; targetV = 0.52f; break; // 图书馆 旧书暖光
                case 5: targetTint = new Color(0.86f, 0.95f, 1.05f, 1f); targetC = 1.12f; targetV = 0.55f; break; // 计算机房 冷蓝
                case 6: targetTint = new Color(1.0f, 0.98f, 0.94f, 1f); targetV = 0.32f; targetS = 1.12f; break; // 体育馆 明亮
                case 7: targetTint = new Color(1.04f, 0.98f, 0.93f, 1f); targetS = 1.20f; targetV = 0.44f; break; // 美术教室 高饱和
                case 8: targetTint = new Color(0.96f, 0.92f, 1.04f, 1f); targetS = 1.05f; targetV = 0.52f; break; // 音乐教室 紫调
                case 9: targetTint = new Color(0.84f, 0.92f, 1.06f, 1f); targetV = 0.58f; targetC = 1.10f; break; // 天文台 深蓝夜空
            }
        }

        private void OnEnable()
        {
            if (!hasBase) { baseV = vignette; baseS = saturation; baseC = contrast; baseTint = tint; hasBase = true; }
            targetV = vignette; targetS = saturation; targetC = contrast; targetTint = tint;
        }

        private void Update()
        {
            float k = 1f - Mathf.Exp(-Time.unscaledDeltaTime * 2.2f);
            vignette = Mathf.Lerp(vignette, targetV, k);
            saturation = Mathf.Lerp(saturation, targetS, k);
            contrast = Mathf.Lerp(contrast, targetC, k);
            tint = Color.Lerp(tint, targetTint, k);
        }

        private void OnRenderImage(RenderTexture src, RenderTexture dst)
        {
            if (failed) { Graphics.Blit(src, dst); return; }
            if (mat == null)
            {
                Shader sh = Shader.Find("Hidden/SchoolEscape/CinematicPost");
                if (sh == null || !sh.isSupported)
                {
                    failed = true;
                    Graphics.Blit(src, dst);
                    return;
                }
                mat = new Material(sh);
                mat.hideFlags = HideFlags.HideAndDontSave;
            }
            mat.SetFloat("_Vignette", vignette);
            mat.SetFloat("_VignetteSoft", vignetteSoft);
            mat.SetFloat("_Grain", grain);
            mat.SetFloat("_Saturation", saturation);
            mat.SetFloat("_Contrast", contrast);
            mat.SetColor("_Tint", tint);
            Graphics.Blit(src, dst, mat);
        }

        private void OnDestroy()
        {
            if (mat != null) Destroy(mat);
        }
    }
}
