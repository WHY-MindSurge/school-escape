using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace SchoolEscape
{
    /// <summary>
    /// 开发用的自动验收（仅在命令行带 -selftest-tour / -selftest-logic 时启用，正常游玩完全不触发）。
    /// 截图写入 Application.persistentDataPath/selftest，日志带 [SELFTEST] 前缀。
    /// </summary>
    public class DevSelfTest : MonoBehaviour
    {
        private GameManager gm;
        private bool tour;
        private bool logic;
        private string outDir;

        public static void TryAttach(GameManager game)
        {
            string[] args = Environment.GetCommandLineArgs();
            bool t = Array.IndexOf(args, "-selftest-tour") >= 0;
            bool l = Array.IndexOf(args, "-selftest-logic") >= 0;
            if (!t && !l) return;
            var go = new GameObject("DevSelfTest");
            go.transform.SetParent(game.transform, false);
            var st = go.AddComponent<DevSelfTest>();
            st.gm = game;
            st.tour = t;
            st.logic = l;
        }

        private static void Log(string msg) { Debug.Log("[SELFTEST] " + msg); }

        private IEnumerator Capture(string name)
        {
            yield return new WaitForEndOfFrame();
            // 不用 ScreenCapture 模块（该模块未包含在最小化工程里），直接读回帧缓冲写 PNG。
            var tex = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0f, 0f, Screen.width, Screen.height), 0, 0);
            tex.Apply();
            string path = Path.Combine(outDir, name + ".png");
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Destroy(tex);
            Log("capture " + name + " " + Screen.width + "x" + Screen.height);
            yield return null;
        }

        IEnumerator Start()
        {
            outDir = Path.Combine(Application.persistentDataPath, "selftest");
            Directory.CreateDirectory(outDir);
            Log("start tour=" + tour + " logic=" + logic + " dir=" + outDir);
            yield return new WaitForSeconds(0.5f);

            gm.StartSingleGame();
            yield return new WaitForSeconds(1.2f);
            Log("single started state=" + gm.state + " active=" + gm.ActiveCount + " player=" + (gm.Player != null));
            if (tour) yield return new WaitForSeconds(3.4f); // 等开场横幅与彩纸散去再取景

            if (TouchControls.Active) yield return RunTouchUiShots();
            if (tour) yield return RunTour();
            if (logic) yield return RunLogic();

            Log("done");
            yield return new WaitForSeconds(0.4f);
            Application.Quit();
        }

        private IEnumerator RunTouchUiShots()
        {
            yield return new WaitForSeconds(0.8f);
            yield return Capture("touch-01-hud");
            gm.UI.OpenMobileBag();
            yield return new WaitForSeconds(0.5f);
            yield return Capture("touch-02-bag");
            gm.UI.CloseMobileBag();
            yield return new WaitForSeconds(0.3f);
            gm.UI.OpenChat();
            yield return new WaitForSeconds(0.4f);
            yield return Capture("touch-03-chat");
            gm.UI.CloseChat();
            gm.SetPaused(true);
            yield return new WaitForSeconds(0.5f);
            yield return Capture("touch-04-pause");
            gm.SetPaused(false);
            yield return new WaitForSeconds(0.3f);
        }

        private IEnumerator RunTour()
        {
            if (gm.Player == null) { Log("FAIL no local player"); yield break; }
            string p = "v5-";

            // 1) 校门口出生点（第一人称）
            gm.Player.SetThirdPerson(false);
            gm.Player.Teleport(gm.SpawnPosition(0), 0f);
            yield return new WaitForSeconds(0.9f);
            yield return Capture(p + "01-gate");

            // 2) 中央广场与喷泉，面向北侧成栋教学楼
            gm.Player.Teleport(new Vector3(-18f, 0.06f, 6.5f), 12f);
            yield return new WaitForSeconds(0.9f);
            yield return Capture(p + "02-plaza-north");

            // 3) 三栋建筑外观：成栋楼群（明德楼/博雅楼在 -z 一侧，科技楼在 +z 一侧）
            gm.Player.Teleport(new Vector3(-32f, 0.06f, 2.5f), 180f);
            yield return new WaitForSeconds(0.9f);
            yield return Capture(p + "03-building-mingde");
            gm.Player.Teleport(new Vector3(46f, 0.06f, 2.5f), 180f);
            yield return new WaitForSeconds(0.9f);
            yield return Capture(p + "03-building-boya");
            gm.Player.Teleport(new Vector3(16f, 0.06f, 3f), 313f);
            yield return new WaitForSeconds(0.9f);
            yield return Capture(p + "03-building-keji");

            // 4) 十间教室的正门外观（站在建筑外侧，面向房门）
            for (int z = 0; z < 10; z++)
            {
                float cx = WorldBuilder.ZoneCenterX(z);
                int side = WorldBuilder.ZoneSide(z);
                float doorZ = WorldBuilder.ZoneDoorZ(z);
                gm.Player.Teleport(new Vector3(cx, 0.06f, doorZ - side * 4.6f), side > 0 ? 0f : 180f);
                yield return new WaitForSeconds(0.65f);
                yield return Capture(p + "zone-" + z.ToString("00") + "-front");
            }

            // 5) 走进几间真正独立的教室内部
            int[] insideZones = { 0, 5, 7 };
            for (int i = 0; i < insideZones.Length; i++)
            {
                int z = insideZones[i];
                float cx = WorldBuilder.ZoneCenterX(z);
                int side = WorldBuilder.ZoneSide(z);
                float doorZ = WorldBuilder.ZoneDoorZ(z);
                gm.Player.Teleport(new Vector3(cx, 0.06f, doorZ + side * 1.5f), side > 0 ? 0f : 180f);
                yield return new WaitForSeconds(0.8f);
                yield return Capture(p + "zone-" + z.ToString("00") + "-inside");
            }

            // 6) 校园里的其他地点：食堂、停车棚、操场、体育馆正门
            gm.Player.Teleport(new Vector3(-46.5f, 0.06f, 2f), 270f);
            yield return new WaitForSeconds(0.8f);
            yield return Capture(p + "04-cafeteria");
            gm.Player.Teleport(new Vector3(-27f, 0.06f, -34.6f), 180f);
            yield return new WaitForSeconds(0.8f);
            yield return Capture(p + "05-bikeshed");
            gm.Player.Teleport(new Vector3(36f, 0.06f, 4f), 90f);
            yield return new WaitForSeconds(0.8f);
            yield return Capture(p + "06-field");
            gm.Player.Teleport(new Vector3(44f, 0.06f, 12.5f), 0f);
            yield return new WaitForSeconds(0.8f);
            yield return Capture(p + "06-gym");

            // 7) 背包 / 物品详情 / 必需品图鉴 / 线索笔记（放几件物品进去展示界面）
            if (gm.inventory.Count == 0)
            {
                gm.AddItem("教务处金钥匙");
                gm.AddItem("图书馆借阅卡");
                gm.AddItem("停车棚钥匙");
                gm.AddItem("值日生袖章");
                gm.AddItem("生物标本标签");
                gm.AddItem("天文台铜钥匙");
                gm.AddItem("食堂饭票");
                gm.AddItem("看台储物牌");
            }
            gm.RequestSolve(0);
            yield return new WaitForSeconds(0.3f);
            gm.UI.OpenMobileBag();
            yield return new WaitForSeconds(0.6f);
            yield return Capture(p + "07-bag-items");
            gm.UI.SetBagTab(1);
            yield return new WaitForSeconds(0.4f);
            yield return Capture(p + "07-bag-notes");
            gm.UI.CloseMobileBag();
            gm.Player.Teleport(gm.SpawnPosition(0), 0f);

            // 8) 第三人称人物
            gm.Player.SetThirdPerson(true);
            gm.Player.Teleport(new Vector3(-7f, 0.06f, 0f), 20f);
            yield return new WaitForSeconds(0.9f);
            yield return Capture(p + "08-third-person");
            gm.Player.SetThirdPerson(false);
            yield return null;
        }

        private IEnumerator RunLogic()
        {
            // 巡游阶段为了展示背包界面塞过物品、解过题；逻辑测试前恢复干净的一局。
            if (tour)
            {
                gm.ResetProgressForTest();
                yield return new WaitForSeconds(0.3f);
            }
            // 世界里应正好 100 个谜题交互点，且 id 覆盖 0..99。
            var stations = FindObjectsOfType<PuzzleStation>();
            int duplicates = 0, invalid = 0, nullDef = 0;
            bool[] seen = new bool[100];
            for (int i = 0; i < stations.Length; i++)
            {
                PuzzleDef d = stations[i].def;
                if (d == null) { nullDef++; continue; }
                if (d.id < 0 || d.id >= 100) { invalid++; continue; }
                if (seen[d.id]) duplicates++;
                seen[d.id] = true;
            }
            int missing = 0;
            for (int i = 0; i < 100; i++) if (!seen[i]) missing++;
            Log("stations total=" + stations.Length + " nullDef=" + nullDef + " invalid=" + invalid + " duplicates=" + duplicates + " missing=" + missing);
            if (stations.Length != 100 || missing != 0 || nullDef != 0 || invalid != 0 || duplicates != 0) Log("FAIL station coverage");

            var pickups = FindObjectsOfType<CampusPickup>();
            Log("campusPickups=" + pickups.Length + " gateItems=" + NecessityCatalog.All.Length);
            if (pickups.Length != 3) Log("FAIL campus pickup count");

            // 开放校园：多数房间直接开放，只有 4 个门锁 + 体育馆 + 天文台共 6 把必需品。
            // 初始可进：0/1/2/5/6；上锁：3/4/7/8/9（8 需操场捡卡，9 需停车棚工具柜）。
            for (int z = 0; z < 10; z++)
            {
                bool locked = z == 3 || z == 4 || z == 7 || z == 8 || z == 9;
                if (locked && gm.CanAccessZone(z)) Log("FAIL locked zone " + z + " open at start");
                if (!locked && !gm.CanAccessZone(z)) Log("FAIL open zone " + z + " locked at start");
            }

            PuzzleDef[] defs = PuzzleCatalog.Build();
            int expectTotal = 0;
            for (int z = 0; z < 10; z++)
            {
                // 模拟玩家在校园里提前拿到非谜题奖励的必需品（操场门禁卡、停车棚钥匙→工具柜铜钥匙）。
                if (z == 8 && !gm.HasItem("体育馆门禁卡")) gm.AddItem("体育馆门禁卡");
                if (z == 9)
                {
                    if (!gm.HasItem("停车棚钥匙")) gm.AddItem("停车棚钥匙");
                    if (!gm.HasItem("天文台铜钥匙")) gm.AddItem("天文台铜钥匙");
                }

                if (!gm.CanAccessZone(z)) Log("FAIL zone " + z + " locked when its turn comes");
                for (int slot = 0; slot < 10; slot++)
                {
                    PuzzleDef d = defs[z * 10 + slot];
                    // 模拟玩家已找到所需道具；使用物品不会被消耗。
                    if (!string.IsNullOrEmpty(d.needItem) && !gm.HasItem(d.needItem)) gm.AddItem(d.needItem);
                    gm.RequestSolve(d.id);
                }
                yield return new WaitForSeconds(0.15f);
                expectTotal += 10;

                // 关键解锁断言
                if (z == 0 && !gm.CanAccessZone(4)) Log("FAIL zone 4 not unlocked by 门厅纪念章");
                if (z == 1 && !gm.CanAccessZone(3)) Log("FAIL zone 3 not unlocked by 教务处金钥匙");
                if (z == 6 && !gm.CanAccessZone(7)) Log("FAIL zone 7 not unlocked by 美术教室徽章");

                Log("zone " + z + " solved=" + gm.ZoneSolved(z) + "/10 total=" + gm.SolvedTotal + "/" + expectTotal
                    + " items=" + gm.inventory.Count + " state=" + gm.state);
                if (gm.ZoneSolved(z) != 10) Log("FAIL zone " + z + " count");
            }
            if (!gm.CanAccessZone(8)) Log("FAIL zone 8 not unlocked by 体育馆门禁卡");
            if (!gm.CanAccessZone(9)) Log("FAIL zone 9 not unlocked by 天文台铜钥匙");

            yield return new WaitForSeconds(0.3f);
            Log("allSolved=" + gm.AllSolved + " resolved=" + gm.SolvedTotal + "/" + gm.ActiveCount + " remaining=" + gm.RemainingCount
                + " unlocked=" + NecessityCatalog.UnlockedCount(gm) + "/6");
            if (!gm.AllSolved || gm.SolvedTotal != 100) Log("FAIL all solved");

            gm.RequestFinish();
            yield return new WaitForSeconds(1.0f);
            Log("finish state=" + gm.state);
            if (gm.state != AppState.Ended) Log("FAIL finish");
        }
    }
}
