using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace SchoolEscape
{
    /// <summary>
    /// 十种谜题的交互面板：键盘密码、记忆灯序、转盘密锁、行列推理、时序排序、
    /// 凯撒密文、知识问答、联动阀门、熄灯矩阵、字母重组。
    /// 全部在运行时用代码搭建；每次打开会重建题目区。
    /// </summary>
    public class PuzzlePanelUI : MonoBehaviour
    {
        private GameManager g;
        private Canvas canvas;
        private RectTransform root, card, bodyRoot;
        private Image accentBar, iconBg;
        private Text iconText, titleText, subtitleText, promptText, hintText, statusText, hintBtnLabel;
        private Button hintBtn;
        private PuzzleDef def;
        private bool IsOpenInternal;
        public bool IsOpen { get { return IsOpenInternal; } }

        private bool success;
        private float successTimer = -1f;
        private float shakeTime;
        private Vector2 cardBasePos = new Vector2(0f, -6f);
        private bool hintShown;

        private static readonly Color[] SimonColors =
        {
            GameUtil.Hex("F26D6D"), GameUtil.Hex("F4D03F"), GameUtil.Hex("58D68D"), GameUtil.Hex("5DADE2")
        };
        private static readonly Color LogicOnColor = GameUtil.Hex("77C8E8");
        private static readonly Color LightsOnColor = GameUtil.Hex("FFD166");
        private static readonly Color DarkPanel = new Color(0.045f, 0.07f, 0.13f, 0.95f);
        private static readonly Color BadOptionColor = new Color(0.34f, 0.15f, 0.20f, 0.95f);
        private static readonly Color GoodOptionColor = new Color(0.22f, 0.55f, 0.36f, 0.95f);

        // 键盘密码
        private string keypadEntry = "";
        private Text keypadDisplay;
        private int keypadLen;
        // 记忆灯序
        private readonly Button[] simonBtns = new Button[4];
        private readonly Image[] simonImgs = new Image[4];
        private Text simonProgress;
        private bool simonPlaying;
        private string simonEntry = "";
        // 转盘密锁
        private int[] dialVals = new int[3];
        private Text[] dialTexts = new Text[3];
        // 行列推理
        private bool[] gridBits = new bool[9];
        private Image[] gridImgs = new Image[9];
        private Text[] gridLabels = new Text[9];
        // 时序排序
        private string[] sortItems;
        private int[] sortOrig;
        private Button[] sortBtns;
        private bool[] sortUsed;
        private List<int> sortChosen = new List<int>();
        private Text sortSequenceText;
        // 凯撒密文
        private InputField caesarInput;
        // 知识问答
        private string[] quizOptions;
        private Button[] quizBtns;
        // 联动阀门
        private int[] valveVals = new int[4];
        private int[] valveTargets = new int[4];
        private Text[] valveValueTexts = new Text[4];
        private Text[] valveTargetTexts = new Text[4];
        // 熄灯矩阵
        private char[] lightsBits;
        private Image[] lightImgs = new Image[9];
        private Text[] lightLabels = new Text[9];
        private Text lightsProgress;
        // 字母重组
        private InputField scrambleInput;

        // ============================================================
        // 初始化
        // ============================================================

        public void Init(GameManager game, Transform canvasRoot)
        {
            g = game;
            var cgo = new GameObject("PuzzleCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            cgo.transform.SetParent(transform, false);
            canvas = cgo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 30;
            var scaler = cgo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 1f;

            root = UIFactory.Fill("Root", cgo.transform);
            UIFactory.FillImg("Dim", root, new Color(0.012f, 0.022f, 0.05f, 0.84f), true);

            card = UIFactory.Center("Card", root, cardBasePos.x, cardBasePos.y, 1200f, 800f);
            UIFactory.Img(card, new Color(0.05f, 0.075f, 0.135f, 0.985f), UIFactory.Rounded, true, true);
            UIFactory.AddPop(card.gameObject, 0.18f);

            accentBar = UIFactory.BoxImg("Accent", card, 24f, 790f, 1152f, 6f, UIFactory.Gold, false, false);
            iconBg = UIFactory.BoxImg("KindIconBg", card, 48f, 728f, 54f, 54f, UIFactory.Gold, false, true);
            iconText = UIFactory.Label(iconBg.transform, "", 30, UIFactory.Ink, TextAnchor.MiddleCenter, 0f, 0f, 54f, 54f, true, false);
            titleText = UIFactory.Label(card, "", 34, UIFactory.TextMain, TextAnchor.MiddleLeft, 118f, 732f, 878f, 46f, true);
            subtitleText = UIFactory.Label(card, "", 18, UIFactory.TextDim, TextAnchor.MiddleLeft, 118f, 698f, 878f, 28f);

            promptText = UIFactory.Label(card, "", 19, UIFactory.TextMain, TextAnchor.UpperLeft, 48f, 610f, 1108f, 80f, false, true);
            hintText = UIFactory.Label(card, "", 17, UIFactory.Gold, TextAnchor.MiddleLeft, 48f, 571f, 1108f, 28f, false, false);
            bodyRoot = UIFactory.Box("Body", card, 48f, 88f, 1104f, 480f);
            statusText = UIFactory.Label(card, "", 19, UIFactory.TextDim, TextAnchor.MiddleLeft, 48f, 22f, 716f, 36f, false, false);
            hintBtn = UIFactory.Btn(card, "提示", 19, UIFactory.PanelLight, UIFactory.TextMain, 790f, 18f, 150f, 48f, ToggleHint);
            hintBtnLabel = hintBtn.GetComponentInChildren<Text>();
            UIFactory.Btn(card, "关闭 (Esc)", 17, UIFactory.PanelLight, UIFactory.TextDim, 1012f, 730f, 140f, 44f, Close);
            UIFactory.Btn(card, "返回探索", 22, UIFactory.Gold, UIFactory.Ink, 956f, 18f, 196f, 48f, Close);

            root.gameObject.SetActive(false);
            IsOpenInternal = false;
        }

        // ============================================================
        // 打开 / 关闭
        // ============================================================

        public void Open(PuzzleDef d)
        {
            if (d == null || g == null) return;
            StopAllCoroutines();
            def = d;
            IsOpenInternal = true;
            success = false;
            successTimer = -1f;
            shakeTime = 0f;
            hintShown = false;
            simonPlaying = false;

            root.gameObject.SetActive(true);
            card.anchoredPosition = cardBasePos;

            Color kc = GameUtil.KindColor(d.kind);
            accentBar.color = kc;
            iconBg.color = kc;
            iconText.text = GameUtil.KindIcon(d.kind);
            titleText.text = d.title;
            subtitleText.text = "【" + ZoneInfo.All[d.zone].name + " · " + ZoneInfo.All[d.zone].subtitle + "】";
            promptText.text = d.prompt;
            hintText.text = "提示：" + d.hint;
            hintText.gameObject.SetActive(false);
            hintBtnLabel.text = "提示";

            ClearBody();
            switch (d.kind)
            {
                case PuzzleKind.Keypad: BuildKeypad(); break;
                case PuzzleKind.Simon: BuildSimon(); break;
                case PuzzleKind.DialLock: BuildDial(); break;
                case PuzzleKind.LogicGrid: BuildLogicGrid(); break;
                case PuzzleKind.SortOrder: BuildSort(); break;
                case PuzzleKind.Caesar: BuildCaesar(); break;
                case PuzzleKind.Quiz: BuildQuiz(); break;
                case PuzzleKind.Valve: BuildValve(); break;
                case PuzzleKind.LightsOut: BuildLightsOut(); break;
                case PuzzleKind.WordScramble: BuildWordScramble(); break;
            }
        }

        public void Close()
        {
            if (!IsOpenInternal) return;
            StopAllCoroutines();
            success = false;
            successTimer = -1f;
            simonPlaying = false;
            IsOpenInternal = false;
            if (card != null) card.anchoredPosition = cardBasePos;
            if (root != null) root.gameObject.SetActive(false);
        }

        private void ClearBody()
        {
            if (bodyRoot == null) return;
            for (int i = bodyRoot.childCount - 1; i >= 0; i--)
            {
                GameObject c = bodyRoot.GetChild(i).gameObject;
                c.SetActive(false);
                Destroy(c);
            }
        }

        private void ToggleHint()
        {
            if (hintText == null) return;
            hintShown = !hintShown;
            hintText.gameObject.SetActive(hintShown);
            if (hintBtnLabel != null) hintBtnLabel.text = hintShown ? "收起提示" : "提示";
        }

        private void SetStatus(string msg, Color c)
        {
            if (statusText == null) return;
            statusText.text = msg;
            statusText.color = c;
        }

        private void Wrong(string msg)
        {
            SetStatus(msg, UIFactory.Red);
            shakeTime = 0.32f;
            if (g != null && g.Audio != null) g.Audio.PlayError();
        }

        /// <summary>本地判定正确：锁定面板、播放提示音、上报解法，稍后自动返回探索。</summary>
        private void ConfirmSolve()
        {
            if (success || def == null) return;
            success = true;
            successTimer = 1.3f;
            StopAllCoroutines();
            simonPlaying = false;
            SetStatus("✓ 答案正确！谜题已解开，正在返回探索…", UIFactory.Green);
            DisableBody();
            if (g.Audio != null)
            {
                Vector3 pos = g.Player != null ? g.Player.transform.position : Vector3.zero;
                g.Audio.PlaySolveChime(pos);
            }
            g.RequestSolve(def.id);
        }

        private void DisableBody()
        {
            if (bodyRoot == null) return;
            Button[] bs = bodyRoot.GetComponentsInChildren<Button>(true);
            for (int i = 0; i < bs.Length; i++) bs[i].interactable = false;
            InputField[] fs = bodyRoot.GetComponentsInChildren<InputField>(true);
            for (int i = 0; i < fs.Length; i++) fs[i].interactable = false;
        }

        void Update()
        {
            if (g == null || !IsOpenInternal) return;
            if (g.state != AppState.Playing)
            {
                Close();
                return;
            }
            float dt = Time.unscaledDeltaTime;

            if (shakeTime > 0f)
            {
                shakeTime -= dt;
                if (shakeTime <= 0f)
                {
                    shakeTime = 0f;
                    card.anchoredPosition = cardBasePos;
                }
                else
                {
                    float k = Mathf.Clamp01(shakeTime / 0.32f);
                    card.anchoredPosition = cardBasePos + new Vector2(Mathf.Sin(shakeTime * 68f) * 9f * k, 0f);
                }
            }

            if (!success && def != null && g.IsSolved(def.id))
            {
                // 队友在网络另一端先解开了同一道题。
                success = true;
                successTimer = 0.9f;
                StopAllCoroutines();
                simonPlaying = false;
                SetStatus("这道题已经被队友解开了。", UIFactory.Green);
                DisableBody();
                return;
            }

            if (success)
            {
                successTimer -= dt;
                if (successTimer <= 0f) Close();
            }
        }

        // ============================================================
        // 1. 键盘密码
        // ============================================================

        private void BuildKeypad()
        {
            keypadLen = Mathf.Max(1, def.answer.Length);
            keypadEntry = "";
            var dispBg = UIFactory.BoxImg("KeypadDisplayBg", bodyRoot, 352f, 370f, 400f, 100f, UIFactory.PanelLight, false, true);
            keypadDisplay = UIFactory.Label(dispBg.transform, "", 46, UIFactory.Gold, TextAnchor.MiddleCenter, 12f, 8f, 376f, 84f, true, false);
            UpdateKeypadDisplay();

            string[] labels = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "清除", "0", "确认" };
            int[] codes = { 1, 2, 3, 4, 5, 6, 7, 8, 9, -1, 0, -2 };
            for (int i = 0; i < 12; i++)
            {
                int r = i / 3, c = i % 3;
                float x = 368f + c * 128f;
                float y = 278f - r * 90f;
                int code = codes[i];
                Color bg, fg;
                int fs;
                if (code >= 0)
                {
                    bg = UIFactory.PanelLight; fg = UIFactory.TextMain; fs = 30;
                }
                else if (code == -1)
                {
                    bg = new Color(0.28f, 0.15f, 0.19f, 0.95f); fg = UIFactory.TextMain; fs = 23;
                }
                else
                {
                    bg = UIFactory.Gold; fg = UIFactory.Ink; fs = 24;
                }
                int d = code;
                UIFactory.Btn(bodyRoot, labels[i], fs, bg, fg, x, y, 112f, 76f, () => KeypadPress(d));
            }
            SetStatus("输入完整密码后会自动校验，也可以按『确认』。", UIFactory.TextDim);
        }

        private void UpdateKeypadDisplay()
        {
            if (keypadDisplay == null) return;
            var sb = new StringBuilder();
            for (int i = 0; i < keypadLen; i++)
            {
                if (i > 0) sb.Append(' ');
                sb.Append(i < keypadEntry.Length ? keypadEntry[i] : '＿');
            }
            keypadDisplay.text = sb.ToString();
        }

        private void KeypadPress(int code)
        {
            if (success || def == null) return;

            if (code == -1)
            {
                keypadEntry = "";
                UpdateKeypadDisplay();
                SetStatus("已清空，重新输入密码。", UIFactory.TextDim);
                return;
            }
            if (code == -2)
            {
                KeypadCheck();
                return;
            }
            if (keypadEntry.Length >= keypadLen) return;

            keypadEntry += (char)('0' + code);
            if (g.Audio != null) g.Audio.PlayKey(code);
            UpdateKeypadDisplay();
            if (keypadEntry.Length == keypadLen) KeypadCheck();
        }

        private void KeypadCheck()
        {
            if (success || def == null) return;
            if (keypadEntry.Length < keypadLen)
            {
                Wrong("密码还没输完，请输入 " + keypadLen + " 位数字。");
                return;
            }
            if (keypadEntry == def.answer)
            {
                ConfirmSolve();
            }
            else
            {
                keypadEntry = "";
                UpdateKeypadDisplay();
                Wrong("密码不对，再想想。");
            }
        }

        // ============================================================
        // 2. 记忆灯序
        // ============================================================

        private void BuildSimon()
        {
            simonEntry = "";
            simonPlaying = false;
            simonProgress = UIFactory.Label(bodyRoot, "准备播放灯序…", 24, UIFactory.Gold, TextAnchor.MiddleCenter, 0f, 426f, 1104f, 40f, true);
            string[] names = { "红 0", "黄 1", "绿 2", "蓝 3" };
            float cellW = 210f, cellH = 144f, gap = 18f;
            float gx = (1104f - (cellW * 2f + gap)) * 0.5f;
            float gy = 86f;
            for (int r = 0; r < 2; r++)
            {
                for (int c = 0; c < 2; c++)
                {
                    int idx = r * 2 + c;
                    float x = gx + c * (cellW + gap);
                    float y = gy + (1 - r) * (cellH + gap);
                    Color bright = SimonColors[idx];
                    Button b = UIFactory.Btn(bodyRoot, names[idx], 26, GameUtil.Shade(bright, 0.70f), UIFactory.Ink, x, y, cellW, cellH, () => SimonPress(idx), false);
                    simonBtns[idx] = b;
                    simonImgs[idx] = b.GetComponent<Image>();
                }
            }
            UIFactory.Btn(bodyRoot, "再看一遍", 22, UIFactory.PanelLight, UIFactory.TextMain, 442f, 16f, 220f, 52f, SimonReplay);
            SetStatus("灯序播放时先观察，播完后再点击。", UIFactory.TextDim);
            StartCoroutine(SimonPlayback());
        }

        private void SimonSetLit(int c, bool lit)
        {
            if (c < 0 || c > 3) return;
            if (simonImgs[c] != null)
            {
                simonImgs[c].color = lit ? SimonColors[c] : GameUtil.Shade(SimonColors[c], 0.70f);
            }
            if (simonBtns[c] != null)
            {
                simonBtns[c].transform.localScale = lit ? new Vector3(1.06f, 1.06f, 1f) : Vector3.one;
            }
        }

        private IEnumerator SimonPlayback()
        {
            if (def == null || !IsOpenInternal) yield break;
            simonPlaying = true;
            simonEntry = "";
            for (int i = 0; i < 4; i++) SimonSetLit(i, false);
            if (simonProgress != null) simonProgress.text = "灯序播放中……";
            SetStatus("灯序播放中……请先看，不要点击。", UIFactory.Gold);
            yield return new WaitForSecondsRealtime(0.4f);

            string seq = def.answer;
            int len = seq.Length;
            for (int k = 0; k < len; k++)
            {
                if (def == null || !IsOpenInternal) yield break;
                int c = seq[k] - '0';
                if (c < 0 || c > 3) continue;
                SimonSetLit(c, true);
                if (g != null && g.Audio != null) g.Audio.PlaySimon(c);
                yield return new WaitForSecondsRealtime(0.40f);
                SimonSetLit(c, false);
                yield return new WaitForSecondsRealtime(0.18f);
            }

            simonPlaying = false;
            if (def == null || !IsOpenInternal) yield break;
            if (simonProgress != null) simonProgress.text = "已输入 0 / " + len;
            SetStatus("轮到你了：按相同顺序点击颜色。", UIFactory.TextDim);
        }

        private void SimonReplay()
        {
            if (success || def == null) return;
            StopAllCoroutines();
            simonPlaying = false;
            simonEntry = "";
            for (int i = 0; i < 4; i++) SimonSetLit(i, false);
            if (simonProgress != null) simonProgress.text = "准备重播灯序…";
            StartCoroutine(SimonPlayback());
        }

        private void SimonPress(int c)
        {
            if (success || def == null) return;
            if (simonPlaying)
            {
                SetStatus("先看灯序，播放结束后再点击。", UIFactory.Gold);
                return;
            }
            simonEntry += c.ToString();
            if (g.Audio != null) g.Audio.PlaySimon(c);
            StartCoroutine(SimonBlink(c));

            if (!def.answer.StartsWith(simonEntry))
            {
                simonEntry = "";
                if (simonProgress != null) simonProgress.text = "已重置";
                Wrong("顺序不对，再试一次。可以点『再看一遍』。");
                return;
            }
            if (simonEntry.Length == def.answer.Length)
            {
                ConfirmSolve();
                return;
            }
            if (simonProgress != null) simonProgress.text = "已输入 " + simonEntry.Length + " / " + def.answer.Length;
        }

        private IEnumerator SimonBlink(int c)
        {
            SimonSetLit(c, true);
            yield return new WaitForSecondsRealtime(0.16f);
            if (!simonPlaying) SimonSetLit(c, false);
        }

        // ============================================================
        // 3. 转盘密锁
        // ============================================================

        private void BuildDial()
        {
            dialVals = new int[3];
            dialTexts = new Text[3];
            string[] place = { "百位", "十位", "个位" };
            float cw = 180f, gap = 60f, gx = 222f;
            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                float x = gx + i * (cw + gap);
                UIFactory.Label(bodyRoot, place[i], 19, UIFactory.TextDim, TextAnchor.MiddleCenter, x, 440f, cw, 28f, true);
                UIFactory.Btn(bodyRoot, "▲", 30, UIFactory.PanelLight, UIFactory.TextMain, x, 364f, cw, 64f, () => DialStep(idx, 1));
                var disp = UIFactory.BoxImg("DialDisp" + i, bodyRoot, x, 204f, cw, 144f, UIFactory.PanelLight, false, true);
                dialTexts[idx] = UIFactory.FillLabel(disp.transform, "0", 84, UIFactory.Gold, TextAnchor.MiddleCenter, true);
                UIFactory.Btn(bodyRoot, "▼", 30, UIFactory.PanelLight, UIFactory.TextMain, x, 128f, cw, 64f, () => DialStep(idx, -1));
            }
            UIFactory.Btn(bodyRoot, "尝试开锁", 24, UIFactory.Gold, UIFactory.Ink, 402f, 44f, 300f, 58f, DialTryOpen);
            SetStatus("上下拨动数字轮，再按『尝试开锁』。", UIFactory.TextDim);
        }

        private void DialStep(int idx, int delta)
        {
            if (success || dialTexts == null) return;
            dialVals[idx] = (dialVals[idx] + delta + 10) % 10;
            if (dialTexts[idx] != null) dialTexts[idx].text = dialVals[idx].ToString();
            if (g.Audio != null) g.Audio.PlayKey(dialVals[idx]);
        }

        private string DialCode()
        {
            var sb = new StringBuilder(3);
            for (int i = 0; i < dialVals.Length; i++) sb.Append((char)('0' + dialVals[i]));
            return sb.ToString();
        }

        private void DialTryOpen()
        {
            if (success || def == null) return;
            if (DialCode() == def.answer) ConfirmSolve();
            else Wrong("锁没有打开，再检查每一位数字。");
        }

        // ============================================================
        // 4. 行列推理
        // ============================================================

        private void BuildLogicGrid()
        {
            gridBits = new bool[9];
            gridImgs = new Image[9];
            gridLabels = new Text[9];
            string[] rows = def.data[0].Split(',');
            string[] cols = def.data[1].Split(',');
            float cell = 108f, gap = 12f, gx = 378f, gy = 76f;

            for (int c = 0; c < 3; c++)
            {
                UIFactory.Label(bodyRoot, cols[c].Trim(), 28, UIFactory.Gold, TextAnchor.MiddleCenter, gx + c * (cell + gap), 432f, cell, 36f, true);
            }
            for (int r = 0; r < 3; r++)
            {
                float y = gy + (2 - r) * (cell + gap);
                UIFactory.Label(bodyRoot, rows[r].Trim(), 28, UIFactory.Gold, TextAnchor.MiddleRight, gx - 66f, y + 30f, 52f, 48f, true);
                for (int c = 0; c < 3; c++)
                {
                    int idx = r * 3 + c;
                    float x = gx + c * (cell + gap);
                    Button b = UIFactory.Btn(bodyRoot, "○", 44, DarkPanel, UIFactory.TextDim, x, y, cell, cell, () => LogicToggle(idx));
                    gridImgs[idx] = b.GetComponent<Image>();
                    gridLabels[idx] = b.GetComponentInChildren<Text>();
                }
            }
            UIFactory.Btn(bodyRoot, "重置", 21, UIFactory.PanelLight, UIFactory.TextMain, 472f, 16f, 160f, 48f, LogicReset);
            UpdateLogicVisuals();
            SetStatus("点亮格子，使每行每列的亮格数与外侧数字一致。", UIFactory.TextDim);
        }

        private void LogicToggle(int idx)
        {
            if (success) return;
            gridBits[idx] = !gridBits[idx];
            if (g.Audio != null) g.Audio.PlayKey(idx);
            UpdateLogicVisuals();
            if (LogicBitsString() == def.answer) ConfirmSolve();
            else SetStatus("已点亮 " + LogicLitCount() + " 格，继续对照行列数字。", UIFactory.TextDim);
        }

        private void LogicReset()
        {
            if (success) return;
            for (int i = 0; i < 9; i++) gridBits[i] = false;
            UpdateLogicVisuals();
            SetStatus("已重置，重新点亮格子。", UIFactory.TextDim);
        }

        private int LogicLitCount()
        {
            int n = 0;
            for (int i = 0; i < 9; i++) if (gridBits[i]) n++;
            return n;
        }

        private string LogicBitsString()
        {
            var sb = new StringBuilder(9);
            for (int i = 0; i < 9; i++) sb.Append(gridBits[i] ? '1' : '0');
            return sb.ToString();
        }

        private void UpdateLogicVisuals()
        {
            for (int i = 0; i < 9; i++)
            {
                if (gridImgs[i] == null || gridLabels[i] == null) continue;
                bool on = gridBits[i];
                gridImgs[i].color = on ? LogicOnColor : DarkPanel;
                gridLabels[i].text = on ? "●" : "○";
                gridLabels[i].color = on ? UIFactory.Ink : UIFactory.TextDim;
            }
        }

        // ============================================================
        // 5. 时序排序
        // ============================================================

        private void BuildSort()
        {
            sortItems = def.data[0].Split('|');
            int n = sortItems.Length;
            sortChosen = new List<int>();
            sortUsed = new bool[n];
            sortBtns = new Button[n];
            sortOrig = new int[n];
            for (int i = 0; i < n; i++) sortOrig[i] = i;

            var rnd = new System.Random(def.id * 131 + 7);
            for (int i = n - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                int t = sortOrig[i]; sortOrig[i] = sortOrig[j]; sortOrig[j] = t;
            }
            bool identity = true;
            for (int i = 0; i < n; i++) if (sortOrig[i] != i) { identity = false; break; }
            if (identity && n > 1)
            {
                int t = sortOrig[0]; sortOrig[0] = sortOrig[1]; sortOrig[1] = t;
            }

            float[] xs = { 12f, 568f };
            for (int p = 0; p < n; p++)
            {
                int pos = p;
                int row = p / 2, col = p % 2;
                float x = xs[col];
                float y = 400f - row * 86f;
                Button b = UIFactory.Btn(bodyRoot, sortItems[sortOrig[p]], 23, UIFactory.PanelLight, UIFactory.TextMain, x, y, 524f, 72f, () => SortPick(pos));
                sortBtns[p] = b;
            }
            var seqBg = UIFactory.BoxImg("SortSeqBg", bodyRoot, 12f, 112f, 1080f, 94f, new Color(0.03f, 0.05f, 0.10f, 0.75f), false, true);
            sortSequenceText = UIFactory.Label(seqBg.transform, "", 21, UIFactory.Gold, TextAnchor.MiddleLeft, 16f, 8f, 1048f, 78f, false, true);
            UIFactory.Btn(bodyRoot, "撤销上一步", 21, UIFactory.PanelLight, UIFactory.TextMain, 12f, 34f, 220f, 54f, SortUndo);
            UpdateSortVisuals();
            SetStatus("按提示的顺序依次点击项目，选错可撤销。", UIFactory.TextDim);
        }

        private void UpdateSortVisuals()
        {
            if (sortBtns == null || sortOrig == null || sortUsed == null) return;
            int n = sortOrig.Length;
            for (int p = 0; p < n; p++)
            {
                if (sortBtns[p] != null) sortBtns[p].interactable = !sortUsed[sortOrig[p]];
            }
            if (sortSequenceText != null)
            {
                if (sortChosen.Count == 0)
                {
                    sortSequenceText.text = "已选顺序：（尚未选择）";
                }
                else
                {
                    var sb = new StringBuilder();
                    sb.Append("已选顺序：");
                    for (int i = 0; i < sortChosen.Count; i++)
                    {
                        if (i > 0) sb.Append("  →  ");
                        sb.Append(i + 1).Append(". ").Append(sortItems[sortChosen[i]]);
                    }
                    sortSequenceText.text = sb.ToString();
                }
            }
        }

        private void SortPick(int pos)
        {
            if (success || sortChosen == null || sortOrig == null) return;
            int orig = sortOrig[pos];
            if (sortUsed[orig]) return;
            sortUsed[orig] = true;
            sortChosen.Add(orig);
            if (g.Audio != null) g.Audio.PlayKey(orig);
            UpdateSortVisuals();

            int n = sortItems.Length;
            if (sortChosen.Count < n)
            {
                SetStatus("已选择 " + sortChosen.Count + " / " + n + " 项，继续选择。", UIFactory.TextDim);
                return;
            }

            var sb = new StringBuilder();
            for (int i = 0; i < sortChosen.Count; i++)
            {
                if (i > 0) sb.Append('|');
                sb.Append(sortItems[sortChosen[i]]);
            }
            if (sb.ToString() == def.answer)
            {
                ConfirmSolve();
            }
            else
            {
                SortResetState();
                Wrong("顺序不对，已重置，再想想。");
            }
        }

        private void SortResetState()
        {
            if (sortChosen == null) return;
            sortChosen.Clear();
            for (int i = 0; i < sortUsed.Length; i++) sortUsed[i] = false;
            UpdateSortVisuals();
        }

        private void SortUndo()
        {
            if (success || sortChosen == null) return;
            if (sortChosen.Count == 0) return;
            int last = sortChosen[sortChosen.Count - 1];
            sortChosen.RemoveAt(sortChosen.Count - 1);
            sortUsed[last] = false;
            UpdateSortVisuals();
            SetStatus("已撤销上一步，当前 " + sortChosen.Count + " / " + sortItems.Length + " 项。", UIFactory.TextDim);
        }

        // ============================================================
        // 6. 凯撒密文
        // ============================================================

        private static string SpaceOut(string s)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                if (i > 0) sb.Append(' ');
                sb.Append(s[i]);
            }
            return sb.ToString();
        }

        private void BuildCaesar()
        {
            string cipher = (def.data != null && def.data.Length > 0) ? def.data[0] : "";
            string shift = (def.data != null && def.data.Length > 1) ? def.data[1] : "?";
            UIFactory.Label(bodyRoot, "密 文", 18, UIFactory.TextDim, TextAnchor.MiddleLeft, 190f, 434f, 200f, 28f, true);
            var cbg = UIFactory.BoxImg("CipherBg", bodyRoot, 190f, 314f, 724f, 108f, UIFactory.PanelLight, false, true);
            UIFactory.Label(cbg.transform, SpaceOut(cipher), 50, UIFactory.Gold, TextAnchor.MiddleCenter, 12f, 8f, 700f, 92f, true, false);
            UIFactory.Label(bodyRoot, "解密规则：每个字母向前移 " + shift + " 位（如 D → A）。", 19, UIFactory.TextDim, TextAnchor.MiddleCenter, 190f, 274f, 724f, 30f);
            UIFactory.Label(bodyRoot, "你的答案", 18, UIFactory.TextDim, TextAnchor.MiddleLeft, 190f, 224f, 200f, 26f, true);
            caesarInput = UIFactory.Input(bodyRoot, "输入解密后的英文单词", 190f, 152f, 724f, 68f, 34, false, def.answer.Length + 4);
            caesarInput.onEndEdit.AddListener(delegate(string s)
            {
                if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) CaesarSubmit();
            });
            UIFactory.Btn(bodyRoot, "提交答案", 25, UIFactory.Gold, UIFactory.Ink, 402f, 64f, 300f, 58f, CaesarSubmit);
            SetStatus("在输入框里填写解密后的英文单词。", UIFactory.TextDim);
        }

        private void CaesarSubmit()
        {
            if (success || def == null || caesarInput == null) return;
            string s = GameUtil.Normalize(caesarInput.text);
            if (s == def.answer) ConfirmSolve();
            else Wrong("解出来还差一点，再检查字母的移位。");
        }

        // ============================================================
        // 7. 知识问答
        // ============================================================

        private void BuildQuiz()
        {
            string[] src = def.data;
            int n = src.Length;
            quizBtns = new Button[n];
            int[] order = new int[n];
            for (int i = 0; i < n; i++) order[i] = i;
            var rnd = new System.Random(def.id * 53 + 11);
            for (int i = n - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                int t = order[i]; order[i] = order[j]; order[j] = t;
            }
            // 正确选项原本在第一位，打乱时避免它总留在第一项。
            if (order[0] == 0 && n > 1)
            {
                int t = order[0]; order[0] = order[n - 1]; order[n - 1] = t;
            }

            quizOptions = new string[n];
            for (int p = 0; p < n; p++)
            {
                quizOptions[p] = src[order[p]];
                int pos = p;
                string label = ((char)('A' + p)) + ".  " + quizOptions[p];
                float y = 45f + (n - 1 - p) * (84f + 18f);
                Button b = UIFactory.Btn(bodyRoot, label, 26, UIFactory.PanelLight, UIFactory.TextMain, 32f, y, 1040f, 84f, () => QuizPick(pos));
                quizBtns[p] = b;
            }
            SetStatus("点击你认为正确的选项。", UIFactory.TextDim);
        }

        private void QuizPick(int pos)
        {
            if (success || quizBtns == null || quizOptions == null) return;
            if (pos < 0 || pos >= quizBtns.Length) return;
            Button b = quizBtns[pos];
            if (b == null) return;

            if (quizOptions[pos] == def.answer)
            {
                Image img = b.GetComponent<Image>();
                if (img != null) img.color = GoodOptionColor;
                ConfirmSolve();
                return;
            }

            b.interactable = false;
            Image wimg = b.GetComponent<Image>();
            if (wimg != null) wimg.color = BadOptionColor;
            Wrong("这个选项不对，再想想。");
        }

        // ============================================================
        // 8. 联动阀门
        // ============================================================

        private void BuildValve()
        {
            valveVals = new int[4];
            valveTargets = new int[4];
            valveValueTexts = new Text[4];
            valveTargetTexts = new Text[4];
            string[] parts = def.data[0].Split(',');
            for (int i = 0; i < 4; i++)
            {
                int t = 0;
                if (i < parts.Length) int.TryParse(parts[i].Trim(), out t);
                valveTargets[i] = Mathf.Clamp(t, 0, 3);
            }
            UIFactory.Label(bodyRoot, "每次旋转：本阀 +1，右邻阀 +1（4 号的右边是 1 号）", 19, UIFactory.TextDim, TextAnchor.MiddleCenter, 0f, 408f, 1104f, 30f);
            float cw = 200f, gap = 28f, gx = 110f;
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                float x = gx + i * (cw + gap);
                var tbg = UIFactory.BoxImg("ValveTarget" + i, bodyRoot, x, 320f, cw, 56f, new Color(1f, 1f, 1f, 0.06f), false, true);
                valveTargetTexts[idx] = UIFactory.Label(tbg.transform, "目标 " + valveTargets[idx], 26, UIFactory.Gold, TextAnchor.MiddleCenter, 4f, 4f, cw - 8f, 48f, true, false);
                var vbg = UIFactory.BoxImg("ValveValue" + i, bodyRoot, x, 160f, cw, 148f, UIFactory.PanelLight, false, true);
                valveValueTexts[idx] = UIFactory.Label(vbg.transform, "0", 76, UIFactory.TextMain, TextAnchor.MiddleCenter, 0f, 0f, cw, 148f, true, false);
                UIFactory.Btn(bodyRoot, "旋转 +1", 24, UIFactory.Gold, UIFactory.Ink, x + 10f, 66f, cw - 20f, 68f, () => ValveTurn(idx));
            }
            UpdateValveVisuals();
            SetStatus("旋转阀门改变读数，把所有读数调到目标值。", UIFactory.TextDim);
        }

        private void ValveTurn(int idx)
        {
            if (success || valveVals == null) return;
            valveVals[idx] = (valveVals[idx] + 1) % 4;
            int right = (idx + 1) % 4;
            valveVals[right] = (valveVals[right] + 1) % 4;
            if (g.Audio != null) g.Audio.PlayKey(idx * 2);
            UpdateValveVisuals();

            bool all = true;
            for (int i = 0; i < 4; i++) if (valveVals[i] != valveTargets[i]) { all = false; break; }
            if (all) ConfirmSolve();
            else SetStatus("继续旋转；让四个读数同时等于上方的目标值。", UIFactory.TextDim);
        }

        private void UpdateValveVisuals()
        {
            for (int i = 0; i < 4; i++)
            {
                if (valveValueTexts[i] == null) continue;
                bool ok = valveVals[i] == valveTargets[i];
                valveValueTexts[i].text = valveVals[i].ToString();
                valveValueTexts[i].color = ok ? UIFactory.Green : UIFactory.TextMain;
                if (valveTargetTexts[i] != null) valveTargetTexts[i].color = ok ? UIFactory.Green : UIFactory.Gold;
            }
        }

        // ============================================================
        // 9. 熄灯矩阵
        // ============================================================

        private void BuildLightsOut()
        {
            string initial = (def.data != null && def.data.Length > 0) ? def.data[0] : "111111111";
            lightsBits = initial.ToCharArray();
            lightImgs = new Image[9];
            lightLabels = new Text[9];
            lightsProgress = UIFactory.Label(bodyRoot, "", 24, UIFactory.Gold, TextAnchor.MiddleCenter, 0f, 434f, 1104f, 34f, true);
            float cell = 108f, gap = 12f, gx = 378f, gy = 76f;
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    int idx = r * 3 + c;
                    float x = gx + c * (cell + gap);
                    float y = gy + (2 - r) * (cell + gap);
                    Button b = UIFactory.Btn(bodyRoot, "○", 42, DarkPanel, UIFactory.TextDim, x, y, cell, cell, () => LightsPress(idx));
                    lightImgs[idx] = b.GetComponent<Image>();
                    lightLabels[idx] = b.GetComponentInChildren<Text>();
                }
            }
            UIFactory.Btn(bodyRoot, "重新开始", 21, UIFactory.PanelLight, UIFactory.TextMain, 442f, 16f, 220f, 48f, LightsReset);
            UpdateLightsVisuals();
            SetStatus("点击一盏灯会切换它和上下左右相邻的灯。", UIFactory.TextDim);
        }

        private void LightsPress(int idx)
        {
            if (success || lightsBits == null || lightsBits.Length < 9) return;
            PuzzleCatalog.ToggleLights(lightsBits, idx);
            if (g.Audio != null) g.Audio.PlayKey(idx);
            UpdateLightsVisuals();
            int lit = LightsLitCount();
            if (lit == 9) ConfirmSolve();
            else SetStatus("已点亮 " + lit + " / 9 盏灯，再想想哪几格需要按。", UIFactory.TextDim);
        }

        private void LightsReset()
        {
            if (success || def == null) return;
            string initial = (def.data != null && def.data.Length > 0) ? def.data[0] : "111111111";
            lightsBits = initial.ToCharArray();
            UpdateLightsVisuals();
            SetStatus("已重新开始，点亮全部 9 盏灯。", UIFactory.TextDim);
        }

        private int LightsLitCount()
        {
            if (lightsBits == null) return 0;
            int n = 0;
            for (int i = 0; i < 9 && i < lightsBits.Length; i++) if (lightsBits[i] == '1') n++;
            return n;
        }

        private void UpdateLightsVisuals()
        {
            int lit = LightsLitCount();
            for (int i = 0; i < 9; i++)
            {
                if (lightImgs[i] == null || lightLabels[i] == null) continue;
                bool on = i < lightsBits.Length && lightsBits[i] == '1';
                lightImgs[i].color = on ? LightsOnColor : DarkPanel;
                lightLabels[i].text = on ? "●" : "○";
                lightLabels[i].color = on ? UIFactory.Ink : UIFactory.TextDim;
            }
            if (lightsProgress != null)
            {
                lightsProgress.text = "已点亮 " + lit + " / 9";
                lightsProgress.color = lit == 9 ? UIFactory.Green : UIFactory.Gold;
            }
        }

        // ============================================================
        // 10. 字母重组
        // ============================================================

        private void BuildWordScramble()
        {
            string scrambled = (def.data != null && def.data.Length > 0) ? def.data[0] : def.answer;
            int n = scrambled.Length;
            float tileW = 70f, tileH = 84f, gap = 10f;
            float total = n * tileW + Mathf.Max(0, n - 1) * gap;
            float x0 = (1104f - total) * 0.5f;
            UIFactory.Label(bodyRoot, "按照提示重新排列字母（也可以直接用键盘输入）", 19, UIFactory.TextDim, TextAnchor.MiddleCenter, 0f, 414f, 1104f, 28f);
            for (int i = 0; i < n; i++)
            {
                char ch = scrambled[i];
                float x = x0 + i * (tileW + gap);
                UIFactory.Btn(bodyRoot, ch.ToString(), 38, UIFactory.PanelLight, UIFactory.Gold, x, 322f, tileW, tileH, () => ScrambleAdd(ch));
            }
            UIFactory.Label(bodyRoot, "你的答案", 18, UIFactory.TextDim, TextAnchor.MiddleLeft, 190f, 268f, 200f, 26f, true);
            scrambleInput = UIFactory.Input(bodyRoot, "输入重新排列后的英文单词", 190f, 196f, 724f, 68f, 34, false, 20);
            scrambleInput.onEndEdit.AddListener(delegate(string s)
            {
                if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) ScrambleSubmit();
            });
            UIFactory.Btn(bodyRoot, "清空", 21, UIFactory.PanelLight, UIFactory.TextMain, 246f, 112f, 140f, 58f, ScrambleClear);
            UIFactory.Btn(bodyRoot, "提交答案", 24, UIFactory.Gold, UIFactory.Ink, 402f, 112f, 300f, 58f, ScrambleSubmit);
            UIFactory.Btn(bodyRoot, "退格", 21, UIFactory.PanelLight, UIFactory.TextMain, 716f, 112f, 140f, 58f, ScrambleBackspace);
            SetStatus("点击字母块或直接打字，拼出英文单词。", UIFactory.TextDim);
        }

        private void ScrambleAdd(char ch)
        {
            if (success || scrambleInput == null) return;
            if (scrambleInput.text.Length >= 20) return;
            scrambleInput.text += ch;
            if (g.Audio != null) g.Audio.PlayKey((int)ch);
        }

        private void ScrambleBackspace()
        {
            if (success || scrambleInput == null) return;
            string t = scrambleInput.text;
            if (t.Length > 0) scrambleInput.text = t.Substring(0, t.Length - 1);
        }

        private void ScrambleClear()
        {
            if (success || scrambleInput == null) return;
            scrambleInput.text = "";
        }

        private void ScrambleSubmit()
        {
            if (success || def == null || scrambleInput == null) return;
            string s = GameUtil.Normalize(scrambleInput.text);
            if (s == def.answer) ConfirmSolve();
            else Wrong("还不对，对照提示再排一排字母。");
        }
    }
}