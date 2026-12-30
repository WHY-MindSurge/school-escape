using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SchoolEscape
{
    public class PlayerSlot
    {
        public int id;
        public string name = "同学";
        public bool isLocal;
        public float px, py, pz, yaw = 90f;
        public GameObject avatar;
        public RemoteAvatar remote;
    }

    /// <summary>
    /// 全局游戏管理：状态机、谜题进度、局域网消息处理、镜头与玩家控制切换。
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager I { get; private set; }

        public AppState state = AppState.Menu;
        public NetRole role = NetRole.None;
        public PuzzleMode mode = PuzzleMode.Full100;

        // ----- 谜题与世界 -----
        public PuzzleDef[] Puzzles;
        public readonly List<PuzzleStation> Stations = new List<PuzzleStation>();
        public readonly List<ZoneDoor> Doors = new List<ZoneDoor>();
        public readonly List<PuzzleDef> ActivePuzzles = new List<PuzzleDef>();
        private readonly bool[] activeSet = new bool[PuzzleCatalog.Total];
        private readonly bool[] solvedSet = new bool[PuzzleCatalog.Total];
        private readonly int[] zoneSolved = new int[10];
        private readonly int[] zoneTotal = new int[10];
        private readonly bool[] zoneVisited = new bool[10];
        private readonly bool[] zoneUnlocked = new bool[10];
        private string currentArea = "";
        public string CurrentArea { get { return currentArea; } }
        private readonly Dictionary<int, PuzzleStation> stationById = new Dictionary<int, PuzzleStation>();
        private int solvedTotal;
        public readonly List<string> inventory = new List<string>();

        /// <summary>线索笔记：每解开一道谜题，就把题目、答案与所得物品记录在这里，随时可在背包中回看。</summary>
        public class ClueNote
        {
            public int puzzleId;
            public int zone;
            public string title;
            public string prompt;
            public string answer;
            public string rewardItem;
            public string rewardDesc;
        }
        public readonly List<ClueNote> clueNotes = new List<ClueNote>();
        private readonly RaycastHit[] interactHits = new RaycastHit[32];

        // ----- 子系统 -----
        public UIScreens UI;
        public AudioManager Audio;
        public LanNetwork Net;
        public PlayerController Player;
        public PuzzlePanelUI PuzzlePanel;

        // ----- 联机与玩家 -----
        public string localName = "同学";
        public string roomName = "";
        public string connectedAddress = "";
        public int port = LanNetwork.DefaultPort;
        public int myId;
        public readonly List<PlayerSlot> players = new List<PlayerSlot>();
        private float posTimer;
        private float lobbyWaitTimer;
        private float helloTimer;
        private const float JoinWaitTimeout = 15f;
        private const float AutoSearchSeconds = 7f;
        private bool autoSearching;
        private float autoSearchUntil;
        private float autoSearchUiTimer;

        // ----- 局内状态 -----
        public float elapsed;
        public bool Paused;
        public int currentZone = -2;
        private Interactable interactTarget;
        private Light flashlight;
        private GameObject menuCamObject;
        private bool exitBannerShown;

        public int ActiveCount { get { return ActivePuzzles.Count; } }
        public int SolvedTotal { get { return solvedTotal; } }
        public int RemainingCount { get { return Mathf.Max(0, ActiveCount - solvedTotal); } }
        public bool AllSolved { get { return ActiveCount > 0 && solvedTotal >= ActiveCount; } }

        public bool CanControlPlayer
        {
            get
            {
                return state == AppState.Playing && !Paused
                    && PuzzlePanel != null && !PuzzlePanel.IsOpen
                    && UI != null && !UI.IsChatOpen
                    && !UI.IsMobileBagOpen;
            }
        }

        public bool HasItem(string item) { return !string.IsNullOrEmpty(item) && inventory.Contains(item); }
        public void AddItem(string item)
        {
            if (string.IsNullOrEmpty(item) || inventory.Contains(item)) return;
            inventory.Add(item);
            if (UI != null) UI.RefreshInventory();
            OnKeyItemCollected(item);
        }
        public bool IsSolved(int id) { return id >= 0 && id < solvedSet.Length && solvedSet[id]; }
        public bool IsActive(int id) { return id >= 0 && id < activeSet.Length && activeSet[id]; }

        /// <summary>把已解谜题记录进线索笔记（题目、答案、所得物品、描述），供背包中随时回看。</summary>
        private void AddClueNote(PuzzleDef def)
        {
            if (def == null) return;
            for (int i = 0; i < clueNotes.Count; i++) if (clueNotes[i].puzzleId == def.id) return;
            clueNotes.Add(new ClueNote
            {
                puzzleId = def.id,
                zone = def.zone,
                title = def.title ?? "",
                prompt = def.prompt ?? "",
                answer = def.answer ?? "",
                rewardItem = def.rewardItem ?? "",
                rewardDesc = def.rewardDesc ?? ""
            });
        }

        /// <summary>背包里点选一件物品时显示的详细信息（用途、来源、描述）。</summary>
        public string GetItemDetails(string item)
        {
            if (string.IsNullOrEmpty(item)) return "";
            var sb = new System.Text.StringBuilder();
            NecessityDef nd = NecessityCatalog.Find(item);
            PuzzleDef src = null;
            for (int i = 0; i < Puzzles.Length; i++)
            {
                if (Puzzles[i] != null && Puzzles[i].rewardItem == item) { src = Puzzles[i]; break; }
            }
            if (nd != null)
            {
                sb.Append("<size=28><color=#").Append(nd.hex).Append(">【").Append(item).Append("】</color></size>\n");
                sb.Append("<color=#F4C95D>◆ 必需品");
                if (nd.gateZone >= 0) sb.Append(" · 可打开【").Append(ZoneInfo.All[nd.gateZone].name).Append("】");
                else sb.Append(" · 关键道具");
                sb.Append("</color>\n\n");
                sb.Append("<color=#8FA3C4>用途</color>\n").Append(nd.useText).Append("\n\n");
                sb.Append("<color=#8FA3C4>获取线索</color>\n").Append(nd.source).Append("\n\n");
                sb.Append("<color=#8FA3C4>物品描述</color>\n").Append(nd.desc);
                if (src != null && !string.IsNullOrEmpty(src.rewardDesc) && src.rewardDesc != nd.desc)
                    sb.Append("\n\n").Append(src.rewardDesc);
            }
            else if (src != null)
            {
                sb.Append("<size=28><color=#F4C95D>【").Append(item).Append("】</color></size>\n");
                sb.Append("<color=#9CCBFF>◇ 线索物品 · 解开谜题后永久保留</color>\n\n");
                sb.Append("<color=#8FA3C4>物品描述</color>\n")
                  .Append(string.IsNullOrEmpty(src.rewardDesc) ? "一件在探索中找到的物品。" : src.rewardDesc).Append("\n\n");
                sb.Append("<color=#8FA3C4>获得途径</color>\n").Append(ZoneInfo.All[src.zone].name).Append(" · ").Append(src.title);
                if (!string.IsNullOrEmpty(src.answer))
                    sb.Append("\n\n<color=#8FA3C4>关联密码</color>\n<color=#F4C95D>").Append(src.answer).Append("</color>");
            }
            else
            {
                sb.Append("<size=28><color=#F4C95D>【").Append(item).Append("】</color></size>\n");
                sb.Append("<color=#9CCBFF>◇ 随身物品</color>\n\n你在校园探索中找到并收进了背包，它会一直保留到本局结束。");
            }
            return sb.ToString();
        }

        public int ZoneSolved(int zone) { return zone >= 0 && zone < 10 ? zoneSolved[zone] : 0; }
        public int ZoneTotal(int zone) { return zone >= 0 && zone < 10 ? zoneTotal[zone] : 0; }

        /// <summary>校园里的房间不再按顺序解锁：大部分直接开放，只有几间上锁，需要找到对应必需品。</summary>
        public bool CanAccessZone(int zone)
        {
            if (zone <= 0 || zone >= 10) return true;
            if (zoneUnlocked[zone]) return true;
            string need = NecessityCatalog.GateItem(zone);
            if (string.IsNullOrEmpty(need)) { zoneUnlocked[zone] = true; return true; }
            if (HasItem(need)) { zoneUnlocked[zone] = true; return true; }
            return false;
        }

        /// <summary>刚拿到一件必需品时：解除对应门锁、刷新门状态并提示玩家。</summary>
        private void OnKeyItemCollected(string item)
        {
            if (state != AppState.Playing || string.IsNullOrEmpty(item)) return;
            for (int z = 1; z < 10; z++)
            {
                if (zoneUnlocked[z]) continue;
                if (NecessityCatalog.GateItem(z) != item) continue;
                if (!HasItem(item)) continue;
                zoneUnlocked[z] = true;
                UI.ShowBanner("必需品生效", "【" + item + "】可以打开【" + ZoneInfo.All[z].name + "】的门了", UIFactory.Gold);
                Audio.PlayDoor();
                break;
            }
            RefreshDoors();
        }
        public float Elapsed { get { return elapsed; } }
        public int PlayerCount { get { return players.Count; } }

        void Awake()
        {
            if (I != null && I != this)
            {
                Destroy(gameObject);
                return;
            }
            I = this;
            Application.targetFrameRate = 120;
            QualitySettings.vSyncCount = 1;

            UIFactory.Init();
            Puzzles = PuzzleCatalog.Build();

            Audio = gameObject.AddComponent<AudioManager>();
            Audio.Init();

            Net = gameObject.AddComponent<LanNetwork>();
            Net.MessageReceived += OnNetMessage;

            WorldBuilder.Build(this);
            foreach (PuzzleStation st in Stations)
            {
                if (st != null && st.def != null) stationById[st.def.id] = st;
            }

            CreatePlayerAndCameras();
            localName = "同学" + Random.Range(10, 100);

            UI = gameObject.AddComponent<UIScreens>();
            UI.Init(this);

            var ppGo = new GameObject("PuzzlePanelUI");
            ppGo.transform.SetParent(transform, false);
            PuzzlePanel = ppGo.AddComponent<PuzzlePanelUI>();
            PuzzlePanel.Init(this, UI.CanvasTransform);

            EnterMenu();
        }

        void OnDestroy()
        {
            if (Net != null)
            {
                Net.MessageReceived -= OnNetMessage;
                Net.Stop();
            }
            if (I == this) I = null;
        }

        void OnApplicationQuit()
        {
            if (Net != null) Net.Stop();
        }

        // ============================================================
        // 初始化与镜头
        // ============================================================

        private void CreatePlayerAndCameras()
        {
            var pgo = new GameObject("LocalPlayer");
            Player = pgo.AddComponent<PlayerController>();
            Player.Setup();
            Player.cam.gameObject.SetActive(false);
            Player.Teleport(SpawnPosition(0), 0f);

            var lgo = new GameObject("Flashlight");
            lgo.transform.SetParent(Player.cam.transform, false);
            lgo.transform.localPosition = new Vector3(0.18f, -0.16f, 0.12f);
            lgo.transform.localRotation = Quaternion.identity;
            flashlight = lgo.AddComponent<Light>();
            flashlight.type = LightType.Spot;
            flashlight.spotAngle = 58f;
            flashlight.innerSpotAngle = 32f;
            flashlight.range = 21f;
            flashlight.intensity = 2.7f;
            flashlight.color = GameUtil.Hex("FFF1D6");
            flashlight.shadows = LightShadows.None;
            flashlight.enabled = false;

            menuCamObject = new GameObject("MenuCamera");
            menuCamObject.AddComponent<Camera>();
            menuCamObject.AddComponent<AudioListener>();
            var drift = menuCamObject.AddComponent<MenuCameraDrift>();
            drift.Setup();
        }

        private void SetMenuView(bool menuView)
        {
            if (menuCamObject != null) menuCamObject.SetActive(menuView);
            if (Player != null && Player.cam != null) Player.cam.gameObject.SetActive(!menuView);
        }

        // ============================================================
        // 进度与回合状态
        // ============================================================

        /// <summary>仅自动化验收使用：把一局进度清空，便于先跑展示巡游再跑逻辑测试。</summary>
        public void ResetProgressForTest() { ClearProgress(); }

        private void ClearProgress()
        {
            for (int i = 0; i < solvedSet.Length; i++) solvedSet[i] = false;
            for (int i = 0; i < 10; i++) { zoneSolved[i] = 0; zoneVisited[i] = false; zoneUnlocked[i] = false; }
            currentArea = "";
            currentZone = -2;
            solvedTotal = 0;
            exitBannerShown = false;
            inventory.Clear();
            clueNotes.Clear();
            if (UI != null) { UI.RefreshInventory(); UI.RefreshMobileBag(); }
            foreach (PuzzleStation st in Stations) if (st != null) st.ResetState();
            foreach (ZoneDoor d in Doors) if (d != null) d.ResetDoor();
        }

        private void PrepareRound()
        {
            ClearProgress();
            ActivePuzzles.Clear();
            for (int i = 0; i < activeSet.Length; i++) activeSet[i] = false;
            for (int i = 0; i < 10; i++) zoneTotal[i] = 0;

            foreach (PuzzleDef def in Puzzles)
            {
                bool on = mode == PuzzleMode.Full100 || def.slot < 5;
                activeSet[def.id] = on;
                if (on)
                {
                    ActivePuzzles.Add(def);
                    zoneTotal[def.zone]++;
                }
            }
        }

        private void RefreshDoors()
        {
            foreach (ZoneDoor d in Doors) if (d != null) d.RefreshLockState();
        }

        // ============================================================
        // 座位与出生点
        // ============================================================

        public Vector3 SpawnPosition(int index)
        {
            // v4 开放校园：全员在校门口主干道上出生，面朝广场
            float x = -8f + (index % 4) * 1.1f;
            float z = -33.8f + (index / 4) * 1.25f;
            return new Vector3(x, 0.06f, z);
        }

        public PlayerSlot FindSlot(int id)
        {
            for (int i = 0; i < players.Count; i++) if (players[i].id == id) return players[i];
            return null;
        }

        public PlayerSlot LocalSlot { get { return FindSlot(myId); } }

        private int[] Ids()
        {
            var a = new int[players.Count];
            for (int i = 0; i < players.Count; i++) a[i] = players[i].id;
            return a;
        }

        private string[] Names()
        {
            var a = new string[players.Count];
            for (int i = 0; i < players.Count; i++) a[i] = players[i].name;
            return a;
        }

        private void ConfigureSlots(int[] ids, string[] names)
        {
            ClearAvatars();
            players.Clear();
            if (ids == null) return;
            for (int i = 0; i < ids.Length; i++)
            {
                var s = new PlayerSlot();
                s.id = ids[i];
                s.name = (names != null && i < names.Length && !string.IsNullOrEmpty(names[i])) ? names[i] : "同学" + (ids[i] + 1);
                s.isLocal = ids[i] == myId;
                players.Add(s);
            }
        }

        private void ClearAvatars()
        {
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].avatar != null) Destroy(players[i].avatar);
                players[i].avatar = null;
                players[i].remote = null;
            }
        }

        private GameObject AddPart(Transform parent, PrimitiveType type, string name, Vector3 localPos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            var c = go.GetComponent<Collider>();
            if (c != null) { c.enabled = false; Destroy(c); }
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            var r = go.GetComponent<Renderer>();
            if (r != null) r.sharedMaterial = mat;
            return go;
        }

        private GameObject CreateAvatar(PlayerSlot slot, Vector3 pos, int order)
        {
            var root = new GameObject("Avatar_" + slot.id);
            root.transform.position = pos;
            root.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            var model = new GameObject("Model").transform;
            model.SetParent(root.transform, false);

            Color shirtColor = Color.HSVToRGB(Mathf.Repeat(slot.id * 0.17f + 0.04f, 1f), 0.42f, 0.74f);
            Material shirt = MatBank.Lit("avatar_shirt_" + slot.id + "_" + slot.name, shirtColor, 0.3f, 0.05f);
            Material pants = MatBank.Lit("avatar_pants_plain", GameUtil.Hex("222A3A"), 0.25f);
            Material skin = MatBank.Lit("avatar_skin", GameUtil.Hex("E7BE9C"), 0.35f);
            Material dark = MatBank.Lit("avatar_dark", GameUtil.Hex("151A24"), 0.3f);
            Material bag = MatBank.Lit("avatar_backpack", GameUtil.Hex("3E4E68"), 0.25f);

            AddPart(model, PrimitiveType.Capsule, "Legs", new Vector3(0f, 0.42f, 0f), new Vector3(0.42f, 0.42f, 0.38f), pants);
            AddPart(model, PrimitiveType.Capsule, "Torso", new Vector3(0f, 1.05f, 0f), new Vector3(0.56f, 0.5f, 0.38f), shirt);
            AddPart(model, PrimitiveType.Capsule, "ArmL", new Vector3(-0.36f, 1.03f, 0f), new Vector3(0.16f, 0.42f, 0.16f), shirt);
            AddPart(model, PrimitiveType.Capsule, "ArmR", new Vector3(0.36f, 1.03f, 0f), new Vector3(0.16f, 0.42f, 0.16f), shirt);
            AddPart(model, PrimitiveType.Sphere, "Head", new Vector3(0f, 1.6f, 0f), new Vector3(0.32f, 0.34f, 0.32f), skin);
            AddPart(model, PrimitiveType.Sphere, "Hair", new Vector3(0f, 1.72f, -0.02f), new Vector3(0.35f, 0.2f, 0.35f), dark);
            AddPart(model, PrimitiveType.Sphere, "EyeL", new Vector3(-0.062f, 1.62f, 0.148f), new Vector3(0.045f, 0.05f, 0.03f), dark);
            AddPart(model, PrimitiveType.Sphere, "EyeR", new Vector3(0.062f, 1.62f, 0.148f), new Vector3(0.045f, 0.05f, 0.03f), dark);
            AddPart(model, PrimitiveType.Cube, "Backpack", new Vector3(0f, 1.1f, -0.25f), new Vector3(0.36f, 0.44f, 0.18f), bag);

            string label = (slot.id == 0 ? "★ " : "") + slot.name;
            WorldBuilder.MakeText3D("NameLabel", root.transform, label, pos + Vector3.up * 2.16f, Quaternion.identity, 46f, 0.03f, Color.Lerp(Color.white, shirtColor, 0.4f), true);

            var ra = root.AddComponent<RemoteAvatar>();
            ra.Init(model);
            slot.avatar = root;
            slot.remote = ra;
            return root;
        }

        private void SpawnRemoteAvatarsAndLocal()
        {
            for (int i = 0; i < players.Count; i++)
            {
                PlayerSlot s = players[i];
                if (s.avatar != null) { Destroy(s.avatar); s.avatar = null; s.remote = null; }
                Vector3 pos = SpawnPosition(i);
                s.px = pos.x; s.py = pos.y; s.pz = pos.z; s.yaw = 90f;
                if (!s.isLocal) CreateAvatar(s, pos, i);
            }
            PlayerSlot me = LocalSlot;
            if (me == null)
            {
                me = new PlayerSlot { id = myId, name = localName, isLocal = true };
                players.Insert(0, me);
            }
            int idx = players.IndexOf(me);
            Vector3 lp = SpawnPosition(idx < 0 ? 0 : idx);
            me.px = lp.x; me.py = lp.y; me.pz = lp.z;
            Player.Teleport(lp, 90f);
        }

        private void UpdateSlotPosition(int id, float x, float y, float z, float yaw)
        {
            PlayerSlot s = FindSlot(id);
            if (s == null || s.isLocal) return;
            float dx = x - s.px;
            float dz = z - s.pz;
            s.px = x; s.py = y; s.pz = z; s.yaw = yaw;
            if (s.avatar != null)
            {
                s.avatar.transform.position = new Vector3(x, y, z);
                s.avatar.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            }
            if (s.remote != null) s.remote.moving = (dx * dx + dz * dz) > 0.00025f;
        }

        // ============================================================
        // 主菜单、房间与开始游戏
        // ============================================================

        private void EnterMenu()
        {
            if (PuzzlePanel != null) PuzzlePanel.Close();
            if (UI != null)
            {
                UI.ShowPause(false);
                UI.CloseChat();
                UI.ClearChatInput();
                UI.ClearChat();
            }
            if (Net != null)
            {
                Net.StopDiscovery();
                if (role == NetRole.Host || role == NetRole.Client) Net.Stop();
            }
            autoSearching = false;
            ClearAvatars();
            players.Clear();
            role = NetRole.None;
            myId = 0;
            roomName = "";
            connectedAddress = "";
            for (int i = 0; i < activeSet.Length; i++) activeSet[i] = false;
            ActivePuzzles.Clear();
            ClearProgress();
            for (int i = 0; i < 10; i++) zoneTotal[i] = 0;
            state = AppState.Menu;
            Paused = false;
            elapsed = 0f;
            currentZone = -2;
            interactTarget = null;
            if (Player != null)
            {
                Player.Teleport(SpawnPosition(0), 0f);
                if (flashlight != null) flashlight.enabled = false;
            }
            SetMenuView(true);
            UI.ShowMenu();
            UI.RefreshMenu();
            UpdateCursor();
        }

        public void LeaveToMenu()
        {
            if (role == NetRole.Host && Net != null && Net.Running)
            {
                Net.Broadcast(new NetMessage { type = "system", text = "房主解散了房间。" });
            }
            EnterMenu();
        }

        public void StartSingleGame()
        {
            if (state != AppState.Menu) return;
            StopAutoSearch(true);
            localName = CleanName(UI.ReadName(), 0);
            UI.SetName(localName);
            role = NetRole.None;
            myId = 0;
            roomName = "单人探索";
            ClearAvatars();
            players.Clear();
            players.Add(new PlayerSlot { id = 0, name = localName, isLocal = true });
            PrepareRound();
            StartPlaying();
        }

        public void CreateRoom()
        {
            if (state != AppState.Menu) return;
            localName = CleanName(UI.ReadName(), 0);
            UI.SetName(localName);
            int p;
            if (!UI.TryReadPort(out p)) { UI.SetMenuStatus("端口无效：请输入 1024–65535 之间的数字。", UIFactory.Red); return; }
            port = p;
            StopAutoSearch(false);
            if (!Net.StartHost(port))
            {
                UI.SetMenuStatus(Net.LastError ?? "创建房间失败。", UIFactory.Red);
                return;
            }
            role = NetRole.Host;
            myId = 0;
            string customRoom = CleanRoomName(UI.ReadRoomName());
            roomName = customRoom.Length > 0 ? customRoom : (localName + "的房间");
            ClearAvatars();
            players.Clear();
            players.Add(new PlayerSlot { id = 0, name = localName, isLocal = true });
            state = AppState.Lobby;
            lobbyWaitTimer = 0f;
            UpdateHostBeacon();
            UI.ShowLobby();
            UI.RefreshLobby();
            UI.AddChatLineSystem("已创建房间。告诉好友你的局域网地址与端口，等待他们加入。");
            UpdateCursor();
        }

        public void JoinRoom()
        {
            if (state != AppState.Menu) return;
            string address = UI.ReadJoinAddress();
            int p;
            if (!UI.TryReadPort(out p)) { localName = CleanName(UI.ReadName(), 0); UI.SetName(localName); UI.SetMenuStatus("端口无效：请输入 1024–65535 之间的数字。", UIFactory.Red); return; }
            JoinRoomAt(address, p);
        }

        /// <summary>用手动填写的地址或自动搜索结果里的地址直接加入房间。</summary>
        public void JoinRoomAt(string address, int p)
        {
            if (state != AppState.Menu) return;
            localName = CleanName(UI.ReadName(), 0);
            UI.SetName(localName);
            address = (address ?? "").Trim();
            if (address.StartsWith("http://")) address = address.Substring(7);
            if (address.StartsWith("https://")) address = address.Substring(8);
            int slash = address.IndexOf('/');
            if (slash >= 0) address = address.Substring(0, slash);
            if (string.IsNullOrEmpty(address)) { UI.SetMenuStatus("请先填写主机的局域网 IP，或点击「自动搜索房间」。", UIFactory.Red); return; }
            if (p < 1024 || p > 65535) { UI.SetMenuStatus("端口无效：请输入 1024–65535 之间的数字。", UIFactory.Red); return; }
            StopAutoSearch(false);
            port = p;
            if (!Net.Join(address, p))
            {
                UI.SetMenuStatus(Net.LastError ?? "无法连接主机。", UIFactory.Red);
                return;
            }
            role = NetRole.Client;
            myId = -1;
            roomName = "";
            connectedAddress = address;
            players.Clear();
            ClearAvatars();
            state = AppState.Lobby;
            lobbyWaitTimer = 0f;
            UI.ShowLobby();
            UI.RefreshLobby();
            UI.AddChatLineSystem("正在连接主机 " + address + ":" + p + " …");
            helloTimer = 1f;
            Net.SendToHost(new NetMessage { type = "hello", name = localName });
            UpdateCursor();
        }

        // ============================================================
        // 自动搜索房间
        // ============================================================

        public void StartAutoSearch()
        {
            if (state != AppState.Menu || Net == null) return;
            if (!Net.BeginDiscovery())
            {
                UI.SetMenuStatus(Net.DiscoveryError ?? "自动搜索启动失败。", UIFactory.Red);
                return;
            }
            autoSearching = true;
            autoSearchUntil = Time.unscaledTime + AutoSearchSeconds;
            autoSearchUiTimer = 0f;
            UI.SetAutoSearchState(true, 0, true);
            UI.ShowDiscoveredRooms(Net.GetDiscoveredRooms());
            UI.SetMenuStatus("正在自动搜索同一 Wi-Fi 下的房间…\n请确认房主已创建房间并在大厅等待。", UIFactory.TextDim);
        }

        public void StopAutoSearch(bool stopUdp)
        {
            autoSearching = false;
            if (stopUdp && Net != null) Net.StopDiscovery();
            if (UI != null) UI.SetAutoSearchState(false, 0, false);
        }

        private void UpdateAutoSearch()
        {
            if (!autoSearching || Net == null || UI == null) return;
            autoSearchUiTimer -= Time.unscaledDeltaTime;
            if (autoSearchUiTimer <= 0f)
            {
                autoSearchUiTimer = 0.35f;
                List<LanRoomInfo> rooms = Net.GetDiscoveredRooms();
                UI.ShowDiscoveredRooms(rooms);
                UI.SetAutoSearchState(true, rooms.Count, false);
            }
            if (Time.unscaledTime >= autoSearchUntil)
            {
                autoSearching = false;
                Net.StopDiscovery();
                List<LanRoomInfo> rooms = Net.GetDiscoveredRooms();
                UI.ShowDiscoveredRooms(rooms);
                UI.SetAutoSearchState(false, rooms.Count, false);
                UI.SetMenuStatus(rooms.Count > 0
                    ? "找到 " + rooms.Count + " 个房间：点击下方房间名称即可直接加入。"
                    : "自动搜索结束：未发现房间。请确认房主已创建房间并仍在大厅、两台设备在同一 Wi-Fi，且已允许防火墙访问。",
                    rooms.Count > 0 ? UIFactory.Green : UIFactory.TextDim);
            }
        }

        public void JoinFoundRoom(LanRoomInfo info)
        {
            if (info == null || state != AppState.Menu) return;
            UI.SetJoinAddress(info.address);
            UI.SetJoinPort(info.port);
            JoinRoomAt(info.address, info.port);
        }

        private void UpdateHostBeacon()
        {
            if (Net == null || role != NetRole.Host || !Net.Running) return;
            Net.UpdateHostBeacon(roomName, localName, players.Count, (int)mode, state == AppState.Lobby);
        }

        private static string CleanRoomName(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s = s.Replace("\n", " ").Replace("\r", " ").Replace("\t", " ").Replace("<", "").Replace(">", "").Replace("|", " ").Trim();
            while (s.Contains("  ")) s = s.Replace("  ", " ");
            if (s.Length > 16) s = s.Substring(0, 16).Trim();
            return s;
        }

        public void ToggleMode()
        {
            if (state == AppState.Menu && role == NetRole.None)
            {
                mode = mode == PuzzleMode.Full100 ? PuzzleMode.Quick50 : PuzzleMode.Full100;
                UI.RefreshMenu();
            }
            else if (state == AppState.Lobby && role == NetRole.Host)
            {
                mode = mode == PuzzleMode.Full100 ? PuzzleMode.Quick50 : PuzzleMode.Full100;
                BroadcastLobby();
                UI.RefreshLobby();
                UI.ShowToast("谜题规模已切换为 " + (mode == PuzzleMode.Full100 ? "100 题（完整校园）" : "50 题（快速探索）") + "。", UIFactory.Gold);
            }
        }

        public void HostStartGame()
        {
            if (state != AppState.Lobby || role != NetRole.Host) return;
            Net.Broadcast(new NetMessage { type = "start", senderId = 0, mode = (int)mode });
            PrepareRound();
            StartPlaying();
            UpdateHostBeacon();
        }

        private void StartPlaying()
        {
            if (state == AppState.Menu)
            {
                // 单人模式：准备回合后直接进入。
                PrepareRound();
            }
            state = AppState.Playing;
            Paused = false;
            elapsed = 0f;
            currentZone = -2;
            exitBannerShown = false;
            interactTarget = null;
            posTimer = 0f;

            UI.ShowPause(false);
            UI.CloseChat();
            UI.ClearChatInput();
            UI.ClearChat();
            UI.ShowHud();
            UI.SetChatVisible(true);

            SetMenuView(false);
            if (flashlight != null) flashlight.enabled = false;

            SpawnRemoteAvatarsAndLocal();
            RefreshDoors();
            UI.RefreshHud();

            string sub = mode == PuzzleMode.Full100
                ? "100 道谜题 · 10 间教室 · 完整校园"
                : "50 道谜题 · 10 间教室 · 快速探索";
            UI.ShowBanner("探索开始", sub + (players.Count > 1 ? " · " + players.Count + " 人联机" : ""), UIFactory.Gold);
            UI.AddChatLineSystem("游戏开始：共 " + ActiveCount + " 道谜题。校园大多数房间可直接进入，少数上锁房间需要从操场、停车棚、食堂等地方找到必需品（按 B 查看图鉴）。");
            UpdateCursor();
        }

        private void SendPositions()
        {
            if (Player == null) return;
            Vector3 p = Player.transform.position;
            float yaw = Player.Yaw;
            PlayerSlot me = LocalSlot;
            if (me != null) { me.px = p.x; me.py = p.y; me.pz = p.z; me.yaw = yaw; }
            if (role == NetRole.Host)
            {
                Net.Broadcast(new NetMessage { type = "pos", senderId = myId, px = p.x, py = p.y, pz = p.z, yaw = yaw });
            }
            else if (role == NetRole.Client)
            {
                Net.SendToHost(new NetMessage { type = "pos", senderId = myId, px = p.x, py = p.y, pz = p.z, yaw = yaw });
            }
        }

        // ============================================================
        // 谜题与进度
        // ============================================================

        public void OpenPuzzle(PuzzleStation station)
        {
            if (station == null || state != AppState.Playing || Paused) return;
            if (station.solved)
            {
                UI.ShowToast("这道谜题已经解开了，去别处看看吧。");
                return;
            }
            if (PuzzlePanel.IsOpen) return;
            UI.CloseChat();
            UI.SetPrompt(null, false);
            Audio.PlayUiClick();
            PuzzlePanel.Open(station.def);
            UpdateCursor();
        }

        /// <summary>本地已确认答案正确：主机/单人立即生效，客户端提交给主机。</summary>
        public void RequestSolve(int puzzleId)
        {
            if (state != AppState.Playing) return;
            if (role == NetRole.Client)
            {
                Net.SendToHost(new NetMessage { type = "solve", senderId = myId, name = localName, puzzleId = puzzleId });
                return;
            }
            PuzzleDef def = FindDef(puzzleId);
            if (def == null) return;
            ApplySolved(puzzleId, myId, localName, true);
            if (role == NetRole.Host)
            {
                Net.Broadcast(new NetMessage { type = "solved", senderId = myId, name = localName, puzzleId = puzzleId });
            }
        }

        /// <summary>
        /// 校园拾取请求：客户端先提交给主机，主机校验并生效后再广播给所有人，
        /// 这样“必需品”和上锁房间的解锁进度在整个房间里是唯一的、共享的。
        /// </summary>
        public void RequestPickup(CampusPickup pickup)
        {
            if (pickup == null || pickup.taken || string.IsNullOrEmpty(pickup.item)) return;
            if (state != AppState.Playing) return;
            if (!string.IsNullOrEmpty(pickup.needItem) && !HasItem(pickup.needItem)) return;
            string item = pickup.item;
            if (role == NetRole.Client)
            {
                Net.SendToHost(new NetMessage { type = "pickup", senderId = myId, name = localName, text = item });
                return;
            }
            ResolvePickup(item, myId, localName, true);
            if (role == NetRole.Host)
            {
                Net.Broadcast(new NetMessage { type = "pickup", senderId = myId, name = localName, text = item });
            }
        }

        private CampusPickup FindPickupByItem(string item)
        {
            CampusPickup[] all = UnityEngine.Object.FindObjectsOfType<CampusPickup>();
            for (int i = 0; i < all.Length; i++)
                if (all[i] != null && all[i].item == item) return all[i];
            return null;
        }

        private bool ResolvePickup(string item, int senderId, string senderName, bool localPicker)
        {
            if (state != AppState.Playing || string.IsNullOrEmpty(item)) return false;
            CampusPickup pickup = FindPickupByItem(item);
            if (pickup == null || pickup.taken) return false;
            if (!string.IsNullOrEmpty(pickup.needItem) && !HasItem(pickup.needItem)) return false;

            bool wasNew = !HasItem(item);
            AddItem(item);
            pickup.MarkTaken();
            if (Audio != null) Audio.PlaySolveChime(pickup.transform.position);
            if (wasNew && UI != null)
            {
                NecessityDef d = NecessityCatalog.Find(item);
                string tail = d != null ? " · " + d.useText : "";
                string who = localPicker ? "你" : (string.IsNullOrEmpty(senderName) ? "队友" : senderName);
                UI.ShowToast(who + " 找到了必需品：" + item + tail, GameUtil.Hex(NecessityCatalog.HexOf(item)));
            }
            if (UI != null) { UI.RefreshHud(); UI.RefreshMobileBag(); }
            return true;
        }

        private PuzzleDef FindDef(int id)
        {
            for (int i = 0; i < ActivePuzzles.Count; i++) if (ActivePuzzles[i].id == id) return ActivePuzzles[i];
            return null;
        }

        private void ApplySolved(int puzzleId, int solverId, string solverName, bool localSolver)
        {
            if (state != AppState.Playing) return;
            if (!IsActive(puzzleId) || solvedSet[puzzleId]) return;
            PuzzleDef def = FindDef(puzzleId);
            if (def == null) return;

            bool wasAll = AllSolved;
            solvedSet[puzzleId] = true;
            solvedTotal++;
            zoneSolved[def.zone]++;

            PuzzleStation st;
            if (stationById.TryGetValue(puzzleId, out st) && st != null) st.MarkSolved(true);

            string who = localSolver ? "你" : (string.IsNullOrEmpty(solverName) ? "队友" : solverName);
            UI.ShowToast("✓ " + def.title + " · " + who + " 解开了", UIFactory.Green);
            if (!string.IsNullOrEmpty(def.rewardItem) && !inventory.Contains(def.rewardItem))
            {
                inventory.Add(def.rewardItem);
                UI.ShowToast("获得：" + def.rewardItem + (string.IsNullOrEmpty(def.rewardDesc) ? "" : " — " + def.rewardDesc), UIFactory.Gold);
                if (UI != null) UI.RefreshInventory();
                OnKeyItemCollected(def.rewardItem);
            }
            AddClueNote(def);
            if (UI != null) UI.RefreshMobileBag();

            RefreshDoors();

            if (!wasAll && AllSolved)
            {
                exitBannerShown = true;
                UI.ShowBanner("全部谜题已解开", "回到校门口，推开校门离开校园", UIFactory.Green);
                UI.AddChatLineSystem("全部谜题已解开！校门已经可以推开。");
                Audio.PlayVictory();
            }

            UI.RefreshHud();
        }

        public string GetDoorLockText(int zone)
        {
            if (zone <= 0) return "E  推开 · 门厅";
            if (CanAccessZone(zone)) return "E  推开 · " + ZoneInfo.All[zone].name;
            string need = NecessityCatalog.GateItem(zone);
            if (!string.IsNullOrEmpty(need))
                return "门锁着：需要【" + need + "】 · " + NecessityCatalog.SourceOf(need);
            return "门锁着";
        }

        public string GetObjectiveText()
        {
            if (state != AppState.Playing) return "";
            if (AllSolved) return "全部谜题已解开！回到校门口，推开校门离开校园。";
            if (currentZone >= 0)
            {
                int z = currentZone;
                string gate = NecessityCatalog.GateItem(z + 1);
                if (z < 9 && !string.IsNullOrEmpty(gate) && !CanAccessZone(z + 1))
                    return "探索【" + ZoneInfo.All[z].name + "】。例如找到【" + gate + "】就能打开另一间上锁的教室；打开背包（B）可查看必需品图鉴。";
                return "探索【" + ZoneInfo.All[z].name + "】。背包（B）里的必需品图鉴会提示哪些房间需要钥匙。";
            }
            if (solvedTotal == 0)
                return "校园里散落着 10 处主题房间与操场、食堂、停车棚。大多数房间可以直接进入，少数门锁着——找到必需品的房间就能打开。";
            if (ActiveCount - solvedTotal <= 5)
                return "只剩 " + RemainingCount + " 道谜题了！很快就能推开校门。";
            return "已解开 " + solvedTotal + " / " + ActiveCount + " 道谜题。继续探索校园各处的房间与场地，或查看背包（B）里的必需品图鉴。";
        }

        // ============================================================
        // 通关
        // ============================================================

        public void RequestFinish()
        {
            if (state != AppState.Playing || !AllSolved) return;
            if (role == NetRole.Client)
            {
                Net.SendToHost(new NetMessage { type = "finish", senderId = myId, name = localName });
                return;
            }
            FinishGame();
            if (role == NetRole.Host)
            {
                Net.Broadcast(new NetMessage { type = "ended", senderId = 0, text = elapsed.ToString("F1") });
            }
        }

        private void FinishGame()
        {
            if (state == AppState.Ended) return;
            state = AppState.Ended;
            Paused = false;
            interactTarget = null;
            UI.SetPrompt(null, false);
            UI.ShowPause(false);
            UI.CloseChat();
            UI.SetChatVisible(false);
            Audio.PlayVictory();
            UI.ShowEnd();
            UpdateCursor();
        }

        // ============================================================
        // 每帧逻辑
        // ============================================================

        void Update()
        {
            if (Net != null) Net.Pump();

            if (state == AppState.Playing)
            {
                bool modal = Paused || (PuzzlePanel != null && PuzzlePanel.IsOpen) || (UI != null && UI.IsMobileBagOpen);
                bool chatting = UI != null && UI.IsChatOpen;

                if (!modal && !chatting) elapsed += Time.deltaTime;

                if (chatting)
                {
                    HandleChatKeys();
                }
                else if (Input.GetKeyDown(KeyCode.Escape))
                {
                    if (UI != null && UI.IsMobileBagOpen) UI.CloseMobileBag();
                    else if (PuzzlePanel != null && PuzzlePanel.IsOpen) PuzzlePanel.Close();
                    else if (Paused) SetPaused(false);
                    else SetPaused(true);
                }
                else if (!modal)
                {
                    if (Input.GetKeyDown(KeyCode.B) || Input.GetKeyDown(KeyCode.I))
                    {
                        UI.ToggleMobileBag();
                    }
                    else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                    {
                        UI.OpenChat();
                    }
                    else
                    {
                        if (Input.GetKeyDown(KeyCode.F)) ToggleFlashlightUi();
                        UpdateInteraction();
                    }
                }
                else
                {
                    UI.SetPrompt(null, false);
                    interactTarget = null;
                }

                if (!modal && !chatting)
                {
                    UpdateZone();
                    posTimer -= Time.unscaledDeltaTime;
                    if (posTimer <= 0f)
                    {
                        posTimer = 0.1f;
                        SendPositions();
                    }
                }
            }
            else if (state == AppState.Lobby)
            {
                if (role == NetRole.Client && myId < 0)
                {
                    lobbyWaitTimer += Time.unscaledDeltaTime;
                    helloTimer -= Time.unscaledDeltaTime;
                    if (helloTimer <= 0f)
                    {
                        // 每秒重发一次 hello：即使第一次请求丢失或主机当时正忙，也能自动恢复。
                        helloTimer = 1f;
                        Net.SendToHost(new NetMessage { type = "hello", name = localName });
                    }
                    if (UI != null) UI.SetLobbyConnecting(lobbyWaitTimer, JoinWaitTimeout);
                    if (lobbyWaitTimer > JoinWaitTimeout)
                    {
                        Net.Stop();
                        role = NetRole.None;
                        EnterMenu();
                        UI.SetMenuStatus("主机没有响应（已重试 " + (int)JoinWaitTimeout + " 秒）：请确认 IP 与端口正确、房主仍在房间大厅且尚未开始游戏，并允许防火墙放行 SchoolEscape.exe（TCP " + port + "）。", UIFactory.Red);
                    }
                }
                HandleLobbyChat();
            }
            else if (state == AppState.Menu)
            {
                UpdateAutoSearch();
            }

            UpdateCursor();
        }

        private void HandleLobbyChat()
        {
            if (UI == null) return;
            if (UI.IsChatOpen)
            {
                HandleChatKeys();
            }
            else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                UI.OpenChat();
            }
        }

        private void HandleChatKeys()
        {
            if (UI == null || !UI.IsChatOpen) return;
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                UI.CloseChat();
                UI.ClearChatInput();
            }
            else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                string text = UI.ChatInputValue;
                UI.ClearChatInput();
                UI.CloseChat();
                if (!string.IsNullOrEmpty(text) && text.Trim().Length > 0) SendChat(text);
            }
        }

        private void SendChat(string raw)
        {
            string text = (raw ?? "").Replace("\n", " ").Replace("\r", " ").Trim();
            if (text.Length > 80) text = text.Substring(0, 80);
            if (text.Length == 0) return;

            if (role == NetRole.Client)
            {
                UI.AddChatLine("你", text);
                Net.SendToHost(new NetMessage { type = "chat", senderId = myId, name = localName, text = text });
            }
            else if (role == NetRole.Host)
            {
                UI.AddChatLine("你", text);
                Net.Broadcast(new NetMessage { type = "chat", senderId = myId, name = localName, text = text });
            }
            else
            {
                UI.AddChatLine("你", text);
            }
        }

        public void RefreshCursor()
        {
            UpdateCursor();
        }

        public void ToggleFlashlightUi()
        {
            if (flashlight == null || UI == null) return;
            flashlight.enabled = !flashlight.enabled;
            UI.ShowToast(flashlight.enabled ? "手电筒：开" : "手电筒：关", UIFactory.TextDim);
        }

        public void SetPaused(bool paused)
        {
            if (state != AppState.Playing) return;
            Paused = paused;
            if (paused)
            {
                UI.CloseChat();
                UI.CloseMobileBag();
                interactTarget = null;
                UI.SetPrompt(null, false);
            }
            UI.ShowPause(paused);
            UpdateCursor();
        }

        private void UpdateCursor()
        {
            bool uiMode = state != AppState.Playing || Paused
                || (PuzzlePanel != null && PuzzlePanel.IsOpen)
                || (UI != null && (UI.IsChatOpen || UI.IsMobileBagOpen));
            if (TouchControls.Active)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = uiMode;
            }
            else
            {
                Cursor.lockState = uiMode ? CursorLockMode.None : CursorLockMode.Locked;
                Cursor.visible = uiMode;
            }
        }

        private void UpdateInteraction()
        {
            if (UI == null || Player == null || Player.cam == null) return;
            if (!CanControlPlayer)
            {
                UI.SetPrompt(null, false);
                interactTarget = null;
                return;
            }

            // 宽容瞄准：不再是极细的单线射线，而是半径 0.24 的球形扫掠 + 4.6m 距离，
            // 并检查前方是否有实心障碍物挡在互动目标之前（避免隔墙互动）。
            Interactable target = null;
            Ray ray = new Ray(Player.cam.transform.position, Player.cam.transform.forward);
            int hitCount = Physics.SphereCastNonAlloc(ray, 0.24f, interactHits, 4.6f, ~0, QueryTriggerInteraction.Collide);
            float bestDist = float.MaxValue;
            float firstSolid = float.MaxValue;
            for (int i = 0; i < hitCount; i++)
            {
                RaycastHit h = interactHits[i];
                if (h.collider == null) continue;
                Interactable it = h.collider.GetComponentInParent<Interactable>();
                if (it != null)
                {
                    if (string.IsNullOrEmpty(it.GetPrompt())) continue;
                    if (h.distance < bestDist) { bestDist = h.distance; target = it; }
                }
                else if (!h.collider.isTrigger && h.distance < firstSolid)
                {
                    firstSolid = h.distance;
                }
            }
            if (target != null && bestDist > firstSolid + 0.9f) target = null;
            if (target == null)
            {
                // 第二遍：准星稍偏时（视角斜对物品）扩大半径再找一次
                hitCount = Physics.SphereCastNonAlloc(ray, 0.42f, interactHits, 3.8f, ~0, QueryTriggerInteraction.Collide);
                bestDist = float.MaxValue;
                firstSolid = float.MaxValue;
                for (int i = 0; i < hitCount; i++)
                {
                    RaycastHit h = interactHits[i];
                    if (h.collider == null) continue;
                    Interactable it = h.collider.GetComponentInParent<Interactable>();
                    if (it != null)
                    {
                        if (string.IsNullOrEmpty(it.GetPrompt())) continue;
                        if (h.distance < bestDist) { bestDist = h.distance; target = it; }
                    }
                    else if (!h.collider.isTrigger && h.distance < firstSolid)
                    {
                        firstSolid = h.distance;
                    }
                }
                if (target != null && bestDist > firstSolid + 0.9f) target = null;
            }
            interactTarget = target;
            if (target != null)
            {
                UI.SetPrompt(target.GetPrompt(), true);
                bool touchTap = TouchControls.Active && TouchControls.ConsumeInteractTap();
                if (Input.GetKeyDown(KeyCode.E) || touchTap) target.Interact();
            }
            else
            {
                UI.SetPrompt(null, false);
            }
        }

        private int ComputeZone(Vector3 p)
        {
            return WorldBuilder.ZoneAtPoint(p);
        }

        private void UpdateZone()
        {
            if (Player == null || UI == null) return;
            Vector3 pp = Player.transform.position;
            int z = ComputeZone(pp);
            if (z == currentZone)
            {
                string area = z < 0 ? WorldBuilder.OutdoorAreaName(pp) : null;
                if (area != currentArea)
                {
                    currentArea = area;
                    if (!string.IsNullOrEmpty(area) && area != "校园")
                        UI.ShowToast("进入 · " + area, GameUtil.Hex("F2C14E"));
                    UI.RefreshHud();
                }
                return;
            }
            currentZone = z;
            currentArea = "";
            if (Player != null) Player.SetZoneMood(z);
            if (z >= 0 && !zoneVisited[z])
            {
                zoneVisited[z] = true;
                UI.ShowToast("进入 · " + ZoneInfo.All[z].name + "「" + ZoneInfo.All[z].subtitle + "」", ZoneInfo.All[z].accent);
            }
            UI.RefreshHud();
        }

        // ============================================================
        // 网络消息
        // ============================================================

        private void OnNetMessage(NetMessage msg)
        {
            if (msg == null || string.IsNullOrEmpty(msg.type)) return;

            if (role == NetRole.Host)
            {
                switch (msg.type)
                {
                    case "__disconnected":
                        HostRemoveClient(msg.senderId);
                        break;
                    case "hello":
                        if (state == AppState.Lobby)
                        {
                            HostAcceptClient(msg.senderId, msg.name);
                        }
                        else
                        {
                            // 房主已开始游戏 / 对局已结束时不接受中途加入，但必须明确回应，
                            // 否则客户端会一直等到超时，只看到“主机没有响应”。
                            string why = state == AppState.Playing
                                ? "房主已经开始探索，无法中途加入。请等下一局，或让房主回到主菜单重新创建房间。"
                                : "房间当前不在大厅状态，请让房主重新创建房间后再加入。";
                            Net.SendTo(msg.senderId, new NetMessage { type = "reject", senderId = 0, text = why });
                            Net.Kick(msg.senderId);
                        }
                        break;
                    case "solve":
                        if (state == AppState.Playing)
                        {
                            int id = msg.puzzleId;
                            if (IsActive(id) && !solvedSet[id])
                            {
                                string name = null;
                                PlayerSlot s = FindSlot(msg.senderId);
                                if (s != null) name = s.name;
                                if (string.IsNullOrEmpty(name)) name = CleanName(msg.name, msg.senderId);
                                ApplySolved(id, msg.senderId, name, false);
                                Net.Broadcast(new NetMessage { type = "solved", senderId = msg.senderId, name = name, puzzleId = id });
                            }
                        }
                        break;
                    case "pickup":
                        if (state == AppState.Playing)
                        {
                            PlayerSlot ps = FindSlot(msg.senderId);
                            string pname = ps != null ? ps.name : CleanName(msg.name, msg.senderId);
                            string item = msg.text ?? "";
                            if (ResolvePickup(item, msg.senderId, pname, false))
                            {
                                Net.Broadcast(new NetMessage { type = "pickup", senderId = msg.senderId, name = pname, text = item });
                            }
                        }
                        break;
                    case "pos":
                        if (state == AppState.Playing)
                        {
                            UpdateSlotPosition(msg.senderId, msg.px, msg.py, msg.pz, msg.yaw);
                            Net.Broadcast(msg, msg.senderId);
                        }
                        break;
                    case "chat":
                        if (state == AppState.Lobby || state == AppState.Playing)
                        {
                            PlayerSlot s = FindSlot(msg.senderId);
                            string name = s != null ? s.name : CleanName(msg.name, msg.senderId);
                            string text = SanitizeChat(msg.text);
                            if (text.Length > 0)
                            {
                                UI.AddChatLine(name, text);
                                var relay = new NetMessage { type = "chat", senderId = msg.senderId, name = name, text = text };
                                Net.Broadcast(relay, msg.senderId);
                            }
                        }
                        break;
                    case "finish":
                        if (state == AppState.Playing && AllSolved)
                        {
                            FinishGame();
                            Net.Broadcast(new NetMessage { type = "ended", senderId = 0, text = elapsed.ToString("F1") });
                        }
                        break;
                }
                return;
            }

            if (role == NetRole.Client)
            {
                switch (msg.type)
                {
                    case "__disconnected":
                        if (Net != null && Net.Running) Net.Stop();
                        EnterMenu();
                        UI.SetMenuStatus("与主机的连接已断开。", UIFactory.Red);
                        break;
                    case "welcome":
                        ClientWelcome(msg);
                        break;
                    case "reject":
                        Net.Stop();
                        EnterMenu();
                        UI.SetMenuStatus(string.IsNullOrEmpty(msg.text) ? "无法加入该房间。" : msg.text, UIFactory.Red);
                        break;
                    case "lobby":
                        if (state == AppState.Lobby)
                        {
                            mode = (PuzzleMode)msg.mode;
                            roomName = msg.room ?? roomName;
                            ConfigureSlots(msg.players, msg.names);
                            PlayerSlot me = LocalSlot;
                            if (me != null) localName = me.name;
                            UI.RefreshLobby();
                        }
                        break;
                    case "start":
                        if (state == AppState.Lobby)
                        {
                            mode = (PuzzleMode)msg.mode;
                            PrepareRound();
                            StartPlaying();
                        }
                        break;
                    case "solved":
                        ApplySolved(msg.puzzleId, msg.senderId, msg.name, false);
                        break;
                    case "pickup":
                        ResolvePickup(msg.text, msg.senderId, msg.name, msg.senderId == myId);
                        break;
                    case "pos":
                        if (state == AppState.Playing) UpdateSlotPosition(msg.senderId, msg.px, msg.py, msg.pz, msg.yaw);
                        break;
                    case "chat":
                        if (state == AppState.Lobby || state == AppState.Playing)
                        {
                            UI.AddChatLine(msg.name, msg.text);
                        }
                        break;
                    case "system":
                        if (state == AppState.Lobby || state == AppState.Playing)
                        {
                            UI.AddChatLineSystem(msg.text);
                            UI.ShowToast(msg.text, UIFactory.TextDim);
                        }
                        break;
                    case "ended":
                        if (state == AppState.Playing) FinishGame();
                        break;
                }
            }
        }

        private void SendWelcome(int clientId)
        {
            Net.SendTo(clientId, new NetMessage
            {
                type = "welcome", senderId = 0, name = localName, room = roomName,
                mode = (int)mode, puzzleId = clientId, players = Ids(), names = Names()
            });
        }

        private void HostAcceptClient(int clientId, string rawName)
        {
            if (FindSlot(clientId) != null)
            {
                // 客户端因重发 hello 再次请求：重复发送 welcome，保证握手一定能完成。
                SendWelcome(clientId);
                return;
            }
            if (players.Count >= LanNetwork.MaxPlayers)
            {
                Net.SendTo(clientId, new NetMessage { type = "reject", text = "房间已满（最多 " + LanNetwork.MaxPlayers + " 人）。" });
                Net.Kick(clientId);
                return;
            }
            string name = CleanName(rawName, clientId);
            players.Add(new PlayerSlot { id = clientId, name = name, isLocal = false });
            SendWelcome(clientId);
            BroadcastLobby();
            string sys = name + " 加入了房间。";
            Net.Broadcast(new NetMessage { type = "system", text = sys });
            UI.AddChatLineSystem(sys);
            UI.ShowToast(name + " 加入了房间", UIFactory.Green);
        }

        private void ClientWelcome(NetMessage msg)
        {
            if (role != NetRole.Client) return;
            bool alreadyWelcomed = myId >= 0 && myId == msg.puzzleId;
            myId = msg.puzzleId;
            roomName = msg.room ?? "";
            mode = (PuzzleMode)msg.mode;
            ConfigureSlots(msg.players, msg.names);
            PlayerSlot me = LocalSlot;
            if (me != null) localName = me.name;
            UI.RefreshLobby();
            if (!alreadyWelcomed) UI.AddChatLineSystem("已加入房间，等待房主开始探索…");
        }

        private void HostRemoveClient(int id)
        {
            PlayerSlot slot = FindSlot(id);
            if (slot == null) return;
            string name = slot.name;
            if (slot.avatar != null) Destroy(slot.avatar);
            slot.avatar = null; slot.remote = null;
            players.Remove(slot);
            if (state == AppState.Lobby)
            {
                BroadcastLobby();
                string sys = name + " 离开了房间。";
                Net.Broadcast(new NetMessage { type = "system", text = sys });
                UI.AddChatLineSystem(sys);
                UI.ShowToast(sys, UIFactory.TextDim);
                UI.RefreshLobby();
            }
            else if (state == AppState.Playing)
            {
                string sys = name + " 离开了房间。";
                Net.Broadcast(new NetMessage { type = "system", text = sys });
                UI.AddChatLineSystem(sys);
                UI.ShowToast(sys, UIFactory.TextDim);
                UI.RefreshHud();
            }
        }

        private void BroadcastLobby()
        {
            if (role != NetRole.Host) return;
            Net.Broadcast(new NetMessage
            {
                type = "lobby", senderId = 0, name = localName, room = roomName,
                mode = (int)mode, players = Ids(), names = Names()
            });
            // 房主自己的大厅界面也要随成员变化刷新（此前只在客户端 welcome/lobby 时刷新，
            // 导致房主看到的一直是 1 人，误以为同学没有加进来）。
            UpdateHostBeacon();
            if (state == AppState.Lobby && UI != null) UI.RefreshLobby();
        }

        private static string CleanName(string s, int fallbackId)
        {
            if (s == null) s = "";
            s = s.Replace("\n", " ").Replace("\r", " ").Replace("\t", " ").Replace("<", "").Replace(">", "").Trim();
            if (s.Length > 10) s = s.Substring(0, 10);
            if (s.Length == 0) s = "同学" + ((fallbackId < 0 ? 0 : fallbackId) + 1);
            return s;
        }

        private static string SanitizeChat(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s = s.Replace("\n", " ").Replace("\r", " ").Replace("<", "＜").Replace(">", "＞").Trim();
            if (s.Length > 90) s = s.Substring(0, 90);
            return s;
        }
    }
}
