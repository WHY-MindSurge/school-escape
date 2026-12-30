using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SchoolEscape
{
    /// <summary>
    /// 移动端触屏操作层（三角洲行动风格的半透明圆形按键群）。
    /// 左侧虚拟摇杆移动，右侧空白处拖动观察，右下角大号「互动」键 + 弧形功能键，
    /// 右上角保留「聊」「暂停」。所有按键都有真实功能，不额外放无用按钮。
    /// </summary>
    public class TouchControls : MonoBehaviour
    {
        public static TouchControls I;
        public static readonly bool Active = Detect();

        private static bool Detect()
        {
            if (Application.isMobilePlatform) return true;
            string[] args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
                if (args[i] == "-touchui") return true;
            return false;
        }

        private UIScreens ui;
        private RectTransform root;
        private VirtualJoystick joystick;

        private int lookFinger = -1;
        private Vector2 lookDelta;
        private bool interactQueued;
        private bool jumpQueued;

        public static Vector2 Move { get { return I != null && I.joystick != null ? I.joystick.Value : Vector2.zero; } }
        public static bool Sprinting
        {
            get
            {
                if (I == null || I.joystick == null) return false;
                Vector2 v = I.joystick.Value;
                return v.magnitude > 0.9f && v.y > 0.55f;
            }
        }

        public static bool ConsumeInteractTap()
        {
            if (I == null) return false;
            bool b = I.interactQueued;
            I.interactQueued = false;
            return b;
        }

        public static bool ConsumeJumpTap()
        {
            if (I == null) return false;
            bool b = I.jumpQueued;
            I.jumpQueued = false;
            return b;
        }

        public static Vector2 ConsumeLookDelta()
        {
            if (I == null) return Vector2.zero;
            Vector2 d = I.lookDelta;
            I.lookDelta = Vector2.zero;
            return d;
        }

        private static void Click()
        {
            if (GameManager.I != null && GameManager.I.Audio != null) GameManager.I.Audio.PlayUiClick();
        }

        public void Init(UIScreens owner, Transform parent)
        {
            I = this;
            ui = owner;
            // 与 HUD 使用同一块 1920×1080 设计稿区域（居中，超出部分由 3D 场景填充）
            root = UIFactory.Box("TouchRoot", parent, 0f, 0f, 1920f, 1080f);
            root.anchorMin = new Vector2(0.5f, 0.5f);
            root.anchorMax = new Vector2(0.5f, 0.5f);
            root.pivot = new Vector2(0.5f, 0.5f);
            root.anchoredPosition = Vector2.zero;

            BuildJoystick();

            // 右下主操作：大号「互动」
            MakeButton("Interact", 1736f, 236f, 152f, "互动", 28, true,
                () => { interactQueued = true; Click(); }, null, null);

            // 弧形功能键
            MakeButton("Bag", 1516f, 352f, 92f, "背包", 20, false,
                null, null, () => { Click(); ui.ToggleMobileBag(); });
            MakeButton("View", 1484f, 226f, 92f, "视角", 20, false,
                null, null, () => { Click(); if (GameManager.I != null && GameManager.I.Player != null) GameManager.I.Player.ToggleView(); });
            MakeButton("Light", 1548f, 108f, 92f, "手电", 20, false,
                null, null, () => { Click(); if (GameManager.I != null) GameManager.I.ToggleFlashlightUi(); });
            MakeButton("Jump", 1812f, 422f, 92f, "跳跃", 20, false,
                () => { jumpQueued = true; Click(); }, null, null);

            // 右上角小号「聊」「暂停」，样式与按键群统一
            MakeButton("Chat", 1758f, 1028f, 60f, "聊", 18, false,
                null, null, () => { Click(); if (ui.IsChatOpen) ui.CloseChat(); else ui.OpenChat(); });
            MakeButton("Pause", 1838f, 1028f, 60f, "Ⅱ", 22, false,
                null, null, () => { Click(); if (GameManager.I != null) GameManager.I.SetPaused(true); });
        }

        private void BuildJoystick()
        {
            // Center() 的原点是父节点中心：设计稿坐标 (246,246) 相对 1920×1080 中心为 (-714,-294)
            var zone = UIFactory.Center("JoystickZone", root, -714f, -294f, 460f, 460f);
            var hit = zone.gameObject.AddComponent<Image>();
            hit.color = new Color(1f, 1f, 1f, 0.001f);
            hit.raycastTarget = true;

            var glow = UIFactory.CenterImg("RingGlow", zone, 0f, 0f, 232f, 232f, new Color(0.96f, 0.80f, 0.38f, 0f), false);
            UIFactory.CenterImg("BaseRing", zone, 0f, 0f, 228f, 228f, new Color(0.74f, 0.82f, 0.94f, 0.26f), false);
            UIFactory.CenterImg("BaseInner", zone, 0f, 0f, 220f, 220f, new Color(0.02f, 0.035f, 0.06f, 0.52f), false);

            Color tick = new Color(0.80f, 0.86f, 0.94f, 0.34f);
            UIFactory.CenterLabel(zone, "▲", 13, tick, TextAnchor.MiddleCenter, 0f, 92f, 28f, 20f);
            UIFactory.CenterLabel(zone, "▼", 13, tick, TextAnchor.MiddleCenter, 0f, -92f, 28f, 20f);
            UIFactory.CenterLabel(zone, "◀", 13, tick, TextAnchor.MiddleCenter, -92f, 0f, 28f, 20f);
            UIFactory.CenterLabel(zone, "▶", 13, tick, TextAnchor.MiddleCenter, 92f, 0f, 28f, 20f);

            var knob = UIFactory.Center("Knob", zone, 0f, 0f, 104f, 104f);
            UIFactory.CenterImg("KnobRing", knob, 0f, 0f, 98f, 98f, new Color(0.86f, 0.90f, 0.96f, 0.55f), false);
            UIFactory.CenterImg("KnobDisc", knob, 0f, 0f, 92f, 92f, new Color(0.09f, 0.13f, 0.19f, 0.95f), false);
            UIFactory.CenterLabel(knob, "移动", 19, UIFactory.TextMain, TextAnchor.MiddleCenter, 0f, 0f, 100f, 28f, true);

            joystick = zone.gameObject.AddComponent<VirtualJoystick>();
            joystick.Configure(zone, knob, glow);
        }

        private void MakeButton(string name, float cx, float cy, float d, string label, int fontSize, bool primary,
            System.Action onDown, System.Action onUp, System.Action onTap)
        {
            // 传入的是 1920×1080 左下角坐标系，转换为相对 Root 中心的坐标
            var rt = UIFactory.Center("TB_" + name, root, cx - 960f, cy - 540f, d, d);
            var hit = rt.gameObject.AddComponent<Image>();
            hit.color = new Color(1f, 1f, 1f, 0.001f);
            hit.raycastTarget = true;

            Color ringCol = primary ? new Color(0.96f, 0.80f, 0.38f, 0.90f) : new Color(0.80f, 0.86f, 0.94f, 0.34f);
            Color pressedCol = primary ? new Color(1f, 0.90f, 0.62f, 1f) : new Color(0.95f, 0.97f, 1f, 0.82f);
            Color bgCol = primary ? new Color(0.10f, 0.09f, 0.06f, 0.78f) : new Color(0.025f, 0.04f, 0.07f, 0.62f);
            Color bgPressed = primary ? new Color(0.22f, 0.18f, 0.09f, 0.92f) : new Color(0.10f, 0.13f, 0.19f, 0.88f);
            Color textCol = primary ? new Color(1f, 0.90f, 0.62f, 1f) : new Color(0.94f, 0.96f, 1f, 0.95f);

            var ring = UIFactory.CenterImg("Ring", rt, 0f, 0f, d, d, ringCol, false);
            var bg = UIFactory.CenterImg("Bg", rt, 0f, 0f, d - 4f, d - 4f, bgCol, false, false);
            if (primary)
                UIFactory.CenterImg("InnerLine", rt, 0f, 0f, d - 16f, d - 16f, new Color(1f, 0.90f, 0.62f, 0.16f), false);
            var tx = UIFactory.CenterLabel(rt, label, fontSize, textCol, TextAnchor.MiddleCenter, 0f, 0f, d + 16f, fontSize + 14f, true);

            var btn = rt.gameObject.AddComponent<RoundActionButton>();
            btn.Configure(ring, bg, tx, ringCol, pressedCol, bgCol, bgPressed, onDown, onUp, onTap);
        }

        private bool PointerOverUi(int pointerId)
        {
            return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(pointerId);
        }

        void Update()
        {
            if (ui == null) return;
            if (GameManager.I == null) return;
            GameManager g = GameManager.I;

            if (!g.CanControlPlayer)
            {
                lookFinger = -1;
                lookDelta = Vector2.zero;
                interactQueued = false;
                jumpQueued = false;
                return;
            }

            lookDelta = Vector2.zero;
            float screenW = Screen.width;
            float lookMinX = screenW * 0.36f;

            if (Input.touchCount > 0)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    Touch t = Input.touches[i];
                    if (t.fingerId == lookFinger)
                    {
                        if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary)
                            lookDelta += t.deltaPosition;
                        else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                            lookFinger = -1;
                    }
                    else if (lookFinger == -1 && t.phase == TouchPhase.Began)
                    {
                        if (t.position.x > lookMinX && !PointerOverUi(t.fingerId))
                            lookFinger = t.fingerId;
                    }
                }
            }
            else if (lookFinger == -1 && Input.GetMouseButton(0) && Input.mousePosition.x > lookMinX && !PointerOverUi(-1))
            {
                // Windows 上带 -touchui 预览触屏界面时，可用鼠标左键拖动模拟右侧划屏观察
                lookDelta += new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y")) * 14f;
            }
        }
    }

    /// <summary>左侧固定虚拟摇杆：按下即捕获该手指，拖动输出归一化方向，松手回中。</summary>
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public Vector2 Value { get; private set; }
        private RectTransform rt;
        private RectTransform knob;
        private Image glow;
        private float radius = 92f;
        private int activePointer = -1;

        public void Configure(RectTransform zone, RectTransform knobRect, Image ringGlow)
        {
            rt = zone;
            knob = knobRect;
            glow = ringGlow;
        }

        private void UpdateFrom(PointerEventData e)
        {
            Vector2 local;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, e.position, e.pressEventCamera, out local))
                return;
            Vector2 v = Vector2.ClampMagnitude(local, radius) / radius;
            // 小死区，避免误触漂移
            if (v.magnitude < 0.12f) v = Vector2.zero;
            Value = v;
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (activePointer != -1) return;
            activePointer = e.pointerId;
            UpdateFrom(e);
        }

        public void OnDrag(PointerEventData e)
        {
            if (e.pointerId == activePointer) UpdateFrom(e);
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (e.pointerId == activePointer)
            {
                activePointer = -1;
                Value = Vector2.zero;
            }
        }

        private void OnDisable()
        {
            activePointer = -1;
            Value = Vector2.zero;
            if (knob != null) knob.anchoredPosition = Vector2.zero;
            if (glow != null) glow.color = new Color(0.96f, 0.80f, 0.38f, 0f);
        }

        void Update()
        {
            if (knob == null) return;
            Vector2 target = Value * radius;
            knob.anchoredPosition = Vector2.Lerp(knob.anchoredPosition, target, 1f - Mathf.Exp(-Time.unscaledDeltaTime * 26f));
            if (glow != null)
            {
                bool sprint = Value.magnitude > 0.9f && Value.y > 0.55f;
                Color c = sprint ? new Color(0.96f, 0.80f, 0.38f, 0.55f) : new Color(0.96f, 0.80f, 0.38f, Value.sqrMagnitude > 0.25f ? 0.18f : 0f);
                glow.color = Color.Lerp(glow.color, c, 1f - Mathf.Exp(-Time.unscaledDeltaTime * 12f));
            }
        }
    }

    /// <summary>圆形 HUD 按键：按下缩小并高亮描边，支持点击 / 按下 / 抬起三种回调。</summary>
    public class RoundActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
    {
        private Image ring, bg;
        private Text label;
        private Color ringNormal, ringPressed, bgNormal, bgPressed;
        private System.Action onDown, onUp, onTap;
        private bool pressed;

        public void Configure(Image ringImg, Image bgImg, Text labelText, Color rNormal, Color rPressed,
            Color bNormal, Color bPressed, System.Action down, System.Action up, System.Action tap)
        {
            ring = ringImg; bg = bgImg; label = labelText;
            ringNormal = rNormal; ringPressed = rPressed;
            bgNormal = bNormal; bgPressed = bPressed;
            onDown = down; onUp = up; onTap = tap;
        }

        public void OnPointerDown(PointerEventData e)
        {
            pressed = true;
            transform.localScale = new Vector3(0.92f, 0.92f, 1f);
            if (ring != null) ring.color = ringPressed;
            if (bg != null) bg.color = bgPressed;
            if (onDown != null) onDown();
        }

        public void OnPointerUp(PointerEventData e)
        {
            ResetVisual();
            if (pressed && onUp != null) onUp();
            pressed = false;
        }

        public void OnPointerClick(PointerEventData e)
        {
            if (onTap != null) onTap();
        }

        private void ResetVisual()
        {
            transform.localScale = Vector3.one;
            if (ring != null) ring.color = ringNormal;
            if (bg != null) bg.color = bgNormal;
        }

        private void OnDisable()
        {
            pressed = false;
            ResetVisual();
        }
    }
}
