using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SchoolEscape
{
    /// <summary>
    /// 全部 2D 界面：主菜单、房间大厅、游戏 HUD、暂停、结算、聊天与提示。
    /// 统一用 1920×1080 参考分辨率手工排版，不依赖预制体。
    /// </summary>
    public class UIScreens : MonoBehaviour
    {
        public GameManager g;
        public Canvas canvas;
        public RectTransform CanvasTransform { get; private set; }
        private RectTransform root;
        private Image letterboxBg;
        private CanvasScaler fitScaler;
        private float lastFitScale = -1f;

        // 界面根节点
        private RectTransform menuPanel, lobbyPanel, hudPanel, endPanel, pausePanel, chatRoot, toastRoot, bannerRoot;

        // 主菜单
        private InputField menuNameInput, menuRoomInput, joinIpInput, joinPortInput;
        private Button menuModeBtn, menuAutoSearchBtn;
        private Text menuHelp, menuStatus, menuAutoSearchLabel;
        private readonly Button[] foundRoomBtns = new Button[4];
        private readonly Text[] foundRoomTexts = new Text[4];
        private readonly List<LanRoomInfo> foundRooms = new List<LanRoomInfo>();

        // 大厅
        private Text lobbyTitle, lobbySubtitle, lobbyMembersHeader, lobbyPlayers, lobbyPlayers2, lobbyPlayers3, lobbyAddress, lobbyInfo, lobbyHint, lobbyModeBtnLabel;
        private int connectingShownSecond = -1;
        private Button lobbyStartBtn, lobbyModeBtn, lobbyLeaveBtn;
        private Text lobbyWaitLabel;

        // HUD
        private Text hudZone, hudZoneSub, hudTimer, hudProgress, hudRoom, hudObjective, promptText, hudMenuBtnLabel, inventoryText;
        private RectTransform promptRoot;
        // 移动端背包弹层
        private RectTransform mobileBagPanel, bagTab0, bagTab1;
        private Text mobileBagBook, mobileBagDetail, mobileBagPageLabel, mobileBagClueText, mobileBagCluePageLabel;
        private readonly Button[] bagItemBtns = new Button[6];
        private Button bagPrevBtn, bagNextBtn, cluePrevBtn, clueNextBtn, bagTabBtn0, bagTabBtn1;
        private int bagPage, bagSelected = -1, bagTab, cluePage;
        private const int BagPageSize = 6;
        private const int CluesPerPage = 3;
        private GameObject touchRootGo;
        public bool IsMobileBagOpen { get; private set; }
        private Image progressFill;
        private Image[] zoneRowBg = new Image[10];
        private Text[] zoneRowName = new Text[10];
        private Text[] zoneRowCount = new Text[10];

        // 结算
        private Text endTimeText, endSolvedText, endPlayersText, endRoster;

        // 聊天
        private Image chatLogBg, chatBarBg;
        private Text chatText, chatHint;
        private InputField chatInput;
        private readonly List<string> chatLines = new List<string>();
        public bool IsChatOpen { get; private set; }
        public string ChatInputValue { get { return chatInput != null ? chatInput.text : ""; } }

        // 提示气泡（Toast）
        private class ToastItem
        {
            public RectTransform rt;
            public CanvasGroup group;
            public float age;
        }
        private readonly List<ToastItem> toasts = new List<ToastItem>();
        private const float ToastLife = 3.8f;

        // 顶部横幅
        private Text bannerTitle, bannerSub;
        private Image bannerLine;
        private CanvasGroup bannerGroup;
        private float bannerAge = 99f;
        private const float BannerLife = 3.4f;

        // ============================================================
        // 初始化
        // ============================================================

        public void Init(GameManager game)
        {
            g = game;

            // Canvas
            var cgo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            cgo.transform.SetParent(transform, false);
            canvas = cgo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;
            // 1920×1080 设计稿等比缩放并居中（任何宽高比都完整可见，多出的边用深色底填充）。
            var scaler = cgo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            scaler.scaleFactor = 1f;
            fitScaler = scaler;
            CanvasTransform = (RectTransform)cgo.transform;

            if (EventSystem.current == null)
            {
                var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                es.transform.SetParent(transform, false);
            }

// 菜单/大厅时用深色底填满设计稿之外的边缘；进入 HUD 后隐藏，露出 3D 场景。
            letterboxBg = UIFactory.FillImg("LetterboxBackdrop", CanvasTransform, new Color(0.024f, 0.038f, 0.068f, 1f), false, false);
            root = UIFactory.Box("Root", CanvasTransform, 0f, 0f, 1920f, 1080f);
            root.anchorMin = new Vector2(0.5f, 0.5f);
            root.anchorMax = new Vector2(0.5f, 0.5f);
            root.pivot = new Vector2(0.5f, 0.5f);
            root.anchoredPosition = Vector2.zero;
            ApplyFitScale(true);

            BuildMenu();
            BuildLobby();
            BuildHud();
            BuildTouchControls(); // 位于 HUD 之上、暂停/背包等弹层之下
            BuildEnd();
            BuildToasts();
            BuildChat();
            BuildBanner();
            BuildPause();
            BuildMobileBag();     // 最上层：打开背包时挡住触屏按键

            // 初始化隐藏所有界面
            menuPanel.gameObject.SetActive(false);
            lobbyPanel.gameObject.SetActive(false);
            hudPanel.gameObject.SetActive(false);
            endPanel.gameObject.SetActive(false);
            pausePanel.gameObject.SetActive(false);
            chatRoot.gameObject.SetActive(false);
            toastRoot.gameObject.SetActive(false);
            bannerRoot.gameObject.SetActive(false);
        }

        // ============================================================
        // 主菜单
        // ============================================================

        private void BuildMenu()
        {
            menuPanel = UIFactory.Fill("MenuPanel", root);

            UIFactory.BoxImg("MenuLeftTint", menuPanel, 0f, 0f, 980f, 1080f, new Color(0.025f, 0.045f, 0.09f, 0.66f), false, false);
            UIFactory.BoxImg("MenuTopLine", menuPanel, 0f, 1074f, 1920f, 6f, GameUtil.WithA(UIFactory.Gold, 0.8f), false, false);
            UIFactory.BoxImg("MenuBottomLine", menuPanel, 0f, 0f, 1920f, 4f, new Color(0.35f, 0.42f, 0.58f, 0.4f), false, false);

            UIFactory.Label(menuPanel, "SCHOOL ESCAPE  ·  AFTER CLASS", 21, UIFactory.Gold, TextAnchor.MiddleLeft, 110f, 948f, 780f, 30f, true);
            UIFactory.Label(menuPanel, "放学后的密室", 94, UIFactory.TextMain, TextAnchor.MiddleLeft, 98f, 824f, 900f, 112f, true);
            UIFactory.Label(menuPanel, "校 园 逃 脱", 64, UIFactory.Gold, TextAnchor.MiddleLeft, 104f, 738f, 780f, 82f, true);
            UIFactory.Label(menuPanel, "黄昏的放学铃响过，校门却在身后合上。\n十间教室、一百道谜题，和同学一起找到离开的路。", 24, UIFactory.TextDim, TextAnchor.UpperLeft, 108f, 640f, 780f, 78f);
            UIFactory.Label(menuPanel, "10 间主题教室  ·  100 道谜题  ·  局域网最多 " + LanNetwork.MaxPlayers + " 人联机", 21, GameUtil.Hex("B8C7E0"), TextAnchor.MiddleLeft, 108f, 596f, 800f, 32f, true);

            UIFactory.Btn(menuPanel, "单人探索", 28, UIFactory.Gold, UIFactory.Ink, 108f, 498f, 380f, 70f, () => g.StartSingleGame());
            UIFactory.Btn(menuPanel, "创建房间", 28, UIFactory.PanelLight, UIFactory.TextMain, 108f, 412f, 380f, 70f, () => g.CreateRoom());
            UIFactory.Btn(menuPanel, "加入房间", 28, UIFactory.PanelLight, UIFactory.TextMain, 108f, 326f, 380f, 70f, () => g.JoinRoom());
            UIFactory.Btn(menuPanel, "退出游戏", 23, new Color(0.20f, 0.12f, 0.16f, 0.9f), UIFactory.TextDim, 108f, 248f, 380f, 56f, QuitGame);

            UIFactory.Label(menuPanel, "v1.0  ·  Unity 程序化校园  ·  同一 Wi-Fi 直连", 17, new Color(0.62f, 0.68f, 0.80f, 0.9f), TextAnchor.MiddleLeft, 108f, 26f, 700f, 26f);

            // 右侧设置面板
            var settings = UIFactory.Box("Settings", menuPanel, 1180f, 110f, 640f, 860f);
            UIFactory.Img(settings, new Color(0.055f, 0.08f, 0.14f, 0.88f), UIFactory.Rounded, true, true);
            UIFactory.BoxImg("SettingsAccent", settings, 36f, 842f, 80f, 5f, UIFactory.Gold, false, false);

            UIFactory.Label(settings, "冒险设置", 30, UIFactory.TextMain, TextAnchor.MiddleLeft, 36f, 790f, 560f, 42f, true);
            UIFactory.Label(settings, "你的名字", 18, UIFactory.TextDim, TextAnchor.MiddleLeft, 36f, 744f, 560f, 28f);
            menuNameInput = UIFactory.Input(settings, "输入名字（最多 10 个字）", 36f, 690f, 560f, 52f, 24, false, 10);
            menuNameInput.text = g.localName;

            UIFactory.Label(settings, "房间名称（创建房间时使用，可留空）", 18, UIFactory.TextDim, TextAnchor.MiddleLeft, 36f, 654f, 560f, 28f);
            menuRoomInput = UIFactory.Input(settings, "给房间起个名字（最多 16 个字）", 36f, 600f, 560f, 52f, 22, false, 16);

            UIFactory.Label(settings, "谜题规模（房主可在房间大厅切换）", 18, UIFactory.TextDim, TextAnchor.MiddleLeft, 36f, 566f, 560f, 28f);
            menuModeBtn = UIFactory.Btn(settings, "谜题规模：100 题（完整校园）", 22, UIFactory.PanelLight, UIFactory.TextMain, 36f, 512f, 560f, 52f, () => g.ToggleMode());

            UIFactory.BoxImg("SettingsDivider", settings, 36f, 496f, 560f, 2f, new Color(0.4f, 0.48f, 0.62f, 0.35f), false, false);

            UIFactory.Label(settings, "加入房间  ·  主机地址（局域网 IP）", 18, UIFactory.TextDim, TextAnchor.MiddleLeft, 36f, 462f, 560f, 28f);
            joinIpInput = UIFactory.Input(settings, "例如 192.168.1.20", 36f, 404f, 370f, 54f, 22, false, 40);
            joinPortInput = UIFactory.Input(settings, "端口 7777", 422f, 404f, 174f, 54f, 22, true, 5);
            joinPortInput.text = LanNetwork.DefaultPort.ToString();

            menuAutoSearchBtn = UIFactory.Btn(settings, "自动搜索房间（同一 Wi-Fi）", 21, new Color(0.16f, 0.30f, 0.44f, 0.95f), UIFactory.TextMain, 36f, 340f, 568f, 48f, () => g.StartAutoSearch());
            menuAutoSearchLabel = menuAutoSearchBtn.GetComponentInChildren<Text>();
            menuHelp = UIFactory.Label(settings, "", 15, UIFactory.TextDim, TextAnchor.UpperLeft, 36f, 294f, 568f, 42f);
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                Button row = UIFactory.Btn(settings, "", 15, UIFactory.PanelLight, UIFactory.TextMain, 36f, 246f - i * 42f, 568f, 36f, () => OnFoundRoomClicked(idx));
                foundRoomBtns[i] = row;
                foundRoomTexts[i] = row.GetComponentInChildren<Text>();
                if (foundRoomTexts[i] != null) foundRoomTexts[i].alignment = TextAnchor.MiddleLeft;
                row.gameObject.SetActive(false);
            }
            menuStatus = UIFactory.Label(settings, "", 16, UIFactory.TextDim, TextAnchor.UpperLeft, 36f, 48f, 568f, 68f);
            UIFactory.Label(settings, "TCP 直连 + UDP 自动发现，无需外网服务器；请允许防火墙访问本程序。", 14, new Color(0.55f, 0.61f, 0.74f), TextAnchor.MiddleLeft, 36f, 10f, 568f, 28f);
        }

        private void OnFoundRoomClicked(int idx)
        {
            if (g != null && idx >= 0 && idx < foundRooms.Count) g.JoinFoundRoom(foundRooms[idx]);
        }

        public void SetAutoSearchState(bool searching, int foundCount, bool reset)
        {
            if (menuAutoSearchBtn != null) menuAutoSearchBtn.interactable = !searching;
            if (menuAutoSearchLabel != null)
                menuAutoSearchLabel.text = searching ? "正在搜索同一 Wi-Fi 下的房间…" : "自动搜索房间（同一 Wi-Fi）";
            if (reset)
            {
                foundRooms.Clear();
                for (int i = 0; i < 4; i++) if (foundRoomBtns[i] != null) foundRoomBtns[i].gameObject.SetActive(false);
            }
        }

        public void ShowDiscoveredRooms(List<LanRoomInfo> rooms)
        {
            foundRooms.Clear();
            if (rooms != null) foundRooms.AddRange(rooms);
            for (int i = 0; i < 4; i++)
            {
                bool on = i < foundRooms.Count;
                if (foundRoomBtns[i] != null) foundRoomBtns[i].gameObject.SetActive(on);
                if (on && foundRoomTexts[i] != null)
                {
                    LanRoomInfo r = foundRooms[i];
                    foundRoomTexts[i].text = "  " + TrimText(r.room, 10) + "  ·  " + TrimText(r.host, 8) + "  ·  "
                        + r.players + "/" + r.maxPlayers + "  ·  " + r.address + ":" + r.port;
                }
            }
            if (foundRooms.Count > 4 && menuStatus != null)
                menuStatus.text = "发现 " + foundRooms.Count + " 个房间，仅显示前 4 个；可手动填写其余地址加入。";
        }

        public int GetFoundRoomCount()
        {
            return foundRooms.Count;
        }

        public LanRoomInfo GetFoundRoom(int idx)
        {
            return idx >= 0 && idx < foundRooms.Count ? foundRooms[idx] : null;
        }

        private void ResetDiscoveryUi()
        {
            foundRooms.Clear();
            for (int i = 0; i < 4; i++) if (foundRoomBtns[i] != null) foundRoomBtns[i].gameObject.SetActive(false);
            if (menuAutoSearchBtn != null) menuAutoSearchBtn.interactable = true;
            if (menuAutoSearchLabel != null) menuAutoSearchLabel.text = "自动搜索房间（同一 Wi-Fi）";
        }

        private void QuitGame()
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }

        public void RefreshMenu()
        {
            if (menuModeBtn == null) return;
            Text t = menuModeBtn.GetComponentInChildren<Text>();
            if (t != null)
            {
                t.text = g.mode == PuzzleMode.Full100
                    ? "谜题规模：100 题（完整校园）"
                    : "谜题规模：50 题（快速探索）";
            }
            if (menuHelp != null)
            {
                menuHelp.text = "本机地址：" + string.Join(" / ", LanNetwork.GetLocalAddresses())
                    + "\n自动搜索使用 UDP " + LanNetwork.DiscoveryPort + "，手动加入使用 TCP 端口。";
            }
            if (menuStatus != null)
            {
                menuStatus.color = UIFactory.TextDim;
                menuStatus.text = "创建房间可自定义房间名；同学可点「自动搜索房间」或手动填 IP 加入。\n同一房间内，解谜、必需品与拾取进度由房主统一同步、全员共享。";
            }
        }

        public void SetMenuStatus(string text, Color color)
        {
            if (menuStatus == null) return;
            menuStatus.text = text;
            menuStatus.color = color;
        }

        public string ReadName()
        {
            return menuNameInput != null ? menuNameInput.text : "";
        }

        public void SetName(string name)
        {
            if (menuNameInput != null) menuNameInput.text = name;
        }

        public string ReadRoomName()
        {
            return menuRoomInput != null ? menuRoomInput.text : "";
        }

        public void SetRoomName(string name)
        {
            if (menuRoomInput != null) menuRoomInput.text = name ?? "";
        }

        public string ReadJoinAddress()
        {
            if (joinIpInput == null) return "";
            string s = joinIpInput.text.Trim();
            if (s.StartsWith("http://")) s = s.Substring(7);
            if (s.StartsWith("https://")) s = s.Substring(8);
            int slash = s.IndexOf('/');
            if (slash >= 0) s = s.Substring(0, slash);
            return s.Trim();
        }

        /// <summary>供自动化联机验收写入主机地址；正常游玩由输入框填写。</summary>
        public void SetJoinAddress(string address)
        {
            if (joinIpInput != null) joinIpInput.text = address ?? "";
        }

        public void SetJoinPort(int port)
        {
            if (joinPortInput != null) joinPortInput.text = port.ToString();
        }

        /// <summary>供自动化联机验收读取主菜单底部的状态文字。</summary>
        public string GetMenuStatusText()
        {
            return menuStatus != null ? menuStatus.text : "";
        }

        public bool TryReadPort(out int port)
        {
            port = LanNetwork.DefaultPort;
            if (joinPortInput == null) return true;
            string s = joinPortInput.text.Trim();
            if (s.Length == 0) { port = LanNetwork.DefaultPort; return true; }
            int p;
            if (!int.TryParse(s, out p)) return false;
            if (p < 1024 || p > 65535) return false;
            port = p;
            return true;
        }

        // ============================================================
        // 房间大厅
        // ============================================================

        private void BuildLobby()
        {
            lobbyPanel = UIFactory.Fill("LobbyPanel", root);
            UIFactory.FillImg("Dim", lobbyPanel, new Color(0.025f, 0.04f, 0.08f, 0.55f), true);

            var card = UIFactory.Center("LobbyCard", lobbyPanel, 0f, 70f, 1280f, 720f);
            UIFactory.Img(card, new Color(0.05f, 0.075f, 0.135f, 0.96f), UIFactory.Rounded, true, true);
            UIFactory.AddPop(card.gameObject, 0.22f);
            UIFactory.CenterImg("CardAccent", card, 0f, 356f, 1160f, 5f, UIFactory.Gold, false, false);

            lobbyTitle = UIFactory.Label(card, "房间大厅", 40, UIFactory.TextMain, TextAnchor.MiddleLeft, 40f, 640f, 900f, 50f, true);
            lobbySubtitle = UIFactory.Label(card, "", 20, UIFactory.TextDim, TextAnchor.MiddleLeft, 40f, 606f, 1120f, 30f);

            UIFactory.BoxImg("MembersBg", card, 40f, 150f, 760f, 432f, new Color(0.025f, 0.045f, 0.09f, 0.62f), false, true);
            lobbyMembersHeader = UIFactory.Label(card, "房间成员  0 / " + LanNetwork.MaxPlayers, 22, UIFactory.Gold, TextAnchor.MiddleLeft, 62f, 538f, 700f, 32f, true);
            lobbyPlayers = UIFactory.Label(card, "", 24, UIFactory.TextMain, TextAnchor.UpperLeft, 62f, 166f, 716f, 356f, false, true);
            lobbyPlayers2 = UIFactory.Label(card, "", 19, UIFactory.TextMain, TextAnchor.UpperLeft, 420f, 166f, 348f, 356f, false, true);
            lobbyPlayers3 = UIFactory.Label(card, "", 15, UIFactory.TextMain, TextAnchor.UpperLeft, 522f, 166f, 224f, 356f, false, true);

            UIFactory.BoxImg("InfoBg", card, 840f, 150f, 400f, 432f, new Color(0.025f, 0.045f, 0.09f, 0.62f), false, true);
            UIFactory.Label(card, "房间信息", 22, UIFactory.Gold, TextAnchor.MiddleLeft, 862f, 538f, 360f, 32f, true);
            lobbyAddress = UIFactory.Label(card, "", 21, UIFactory.TextMain, TextAnchor.UpperLeft, 862f, 456f, 360f, 80f, true, true);
            lobbyInfo = UIFactory.Label(card, "", 19, UIFactory.TextDim, TextAnchor.UpperLeft, 862f, 300f, 360f, 146f, false, true);
            lobbyHint = UIFactory.Label(card, "", 17, new Color(0.62f, 0.68f, 0.80f), TextAnchor.UpperLeft, 862f, 164f, 360f, 130f, false, true);

            lobbyStartBtn = UIFactory.Btn(card, "开始探索", 26, UIFactory.Gold, UIFactory.Ink, 40f, 44f, 300f, 64f, () => g.HostStartGame());
            lobbyModeBtn = UIFactory.Btn(card, "当前 100 题 · 点击切换", 20, UIFactory.PanelLight, UIFactory.TextMain, 360f, 44f, 320f, 64f, () => g.ToggleMode());
            lobbyModeBtnLabel = lobbyModeBtn.GetComponentInChildren<Text>();
            lobbyLeaveBtn = UIFactory.Btn(card, "离开房间", 22, new Color(0.22f, 0.12f, 0.16f, 0.95f), UIFactory.TextMain, 940f, 44f, 300f, 64f, () => g.LeaveToMenu());
            lobbyWaitLabel = UIFactory.Label(card, "等待房主开始…", 24, UIFactory.TextDim, TextAnchor.MiddleLeft, 56f, 54f, 640f, 44f, true);
        }

        public void RefreshLobby()
        {
            if (lobbyTitle == null) return;
            bool host = g.role == NetRole.Host;
            bool client = g.role == NetRole.Client;
            bool connected = client && g.myId >= 0;

            if (host)
            {
                lobbyTitle.text = "房间大厅";
                lobbySubtitle.text = "房间「" + EscapeRich(string.IsNullOrEmpty(g.roomName) ? "未命名" : g.roomName) + "」 · 等待同学加入；由房主点击「开始探索」开启校园。";
            }
            else if (connected)
            {
                lobbyTitle.text = "已加入房间";
                lobbySubtitle.text = "等待房主开始探索；你可以在下方输入框聊天。";
            }
            else
            {
                lobbyTitle.text = "正在连接主机…";
                lobbySubtitle.text = "正在向主机发送加入请求，请稍候。";
            }

            // 成员列表：最多 40 人，按人数自动切换 1 / 2 / 3 列排版
            int n = g.players.Count;
            int columnCount = n <= 10 ? 1 : (n <= 24 ? 2 : 3);
            int perCol = Mathf.Max(1, Mathf.CeilToInt(n / (float)columnCount));
            var cols = new StringBuilder[3];
            for (int c = 0; c < 3; c++) cols[c] = new StringBuilder();
            if (n == 0) cols[0].Append("<color=#9FB0CC>正在等待主机回应…</color>");
            for (int i = 0; i < n; i++)
            {
                PlayerSlot s = g.players[i];
                int col = Mathf.Min(i / perCol, columnCount - 1);
                string you = s.isLocal ? (columnCount == 1 ? "  <color=#9FB0CC>（你）</color>" : " <color=#9FB0CC>(你)</color>") : "";
                if (columnCount == 1)
                {
                    string longBadge = i == 0 ? "<color=#F4C95D>★ 房主</color>" : "<color=#7FC8F8>● 同学</color>";
                    cols[col].Append(longBadge).Append("   <color=#F2F4F8>").Append(EscapeRich(s.name)).Append("</color>").Append(you);
                }
                else
                {
                    string badge = i == 0 ? "<color=#F4C95D>★</color>" : "<color=#7FC8F8>●</color>";
                    string role = i == 0 ? (columnCount == 2 ? "房主 " : "主 ") : "";
                    cols[col].Append(badge).Append(role).Append("<color=#F2F4F8>").Append(EscapeRich(s.name)).Append("</color>").Append(you);
                }
                if ((i % perCol) != perCol - 1 && i != n - 1) cols[col].Append("\n");
            }
            int fontSize = columnCount == 1 ? 24 : (columnCount == 2 ? 19 : 15);
            float[] colX = columnCount == 1 ? new float[] { 62f } : (columnCount == 2 ? new float[] { 62f, 420f } : new float[] { 62f, 292f, 522f });
            float[] colW = columnCount == 1 ? new float[] { 716f } : (columnCount == 2 ? new float[] { 348f, 348f } : new float[] { 224f, 224f, 224f });
            Text[] colLabels = { lobbyPlayers, lobbyPlayers2, lobbyPlayers3 };
            for (int c = 0; c < 3; c++)
            {
                bool on = c < columnCount;
                colLabels[c].gameObject.SetActive(on);
                if (!on) continue;
                colLabels[c].fontSize = fontSize;
                colLabels[c].rectTransform.anchoredPosition = new Vector2(colX[c], 166f);
                colLabels[c].rectTransform.sizeDelta = new Vector2(colW[c], 356f);
                colLabels[c].text = cols[c].ToString();
            }
            lobbyMembersHeader.text = "房间成员  " + g.players.Count + " / " + LanNetwork.MaxPlayers;

            // 信息
            string modeText = g.mode == PuzzleMode.Full100 ? "100 题（完整校园）" : "50 题（快速探索）";
            string hostName = g.players.Count > 0 ? g.players[0].name : "—";
            connectingShownSecond = -1;
            if (host)
            {
                List<string> addrs = LanNetwork.GetLocalAddresses();
                string first = addrs[0];
                string others = addrs.Count > 1 ? "\n其他网卡：" + EscapeRich(string.Join(" / ", addrs.GetRange(1, addrs.Count - 1).ToArray())) : "";
                lobbyAddress.text = "房间：" + EscapeRich(string.IsNullOrEmpty(g.roomName) ? "未命名" : g.roomName)
                    + "\n<color=#F4C95D>" + EscapeRich(first) + "</color> : " + g.port;
                lobbyInfo.text = "房主：" + EscapeRich(g.localName) + "\n谜题规模：" + modeText + "\n成员：" + g.players.Count + " / " + LanNetwork.MaxPlayers
                    + "\n\n同一 Wi-Fi 输入左侧首选 IP 加入" + others;
                lobbyHint.text = "· 上限 " + LanNetwork.MaxPlayers + " 人 · 自动搜索已开启\n· 上锁房间需要对应必需品（背包 B 查来源）\n· 解谜、必需品、拾取进度全房间共享\n· 若连不上，请允许防火墙放行 TCP " + g.port + " 与 UDP " + LanNetwork.DiscoveryPort;
            }
            else if (connected)
            {
                string room = string.IsNullOrEmpty(g.roomName) ? "房间" : g.roomName;
                lobbyAddress.text = EscapeRich(room) + "\n<color=#F4C95D>" + EscapeRich(g.connectedAddress) + " : " + g.port + "</color>";
                lobbyInfo.text = "主机：" + EscapeRich(hostName) + "\n谜题规模：" + modeText + "\n成员：" + g.players.Count + " / " + LanNetwork.MaxPlayers
                    + "\n\n谜题、必需品与拾取进度由房主统一同步，全房间共享。";
                lobbyHint.text = "· 开始后与单人模式操作一致\n· 解谜、必需品与拾取进度全房间共享\n· 队友位置与名字显示在场景中\n· 房主离开后房间会关闭";
            }
            else
            {
                lobbyAddress.text = EscapeRich(g.connectedAddress) + " : " + g.port;
                lobbyInfo.text = "正在等待主机的欢迎消息…\n如果长时间没有响应，请检查主机 IP、端口、房主是否已开始游戏以及防火墙。";
                lobbyHint.text = "连接建立后，这里会显示主机、谜题规模和房间成员。";
            }

            bool roomReady = host || connected;
            lobbyStartBtn.gameObject.SetActive(host);
            lobbyModeBtn.gameObject.SetActive(host);
            lobbyWaitLabel.gameObject.SetActive(!host);
            if (host)
            {
                lobbyModeBtnLabel.text = "当前 " + (g.mode == PuzzleMode.Full100 ? "100 题" : "50 题") + " · 点击切换";
            }
            else
            {
                lobbyWaitLabel.text = connected ? "等待房主开始探索…" : "正在连接主机…";
            }
        }

        /// <summary>客户端等待房主握手时，每秒刷新一次带排查提示的连接进度。</summary>
        public void SetLobbyConnecting(float seconds, float timeout)
        {
            if (lobbyHint == null) return;
            int sec = Mathf.FloorToInt(seconds);
            if (sec == connectingShownSecond) return;
            connectingShownSecond = sec;
            lobbyHint.text = "· 正在持续发送加入请求：" + sec + " / " + Mathf.CeilToInt(timeout) + " 秒\n"
                + "· 请确认房主已建房且仍在大厅（未开始探索）\n"
                + "· 地址要填房主界面“局域网地址”的首选 IP\n"
                + "· 连不上时请允许防火墙放行 SchoolEscape.exe / TCP " + g.port;
        }

        private static string EscapeRich(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("<", "＜").Replace(">", "＞");
        }

        // ============================================================
        // 游戏 HUD
        // ============================================================

        private void BuildHud()
        {
            hudPanel = UIFactory.Fill("HudPanel", root);

            // 顶栏
            UIFactory.BoxImg("TopBar", hudPanel, 0f, 1004f, 1920f, 76f, new Color(0.035f, 0.055f, 0.11f, 0.84f), false, false);
            UIFactory.BoxImg("TopBarLine", hudPanel, 0f, 1002f, 1920f, 3f, GameUtil.WithA(UIFactory.Gold, 0.55f), false, false);
            hudZone = UIFactory.Label(hudPanel, "中央广场", 28, UIFactory.TextMain, TextAnchor.MiddleLeft, 28f, 1031f, 620f, 36f, true);
            hudZoneSub = UIFactory.Label(hudPanel, "", 17, UIFactory.TextDim, TextAnchor.MiddleLeft, 28f, 1009f, 640f, 24f);
            hudTimer = UIFactory.Label(hudPanel, "00:00", 32, UIFactory.TextMain, TextAnchor.MiddleCenter, 780f, 1022f, 170f, 40f, true);
            hudProgress = UIFactory.Label(hudPanel, "0 / 0", 23, UIFactory.Gold, TextAnchor.MiddleLeft, 1000f, 1030f, 260f, 34f, true);
            UIFactory.BoxImg("ProgBg", hudPanel, 1000f, 1013f, 300f, 6f, new Color(0.30f, 0.36f, 0.48f, 0.55f), false, false);
            progressFill = UIFactory.BoxImg("ProgFill", hudPanel, 1000f, 1013f, 0f, 6f, UIFactory.Gold, false, false);
            hudRoom = UIFactory.Label(hudPanel, "", 20, UIFactory.TextDim, TextAnchor.MiddleRight, 1240f, 1030f, 420f, 34f);
            if (!TouchControls.Active)
            {
                var hudMenuBtn = UIFactory.Btn(hudPanel, "菜单 (Esc)", 19, UIFactory.PanelLight, UIFactory.TextMain, 1736f, 1017f, 154f, 46f, () => g.SetPaused(true));
                hudMenuBtnLabel = hudMenuBtn.GetComponentInChildren<Text>();
            }

            // 目标卡片
            UIFactory.BoxImg("ObjectiveBg", hudPanel, 24f, 892f, 472f, 92f, new Color(0.035f, 0.055f, 0.11f, 0.74f), false, true);
            UIFactory.BoxImg("ObjectiveAccent", hudPanel, 24f, 892f, 6f, 92f, UIFactory.Gold, false, false);
            UIFactory.Label(hudPanel, "当前目标", 16, UIFactory.Gold, TextAnchor.MiddleLeft, 44f, 956f, 300f, 22f, true);
            hudObjective = UIFactory.Label(hudPanel, "", 20, UIFactory.TextMain, TextAnchor.UpperLeft, 44f, 906f, 436f, 46f);

            // 桌面端右侧信息面板 + 键盘提示；触屏模式下隐藏，背包信息改由触屏「背包」键弹出
            if (!TouchControls.Active)
            {
                UIFactory.BoxImg("ZonePanelBg", hudPanel, 1648f, 292f, 256f, 506f, new Color(0.035f, 0.055f, 0.11f, 0.72f), false, true);
                UIFactory.Label(hudPanel, "校园探索进度", 18, UIFactory.Gold, TextAnchor.MiddleLeft, 1666f, 760f, 220f, 28f, true);
                UIFactory.Label(hudPanel, "上锁房间需对应必需品（B）", 14, UIFactory.TextDim, TextAnchor.MiddleLeft, 1666f, 302f, 232f, 24f);

                for (int z = 0; z < 10; z++)
                {
                    float bgY = 716f - z * 42f;
                    zoneRowBg[z] = UIFactory.BoxImg("ZoneRowBg" + z, hudPanel, 1656f, bgY, 240f, 36f, new Color(1f, 1f, 1f, 0.03f), false, true);
                }
                for (int z = 0; z < 10; z++)
                {
                    float bgY = 716f - z * 42f;
                    zoneRowName[z] = UIFactory.Label(hudPanel, (z + 1).ToString("00") + "  " + ZoneInfo.All[z].name, 19, UIFactory.TextDim, TextAnchor.MiddleLeft, 1666f, bgY + 3f, 178f, 30f);
                    zoneRowCount[z] = UIFactory.Label(hudPanel, "0/0", 17, UIFactory.TextDim, TextAnchor.MiddleRight, 1820f, bgY + 4f, 68f, 28f);
                }

                UIFactory.BoxImg("BagPanelBg", hudPanel, 1648f, 108f, 256f, 166f, new Color(0.035f, 0.055f, 0.11f, 0.72f), false, true);
                UIFactory.Label(hudPanel, "背包物品", 18, UIFactory.Gold, TextAnchor.MiddleLeft, 1666f, 242f, 220f, 26f, true);
                inventoryText = UIFactory.Label(hudPanel, "", 16, UIFactory.TextMain, TextAnchor.UpperLeft, 1666f, 118f, 232f, 118f);

                UIFactory.Label(hudPanel, "WASD 移动 · 鼠标观察 · V 切换视角 · B 背包/图鉴 · E 互动 · F 手电筒 · Enter 聊天 · Esc 菜单", 16, new Color(0.65f, 0.71f, 0.84f, 0.9f), TextAnchor.MiddleLeft, 24f, 14f, 1420f, 26f);
            }

            // 准星
            UIFactory.CircleImg("Crosshair", hudPanel, 0f, 0f, 5f, new Color(1f, 1f, 1f, 0.82f), false);

            // 互动提示条（触屏时上移避开右下按键与聊天栏）
            promptRoot = UIFactory.Box("PromptRoot", hudPanel, 710f, TouchControls.Active ? 196f : 150f, 500f, 52f);
            UIFactory.FillImg("Bg", promptRoot, new Color(0.04f, 0.06f, 0.12f, 0.9f), false, true);
            UIFactory.BoxImg("Accent", promptRoot, 0f, 0f, 5f, 52f, UIFactory.Gold, false, false);
            promptText = UIFactory.FillLabel(promptRoot, "", 22, UIFactory.TextMain, TextAnchor.MiddleCenter, true);
            promptText.rectTransform.offsetMin = new Vector2(14f, 3f);
            promptText.rectTransform.offsetMax = new Vector2(-14f, -3f);
            promptRoot.gameObject.SetActive(false);
        }

        public void RefreshHud()
        {
            if (hudZone == null) return;

            if (g.currentZone < 0)
            {
                string area = string.IsNullOrEmpty(g.CurrentArea) ? "中央广场" : g.CurrentArea;
                hudZone.text = area;
                hudZone.color = UIFactory.TextMain;
                if (area == "校门") hudZoneSub.text = "青藤高级中学 · 黄昏的放学时分";
                else if (area == "食堂") hudZoneSub.text = "食堂 · 打饭窗口与长桌";
                else if (area == "停车棚") hudZoneSub.text = "停车棚 · 自行车与工具柜";
                else if (area == "操场") hudZoneSub.text = "操场 · 跑道、球场与看台";
                else hudZoneSub.text = "青藤高级中学 · 开放校园自由探索";
                hudZoneSub.color = UIFactory.TextDim;
            }
            else
            {
                int z = g.currentZone;
                ZoneInfo info = ZoneInfo.All[z];
                hudZone.text = (z + 1).ToString("00") + "  " + info.name;
                hudZone.color = Color.Lerp(Color.white, info.accent, 0.35f);
                hudZoneSub.text = info.subtitle + " · " + info.blurb;
                hudZoneSub.color = Color.Lerp(UIFactory.TextDim, info.accent, 0.4f);
            }

            hudProgress.text = "谜题  " + g.SolvedTotal + " / " + g.ActiveCount;
            float frac = g.ActiveCount > 0 ? Mathf.Clamp01((float)g.SolvedTotal / g.ActiveCount) : 0f;
            progressFill.rectTransform.sizeDelta = new Vector2(300f * frac, 6f);

            string modeName = g.mode == PuzzleMode.Full100 ? "100 题" : "50 题";
            hudRoom.text = modeName + " · " + (g.role == NetRole.None ? "单人探索" : g.PlayerCount + " / " + LanNetwork.MaxPlayers + " 人房间");
            hudObjective.text = g.GetObjectiveText();

            if (zoneRowName[0] != null)
            {
                for (int z = 0; z < 10; z++)
                {
                    int cnt = g.ZoneSolved(z);
                    int tot = g.ZoneTotal(z);
                    bool current = g.currentZone == z;
                    bool access = g.CanAccessZone(z);
                    zoneRowCount[z].text = cnt + "/" + tot;
                    zoneRowCount[z].color = (tot > 0 && cnt >= tot) ? UIFactory.Green : (current ? Color.Lerp(Color.white, ZoneInfo.All[z].accent, 0.5f) : UIFactory.TextDim);
                    zoneRowName[z].color = access ? (current ? UIFactory.TextMain : new Color(0.82f, 0.86f, 0.94f, 0.92f)) : new Color(0.44f, 0.49f, 0.60f, 0.85f);
                    zoneRowName[z].fontStyle = current ? FontStyle.Bold : FontStyle.Normal;
                    zoneRowBg[z].color = current ? GameUtil.WithA(ZoneInfo.All[z].accent, 0.24f) : new Color(1f, 1f, 1f, 0.03f);
                }
            }
            RefreshInventory();
            if (IsMobileBagOpen) RefreshMobileBag();
        }

        public void RefreshInventory()
        {
            if (inventoryText == null || g == null) return;
            int n = g.inventory.Count;
            if (n == 0)
            {
                inventoryText.text = "（空）\n在教室里仔细找找，\n钥匙和线索都藏在物件里。";
                inventoryText.color = UIFactory.TextDim;
                return;
            }
            inventoryText.color = UIFactory.TextMain;
            var sb = new System.Text.StringBuilder();
            int shown = 0;
            for (int i = n - 1; i >= 0 && shown < 5; i--, shown++)
            {
                if (shown > 0) sb.Append("\n");
                sb.Append("· ").Append(g.inventory[i]);
            }
            if (n > 5) sb.Append("\n… 共 ").Append(n).Append(" 件物品");
            inventoryText.text = sb.ToString();
        }

        // ============================================================
        // 移动端背包 / 区域进度弹层 + 触屏按键层
        // ============================================================

        private void BuildTouchControls()
        {
            if (!TouchControls.Active) return;
            touchRootGo = new GameObject("TouchControls");
            touchRootGo.transform.SetParent(transform, false);
            touchRootGo.AddComponent<TouchControls>().Init(this, CanvasTransform);
            touchRootGo.SetActive(false);
        }

        private Button BagBtn(Transform parent, string label, int size, Color bg, Color fg, float cx, float cy, float w, float h, System.Action onClick)
        {
            return UIFactory.Btn(parent, label, size, bg, fg, 630f + cx - w * 0.5f, 380f + cy - h * 0.5f, w, h, onClick);
        }

        private void BuildMobileBag()
        {
            mobileBagPanel = UIFactory.Fill("MobileBagPanel", root);
            UIFactory.FillImg("Dim", mobileBagPanel, new Color(0.01f, 0.02f, 0.05f, 0.82f), true);

            var card = UIFactory.Center("BagCard", mobileBagPanel, 0f, 0f, 1260f, 760f);
            UIFactory.Img(card, new Color(0.055f, 0.085f, 0.15f, 0.988f), UIFactory.Rounded, true, true);
            UIFactory.AddPop(card.gameObject, 0.16f);
            UIFactory.CenterImg("BagAccent", card, 0f, 366f, 1160f, 5f, UIFactory.Gold, false, false);
            UIFactory.CenterLabel(card, "背包  ·  物品详情  ·  线索笔记  ·  必需品图鉴", 34, UIFactory.TextMain, TextAnchor.MiddleCenter, 0f, 342f, 1080f, 46f, true);
            UIFactory.CenterLabel(card, "所有物品与线索永久保留。点选物品看详情；解开的谜题自动记入线索笔记，密码再也不用背。", 15, UIFactory.TextDim, TextAnchor.MiddleCenter, 0f, 308f, 1140f, 26f);

            // 分页标签
            bagTabBtn0 = BagBtn(card, "背包 · 物品 · 图鉴", 19, new Color(0.24f, 0.36f, 0.58f, 1f), UIFactory.Gold, -122f, 264f, 236f, 38f, () => SetBagTab(0));
            bagTabBtn1 = BagBtn(card, "线索笔记", 19, UIFactory.PanelLight, UIFactory.TextMain, 122f, 264f, 236f, 38f, () => SetBagTab(1));
            bagTab0 = UIFactory.Fill("BagTab0", card);
            bagTab1 = UIFactory.Fill("BagTab1", card);

            // ---------- 第 1 页：背包列表 + 物品详情 + 必需品图鉴 ----------
            UIFactory.CenterLabel(bagTab0, "背包物品", 19, UIFactory.Gold, TextAnchor.MiddleLeft, -432f, 224f, 320f, 28f, true);
            UIFactory.CenterLabel(bagTab0, "物品详情", 19, UIFactory.Gold, TextAnchor.MiddleLeft, -28f, 224f, 372f, 28f, true);
            UIFactory.CenterLabel(bagTab0, "必需品图鉴", 19, UIFactory.Gold, TextAnchor.MiddleLeft, 370f, 224f, 360f, 28f, true);
            UIFactory.CenterImg("BagDividerA", bagTab0, -232f, 8f, 2f, 396f, new Color(0.35f, 0.42f, 0.58f, 0.35f), false, false);
            UIFactory.CenterImg("BagDividerB", bagTab0, 184f, 8f, 2f, 396f, new Color(0.35f, 0.42f, 0.58f, 0.35f), false, false);

            for (int i = 0; i < BagPageSize; i++)
            {
                int slot = i;
                Button btn = BagBtn(bagTab0, "", 15, UIFactory.PanelLight, UIFactory.TextMain, -432f, 178f - i * 48f, 324f, 40f, () => SelectBagItemSlot(slot));
                Text lbl = btn.GetComponentInChildren<Text>();
                lbl.alignment = TextAnchor.MiddleLeft;
                bagItemBtns[i] = btn;
            }
            bagPrevBtn = BagBtn(bagTab0, "◀ 上页", 15, UIFactory.PanelLight, UIFactory.TextMain, -540f, -104f, 98f, 34f, () => ChangeBagPage(-1));
            mobileBagPageLabel = UIFactory.CenterLabel(bagTab0, "0 / 0", 15, UIFactory.TextDim, TextAnchor.MiddleCenter, -432f, -104f, 110f, 28f);
            bagNextBtn = BagBtn(bagTab0, "下页 ▶", 15, UIFactory.PanelLight, UIFactory.TextMain, -326f, -104f, 98f, 34f, () => ChangeBagPage(1));
            UIFactory.CenterLabel(bagTab0, "◆ 金色是必需品，◇ 蓝色是线索物品。\n所有物品在整局中永久保留、不会消耗。\n\n点左侧的物品，中间会显示它的用途、来源与描述。", 13, UIFactory.TextDim, TextAnchor.UpperLeft, -432f, -204f, 318f, 150f);

            var detailRt = UIFactory.Center("BagDetailBody", bagTab0, -28f, 6f, 372f, 404f);
            mobileBagDetail = UIFactory.LabelOn(detailRt, "", 15, UIFactory.TextMain, TextAnchor.UpperLeft, false, true);

            var bookRt = UIFactory.Center("BagBookBody", bagTab0, 370f, 6f, 360f, 404f);
            mobileBagBook = UIFactory.LabelOn(bookRt, "", 13, UIFactory.TextMain, TextAnchor.UpperLeft, false, true);

            // ---------- 第 2 页：线索笔记（每页 3 条，最新在前） ----------
            UIFactory.CenterLabel(bagTab1, "线索笔记 · 题目 · 答案 · 所得物品与描述", 19, UIFactory.Gold, TextAnchor.MiddleLeft, 0f, 220f, 1120f, 30f, true);
            var clueRt = UIFactory.Center("BagClueBody", bagTab1, 0f, 28f, 1120f, 430f);
            mobileBagClueText = UIFactory.LabelOn(clueRt, "", 15, UIFactory.TextMain, TextAnchor.UpperLeft, false, true);
            UIFactory.CenterLabel(bagTab1, "解开的每一道谜题都会自动记录；打开背包点「线索笔记」即可回看。", 13, UIFactory.TextDim, TextAnchor.MiddleCenter, 0f, -218f, 1000f, 24f);
            cluePrevBtn = BagBtn(bagTab1, "◀ 上一页", 15, UIFactory.PanelLight, UIFactory.TextMain, -100f, -284f, 150f, 38f, () => ChangeCluePage(-1));
            mobileBagCluePageLabel = UIFactory.CenterLabel(bagTab1, "0 / 0", 15, UIFactory.TextDim, TextAnchor.MiddleCenter, 0f, -284f, 160f, 30f);
            clueNextBtn = BagBtn(bagTab1, "下一页 ▶", 15, UIFactory.PanelLight, UIFactory.TextMain, 100f, -284f, 150f, 38f, () => ChangeCluePage(1));

            UIFactory.CenterLabel(card, "B / I 开关背包 · Esc 关闭 · 手机端点右下角「背包」", 14, UIFactory.TextDim, TextAnchor.MiddleCenter, 0f, -354f, 900f, 22f);
            UIFactory.Btn(card, "×", 26, UIFactory.PanelLight, UIFactory.TextMain, 1190f, 704f, 52f, 38f, CloseMobileBag);

            bagTab = 0;
            bagTab1.gameObject.SetActive(false);
        }

        private static string ClipText(string s, int max)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Length <= max ? s : s.Substring(0, max - 1) + "…";
        }

        public void SetBagTab(int tab)
        {
            bagTab = tab == 1 ? 1 : 0;
            RefreshMobileBag();
        }

        private void SelectBagItemSlot(int slot)
        {
            if (g == null) return;
            int idx = bagPage * BagPageSize + slot;
            if (idx < 0 || idx >= g.inventory.Count) return;
            bagSelected = idx;
            RefreshMobileBag();
        }

        private void ChangeBagPage(int delta)
        {
            if (g == null) return;
            int pages = Mathf.Max(1, Mathf.CeilToInt(g.inventory.Count / (float)BagPageSize));
            int np = Mathf.Clamp(bagPage + delta, 0, pages - 1);
            if (np == bagPage) return;
            bagPage = np;
            if (g.inventory.Count > 0)
                bagSelected = Mathf.Min(g.inventory.Count - 1, bagPage * BagPageSize + BagPageSize - 1);
            RefreshMobileBag();
        }

        private void ChangeCluePage(int delta)
        {
            if (g == null) return;
            int pages = Mathf.Max(1, Mathf.CeilToInt(g.clueNotes.Count / (float)CluesPerPage));
            int np = Mathf.Clamp(cluePage + delta, 0, pages - 1);
            if (np == cluePage) return;
            cluePage = np;
            RefreshMobileBag();
        }

        private static string FormatClueAnswer(string answer)
        {
            if (string.IsNullOrEmpty(answer)) return "";
            string a = answer.Replace("|", " → ");
            bool binary = a.Length >= 7;
            if (binary)
            {
                for (int i = 0; i < a.Length; i++)
                    if (a[i] != '0' && a[i] != '1' && a[i] != ' ') { binary = false; break; }
            }
            if (binary) return "已按题目提示的顺序完成（记录：" + a + "）";
            return a;
        }

        public void RefreshMobileBag()
        {
            if (mobileBagPanel == null || g == null || bagTab0 == null) return;
            int invCount = g.inventory.Count;
            int bagPages = Mathf.Max(1, Mathf.CeilToInt(invCount / (float)BagPageSize));
            bagPage = Mathf.Clamp(bagPage, 0, bagPages - 1);
            if (invCount == 0) bagSelected = -1;
            else
            {
                if (bagSelected < 0 || bagSelected >= invCount) bagSelected = invCount - 1;
            }

            // 标签状态
            bool tab0Active = bagTab == 0;
            bagTab0.gameObject.SetActive(tab0Active);
            bagTab1.gameObject.SetActive(!tab0Active);
            Color activeBg = new Color(0.24f, 0.36f, 0.58f, 1f);
            Color inactiveBg = new Color(0.10f, 0.14f, 0.23f, 1f);
            if (bagTabBtn0 != null)
            {
                bagTabBtn0.image.color = tab0Active ? activeBg : inactiveBg;
                Text t = bagTabBtn0.GetComponentInChildren<Text>();
                if (t != null) t.color = tab0Active ? UIFactory.Gold : UIFactory.TextMain;
            }
            if (bagTabBtn1 != null)
            {
                bagTabBtn1.image.color = !tab0Active ? activeBg : inactiveBg;
                Text t = bagTabBtn1.GetComponentInChildren<Text>();
                if (t != null) t.color = !tab0Active ? UIFactory.Gold : UIFactory.TextMain;
            }

            // ---- 背包列表 ----
            Color selBg = new Color(0.85f, 0.67f, 0.30f, 1f);
            Color normalBg = new Color(0.10f, 0.14f, 0.23f, 1f);
            for (int i = 0; i < BagPageSize; i++)
            {
                Button btn = bagItemBtns[i];
                if (btn == null) continue;
                int idx = bagPage * BagPageSize + i;
                bool has = idx < invCount;
                btn.gameObject.SetActive(has);
                if (!has) continue;
                string item = g.inventory[idx];
                bool key = NecessityCatalog.IsGateItem(item);
                bool sel = idx == bagSelected;
                Text lbl = btn.GetComponentInChildren<Text>();
                if (lbl != null)
                {
                    lbl.text = (key ? "◆ " : "◇ ") + ClipText(item, 15);
                    lbl.color = sel ? new Color(0.08f, 0.10f, 0.15f, 1f) : (key ? UIFactory.Gold : UIFactory.TextMain);
                }
                Image img = btn.targetGraphic as Image;
                if (img != null) img.color = sel ? selBg : normalBg;
            }
            if (mobileBagPageLabel != null) mobileBagPageLabel.text = invCount == 0 ? "0 / 0" : (bagPage + 1) + " / " + bagPages;
            if (bagPrevBtn != null) bagPrevBtn.interactable = bagPage > 0;
            if (bagNextBtn != null) bagNextBtn.interactable = bagPage < bagPages - 1;

            // ---- 物品详情 ----
            if (mobileBagDetail != null)
            {
                if (bagSelected < 0 || invCount == 0)
                {
                    mobileBagDetail.color = UIFactory.TextDim;
                    mobileBagDetail.text = "<color=#8FA3C4>背包还是空的。</color>\n\n在教室、办公室、食堂、停车棚和操场里仔细探索，找到的物品会永久保存在这里。\n\n点击左侧的物品，这里会显示它的用途、来源和详细描述。";
                }
                else
                {
                    mobileBagDetail.color = UIFactory.TextMain;
                    mobileBagDetail.text = g.GetItemDetails(g.inventory[bagSelected]);
                }
            }

            // ---- 必需品图鉴 ----
            if (mobileBagBook != null)
            {
                var kb = new StringBuilder();
                for (int i = 0; i < NecessityCatalog.All.Length; i++)
                {
                    NecessityDef d = NecessityCatalog.All[i];
                    bool has = g.HasItem(d.item);
                    if (i > 0) kb.Append("\n");
                    if (has)
                        kb.Append("<color=#").Append(d.hex).Append(">● ").Append(EscapeRich(d.item)).Append("  [已获得]</color>");
                    else
                        kb.Append("<color=#").Append(d.hex).Append(">○ ???  [未获得]</color>");
                    kb.Append("\n  开门：").Append(EscapeRich(d.useText));
                    kb.Append("\n  来源：").Append(EscapeRich(d.source));
                }
                mobileBagBook.text = kb.ToString();
            }

            // ---- 线索笔记 ----
            if (mobileBagClueText != null)
            {
                int total = g.clueNotes.Count;
                int cluePages = Mathf.Max(1, Mathf.CeilToInt(total / (float)CluesPerPage));
                cluePage = Mathf.Clamp(cluePage, 0, cluePages - 1);
                var cb = new StringBuilder();
                if (total == 0)
                {
                    mobileBagClueText.color = UIFactory.TextDim;
                    mobileBagClueText.text = "<color=#8FA3C4>还没有线索记录。</color>\n\n每解开一道谜题，题目、答案、获得的物品与描述都会自动记在这里。\n\n例如：\n· 讲台里的座位表 —— 便条写着「第三排第二列，柜子 1203」\n· 柜子上的数字锁 —— 答案 1203\n\n以后随时打开背包 → 线索笔记 就能回看，不需要背下来。";
                }
                else
                {
                    mobileBagClueText.color = UIFactory.TextMain;
                    for (int p = 0; p < CluesPerPage; p++)
                    {
                        int idx = total - 1 - (cluePage * CluesPerPage + p);
                        if (idx < 0) break;
                        GameManager.ClueNote n = g.clueNotes[idx];
                        if (cb.Length > 0) cb.Append("\n");
                        cb.Append("<size=18><color=#F4C95D>").Append(idx + 1).Append(". ").Append(EscapeRich(n.title)).Append("</color></size>");
                        cb.Append("  <color=#8FA3C4>").Append(ZoneInfo.All[n.zone].name).Append("</color>\n");
                        if (!string.IsNullOrEmpty(n.prompt)) cb.Append("<color=#AEBBD3>题目：</color>").Append(EscapeRich(n.prompt)).Append("\n");
                        if (!string.IsNullOrEmpty(n.answer)) cb.Append("<color=#F4C95D>答案：</color><color=#FFE7A8>").Append(EscapeRich(FormatClueAnswer(n.answer))).Append("</color>\n");
                        if (!string.IsNullOrEmpty(n.rewardDesc)) cb.Append("<color=#9CCBFF>线索 / 结果：</color>").Append(EscapeRich(n.rewardDesc)).Append("\n");
                        if (!string.IsNullOrEmpty(n.rewardItem)) cb.Append("<color=#9CCBFF>获得：</color>").Append(EscapeRich(n.rewardItem)).Append("\n");
                        if (string.IsNullOrEmpty(n.answer) && string.IsNullOrEmpty(n.rewardDesc) && string.IsNullOrEmpty(n.rewardItem))
                            cb.Append("谜题已解开，此处没有额外的文字线索。\n");
                    }
                }
                mobileBagClueText.text = cb.ToString();
                if (mobileBagCluePageLabel != null) mobileBagCluePageLabel.text = total == 0 ? "0 / 0" : (cluePage + 1) + " / " + cluePages;
                if (cluePrevBtn != null) cluePrevBtn.interactable = cluePage > 0;
                if (clueNextBtn != null) clueNextBtn.interactable = cluePage < cluePages - 1;
            }
        }

        public void ToggleMobileBag()
        {
            if (g == null || g.state != AppState.Playing || g.Paused) return;
            if (g.PuzzlePanel != null && g.PuzzlePanel.IsOpen) return;
            if (IsMobileBagOpen) CloseMobileBag();
            else OpenMobileBag();
        }

        public void OpenMobileBag()
        {
            if (mobileBagPanel == null || g == null || g.state != AppState.Playing || g.Paused) return;
            if (g.PuzzlePanel != null && g.PuzzlePanel.IsOpen) return;
            CloseChat();
            IsMobileBagOpen = true;
            bagTab = 0;
            cluePage = 0;
            if (g.inventory.Count > 0)
            {
                int pages = Mathf.Max(1, Mathf.CeilToInt(g.inventory.Count / (float)BagPageSize));
                bagPage = pages - 1;
                bagSelected = g.inventory.Count - 1;
            }
            else
            {
                bagPage = 0;
                bagSelected = -1;
            }
            mobileBagPanel.gameObject.SetActive(true);
            RefreshMobileBag();
            g.RefreshCursor();
        }

        public void CloseMobileBag()
        {
            bool was = IsMobileBagOpen;
            IsMobileBagOpen = false;
            if (mobileBagPanel != null) mobileBagPanel.gameObject.SetActive(false);
            if (was && g != null) g.RefreshCursor();
        }

        public void SetPrompt(string text, bool show)
        {
            if (promptRoot == null) return;
            bool vis = show && !string.IsNullOrEmpty(text) && g != null && g.state == AppState.Playing;
            if (promptRoot.gameObject.activeSelf != vis) promptRoot.gameObject.SetActive(vis);
            if (vis && promptText.text != text) promptText.text = text;
        }

        // ============================================================
        // 结算
        // ============================================================

        private void BuildEnd()
        {
            endPanel = UIFactory.Fill("EndPanel", root);
            UIFactory.FillImg("Dim", endPanel, new Color(0.015f, 0.025f, 0.06f, 0.93f), true);

            var card = UIFactory.Center("EndCard", endPanel, 0f, 0f, 1060f, 730f);
            UIFactory.Img(card, new Color(0.055f, 0.085f, 0.15f, 0.985f), UIFactory.Rounded, true, true);
            UIFactory.AddPop(card.gameObject, 0.26f);
            UIFactory.CenterImg("EndAccent", card, 0f, 336f, 900f, 6f, UIFactory.Gold, false, false);

            UIFactory.CenterLabel(card, "逃 出 成 功", 76, UIFactory.Gold, TextAnchor.MiddleCenter, 0f, 254f, 920f, 112f, true);
            UIFactory.CenterLabel(card, "校门在身后合上，夜风第一次吹进来。", 24, UIFactory.TextDim, TextAnchor.MiddleCenter, 0f, 172f, 900f, 44f);

            endTimeText = UIFactory.CenterLabel(card, "00:00", 46, UIFactory.TextMain, TextAnchor.MiddleCenter, -300f, 80f, 280f, 60f, true);
            UIFactory.CenterLabel(card, "用时", 18, UIFactory.TextDim, TextAnchor.MiddleCenter, -300f, 34f, 280f, 28f);
            endSolvedText = UIFactory.CenterLabel(card, "0 / 0", 46, UIFactory.TextMain, TextAnchor.MiddleCenter, 0f, 80f, 280f, 60f, true);
            UIFactory.CenterLabel(card, "解开谜题", 18, UIFactory.TextDim, TextAnchor.MiddleCenter, 0f, 34f, 280f, 28f);
            endPlayersText = UIFactory.CenterLabel(card, "1 人", 46, UIFactory.TextMain, TextAnchor.MiddleCenter, 300f, 80f, 280f, 60f, true);
            UIFactory.CenterLabel(card, "同行伙伴", 18, UIFactory.TextDim, TextAnchor.MiddleCenter, 300f, 34f, 280f, 28f);

            endRoster = UIFactory.CenterLabel(card, "", 20, UIFactory.TextDim, TextAnchor.MiddleCenter, 0f, -36f, 920f, 72f);
            UIFactory.CenterLabel(card, "“每扇门后都藏着一道题，而每道题都记得解开它的人。”", 21, UIFactory.TextMain, TextAnchor.MiddleCenter, 0f, -120f, 920f, 40f);
            UIFactory.CenterBtn(card, "返回主菜单", 26, UIFactory.Gold, UIFactory.Ink, 0f, -258f, 320f, 64f, () => g.LeaveToMenu());
        }

        public void RefreshEnd()
        {
            if (endTimeText == null) return;
            endTimeText.text = GameUtil.FormatTime(g.elapsed);
            endSolvedText.text = g.SolvedTotal + " / " + g.ActiveCount;
            endPlayersText.text = g.PlayerCount + " 人";

            var others = new List<string>();
            for (int i = 0; i < g.players.Count; i++)
            {
                if (!g.players[i].isLocal) others.Add(g.players[i].name);
            }
            if (g.PlayerCount <= 1)
                endRoster.text = "独自完成探索 · " + (g.mode == PuzzleMode.Full100 ? "完整 100 题校园" : "快速 50 题校园");
            else if (others.Count == 0)
                endRoster.text = "与 " + g.PlayerCount + " 位同学一起完成探索";
            else
                endRoster.text = "同行同学：" + string.Join("、", others.ToArray());
        }

        // ============================================================
        // 提示气泡与横幅
        // ============================================================

        private void BuildToasts()
        {
            toastRoot = UIFactory.Fill("ToastRoot", root);
            var cg = toastRoot.gameObject.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false;
            cg.interactable = false;
        }

        public void ShowToast(string text, Color? color = null)
        {
            if (string.IsNullOrEmpty(text) || toastRoot == null) return;
            if (g == null || (g.state != AppState.Playing && g.state != AppState.Lobby)) return;

            var item = new ToastItem();
            item.rt = UIFactory.Center("Toast", toastRoot, 0f, -300f, 800f, 40f);
            UIFactory.FillImg("Bg", item.rt, new Color(0.04f, 0.06f, 0.12f, 0.92f), false, true);
            var tx = UIFactory.Fill("Tx", item.rt, 16f, 2f, 16f, 2f);
            UIFactory.LabelOn(tx, text, 20, color ?? UIFactory.TextMain, TextAnchor.MiddleCenter, false, true);
            item.group = item.rt.gameObject.AddComponent<CanvasGroup>();
            item.group.alpha = 0f;
            item.group.blocksRaycasts = false;
            item.group.interactable = false;
            item.age = 0f;
            item.rt.anchoredPosition = new Vector2(0f, -300f);

            toasts.Insert(0, item);
            while (toasts.Count > 5)
            {
                ToastItem last = toasts[toasts.Count - 1];
                toasts.RemoveAt(toasts.Count - 1);
                if (last.rt != null) Destroy(last.rt.gameObject);
            }
        }

        private void ClearToasts()
        {
            for (int i = 0; i < toasts.Count; i++) if (toasts[i].rt != null) Destroy(toasts[i].rt.gameObject);
            toasts.Clear();
        }

        private void UpdateToasts(float dt)
        {
            for (int i = toasts.Count - 1; i >= 0; i--)
            {
                ToastItem it = toasts[i];
                it.age += dt;
                if (it.age >= ToastLife)
                {
                    if (it.rt != null) Destroy(it.rt.gameObject);
                    toasts.RemoveAt(i);
                }
            }
            for (int i = 0; i < toasts.Count; i++)
            {
                ToastItem it = toasts[i];
                if (it.rt == null) continue;
                Vector2 target = new Vector2(0f, -300f + i * 44f);
                it.rt.anchoredPosition = Vector2.Lerp(it.rt.anchoredPosition, target, 1f - Mathf.Exp(-dt * 16f));
                float fadeIn = Mathf.Clamp01(it.age / 0.16f);
                float fadeOut = Mathf.Clamp01((ToastLife - it.age) / 0.45f);
                if (it.group != null) it.group.alpha = fadeIn * fadeOut;
            }
        }

        private void BuildBanner()
        {
            bannerRoot = UIFactory.Fill("BannerRoot", root);
            bannerGroup = bannerRoot.gameObject.AddComponent<CanvasGroup>();
            bannerGroup.blocksRaycasts = false;
            bannerGroup.interactable = false;
            bannerGroup.alpha = 0f;

            var card = UIFactory.Center("BannerCard", bannerRoot, 0f, 190f, 840f, 130f);
            UIFactory.Img(card, new Color(0.025f, 0.045f, 0.095f, 0.9f), UIFactory.Rounded, false, true);
            bannerLine = UIFactory.CenterImg("BannerLine", card, 0f, 58f, 780f, 4f, UIFactory.Gold, false, false);
            bannerTitle = UIFactory.CenterLabel(card, "", 46, UIFactory.Gold, TextAnchor.MiddleCenter, 0f, 16f, 800f, 58f, true);
            bannerSub = UIFactory.CenterLabel(card, "", 22, UIFactory.TextMain, TextAnchor.MiddleCenter, 0f, -32f, 800f, 36f, false);
        }

        public void ShowBanner(string title, string sub, Color? accent = null)
        {
            if (bannerRoot == null) return;
            Color ac = accent ?? UIFactory.Gold;
            bannerTitle.text = title;
            bannerTitle.color = Color.Lerp(Color.white, ac, 0.35f);
            bannerSub.text = sub;
            bannerLine.color = ac;
            bannerAge = 0f;
            bannerRoot.gameObject.SetActive(true);
            bannerGroup.alpha = 0f;
        }

        private void UpdateBanner(float dt)
        {
            if (bannerRoot == null || !bannerRoot.gameObject.activeSelf) return;
            bannerAge += dt;
            float a = Mathf.Clamp01(bannerAge / 0.25f) * Mathf.Clamp01((BannerLife - bannerAge) / 0.55f);
            bannerGroup.alpha = a;
            if (bannerAge >= BannerLife) bannerRoot.gameObject.SetActive(false);
        }

        private void HideBanner()
        {
            bannerAge = 99f;
            if (bannerRoot != null) bannerRoot.gameObject.SetActive(false);
        }

        // ============================================================
        // 聊天
        // ============================================================

        private void BuildChat()
        {
            chatRoot = UIFactory.Fill("ChatRoot", root);

            chatLogBg = UIFactory.BoxImg("ChatLogBg", chatRoot, 24f, 96f, 520f, 160f, new Color(0.03f, 0.05f, 0.10f, 0.5f), false, true);
            var tx = UIFactory.Fill("ChatText", chatLogBg.transform, 12f, 8f, 12f, 8f);
            chatText = UIFactory.LabelOn(tx, "", 17, UIFactory.TextMain, TextAnchor.LowerLeft, false, true);

            chatBarBg = UIFactory.BoxImg("ChatBarBg", chatRoot, 24f, 46f, 520f, 38f, new Color(0.025f, 0.045f, 0.09f, 0.78f), false, true);
            chatHint = UIFactory.Label(chatRoot, "按 Enter 聊天…", 18, new Color(0.65f, 0.71f, 0.84f, 0.9f), TextAnchor.MiddleLeft, 38f, 48f, 480f, 34f);
            chatInput = UIFactory.Input(chatRoot, "输入聊天内容  Enter 发送  Esc 取消", 24f, 46f, 520f, 38f, 19, false, 80);
            chatInput.gameObject.SetActive(false);
        }

        private void SetBox(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(w, h);
        }

        private void LayoutChat(bool lobbyMode)
        {
            float x = lobbyMode ? 360f : 24f;
            float yLog = lobbyMode ? 92f : 96f;
            float w = lobbyMode ? 900f : 520f;
            float hLog = lobbyMode ? 138f : 160f;
            float yBar = lobbyMode ? 46f : 46f;

            if (TouchControls.Active && !lobbyMode)
            {
                // 触屏 HUD：聊天栏放到摇杆与右侧按键之间的上方，不遮挡操作区
                x = 500f; yLog = 64f; w = 450f; hLog = 112f; yBar = 16f;
            }

            SetBox(chatLogBg.rectTransform, x, yLog, w, hLog);
            SetBox(chatBarBg.rectTransform, x, yBar, w, 38f);
            SetBox(chatHint.rectTransform, x + 14f, yBar + 2f, w - 28f, 34f);
            SetBox(chatInput.GetComponent<RectTransform>(), x, yBar, w, 38f);
            if (chatHint != null)
                chatHint.text = (TouchControls.Active && !lobbyMode) ? "点击右上角「聊」发送消息…" : "按 Enter 聊天…";
        }

        public void OpenChat()
        {
            if (chatRoot == null || !chatRoot.gameObject.activeInHierarchy) return;
            IsChatOpen = true;
            chatHint.gameObject.SetActive(false);
            chatInput.gameObject.SetActive(true);
            chatInput.text = "";
            chatInput.ActivateInputField();
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(chatInput.gameObject);
        }

        public void CloseChat()
        {
            IsChatOpen = false;
            if (chatInput != null)
            {
                chatInput.DeactivateInputField();
                chatInput.gameObject.SetActive(false);
            }
            if (chatHint != null) chatHint.gameObject.SetActive(true);
        }

        public void ClearChatInput()
        {
            if (chatInput != null) chatInput.text = "";
        }

        public void ClearChat()
        {
            chatLines.Clear();
            if (chatText != null) chatText.text = "";
        }

        private static string TrimText(string s, int max)
        {
            if (string.IsNullOrEmpty(s)) return "";
            if (s.Length <= max) return s;
            return s.Substring(0, max) + "…";
        }

        private void PushChatLine(string rich)
        {
            chatLines.Add(rich);
            int maxLines = 5;
            while (chatLines.Count > maxLines) chatLines.RemoveAt(0);
            if (chatText != null) chatText.text = string.Join("\n", chatLines.ToArray());
        }

        public void AddChatLine(string name, string text)
        {
            bool lobby = lobbyPanel != null && lobbyPanel.gameObject.activeSelf;
            string safe = TrimText(EscapeRich(text), lobby ? 42 : 22);
            string safeName = TrimText(EscapeRich(name), 8);
            string line;
            if (name == "你")
                line = "<color=#F4C95D>" + safeName + "</color>  " + safe;
            else
                line = "<color=#7FC8F8>" + safeName + "</color>  " + safe;
            PushChatLine(line);
        }

        public void AddChatLineSystem(string text)
        {
            bool lobby = lobbyPanel != null && lobbyPanel.gameObject.activeSelf;
            string safe = TrimText(EscapeRich(text), lobby ? 52 : 26);
            PushChatLine("<color=#8A98B4>· " + safe + "</color>");
        }

        // ============================================================
        // 暂停
        // ============================================================

        private void BuildPause()
        {
            pausePanel = UIFactory.Fill("PausePanel", root);
            UIFactory.FillImg("Dim", pausePanel, new Color(0.01f, 0.02f, 0.05f, 0.74f), true);

            var card = UIFactory.Center("PauseCard", pausePanel, 0f, 0f, 700f, 620f);
            UIFactory.Img(card, new Color(0.055f, 0.085f, 0.15f, 0.985f), UIFactory.Rounded, true, true);
            UIFactory.AddPop(card.gameObject, 0.18f);
            UIFactory.CenterImg("PauseAccent", card, 0f, 298f, 600f, 5f, UIFactory.Gold, false, false);

            UIFactory.CenterLabel(card, "暂  停", 44, UIFactory.TextMain, TextAnchor.MiddleCenter, 0f, 246f, 600f, 62f, true);
            UIFactory.CenterLabel(card, "深呼吸，谜题不会跑掉。", 20, UIFactory.TextDim, TextAnchor.MiddleCenter, 0f, 196f, 600f, 32f);
            string help = TouchControls.Active
                ? "左侧摇杆           移动（推到底自动奔跑）\n右侧空白处拖动   观察\n「互动」             调查 / 解谜\n「背包」             查看物品与区域进度\n「视角」             第一 / 第三人称\n「手电」             开关手电筒\n「跳跃」             跳过障碍\n右上角                聊天 / 暂停"
                : "W A S D      移动\n鼠标            观察\nShift            奔跑\n空格            跳跃\nB / I            背包与必需品图鉴\nE                 互动 / 解谜\nF                 手电筒\nEnter          聊天（大厅与游戏内）\nEsc             关闭菜单 / 暂停";
            UIFactory.CenterLabel(card, help, 19, UIFactory.TextMain, TextAnchor.UpperLeft, 0f, 56f, 460f, 200f);
            UIFactory.CenterBtn(card, "继续探索", 25, UIFactory.Gold, UIFactory.Ink, 0f, -84f, 320f, 56f, () => g.SetPaused(false));
            UIFactory.CenterBtn(card, "离开并返回主菜单", 21, new Color(0.22f, 0.12f, 0.16f, 0.95f), UIFactory.TextMain, 0f, -160f, 320f, 52f, () => g.LeaveToMenu());
        }

        public void ShowPause(bool show)
        {
            if (pausePanel != null) pausePanel.gameObject.SetActive(show);
            if (letterboxBg != null && hudPanel != null && hudPanel.gameObject.activeSelf) letterboxBg.enabled = show;
            if (touchRootGo != null && hudPanel != null && hudPanel.gameObject.activeSelf) touchRootGo.SetActive(!show);
        }

        // ============================================================
        // 界面切换（一屏一个根面板）
        // ============================================================

        public void ShowMenu()
        {
            CloseChat();
            CloseMobileBag();
            ClearToasts();
            HideBanner();
            ResetDiscoveryUi();
            if (touchRootGo != null) touchRootGo.SetActive(false);
            if (letterboxBg != null) letterboxBg.enabled = true;
            menuPanel.gameObject.SetActive(true);
            lobbyPanel.gameObject.SetActive(false);
            hudPanel.gameObject.SetActive(false);
            endPanel.gameObject.SetActive(false);
            pausePanel.gameObject.SetActive(false);
            chatRoot.gameObject.SetActive(false);
            toastRoot.gameObject.SetActive(false);
            SetPrompt(null, false);
        }

        public void ShowLobby()
        {
            CloseChat();
            CloseMobileBag();
            ClearToasts();
            HideBanner();
            if (touchRootGo != null) touchRootGo.SetActive(false);
            if (letterboxBg != null) letterboxBg.enabled = true;
            menuPanel.gameObject.SetActive(false);
            lobbyPanel.gameObject.SetActive(true);
            hudPanel.gameObject.SetActive(false);
            endPanel.gameObject.SetActive(false);
            pausePanel.gameObject.SetActive(false);
            chatRoot.gameObject.SetActive(true);
            toastRoot.gameObject.SetActive(true);
            LayoutChat(true);
            SetPrompt(null, false);
            RefreshLobby();
        }

        public void ShowHud()
        {
            CloseChat();
            CloseMobileBag();
            ClearToasts();
            HideBanner();
            if (touchRootGo != null) touchRootGo.SetActive(true);
            if (letterboxBg != null) letterboxBg.enabled = false;
            menuPanel.gameObject.SetActive(false);
            lobbyPanel.gameObject.SetActive(false);
            hudPanel.gameObject.SetActive(true);
            endPanel.gameObject.SetActive(false);
            pausePanel.gameObject.SetActive(false);
            chatRoot.gameObject.SetActive(true);
            toastRoot.gameObject.SetActive(true);
            LayoutChat(false);
            SetPrompt(null, false);
            RefreshHud();
        }

        public void ShowEnd()
        {
            CloseChat();
            CloseMobileBag();
            ClearToasts();
            HideBanner();
            if (touchRootGo != null) touchRootGo.SetActive(false);
            if (letterboxBg != null) letterboxBg.enabled = true;
            menuPanel.gameObject.SetActive(false);
            lobbyPanel.gameObject.SetActive(false);
            hudPanel.gameObject.SetActive(false);
            endPanel.gameObject.SetActive(true);
            pausePanel.gameObject.SetActive(false);
            chatRoot.gameObject.SetActive(false);
            toastRoot.gameObject.SetActive(false);
            SetPrompt(null, false);
            RefreshEnd();
        }

        public void SetChatVisible(bool visible)
        {
            if (chatRoot == null) return;
            if (!visible) CloseChat();
            chatRoot.gameObject.SetActive(visible);
        }

        // ============================================================
        // 每帧更新（计时、气泡、横幅）
        // ============================================================

        /// <summary>按屏幕尺寸计算 1920×1080 设计稿的等比缩放（完整显示，不裁切），窗口大小变化时自动跟随。</summary>
        private void ApplyFitScale(bool force)
        {
            if (fitScaler == null) return;
            float s = Mathf.Min(Screen.width / 1920f, Screen.height / 1080f);
            if (s <= 0f) return;
            if (force || Mathf.Abs(s - lastFitScale) > 0.0005f)
            {
                lastFitScale = s;
                fitScaler.scaleFactor = s;
            }
        }

        void Update()
        {
            if (g == null) return;
            ApplyFitScale(false);
            float dt = Time.unscaledDeltaTime;
            if (g.state == AppState.Playing && hudTimer != null)
            {
                hudTimer.text = GameUtil.FormatTime(g.elapsed);
            }
            UpdateToasts(dt);
            UpdateBanner(dt);
        }
    }
}
