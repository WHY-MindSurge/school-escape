using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SchoolEscape
{
    /// <summary>鼠标悬停时轻微放大，给按钮一点“呼吸感”。</summary>
    public class UIHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public float hoverScale = 1.035f;
        public float speed = 14f;
        private Vector3 baseScale = Vector3.one;
        private float target = 1f;

        void Awake() { baseScale = transform.localScale; }
        void OnDisable() { target = 1f; transform.localScale = baseScale; }
        public void OnPointerEnter(PointerEventData eventData) { target = hoverScale; }
        public void OnPointerExit(PointerEventData eventData) { target = 1f; }
        void Update()
        {
            float s = Mathf.Lerp(transform.localScale.x / baseScale.x, target, Time.unscaledDeltaTime * speed);
            transform.localScale = baseScale * s;
        }
    }

    /// <summary>面板出现时缩放 + 淡入的过渡动画。</summary>
    public class UIPop : MonoBehaviour
    {
        public float duration = 0.18f;
        private CanvasGroup group;
        private Vector3 baseScale = Vector3.one;
        private float t = 1f;

        void Awake()
        {
            group = GetComponent<CanvasGroup>();
            if (group == null) group = gameObject.AddComponent<CanvasGroup>();
            baseScale = transform.localScale;
        }
        void OnEnable()
        {
            t = 0f;
            if (group == null) group = GetComponent<CanvasGroup>();
            if (group != null) group.alpha = 0f;
            transform.localScale = baseScale * 0.97f;
        }
        void Update()
        {
            if (t >= 1f) return;
            t += Time.unscaledDeltaTime / Mathf.Max(0.01f, duration);
            float e = 1f - Mathf.Pow(1f - Mathf.Clamp01(t), 3f);
            if (group != null) group.alpha = e;
            transform.localScale = baseScale * Mathf.Lerp(0.97f, 1f, e);
        }
    }

    /// <summary>所有 UI 都在代码里搭建，不依赖预制体与美术资源。</summary>
    public static class UIFactory
    {
        public static Font Font;
        public static Sprite Rounded;
        public static Sprite RoundedSoft;
        public static Sprite Circle;

        private static bool ready;

        public static readonly Color Ink = GameUtil.Hex("0B1020");
        public static readonly Color Panel = GameUtil.Hex("121A2C");
        public static readonly Color PanelLight = GameUtil.Hex("1D2942");
        public static readonly Color Gold = GameUtil.Hex("F4C95D");
        public static readonly Color TextMain = GameUtil.Hex("F2F4F8");
        public static readonly Color TextDim = GameUtil.Hex("9FB0CC");
        public static readonly Color Green = GameUtil.Hex("69D59A");
        public static readonly Color Red = GameUtil.Hex("F07178");
        public static readonly Color Blue = GameUtil.Hex("68B6F0");

        public static void Init()
        {
            if (ready) return;
            ready = true;

            Font = Font.CreateDynamicFontFromOSFont(new[] { "Microsoft YaHei UI", "Microsoft YaHei", "SimHei", "DengXian", "Arial" }, 28);
            if (Font == null)
            {
                Font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }
            Rounded = MakeRoundedSprite(64, 14f, 20, false);
            RoundedSoft = MakeRoundedSprite(64, 10f, 18, true);
            Circle = MakeCircleSprite(64);
        }

        private static Sprite MakeRoundedSprite(int size, float radius, int border, bool soft)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.name = soft ? "SE_RoundedSoft" : "SE_Rounded";
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Max(radius - x - 0.5f, x + 0.5f - (size - radius));
                    float dy = Mathf.Max(radius - y - 0.5f, y + 0.5f - (size - radius));
                    if (dx < 0f) dx = 0f;
                    if (dy < 0f) dy = 0f;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(radius - dist + 0.5f);
                    if (soft) a *= 0.9f;
                    px[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(border, border, border, border));
        }

        private static Sprite MakeCircleSprite(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.name = "SE_Circle";
            tex.filterMode = FilterMode.Bilinear;
            var px = new Color32[size * size];
            float c = (size - 1) * 0.5f;
            float r = size * 0.5f - 1f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                    float a = Mathf.Clamp01(r - d + 0.5f);
                    px[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        // ---------- 基础布局 ----------

        public static RectTransform Box(string name, Transform parent, float x, float y, float w, float h)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(0f, 0f);
            rt.pivot = new Vector2(0f, 0f);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(w, h);
            return rt;
        }

        /// <summary>以父节点中心为原点居中放置。</summary>
        public static RectTransform Center(string name, Transform parent, float cx, float cy, float w, float h)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(cx, cy);
            rt.sizeDelta = new Vector2(w, h);
            return rt;
        }

        public static RectTransform Fill(string name, Transform parent, float left = 0f, float bottom = 0f, float right = 0f, float top = 0f)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
            return rt;
        }

        public static Image Img(RectTransform rt, Color color, Sprite sprite = null, bool raycast = false, bool sliced = false)
        {
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = raycast;
            if (sprite != null) img.sprite = sprite;
            if (sliced) img.type = Image.Type.Sliced;
            return img;
        }

        public static Image BoxImg(string name, Transform parent, float x, float y, float w, float h, Color color, bool raycast = false, bool rounded = true)
        {
            var rt = Box(name, parent, x, y, w, h);
            return Img(rt, color, rounded ? Rounded : null, raycast, rounded);
        }

        public static Image FillImg(string name, Transform parent, Color color, bool raycast = false, bool rounded = false)
        {
            var rt = Fill(name, parent);
            return Img(rt, color, rounded ? Rounded : null, raycast, rounded);
        }

        public static Image CenterImg(string name, Transform parent, float cx, float cy, float w, float h, Color color, bool raycast = false, bool rounded = true)
        {
            var rt = Center(name, parent, cx, cy, w, h);
            return Img(rt, color, rounded ? Rounded : null, raycast, rounded);
        }

        public static Image CircleImg(string name, Transform parent, float cx, float cy, float diameter, Color color, bool raycast = false)
        {
            var rt = Center(name, parent, cx, cy, diameter, diameter);
            return Img(rt, color, Circle, raycast, false);
        }

        public static Image GlowBehind(Transform target, Color color, float alpha = 0.35f)
        {
            var rt = Fill("Glow", target);
            var img = Img(rt, GameUtil.WithA(color, alpha), Circle, false);
            rt.SetSiblingIndex(0);
            return img;
        }

        public static Image Outline(Transform target, Color color, float thickness = 2f)
        {
            // 用四个细条模拟描边，避免额外材质。
            var root = Fill("Outline", target);
            var top = BoxImg("T", root, 0, 0, 0, thickness, color, false, false); StretchBar(top, 0f, 1f, 0f, 1f);
            var bottom = BoxImg("B", root, 0, 0, 0, thickness, color, false, false); bottom.rectTransform.anchorMin = new Vector2(0f, 0f); bottom.rectTransform.anchorMax = new Vector2(1f, 0f); bottom.rectTransform.pivot = new Vector2(0.5f, 0f); bottom.rectTransform.anchoredPosition = Vector2.zero; bottom.rectTransform.sizeDelta = new Vector2(0f, thickness);
            var left = BoxImg("L", root, 0, 0, thickness, 0, color, false, false); left.rectTransform.anchorMin = new Vector2(0f, 0f); left.rectTransform.anchorMax = new Vector2(0f, 1f); left.rectTransform.pivot = new Vector2(0f, 0.5f); left.rectTransform.anchoredPosition = Vector2.zero; left.rectTransform.sizeDelta = new Vector2(thickness, 0f);
            var right = BoxImg("R", root, 0, 0, thickness, 0, color, false, false); right.rectTransform.anchorMin = new Vector2(1f, 0f); right.rectTransform.anchorMax = new Vector2(1f, 1f); right.rectTransform.pivot = new Vector2(1f, 0.5f); right.rectTransform.anchoredPosition = Vector2.zero; right.rectTransform.sizeDelta = new Vector2(thickness, 0f);
            return left;
        }

        private static void StretchBar(Image img, float aminx, float amaxx, float aminy, float amaxy)
        {
            img.rectTransform.anchorMin = new Vector2(aminx, aminy);
            img.rectTransform.anchorMax = new Vector2(amaxx, amaxy);
            img.rectTransform.offsetMin = Vector2.zero;
            img.rectTransform.offsetMax = Vector2.zero;
        }

        // ---------- 文本 / 按钮 / 输入框 ----------

        public static Text Label(Transform parent, string text, int size, Color color, TextAnchor align, float x, float y, float w, float h, bool bold = false, bool wrap = true)
        {
            var rt = Box("Label", parent, x, y, w, h);
            return LabelOn(rt, text, size, color, align, bold, wrap);
        }

        public static Text CenterLabel(Transform parent, string text, int size, Color color, TextAnchor align, float cx, float cy, float w, float h, bool bold = false, bool wrap = true)
        {
            var rt = Center("Label", parent, cx, cy, w, h);
            return LabelOn(rt, text, size, color, align, bold, wrap);
        }

        public static Text FillLabel(Transform parent, string text, int size, Color color, TextAnchor align, bool bold = false)
        {
            var rt = Fill("Label", parent);
            return LabelOn(rt, text, size, color, align, bold, true);
        }

        public static Text LabelOn(RectTransform rt, string text, int size, Color color, TextAnchor align, bool bold = false, bool wrap = true)
        {
            var t = rt.gameObject.AddComponent<Text>();
            t.font = Font;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            t.supportRichText = true;
            t.raycastTarget = false;
            t.horizontalOverflow = wrap ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.lineSpacing = 1.12f;
            return t;
        }

        public static Button Btn(Transform parent, string label, int fontSize, Color bg, Color fg, float x, float y, float w, float h, Action onClick, bool hoverZoom = true)
        {
            var rt = Box("Btn_" + label, parent, x, y, w, h);
            var img = Img(rt, bg, Rounded, true, true);
            var btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
            colors.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
            colors.fadeDuration = 0.08f;
            btn.colors = colors;
            var t = FillLabel(rt, label, fontSize, fg, TextAnchor.MiddleCenter, true);
            t.rectTransform.offsetMin = new Vector2(8f, 2f);
            t.rectTransform.offsetMax = new Vector2(-8f, -2f);
            if (hoverZoom) rt.gameObject.AddComponent<UIHover>();
            Action wrapped = onClick;
            btn.onClick.AddListener(() =>
            {
                if (GameManager.I != null && GameManager.I.Audio != null) GameManager.I.Audio.PlayUiClick();
                if (wrapped != null) wrapped();
            });
            return btn;
        }

        public static Button CenterBtn(Transform parent, string label, int fontSize, Color bg, Color fg, float cx, float cy, float w, float h, Action onClick)
        {
            var rt = Center("Btn_" + label, parent, cx, cy, w, h);
            var img = Img(rt, bg, Rounded, true, true);
            var btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
            colors.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
            colors.fadeDuration = 0.08f;
            btn.colors = colors;
            var t = FillLabel(rt, label, fontSize, fg, TextAnchor.MiddleCenter, true);
            t.rectTransform.offsetMin = new Vector2(8f, 2f);
            t.rectTransform.offsetMax = new Vector2(-8f, -2f);
            rt.gameObject.AddComponent<UIHover>();
            Action wrapped = onClick;
            btn.onClick.AddListener(() =>
            {
                if (GameManager.I != null && GameManager.I.Audio != null) GameManager.I.Audio.PlayUiClick();
                if (wrapped != null) wrapped();
            });
            return btn;
        }

        public static InputField Input(Transform parent, string placeholder, float x, float y, float w, float h, int fontSize = 22, bool numeric = false, int limit = 24)
        {
            var rt = Box("Input", parent, x, y, w, h);
            var bg = Img(rt, GameUtil.Hex("0B1220"), Rounded, true, true);
            var field = rt.gameObject.AddComponent<InputField>();
            field.targetGraphic = bg;

            var textRt = Fill("Text", rt, 18f, 6f, 18f, 6f);
            var text = LabelOn(textRt, "", fontSize, TextMain, TextAnchor.MiddleLeft, false, false);
            text.supportRichText = false;

            var phRt = Fill("Placeholder", rt, 18f, 6f, 18f, 6f);
            var ph = LabelOn(phRt, placeholder, fontSize, GameUtil.WithA(TextDim, 0.65f), TextAnchor.MiddleLeft, false, false);
            ph.fontStyle = FontStyle.Italic;

            field.textComponent = text;
            field.placeholder = ph;
            field.characterLimit = limit;
            field.lineType = InputField.LineType.SingleLine;
            field.contentType = numeric ? InputField.ContentType.IntegerNumber : InputField.ContentType.Standard;
            field.caretColor = Gold;
            field.selectionColor = GameUtil.WithA(Gold, 0.35f);
            field.text = "";
            return field;
        }

        public static Slider SliderBar(Transform parent, float x, float y, float w, float h, float value, Action<float> onChange)
        {
            var rt = Box("Slider", parent, x, y, w, h);
            var bg = FillImg("BG", rt, GameUtil.Hex("0B1220"), true, true);
            var fillArea = Fill("FillArea", rt, 4f, 4f, 4f, 4f);
            var fill = FillImg("Fill", fillArea, Gold, false, true);
            fill.rectTransform.anchorMin = new Vector2(0f, 0f);
            fill.rectTransform.anchorMax = new Vector2(1f, 1f);
            var handleArea = Fill("HandleArea", rt, 4f, 4f, 4f, 4f);
            var handle = CenterImg("Handle", handleArea, 0f, 0f, h + 4f, h + 4f, TextMain, true);
            handle.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            handle.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            handle.rectTransform.sizeDelta = new Vector2(h + 4f, h + 4f);
            var slider = rt.gameObject.AddComponent<Slider>();
            slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = value;
            if (onChange != null) slider.onValueChanged.AddListener(v => onChange(v));
            return slider;
        }

        public static void AddPop(GameObject go, float duration = 0.18f)
        {
            var pop = go.AddComponent<UIPop>();
            pop.duration = duration;
        }

        public static void AddCanvasGroup(GameObject go, float alpha = 0f)
        {
            var g = go.AddComponent<CanvasGroup>();
            g.alpha = alpha;
        }
    }
}
