using System.Collections.Generic;
using UnityEngine;

namespace SchoolEscape
{
    /// <summary>
    /// v4 开放校园：没有一条贯穿全校的大走廊。
    /// 十间主题房间分散在中央广场两侧，各自是独立建筑；体育馆、操场、食堂、停车棚、
    /// 校门、喷泉和绿化组成一座真正可以逛的学校。少数教室门上锁，需要从校园别处取得的必需品。
    /// </summary>
    public static partial class WorldBuilder
    {
        private static Transform campusRoot;
        private static GameObject campusLampPrefab;

        private static Material cmGrass, cmGrassDark, cmPlaza, cmPath, cmStone, cmStoneDark, cmBrick, cmFacade, cmRoof, cmCeilingLight;
        private static Material cmWoodWarm, cmWoodLight, cmWoodDark, cmSteel, cmSteelBlue, cmIron, cmRubber, cmWhitePaint, cmRedTrack, cmLineWhite, cmWater, cmWarmGlow, cmCoolGlow, cmYellow, cmSoil, cmHedge;
        private static Material cmWinWarm, cmWinBlue, cmWinCool, cmWinFrame;

        private const float CampusCeilingY = 4.15f;
        private const float CampusRoofY = 4.72f;

        // ============================================================
        // 入口
        // ============================================================
        private static void BuildCampus(GameManager game)
        {
            SetupAtmosphere();
            CampusMaterials();

            campusRoot = new GameObject("Campus_v4").transform;
            BuildCampusGroundAndFence();
            BuildCampusPaths();
            BuildMainGate();
            BuildPlazaFountain();
            BuildCampusTreesAndBenches();
            BuildCafeteria();
            BuildBikeShed();
            BuildSportsField();

            for (int zone = 0; zone < 10; zone++)
            {
                Transform zr = BuildCampusRoomShell(game, zone);
                BuildCampusRoomLighting(zr, zone);
                BuildRoomInterior(game, zr, zone);
            }
            // v5：把同属一栋楼的房间统一到共享屋顶、门楣、楼名、门廊之下
            BuildCampusBuildings();
            Debug.Log("[SchoolEscape] v5 campus built: 明德楼(3 rooms) / 科技楼(3 rooms) / 博雅楼(3 rooms) / 体育馆, plaza, cafeteria, bike shed, sports field, gate.");
        }

        private static void CampusMaterials()
        {
            Texture2D grassTex = MatBank.MakeNoise(GameUtil.Hex("39543A"), 0.16f, 801);
            cmGrass = MatBank.Lit("v4_grass", Color.white, 0.06f, 0f, null, grassTex, new Vector2(26f, 16f));
            cmGrassDark = MatBank.Lit("v4_grass_dark", GameUtil.Hex("2C412F"), 0.05f, 0f);
            cmPlaza = MatBank.Lit("v4_plaza", Color.white, 0.24f, 0f, null,
                MatBank.MakeTiles(GameUtil.Hex("B9B1A2"), GameUtil.Hex("6A645C"), 802), new Vector2(22f, 7.2f));
            cmPath = MatBank.Lit("v4_path", Color.white, 0.16f, 0f, null,
                MatBank.MakeTiles(GameUtil.Hex("7F7A72"), GameUtil.Hex("4B4741"), 803), new Vector2(3.2f, 8f));
            cmStone = MatBank.Lit("v4_stone", Color.white, 0.25f, 0f, null, MatBank.MakeNoise(GameUtil.Hex("A69C8E"), 0.08f, 804), new Vector2(3f, 3f));
            cmStoneDark = MatBank.Lit("v4_stone_dark", GameUtil.Hex("5D5954"), 0.22f, 0.05f, null, MatBank.MakeNoise(Color.white, 0.1f, 805), new Vector2(3f, 3f));
            cmBrick = MatBank.Lit("v4_brick", Color.white, 0.12f, 0f, null, MatBank.MakeTiles(GameUtil.Hex("9C5844"), GameUtil.Hex("5D3B30"), 806), new Vector2(18f, 1f));
            cmFacade = MatBank.Lit("v4_facade", Color.white, 0.12f, 0f, null, MatBank.MakeNoise(GameUtil.Hex("E3D5BB"), 0.05f, 807), new Vector2(5f, 2f));
            cmRoof = MatBank.Lit("v4_roof", Color.white, 0.28f, 0.05f, null, MatBank.MakeTiles(GameUtil.Hex("3A4653"), GameUtil.Hex("1D242D"), 808), new Vector2(6f, 4f));
            cmCeilingLight = MatBank.Lit("v4_ceiling", Color.white, 0.05f, 0f, null, MatBank.MakeNoise(GameUtil.Hex("D6D0C4"), 0.04f, 809), new Vector2(4f, 4f));
            cmWoodWarm = MatBank.Lit("v4_wood_warm", Color.white, 0.28f, 0f, null, MatBank.MakePlanks(GameUtil.Hex("8A5B38"), GameUtil.Hex("4C2F1C"), 810), new Vector2(1f, 1f));
            cmWoodLight = MatBank.Lit("v4_wood_light", Color.white, 0.24f, 0f, null, MatBank.MakePlanks(GameUtil.Hex("B98A5A"), GameUtil.Hex("6F4C2F"), 811), new Vector2(1f, 1f));
        cmWoodDark = MatBank.Lit("v4_wood_dark", Color.white, 0.26f, 0f, null, MatBank.MakePlanks(GameUtil.Hex("6B4226"), GameUtil.Hex("2E1D12"), 812), new Vector2(1f, 1f));
            cmSteel = MatBank.Lit("v4_steel", GameUtil.Hex("A8B0BA"), 0.6f, 0.7f);
            cmSteelBlue = MatBank.Lit("v4_steel_blue", GameUtil.Hex("3E5A72"), 0.45f, 0.45f);
            cmIron = MatBank.Lit("v4_iron", GameUtil.Hex("2B303A"), 0.35f, 0.55f);
            cmRubber = MatBank.Lit("v4_rubber", GameUtil.Hex("16181D"), 0.2f, 0f);
            cmWhitePaint = MatBank.Lit("v4_white_paint", GameUtil.Hex("F0ECE2"), 0.3f, 0.05f);
            cmRedTrack = MatBank.Lit("v4_track", Color.white, 0.14f, 0f, null, MatBank.MakeNoise(GameUtil.Hex("A84B3A"), 0.07f, 812), new Vector2(6f, 3f));
            cmLineWhite = MatBank.Lit("v4_line", GameUtil.Hex("EFE8DC"), 0.1f, 0f);
            cmWater = MatBank.Lit("v4_water", GameUtil.Hex("4E9DB5"), 0.85f, 0.1f, GameUtil.Hex("2E7E95") * 0.6f);
            cmWarmGlow = MatBank.Glow("v4_warm_glow", GameUtil.Hex("FFD9A0"));
            cmCoolGlow = MatBank.Glow("v4_cool_glow", GameUtil.Hex("9CCBFF"));
            cmYellow = MatBank.Lit("v4_yellow", GameUtil.Hex("D6A744"), 0.35f, 0.05f);
            cmSoil = MatBank.Lit("v4_soil", GameUtil.Hex("3E2E22"), 0.05f, 0f, null, MatBank.MakeNoise(Color.white, 0.12f, 813), new Vector2(2f, 2f));
            cmHedge = MatBank.Lit("v4_hedge", GameUtil.Hex("35543A"), 0.05f, 0f, null, MatBank.MakeNoise(Color.white, 0.2f, 814), new Vector2(5f, 2f));
            cmWinFrame = MatBank.Lit("v4_win_frame", GameUtil.Hex("E8DEC9"), 0.28f, 0.05f);
            cmWinWarm = MatBank.NewGlow(GameUtil.Hex("F2B56D", 0.72f), false, "v4_win_warm");
            cmWinBlue = MatBank.NewGlow(GameUtil.Hex("7FA9DE", 0.68f), false, "v4_win_blue");
            cmWinCool = MatBank.NewGlow(GameUtil.Hex("B5DCFF", 0.75f), false, "v4_win_cool");
        }

        private static Material WinMat(int zone)
        {
            if (zone == 9) return cmWinCool;
            return zone % 3 == 0 ? cmWinBlue : cmWinWarm;
        }

        /// <summary>把某一批刚建好的顶层物件整体平移（用于把食堂/停车棚/操场挪到 v5 新址，几何内部坐标保持一致）。</summary>
        private static void ShiftChildren(Transform parent, int startIndex, Vector3 delta)
        {
            for (int i = startIndex; i < parent.childCount; i++)
            {
                Transform c = parent.GetChild(i);
                c.position = c.position + delta;
            }
        }

        // ============================================================
        // 地面与围墙
        // ============================================================
        private static void BuildCampusGroundAndFence()
        {
            // 草地基底（顶面 y=0），v5 校园扩大：西至食堂，东至操场
            BoxAt(campusRoot, "CampusGround", new Vector3(-4f, -0.25f, 0f), new Vector3(240f, 0.5f, 110f), cmGrass);
            // 外围低矮砖墙，南侧在校门处留缺口
            BoxAt(campusRoot, "FenceSouthL", new Vector3(-68.45f, 0.8f, -52.2f), new Vector3(110.9f, 1.6f, 0.5f), cmBrick);
            BoxAt(campusRoot, "FenceSouthR", new Vector3(56.4f, 0.8f, -52.2f), new Vector3(119.6f, 1.6f, 0.5f), cmBrick);
            BoxAt(campusRoot, "FenceWest", new Vector3(-123.65f, 0.8f, 0f), new Vector3(0.5f, 1.6f, 104.9f), cmBrick);
            BoxAt(campusRoot, "FenceEast", new Vector3(116.05f, 0.8f, 0f), new Vector3(0.5f, 1.6f, 104.9f), cmBrick);
            BoxAt(campusRoot, "FenceNorth", new Vector3(-3.8f, 0.8f, 52.2f), new Vector3(240.1f, 1.6f, 0.5f), cmBrick);
            // 墙帽
            BoxAt(campusRoot, "FenceCapW", new Vector3(-123.65f, 1.68f, 0f), new Vector3(0.7f, 0.12f, 105f), cmStone, null, false);
            BoxAt(campusRoot, "FenceCapE", new Vector3(116.05f, 1.68f, 0f), new Vector3(0.7f, 0.12f, 105f), cmStone, null, false);
            BoxAt(campusRoot, "FenceCapN", new Vector3(-3.8f, 1.68f, 52.2f), new Vector3(240.2f, 0.12f, 0.7f), cmStone, null, false);

            // 草地上的深色斑块与花圃
            for (int i = 0; i < 22; i++)
            {
                float x = -112f + (i * 53f) % 214f;
                float z = ((i * 29f) % 92f) - 44f;
                if (x > -74f && x < 74f && z > -34f && z < 36f) continue; // 建筑群与广场内部不铺
                Prim(PrimitiveType.Cylinder, "GrassPatch", campusRoot, new Vector3(x, 0.012f, z), new Vector3(4.5f + (i % 3), 0.01f, 3.2f + (i % 2)), cmGrassDark, Quaternion.Euler(0f, i * 23f, 0f), false);
            }
        }

        // ============================================================
        // 广场与道路
        // ============================================================
        private static void BuildCampusPaths()
        {
            // 中央广场（四栋楼围合出的校园核心）
            BoxAt(campusRoot, "CentralPlaza", new Vector3(0f, 0.02f, 2.5f), new Vector3(144f, 0.06f, 26f), cmPlaza);
            // 广场边框
            BoxAt(campusRoot, "PlazaEdgeS", new Vector3(0f, 0.065f, -10.35f), new Vector3(144f, 0.03f, 0.35f), cmStoneDark, null, false);
            BoxAt(campusRoot, "PlazaEdgeN", new Vector3(0f, 0.065f, 15.35f), new Vector3(144f, 0.03f, 0.35f), cmStoneDark, null, false);
            BoxAt(campusRoot, "PlazaEdgeW", new Vector3(-71.85f, 0.065f, 2.5f), new Vector3(0.35f, 0.03f, 26f), cmStoneDark, null, false);
            BoxAt(campusRoot, "PlazaEdgeE", new Vector3(71.85f, 0.065f, 2.5f), new Vector3(0.35f, 0.03f, 26f), cmStoneDark, null, false);

            // 校门到广场的主干道
            BoxAt(campusRoot, "MainWalk", new Vector3(-8f, 0.02f, -26f), new Vector3(7.2f, 0.06f, 32f), cmPath);
            BoxAt(campusRoot, "MainWalkEdgeL", new Vector3(-11.75f, 0.062f, -26f), new Vector3(0.28f, 0.03f, 32f), cmStoneDark, null, false);
            BoxAt(campusRoot, "MainWalkEdgeR", new Vector3(-4.25f, 0.062f, -26f), new Vector3(0.28f, 0.03f, 32f), cmStoneDark, null, false);

            // 每间教室门前的小路（在共享门廊下，通向广场）
            for (int z = 0; z < 10; z++)
            {
                float cx = ZoneCenterX(z);
                float dz = ZoneDoorZ(z);
                int side = ZoneSide(z);
                float zc = dz - side * 1.45f;
                BoxAt(campusRoot, "DoorPath_" + z, new Vector3(cx, 0.022f, zc), new Vector3(3.4f, 0.044f, 3.2f), cmPath);
            }
            // 楼与楼之间的侧路（家长接送/消防通道的感觉）
            BoxAt(campusRoot, "SideWalkWest", new Vector3(-74.5f, 0.022f, -3f), new Vector3(3.4f, 0.05f, 30f), cmPath);
            BoxAt(campusRoot, "SideWalkEast", new Vector3(70.5f, 0.022f, -3f), new Vector3(3.4f, 0.05f, 30f), cmPath);
            // 广场到食堂的连廊步道
            BoxAt(campusRoot, "CafeteriaWalk", new Vector3(-81.5f, 0.025f, 2.5f), new Vector3(19.4f, 0.05f, 4.6f), cmPath);
            // 主干道到停车棚
            BoxAt(campusRoot, "BikeShedWalk", new Vector3(-17f, 0.025f, -31.6f), new Vector3(22f, 0.05f, 3.8f), cmPath);
            BoxAt(campusRoot, "BikeShedWalk2", new Vector3(-29f, 0.025f, -34.4f), new Vector3(3.6f, 0.05f, 5.4f), cmPath);
            // 广场东侧到操场
            BoxAt(campusRoot, "FieldGateWalk", new Vector3(73f, 0.025f, -2f), new Vector3(6f, 0.05f, 4.6f), cmPath);

            // 路缘小石墩
            for (int i = 0; i < 6; i++)
            {
                CylAt(campusRoot, "WalkBollard", new Vector3(-11.4f, 0.28f, -39f + i * 5.2f), 0.26f, 0.5f, cmStoneDark, null, true);
                CylAt(campusRoot, "WalkBollardR", new Vector3(-4.6f, 0.28f, -39f + i * 5.2f), 0.26f, 0.5f, cmStoneDark, null, true);
            }
        }

        // ============================================================
        // 校门与 ExitGate
        // ============================================================
        private static void BuildMainGate()
        {
            Transform root = campusRoot;
            // 门柱与门楣
            BoxAt(root, "GatePillarL", new Vector3(-12.6f, 2.2f, -43.2f), new Vector3(1.25f, 4.4f, 1.5f), cmStone);
            BoxAt(root, "GatePillarR", new Vector3(-3.4f, 2.2f, -43.2f), new Vector3(1.25f, 4.4f, 1.5f), cmStone);
            BoxAt(root, "GatePillarCapL", new Vector3(-12.6f, 4.5f, -43.2f), new Vector3(1.55f, 0.22f, 1.8f), cmStoneDark, null, false);
            BoxAt(root, "GatePillarCapR", new Vector3(-3.4f, 4.5f, -43.2f), new Vector3(1.55f, 0.22f, 1.8f), cmStoneDark, null, false);
            BoxAt(root, "GateArch", new Vector3(-8f, 4.34f, -43.2f), new Vector3(11.2f, 0.72f, 1.5f), cmFacade, null, true);
            BoxAt(root, "GateArchTrim", new Vector3(-8f, 4.74f, -43.2f), new Vector3(11.8f, 0.14f, 1.8f), cmStoneDark, null, false);
            MakeText3D("GateArchText", root, "青 藤 高 级 中 学", new Vector3(-8f, 4.34f, -42.36f), Quaternion.Euler(0f, 180f, 0f), 72f, 0.036f, GameUtil.Hex("F2E6C8"));

            // 铁栅门：两扇，各 2.55 宽
            for (int p = 0; p < 2; p++)
            {
                float x0 = p == 0 ? -10.85f : -7.6f;
                float centerX = x0 + 1.275f;
                BoxAt(root, "GateRailTop", new Vector3(centerX, 3.0f, -42.9f), new Vector3(2.6f, 0.1f, 0.1f), cmIron, null, false);
                BoxAt(root, "GateRailBottom", new Vector3(centerX, 0.28f, -42.9f), new Vector3(2.6f, 0.1f, 0.1f), cmIron, null, false);
                for (int b = 0; b < 9; b++)
                {
                    float bx = x0 + 0.15f + b * 0.3f;
                    BoxAt(root, "GateBar", new Vector3(bx, 1.68f, -42.9f), new Vector3(0.055f, 2.72f, 0.055f), cmIron, null, false);
                }
                var panelCol = BoxAt(root, "GatePanelCol", new Vector3(centerX, 1.65f, -42.9f), new Vector3(2.55f, 2.9f, 0.14f), cmIron, null, true);
                panelCol.GetComponent<Renderer>().enabled = false;
            }

            // 校门上方灯牌
            BoxAt(root, "ExitBoard", new Vector3(-8f, 3.55f, -42.32f), new Vector3(4.2f, 0.62f, 0.1f), cmIron, null, false);
            MakeText3D("ExitBoardText", root, "E X I T  · 校 门", new Vector3(-8f, 3.55f, -42.25f), Quaternion.Euler(0f, 180f, 0f), 60f, 0.033f, GameUtil.Hex("9FF5CE"));
            LightAt(root, "GateGlow", new Vector3(-8f, 3.3f, -41.2f), GameUtil.Hex("8FE3C0"), 1.25f, 9f, false, false);

            // 门卫室
            BoxAt(root, "GateHouse", new Vector3(-18.2f, 1.55f, -40.9f), new Vector3(3.4f, 3.1f, 3.0f), cmFacade);
            BoxAt(root, "GateHouseRoof", new Vector3(-18.2f, 3.28f, -40.9f), new Vector3(4.0f, 0.24f, 3.6f), cmRoof, null, false);
            CampusWindowX(root, -16.45f, 2.0f, -40.9f, 1.5f, 1.1f, cmWinWarm);
            CampusWindowX(root, -19.96f, 2.0f, -40.9f, 1.5f, 1.1f, cmWinCool);
            MakeText3D("GateHouseSign", root, "门卫室", new Vector3(-18.2f, 2.7f, -39.34f), Quaternion.Euler(0f, 180f, 0f), 44f, 0.03f, GameUtil.Hex("3B2B20"));

            // 互动区（校门内侧）
            var trig = new GameObject("ExitGateTrigger");
            trig.transform.SetParent(root, false);
            trig.transform.position = new Vector3(-8f, 1.45f, -41.4f);
            var col = trig.AddComponent<BoxCollider>();
            col.size = new Vector3(4.9f, 2.7f, 1.0f);
            col.isTrigger = false;
            trig.AddComponent<ExitGate>();

            // 校门外侧的路与暗色树影
            BoxAt(root, "OuterRoad", new Vector3(-8f, 0.02f, -46.5f), new Vector3(12f, 0.06f, 6.2f), cmPath, null, false);
        }

        // ============================================================
        // 广场喷泉、绿化和长椅
        // ============================================================
        private static void BuildPlazaFountain()
        {
            float x = 0f, z = 2.5f;
            CylAt(campusRoot, "PlazaCircle", new Vector3(x, 0.07f, z), 10.5f, 0.04f, cmStoneDark, null, false);
            CylAt(campusRoot, "FountainBasin", new Vector3(x, 0.33f, z), 5.6f, 0.62f, cmStone, null, true);
            CylAt(campusRoot, "FountainBasinRim", new Vector3(x, 0.66f, z), 5.9f, 0.12f, cmStoneDark, null, false);
            CylAt(campusRoot, "FountainWater", new Vector3(x, 0.61f, z), 5.15f, 0.05f, cmWater, null, false);
            CylAt(campusRoot, "FountainColumn", new Vector3(x, 1.25f, z), 0.9f, 1.5f, cmStone, null, true);
            CylAt(campusRoot, "FountainBowl", new Vector3(x, 2.02f, z), 2.6f, 0.18f, cmStone, null, false);
            CylAt(campusRoot, "FountainBowlWater", new Vector3(x, 2.1f, z), 2.25f, 0.04f, cmWater, null, false);
            CylAt(campusRoot, "FountainJet", new Vector3(x, 2.55f, z), 0.16f, 0.9f, cmWater, null, false);
            SphereAt(campusRoot, "FountainOrb", new Vector3(x, 3.08f, z), 0.32f, cmCoolGlow, false);
            LightAt(campusRoot, "FountainLight", new Vector3(x, 2.65f, z), GameUtil.Hex("7FC8FF"), 1.15f, 8.5f, false, false);
            int petals = 8;
            for (int i = 0; i < petals; i++)
            {
                float a = i * Mathf.PI * 2f / petals;
                Vector3 p = new Vector3(x + Mathf.Sin(a) * 0.55f, 2.36f, z + Mathf.Cos(a) * 0.55f);
                CylAt(campusRoot, "FountainPetal", p, 0.13f, 0.55f, cmWater, Quaternion.Euler(Mathf.Cos(a) * 35f, 0f, Mathf.Sin(a) * 35f), false);
            }
        }

        private static void LampPost(float x, float z, float height = 3.25f, float intensity = 1.15f, float range = 9f)
        {
            CylAt(campusRoot, "LampPole", new Vector3(x, height * 0.5f, z), 0.13f, height, cmIron, null, true);
            CylAt(campusRoot, "LampBase", new Vector3(x, 0.22f, z), 0.42f, 0.44f, cmStoneDark, null, true);
            BoxAt(campusRoot, "LampArm", new Vector3(x, height - 0.05f, z), new Vector3(0.5f, 0.08f, 0.5f), cmIron, null, false);
            SphereAt(campusRoot, "LampGlobe", new Vector3(x, height - 0.22f, z), 0.4f, cmWarmGlow, false);
            LightAt(campusRoot, "LampLight", new Vector3(x, height - 0.3f, z), GameUtil.Hex("FFD7A0"), intensity, range, false, false);
        }

        private static void ParkBench(float x, float z, float rotY)
        {
            var t = new GameObject("ParkBench").transform;
            t.SetParent(campusRoot, false);
            t.position = new Vector3(x, 0.03f, z);
            t.rotation = Quaternion.Euler(0f, rotY, 0f);
            LocalBox(t, "SeatA", new Vector3(0f, 0.45f, 0f), new Vector3(1.9f, 0.1f, 0.5f), cmWoodWarm, true);
            LocalBox(t, "Back", new Vector3(0f, 0.82f, -0.24f), new Vector3(1.9f, 0.5f, 0.08f), cmWoodWarm, false);
            LocalBox(t, "LegL", new Vector3(-0.78f, 0.23f, 0f), new Vector3(0.1f, 0.46f, 0.46f), cmIron, false);
            LocalBox(t, "LegR", new Vector3(0.78f, 0.23f, 0f), new Vector3(0.1f, 0.46f, 0.46f), cmIron, false);
        }

        private static void BuildCampusTreesAndBenches()
        {
            // 广场南缘树（避开每间教室的门廊与主路）
            Plant(campusRoot, new Vector3(-66.0f, 0.03f, -5.4f), 1.05f);
            Plant(campusRoot, new Vector3(-38.0f, 0.03f, -5.6f), 0.95f);
            Plant(campusRoot, new Vector3(10.5f, 0.03f, -5.5f), 1.0f);
            Plant(campusRoot, new Vector3(32.0f, 0.03f, -5.8f), 0.9f);
            Plant(campusRoot, new Vector3(65.0f, 0.03f, -5.4f), 0.95f);
            // 广场北缘树
            Plant(campusRoot, new Vector3(-66.0f, 0.03f, 11.0f), 1.0f);
            Plant(campusRoot, new Vector3(-42.0f, 0.03f, 11.4f), 0.95f);
            Plant(campusRoot, new Vector3(-4.0f, 0.03f, 11.4f), 0.9f);
            Plant(campusRoot, new Vector3(22.0f, 0.03f, 11.2f), 0.9f);
            Plant(campusRoot, new Vector3(67.5f, 0.03f, 11.0f), 1.0f);
            // 校园边缘
            Plant(campusRoot, new Vector3(-118.0f, 0.03f, 20.0f), 1.1f);
            Plant(campusRoot, new Vector3(-118.0f, 0.03f, -24.0f), 1.0f);
            Plant(campusRoot, new Vector3(110.0f, 0.03f, 30.0f), 1.05f);
            Plant(campusRoot, new Vector3(110.0f, 0.03f, -32.0f), 1.0f);
            Plant(campusRoot, new Vector3(78.0f, 0.03f, 44.0f), 1.0f);
            Plant(campusRoot, new Vector3(-88.0f, 0.03f, 43.0f), 1.0f);
            Plant(campusRoot, new Vector3(8.0f, 0.03f, 44.0f), 0.95f);
            // 花坛
            BoxAt(campusRoot, "FlowerBedA", new Vector3(-22f, 0.12f, -8.7f), new Vector3(7f, 0.24f, 1.3f), cmSoil, null, true);
            BoxAt(campusRoot, "FlowerBedB", new Vector3(14f, 0.12f, 13.0f), new Vector3(6f, 0.24f, 1.3f), cmSoil, null, true);
            BoxAt(campusRoot, "FlowerBedC", new Vector3(-40f, 0.12f, 13.0f), new Vector3(6f, 0.24f, 1.3f), cmSoil, null, true);
            Color[] petals = { GameUtil.Hex("E56B6F"), GameUtil.Hex("F2C14E"), GameUtil.Hex("E8A0BF"), GameUtil.Hex("F4EDE4") };
            for (int b = 0; b < 3; b++)
            {
                Vector3 c = b == 0 ? new Vector3(-22f, 0.3f, -8.7f) : b == 1 ? new Vector3(14f, 0.3f, 13.0f) : new Vector3(-40f, 0.3f, 13.0f);
                for (int i = 0; i < 9; i++)
                {
                    float ox = -2.7f + i * 0.66f;
                    Prim(PrimitiveType.Sphere, "Flower", campusRoot, c + new Vector3(ox, 0.05f, (i % 2 == 0 ? 0.22f : -0.2f)),
                        new Vector3(0.22f, 0.22f, 0.22f), MatBank.NewLit(petals[i % petals.Length], 0.2f, 0f, petals[i % petals.Length] * 0.25f, null, null, "v4_flower_" + (b * 9 + i)), null, false);
                }
            }
            // 长椅
            ParkBench(-16f, -4.8f, 0f);
            ParkBench(9f, -4.8f, 0f);
            ParkBench(-16f, 9.6f, 180f);
            ParkBench(9f, 9.6f, 180f);
            ParkBench(66.5f, 8.0f, -90f);
            // 路灯：主路、广场四角、食堂与操场步道、停车棚
            LampPost(-11.3f, -39f, 3.25f, 1.1f, 8.5f);
            LampPost(-4.7f, -39f, 3.25f, 1.1f, 8.5f);
            LampPost(-11.3f, -27f, 3.25f, 1.05f, 8.5f);
            LampPost(-4.7f, -27f, 3.25f, 1.05f, 8.5f);
            LampPost(-11.3f, -15f, 3.25f, 1.05f, 8.5f);
            LampPost(-4.7f, -15f, 3.25f, 1.05f, 8.5f);
            LampPost(-68.5f, -8.2f, 3.25f, 1.1f, 10f);
            LampPost(68.5f, -8.2f, 3.25f, 1.1f, 10f);
            LampPost(-68.5f, 13.2f, 3.25f, 1.1f, 10f);
            LampPost(24.0f, 13.2f, 3.25f, 1.05f, 9f);
            LampPost(68.5f, 13.2f, 3.25f, 1.1f, 10f);
            LampPost(-75f, 5.8f, 3.0f, 1.0f, 8f);
            LampPost(-87f, 6.0f, 3.0f, 1.0f, 8f);
            LampPost(70f, -7.0f, 3.25f, 1.05f, 9f);
            LampPost(70f, 3.6f, 3.25f, 1.05f, 9f);
            LampPost(-29f, -33.0f, 2.9f, 1.0f, 8f);
        }

        // ============================================================
        // 食堂
        // ============================================================
        private static void BuildCafeteria()
        {
            Transform root = campusRoot;
            int mark = campusRoot.childCount;
            // v5：先按原局部坐标搭好，最后整体平移到校园西侧（x -100, z 3）
            float cx = -61f, cz = 3f;
            var tileMat = MatBank.Lit("v4_cafe_floor", Color.white, 0.3f, 0f, null,
                MatBank.MakeTiles(GameUtil.Hex("C9B79F"), GameUtil.Hex("5E5044"), 820), new Vector2(8f, 6f));
            var wallMat = MatBank.Lit("v4_cafe_wall", Color.white, 0.12f, 0f, null,
                MatBank.MakeNoise(GameUtil.Hex("E7D8BF"), 0.06f, 821), new Vector2(6f, 2f));

            BoxAt(root, "CafeteriaFloor", new Vector3(cx, -0.07f, cz), new Vector3(18.2f, 0.2f, 14.2f), tileMat);
            BoxAt(root, "CafeteriaCeiling", new Vector3(cx, 4.3f, cz), new Vector3(18.2f, 0.2f, 14.2f), cmCeilingLight);
            BoxAt(root, "CafeteriaRoof", new Vector3(cx, 4.56f, cz), new Vector3(20.0f, 0.3f, 16.0f), cmRoof, null, false);
            BoxAt(root, "CafeteriaWest", new Vector3(-70f, 2.1f, cz), new Vector3(0.4f, 4.2f, 14.2f), wallMat);
            BoxAt(root, "CafeteriaNorth", new Vector3(cx, 2.1f, 10f), new Vector3(18.2f, 4.2f, 0.4f), wallMat);
            BoxAt(root, "CafeteriaSouth", new Vector3(cx, 2.1f, -4f), new Vector3(18.2f, 4.2f, 0.4f), wallMat);
            // 东墙，门洞 z 1.5..4.5，门高 2.95
            BoxAt(root, "CafeteriaEastA", new Vector3(-52f, 2.1f, -1.25f), new Vector3(0.4f, 4.2f, 5.5f), wallMat);
            BoxAt(root, "CafeteriaEastB", new Vector3(-52f, 2.1f, 7.25f), new Vector3(0.4f, 4.2f, 5.5f), wallMat);
            BoxAt(root, "CafeteriaEastTop", new Vector3(-52f, 3.58f, 3f), new Vector3(0.4f, 1.25f, 3.0f), wallMat);
            // 外墙腰线
            BoxAt(root, "CafeteriaBelt", new Vector3(-61f, 4.16f, 3f), new Vector3(18.7f, 0.14f, 14.7f), cmStoneDark, null, false);
            // 窗户
            CampusWindowX(root, -51.78f, 2.25f, -1.4f, 2.0f, 1.3f, cmWinWarm);
            CampusWindowX(root, -51.78f, 2.25f, 7.4f, 2.0f, 1.3f, cmWinWarm);
            CampusWindowZ(root, -58.5f, 2.3f, 10.02f, 2.2f, 1.3f, cmWinWarm);
            CampusWindowZ(root, -63.5f, 2.3f, 10.02f, 2.2f, 1.3f, cmWinBlue);
            // 入口雨棚与招牌
            BoxAt(root, "CafeAwning", new Vector3(-50.8f, 3.05f, 3f), new Vector3(1.8f, 0.1f, 4.2f), cmRedTrack, Quaternion.Euler(0f, 0f, 12f), false);
            BoxAt(root, "CafeSignBoard", new Vector3(-51.76f, 3.5f, 3f), new Vector3(0.12f, 0.62f, 3.6f), cmIron, null, false);
            MakeText3D("CafeSign", root, "食  堂  ·  CANTEEN", new Vector3(-51.68f, 3.5f, 3f), Quaternion.Euler(0f, -90f, 0f), 52f, 0.03f, GameUtil.Hex("FFE2A8"));

            // 打饭窗口/柜台（西侧）
            BoxAt(root, "CafeCounter", new Vector3(-67.25f, 0.52f, 3f), new Vector3(1.0f, 1.04f, 11.2f), cmWoodWarm);
            BoxAt(root, "CafeCounterTop", new Vector3(-66.95f, 1.08f, 3f), new Vector3(1.35f, 0.08f, 11.4f), cmSteel, null, false);
            BoxAt(root, "CafeKitchenShelf", new Vector3(-69.6f, 2.2f, 3f), new Vector3(0.45f, 0.08f, 9.5f), cmSteel, null, false);
            for (int i = 0; i < 5; i++)
            {
                CylAt(root, "CafePot", new Vector3(-69.1f, 0.35f, -1.0f + i * 2.0f), 0.55f, 0.55f, cmSteel, null, false);
                BoxAt(root, "CafeBowlStack", new Vector3(-68.9f, 1.22f, -1.6f + i * 2.0f), new Vector3(0.3f, 0.18f, 0.3f), cmWhitePaint, null, false);
            }
            // 柜台后的菜单板
            BoxAt(root, "CafeMenuBoard", new Vector3(-66.55f, 3.25f, 1.7f), new Vector3(0.12f, 1.05f, 6.3f), cmIron, null, false);
            MakeText3D("CafeMenuText", root, "今日菜单  ·  番茄炒蛋   糖醋排骨   紫菜蛋花汤", new Vector3(-66.47f, 3.25f, 1.7f), Quaternion.Euler(0f, -90f, 0f), 40f, 0.021f, GameUtil.Hex("F4E7C8"));

            // 餐桌和长凳
            for (int r = 0; r < 3; r++)
            {
                float tz = -1.6f + r * 4.3f;
                BoxAt(root, "CafeTableTop", new Vector3(-60f, 0.8f, tz), new Vector3(7.6f, 0.1f, 1.0f), cmWoodLight);
                BoxAt(root, "CafeTableLegA", new Vector3(-63.2f, 0.4f, tz), new Vector3(0.14f, 0.8f, 0.8f), cmIron, null, false);
                BoxAt(root, "CafeTableLegB", new Vector3(-56.8f, 0.4f, tz), new Vector3(0.14f, 0.8f, 0.8f), cmIron, null, false);
                BoxAt(root, "CafeBenchA", new Vector3(-60f, 0.45f, tz - 0.85f), new Vector3(7.2f, 0.09f, 0.42f), cmWoodWarm);
                BoxAt(root, "CafeBenchB", new Vector3(-60f, 0.45f, tz + 0.85f), new Vector3(7.2f, 0.09f, 0.42f), cmWoodWarm);
                BoxAt(root, "CafeBenchLegA1", new Vector3(-63.1f, 0.22f, tz - 0.85f), new Vector3(0.12f, 0.45f, 0.36f), cmIron, null, false);
                BoxAt(root, "CafeBenchLegA2", new Vector3(-56.9f, 0.22f, tz - 0.85f), new Vector3(0.12f, 0.45f, 0.36f), cmIron, null, false);
                BoxAt(root, "CafeBenchLegB1", new Vector3(-63.1f, 0.22f, tz + 0.85f), new Vector3(0.12f, 0.45f, 0.36f), cmIron, null, false);
                BoxAt(root, "CafeBenchLegB2", new Vector3(-56.9f, 0.22f, tz + 0.85f), new Vector3(0.12f, 0.45f, 0.36f), cmIron, null, false);
                // 餐盘
                for (int d = 0; d < 4; d++)
                {
                    float dx = -62.4f + d * 1.6f;
                    CylAt(root, "CafePlate", new Vector3(dx, 0.87f, tz + (d % 2 == 0 ? 0.12f : -0.14f)), 0.42f, 0.04f, cmWhitePaint, null, false);
                    Prim(PrimitiveType.Sphere, "CafeFood", root, new Vector3(dx, 0.93f, tz + (d % 2 == 0 ? 0.12f : -0.14f)), new Vector3(0.24f, 0.1f, 0.24f),
                        MatBank.Lit("v4_food_" + d, GameUtil.Hex(d % 2 == 0 ? "D98548" : "7DA85C"), 0.3f, 0f), null, false);
                    CylAt(root, "CafeCup", new Vector3(dx + 0.24f, 0.94f, tz - 0.2f), 0.13f, 0.13f, cmSteel, null, false);
                }
            }

            // 吊灯
            for (int i = 0; i < 4; i++)
            {
                Vector3 p = new Vector3(-60f, 3.35f, -1.6f + i * 3.1f);
                CylAt(root, "CafePendantRod", p + new Vector3(0f, 0.55f, 0f), 0.04f, 1.1f, cmIron, null, false);
                CylAt(root, "CafePendantShade", p, 0.72f, 0.32f, cmYellow, null, false);
                SphereAt(root, "CafePendantBulb", p + new Vector3(0f, -0.14f, 0f), 0.24f, cmWarmGlow, false);
                LightAt(root, "CafePendantLight", p + new Vector3(0f, -0.25f, 0f), GameUtil.Hex("FFD9A6"), 1.35f, 8.5f, false, i == 1, 0.08f);
            }
            // 入口内侧筒灯
            LightAt(root, "CafeEntryLight", new Vector3(-54.2f, 3.6f, 3f), GameUtil.Hex("FFE6C2"), 0.9f, 7f, false, false);
            BoxAt(root, "CafeEntryDownlight", new Vector3(-54.2f, 4.16f, 3f), new Vector3(0.6f, 0.05f, 0.6f), cmWarmGlow, null, false);

            // 打饭窗口旁的挂钩与【停车棚钥匙】——必需品
            var keyRoot = new GameObject("CafeteriaKeyHook");
            keyRoot.transform.SetParent(root, false);
            keyRoot.transform.position = new Vector3(-65.6f, 0f, 6.4f);
            var col = keyRoot.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 1.1f, 0f);
            col.size = new Vector3(1.3f, 1.7f, 1.2f);
            var pick = keyRoot.AddComponent<CampusPickup>();
            pick.item = "停车棚钥匙";
            pick.label = "挂钩上的钥匙";
            BoxAt(keyRoot.transform, "HookBoard", new Vector3(0f, 1.55f, -0.25f), new Vector3(0.7f, 0.9f, 0.1f), cmWoodLight, null, false);
            BoxAt(keyRoot.transform, "KeyRing", new Vector3(0f, 1.42f, 0.02f), new Vector3(0.12f, 0.12f, 0.04f), cmSteel, null, false);
            BoxAt(keyRoot.transform, "KeyShaft", new Vector3(0.03f, 1.20f, 0.04f), new Vector3(0.07f, 0.42f, 0.05f), cmYellow, null, false);
            BoxAt(keyRoot.transform, "KeyTag", new Vector3(0.08f, 1.02f, 0.05f), new Vector3(0.24f, 0.16f, 0.04f), cmWhitePaint, null, false);
            MakeText3D("KeyTagText", keyRoot.transform, "停车棚", new Vector3(0.08f, 1.02f, 0.085f), Quaternion.identity, 26f, 0.012f, GameUtil.Hex("3B2B20"));
            LightAt(root, "CafeKeyGlow", new Vector3(-65.4f, 1.9f, 6.4f), GameUtil.Hex("FFE1A0"), 0.5f, 3f, false, false);
            MakeText3D("CafeHint", root, "打饭窗口 · 钥匙挂钩", new Vector3(-65.8f, 2.3f, 6.4f), Quaternion.Euler(0f, -90f, 0f), 30f, 0.015f, GameUtil.Hex("F2E5C8"));
            ShiftChildren(campusRoot, mark, new Vector3(-39f, 0f, 0f));
        }

        // ============================================================
        // 停车棚
        // ============================================================
        private static void BuildBikeShed()
        {
            Transform root = campusRoot;
            int mark = campusRoot.childCount;
            float cx = -28f, cz = -38f;
            BoxAt(root, "BikeShedSlab", new Vector3(cx, 0.02f, cz), new Vector3(17.4f, 0.05f, 7.6f), cmStoneDark);
            BoxAt(root, "BikeShedRoof", new Vector3(cx, 2.98f, cz), new Vector3(17.6f, 0.16f, 8.4f), cmSteelBlue, null, true);
            BoxAt(root, "BikeShedFascia", new Vector3(cx, 2.86f, -33.95f), new Vector3(17.6f, 0.24f, 0.14f), cmYellow, null, false);
            BoxAt(root, "BikeShedBackWall", new Vector3(cx, 0.45f, -41.55f), new Vector3(17.4f, 0.9f, 0.24f), cmStone);
            BoxAt(root, "BikeShedBackRim", new Vector3(cx, 0.93f, -41.55f), new Vector3(17.6f, 0.1f, 0.34f), cmStoneDark, null, false);
            for (int ix = 0; ix < 3; ix++)
                for (int iz = 0; iz < 2; iz++)
                {
                    float px = -36.0f + ix * 8.0f;
                    float pz = iz == 0 ? -41.1f : -34.9f;
                    CylAt(root, "BikeShedPost", new Vector3(px, 1.45f, pz), 0.18f, 2.86f, cmSteelBlue, null, true);
                }
            MakeText3D("BikeShedSign", root, "停 车 棚  ·  BIKE PARKING", new Vector3(cx, 2.86f, -34.0f), Quaternion.Euler(0f, 180f, 0f), 46f, 0.026f, GameUtil.Hex("33270F"));
            // 车架横杆
            BoxAt(root, "BikeRackRail", new Vector3(-29f, 0.75f, -38.2f), new Vector3(11.0f, 0.09f, 0.09f), cmSteel, null, false);
            for (int i = 0; i < 5; i++) CylAt(root, "BikeRackPost", new Vector3(-34.0f + i * 2.4f, 0.38f, -38.2f), 0.08f, 0.76f, cmSteel, null, false);
            // 自行车
            float[] bx = { -33.4f, -30.9f, -28.4f, -25.6f, -23.0f };
            for (int i = 0; i < bx.Length; i++) BuildBike(root, new Vector3(bx[i], 0.05f, -38.3f), i % 2 == 0 ? 2f : -3f, i);

            // 吊灯与点光
            LampPost(-26f, -34.3f, 2.6f, 0.9f, 8f); // 棚外路灯
            SphereAt(root, "BikeShedBulbA", new Vector3(-31f, 2.62f, -38f), 0.26f, cmWarmGlow, false);
            SphereAt(root, "BikeShedBulbB", new Vector3(-24f, 2.62f, -38f), 0.26f, cmWarmGlow, false);
            LightAt(root, "BikeShedLightA", new Vector3(-31f, 2.45f, -38f), GameUtil.Hex("FFD89E"), 1.15f, 8.5f, false, false);
            LightAt(root, "BikeShedLightB", new Vector3(-24f, 2.45f, -38f), GameUtil.Hex("FFD89E"), 1.15f, 8.5f, false, false);
            BoxAt(root, "BikeShedLampRodA", new Vector3(-31f, 2.82f, -38f), new Vector3(0.045f, 0.2f, 0.045f), cmIron, null, false);
            BoxAt(root, "BikeShedLampRodB", new Vector3(-24f, 2.82f, -38f), new Vector3(0.045f, 0.2f, 0.045f), cmIron, null, false);

            // 上锁的工具柜：用【停车棚钥匙】打开后获得【天文台铜钥匙】
            var cab = new GameObject("ParkingToolCabinet");
            cab.transform.SetParent(root, false);
            cab.transform.position = new Vector3(-21.3f, 0f, -40.75f);
            var col = cab.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.95f, 0.2f);
            col.size = new Vector3(2.1f, 1.9f, 1.3f);
            var pick = cab.AddComponent<CampusPickup>();
            pick.item = "天文台铜钥匙";
            pick.needItem = "停车棚钥匙";
            pick.label = "停车棚工具柜";
            pick.lockedToast = "工具柜锁着：需要【停车棚钥匙】，它挂在食堂打饭窗口旁。";
            var steelMat = MatBank.Lit("v4_tool_cabinet", GameUtil.Hex("5B6770"), 0.45f, 0.5f);
            BoxAt(cab.transform, "CabinetBody", new Vector3(0f, 0.95f, 0f), new Vector3(1.75f, 1.9f, 0.55f), steelMat, null, true);
            BoxAt(cab.transform, "CabinetTop", new Vector3(0f, 1.93f, 0.1f), new Vector3(1.9f, 0.08f, 0.75f), cmIron, null, false);
            BoxAt(cab.transform, "CabinetShelf", new Vector3(0f, 1.15f, -0.05f), new Vector3(1.6f, 0.05f, 0.45f), cmIron, null, false);
            // 左门（可开）
            var hinge = new GameObject("CabinetDoorL").transform;
            hinge.SetParent(cab.transform, false);
            hinge.localPosition = new Vector3(-0.86f, 0.95f, 0.3f);
            var doorPanel = LocalBox(hinge, "DoorLPanel", new Vector3(0.43f, 0f, 0.02f), new Vector3(0.86f, 1.8f, 0.06f), steelMat, false);
            LocalBox(hinge, "DoorLHandle", new Vector3(0.74f, 0f, 0.07f), new Vector3(0.05f, 0.22f, 0.06f), cmSteel, false);
            // 右门（可开）
            var hingeR = new GameObject("CabinetDoorR").transform;
            hingeR.SetParent(cab.transform, false);
            hingeR.localPosition = new Vector3(0.86f, 0.95f, 0.3f);
            LocalBox(hingeR, "DoorRPanel", new Vector3(-0.43f, 0f, 0.02f), new Vector3(0.86f, 1.8f, 0.06f), steelMat, false);
            LocalBox(hingeR, "DoorRHandle", new Vector3(-0.74f, 0f, 0.07f), new Vector3(0.05f, 0.22f, 0.06f), cmSteel, false);
            // 柜内铜钥匙
            var keyVis = new GameObject("BronzeKeyVisual").transform;
            keyVis.SetParent(cab.transform, false);
            keyVis.localPosition = new Vector3(0f, 1.32f, 0.16f);
            BoxAt(keyVis, "BronzeKeyShaft", new Vector3(0f, 0f, 0f), new Vector3(0.05f, 0.42f, 0.05f), cmYellow, null, false);
            BoxAt(keyVis, "BronzeKeyHead", new Vector3(0f, 0.25f, 0f), new Vector3(0.22f, 0.2f, 0.05f), cmYellow, null, false);
            BoxAt(keyVis, "BronzeKeyTooth", new Vector3(0.08f, -0.16f, 0f), new Vector3(0.16f, 0.08f, 0.05f), cmYellow, null, false);
            pick.lid = hinge;
            pick.lidOpenEuler = new Vector3(0f, -108f, 0f);
            pick.hideOnPickup = new[] { hinge.gameObject, hingeR.gameObject };
            // 开门时柜内钥匙可见：初始隐藏
            keyVis.gameObject.SetActive(false);
            pick.showOnPickup = new[] { keyVis.gameObject };
            // 取消右门旋转（锁着打不开，拿到钥匙后整个柜门隐藏、露出钥匙）
            LightAt(root, "ToolCabinetGlow", new Vector3(-21f, 2.2f, -39.3f), GameUtil.Hex("FFE0A6"), 0.5f, 3.5f, false, false);
            MakeText3D("ToolCabinetLabel", root, "工具柜", new Vector3(-21.3f, 2.16f, -40.2f), Quaternion.Euler(0f, 180f, 0f), 34f, 0.02f, GameUtil.Hex("F2E6CC"));
            ShiftChildren(campusRoot, mark, new Vector3(-3f, 0f, 0f));
        }

        private static void BuildBike(Transform root, Vector3 basePos, float yaw, int index)
        {
            var b = new GameObject("Bicycle").transform;
            b.SetParent(root, false);
            b.position = basePos;
            b.rotation = Quaternion.Euler(0f, yaw, 0f);
            Material frameMat = MatBank.Lit("v4_bike_frame_" + (index % 3), index % 3 == 0 ? GameUtil.Hex("3F7C8C") : index % 3 == 1 ? GameUtil.Hex("A84A3C") : GameUtil.Hex("C9A227"), 0.35f, 0.45f);
            // 两个轮子（平面为 YZ）
            CylAt(b, "WheelF", new Vector3(0f, 0.36f, 0.56f), 0.66f, 0.055f, cmRubber, Quaternion.Euler(0f, 0f, 90f), false);
            CylAt(b, "WheelB", new Vector3(0f, 0.36f, -0.56f), 0.66f, 0.055f, cmRubber, Quaternion.Euler(0f, 0f, 90f), false);
            CylAt(b, "HubF", new Vector3(0f, 0.36f, 0.56f), 0.16f, 0.09f, cmSteel, Quaternion.Euler(0f, 0f, 90f), false);
            CylAt(b, "HubB", new Vector3(0f, 0.36f, -0.56f), 0.16f, 0.09f, cmSteel, Quaternion.Euler(0f, 0f, 90f), false);
            // 车架
            BoxAt(b, "TubeSeat", new Vector3(0f, 0.6f, -0.08f), new Vector3(0.05f, 0.62f, 0.05f), frameMat, Quaternion.Euler(-18f, 0f, 0f), false);
            BoxAt(b, "TubeTop", new Vector3(0f, 0.82f, 0.2f), new Vector3(0.05f, 0.05f, 0.62f), frameMat, null, false);
            BoxAt(b, "TubeDown", new Vector3(0f, 0.66f, 0.25f), new Vector3(0.05f, 0.05f, 0.78f), frameMat, Quaternion.Euler(34f, 0f, 0f), false);
            BoxAt(b, "TubeRear", new Vector3(0f, 0.58f, -0.32f), new Vector3(0.05f, 0.05f, 0.62f), frameMat, Quaternion.Euler(-30f, 0f, 0f), false);
            BoxAt(b, "Fork", new Vector3(0f, 0.62f, 0.5f), new Vector3(0.05f, 0.6f, 0.05f), frameMat, Quaternion.Euler(12f, 0f, 0f), false);
            // 车把、车座
            BoxAt(b, "HandleBar", new Vector3(0f, 1.04f, 0.46f), new Vector3(0.52f, 0.045f, 0.045f), cmIron, null, false);
            BoxAt(b, "Stem", new Vector3(0f, 0.98f, 0.46f), new Vector3(0.045f, 0.16f, 0.045f), cmIron, null, false);
            BoxAt(b, "Saddle", new Vector3(0f, 1.0f, -0.18f), new Vector3(0.14f, 0.06f, 0.3f), cmRubber, null, false);
            BoxAt(b, "Basket", new Vector3(0f, 0.9f, 0.66f), new Vector3(0.34f, 0.26f, 0.3f), cmSteel, null, false);
        }

        // ============================================================
        // 操场
        // ============================================================
        private static void BuildSportsField()
        {
            Transform root = campusRoot;
            int mark = campusRoot.childCount;
            // v5：操场整体搬到校园东侧（原坐标 + (35, 0, -6)）
            // 草坪内场
            BoxAt(root, "FieldTurf", new Vector3(53f, 0.025f, 4f), new Vector3(26f, 0.05f, 17f), cmGrass);
            // 红色跑道四边
            BoxAt(root, "TrackSouth", new Vector3(53f, 0.035f, -7.2f), new Vector3(32f, 0.07f, 2.4f), cmRedTrack);
            BoxAt(root, "TrackNorth", new Vector3(53f, 0.035f, 15.2f), new Vector3(32f, 0.07f, 2.4f), cmRedTrack);
            BoxAt(root, "TrackWest", new Vector3(38.9f, 0.035f, 4f), new Vector3(2.4f, 0.07f, 20f), cmRedTrack);
            BoxAt(root, "TrackEast", new Vector3(67.1f, 0.035f, 4f), new Vector3(2.4f, 0.07f, 20f), cmRedTrack);
            // 白色跑道线
            for (int i = 0; i < 4; i++)
            {
                float off = -1.0f + i * 0.66f;
                BoxAt(root, "TrackLineS", new Vector3(53f, 0.075f, -7.2f + off), new Vector3(31.6f, 0.012f, 0.07f), cmLineWhite, null, false);
                BoxAt(root, "TrackLineN", new Vector3(53f, 0.075f, 15.2f + off), new Vector3(31.6f, 0.012f, 0.07f), cmLineWhite, null, false);
                BoxAt(root, "TrackLineW", new Vector3(38.9f + off, 0.075f, 4f), new Vector3(0.07f, 0.012f, 19.6f), cmLineWhite, null, false);
                BoxAt(root, "TrackLineE", new Vector3(67.1f + off, 0.075f, 4f), new Vector3(0.07f, 0.012f, 19.6f), cmLineWhite, null, false);
            }
            // 球场白线
            BoxAt(root, "PitchLineA", new Vector3(53f, 0.056f, -1.2f), new Vector3(23f, 0.01f, 0.08f), cmLineWhite, null, false);
            BoxAt(root, "PitchLineB", new Vector3(53f, 0.056f, 9.2f), new Vector3(23f, 0.01f, 0.08f), cmLineWhite, null, false);
            BoxAt(root, "PitchLineC", new Vector3(41.5f, 0.056f, 4f), new Vector3(0.08f, 0.01f, 10.4f), cmLineWhite, null, false);
            BoxAt(root, "PitchLineD", new Vector3(64.5f, 0.056f, 4f), new Vector3(0.08f, 0.01f, 10.4f), cmLineWhite, null, false);
            BoxAt(root, "PitchLineMid", new Vector3(53f, 0.056f, 4f), new Vector3(0.08f, 0.01f, 10.4f), cmLineWhite, null, false);
            CylAt(root, "CenterCircle", new Vector3(53f, 0.057f, 4f), 3.0f, 0.01f, cmLineWhite, null, false);

            // 球门（两端）
            BuildGoal(root, new Vector3(41.2f, 0.05f, 4f), 1);
            BuildGoal(root, new Vector3(64.8f, 0.05f, 4f), -1);
            // 篮球架（操场北侧，靠体育馆）
            CylAt(root, "BasketPole", new Vector3(44f, 1.65f, 16.8f), 0.16f, 3.3f, cmIron, null, true);
            BoxAt(root, "BasketBackboard", new Vector3(44f, 3.1f, 16.25f), new Vector3(1.8f, 1.1f, 0.08f), cmWhitePaint, null, false);
            CylAt(root, "BasketRim", new Vector3(44f, 2.62f, 15.75f), 0.48f, 0.05f, cmYellow, Quaternion.Euler(90f, 0f, 0f), false);

            // 看台（南侧，三层）
            float[] bz = { -10.9f, -11.75f, -12.6f };
            float[] by = { 0.18f, 0.36f, 0.54f };
            for (int r = 0; r < 3; r++)
            {
                BoxAt(root, "BleacherTier" + r, new Vector3(54f, by[r], bz[r]), new Vector3(22f, by[r] * 2f, 0.85f), cmStoneDark, null, true);
                BoxAt(root, "BleacherSeat" + r, new Vector3(54f, by[r] * 2f + 0.04f, bz[r] - 0.05f), new Vector3(21.8f, 0.07f, 0.5f), cmSteel, null, false);
                BoxAt(root, "BleacherBack" + r, new Vector3(54f, by[r] * 2f + 0.25f, bz[r] - 0.42f), new Vector3(21.8f, 0.34f, 0.06f), cmSteel, null, false);
            }
            // 看台雨棚
            for (int i = 0; i < 4; i++) CylAt(root, "BleacherPost", new Vector3(44f + i * 6.5f, 1.6f, -13.3f), 0.14f, 3.2f, cmSteel, null, true);
            BoxAt(root, "BleacherCanopy", new Vector3(54f, 3.3f, -12.2f), new Vector3(23f, 0.12f, 3.2f), cmSteelBlue, Quaternion.Euler(-5f, 0f, 0f), false);
            LightAt(root, "FieldLightA", new Vector3(46f, 3.0f, -11.8f), GameUtil.Hex("FFD6A0"), 1.0f, 9f, false, false);
            LightAt(root, "FieldLightB", new Vector3(61f, 3.0f, -11.8f), GameUtil.Hex("FFD6A0"), 1.0f, 9f, false, false);

            // 【体育馆门禁卡】放在看台最后一排座椅上
            var cardRoot = new GameObject("FieldAccessCard");
            cardRoot.transform.SetParent(root, false);
            cardRoot.transform.position = new Vector3(55f, 1.12f, -12.62f);
            var col = cardRoot.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.1f, 0f);
            col.size = new Vector3(1.7f, 1.1f, 1.2f);
            var pick = cardRoot.AddComponent<CampusPickup>();
            pick.item = "体育馆门禁卡";
            pick.label = "看台座椅上的门禁卡";
            BoxAt(cardRoot.transform, "AccessCard", new Vector3(0f, 0.08f, 0f), new Vector3(0.36f, 0.03f, 0.24f), cmYellow, Quaternion.Euler(0f, 12f, 0f), false);
            BoxAt(cardRoot.transform, "AccessCardStripe", new Vector3(0f, 0.1f, 0f), new Vector3(0.34f, 0.012f, 0.05f), cmIron, Quaternion.Euler(0f, 12f, 0f), false);
            SphereAt(cardRoot.transform, "CardGlint", new Vector3(0f, 0.25f, 0f), 0.12f, cmWarmGlow, false);
            MakeText3D("CardHint", root, "看台 · 最后一排座椅", new Vector3(55f, 1.95f, -12.62f), Quaternion.Euler(0f, 180f, 0f), 30f, 0.014f, GameUtil.Hex("F2E5C8"));
            LightAt(root, "CardGlow", new Vector3(55f, 1.8f, -12.4f), GameUtil.Hex("FFE0A0"), 0.45f, 3f, false, false);
            ShiftChildren(campusRoot, mark, new Vector3(35f, 0f, -6f));
        }

        private static void BuildGoal(Transform root, Vector3 basePos, int facing)
        {
            float z = basePos.z;
            CylAt(root, "GoalPostA", new Vector3(basePos.x, 1.15f, z - 2.1f), 0.12f, 2.3f, cmWhitePaint, null, false);
            CylAt(root, "GoalPostB", new Vector3(basePos.x, 1.15f, z + 2.1f), 0.12f, 2.3f, cmWhitePaint, null, false);
            CylAt(root, "GoalCrossbar", new Vector3(basePos.x, 2.3f, z), 0.12f, 4.2f, cmWhitePaint, Quaternion.Euler(90f, 0f, 0f), false);
            // 球网简化：横竖细杆
            for (int i = 0; i < 5; i++)
            {
                float nz = z - 1.8f + i * 0.9f;
                BoxAt(root, "GoalNetTop", new Vector3(basePos.x + facing * 0.7f, 2.3f, nz), new Vector3(1.4f, 0.025f, 0.025f), cmLineWhite, null, false);
                BoxAt(root, "GoalNetBack", new Vector3(basePos.x + facing * 1.4f, 1.15f, nz), new Vector3(0.03f, 2.3f, 0.03f), cmLineWhite, null, false);
            }
            for (int i = 0; i < 4; i++)
            {
                float ny = 0.35f + i * 0.62f;
                BoxAt(root, "GoalNetLine", new Vector3(basePos.x + facing * 1.4f, ny, z), new Vector3(0.03f, 0.03f, 4.2f), cmLineWhite, null, false);
            }
        }

        // ============================================================
        // v5 成栋外壳：同一栋楼共享山墙、屋檐、楼名牌、柱廊与门廊灯
        // ============================================================
        private static void BuildCampusBuildings()
        {
            BuildAcademicBuilding(0, new[] { 0, 1, 2 }, "明 德 楼", "MINGDE ACADEMIC HALL", GameUtil.Hex("F1CE86"));
            BuildAcademicBuilding(1, new[] { 3, 5, 9 }, "科 技 楼", "SCIENCE & TECHNOLOGY HALL", GameUtil.Hex("9AD6FF"));
            BuildAcademicBuilding(2, new[] { 4, 6, 7 }, "博 雅 楼", "ARTS & HUMANITIES HALL", GameUtil.Hex("F0C0CF"));
            BuildGymBuilding();
        }

        private static void PorchColumn(Transform root, float x, float z, Material shaftMat)
        {
            CylAt(root, "PorchColumnBase", new Vector3(x, 0.11f, z), 0.62f, 0.22f, cmStoneDark, null, true);
            CylAt(root, "PorchColumnShaft", new Vector3(x, 2.03f, z), 0.36f, 3.72f, shaftMat, null, true);
            CylAt(root, "PorchColumnCap", new Vector3(x, 3.94f, z), 0.58f, 0.18f, cmStone, null, false);
        }

        private static void BuildAcademicBuilding(int index, int[] zones, string title, string subtitle, Color accent)
        {
            int side = ZoneSide(zones[0]);
            float dz = ZoneDoorZ(zones[0]);
            float zc = dz + side * 7.5f;
            float minCx = float.MaxValue, maxCx = float.MinValue;
            foreach (int z in zones)
            {
                float cx = ZoneCenterX(z);
                if (cx < minCx) minCx = cx;
                if (cx > maxCx) maxCx = cx;
            }
            float span = maxCx - minCx;
            float midX = (minCx + maxCx) * 0.5f;
            var root = new GameObject("Building_" + index + "_" + title.Replace(" ", "")).transform;
            root.SetParent(campusRoot, false);
            Material accentMat = MatBank.Lit("v5_bld_accent_" + index, accent, 0.45f, 0.15f, accent * 0.3f);
            Material shaftMat = MatBank.Lit("v5_porch_column_" + index, Color.Lerp(cmFacade.color, accent, 0.16f), 0.3f, 0.05f);

            // —— 共享山墙屋顶（比单间平屋顶更高，三间房看起来像同一栋教学楼）——
            float slope = 7.7f;
            BoxAt(root, "GableRoofFront", new Vector3(midX, 5.55f, zc - 4.45f), new Vector3(span + 15.8f, 0.22f, 9.0f), cmRoof, Quaternion.Euler(-slope, 0f, 0f), false);
            BoxAt(root, "GableRoofBack", new Vector3(midX, 5.55f, zc + 4.45f), new Vector3(span + 15.8f, 0.22f, 9.0f), cmRoof, Quaternion.Euler(slope, 0f, 0f), false);
            BoxAt(root, "RoofRidge", new Vector3(midX, 6.18f, zc), new Vector3(span + 15.9f, 0.16f, 0.42f), cmStoneDark, null, false);
            // 山墙端面（三层台阶式，封住屋顶下的三角区）
            float endL = minCx - 7.6f, endR = maxCx + 7.6f;
            for (int e = 0; e < 2; e++)
            {
                float ex = e == 0 ? endL : endR;
                BoxAt(root, "GableEndLow", new Vector3(ex, 4.55f, zc), new Vector3(0.26f, 0.86f, 16.4f), cmFacade, null, false);
                BoxAt(root, "GableEndMid", new Vector3(ex, 5.25f, zc), new Vector3(0.26f, 0.66f, 10.6f), cmFacade, null, false);
                BoxAt(root, "GableEndTop", new Vector3(ex, 5.84f, zc), new Vector3(0.26f, 0.56f, 4.2f), cmFacade, null, false);
                BoxAt(root, "GableEndTrim", new Vector3(ex, 6.0f, zc), new Vector3(0.32f, 0.14f, 17.0f), cmStoneDark, null, false);
            }

            // —— 屋檐与腰线 ——
            BoxAt(root, "EaveFront", new Vector3(midX, 4.98f, dz - side * 1.44f), new Vector3(span + 15.8f, 0.30f, 0.26f), cmStoneDark, null, false);
            BoxAt(root, "EaveBack", new Vector3(midX, 4.98f, dz + side * 16.44f), new Vector3(span + 15.8f, 0.30f, 0.26f), cmStoneDark, null, false);
            BoxAt(root, "EaveLeft", new Vector3(endL, 4.92f, zc), new Vector3(0.26f, 0.30f, 17.6f), cmStoneDark, null, false);
            BoxAt(root, "EaveRight", new Vector3(endR, 4.92f, zc), new Vector3(0.26f, 0.30f, 17.6f), cmStoneDark, null, false);
            BoxAt(root, "Cornice", new Vector3(midX, 4.32f, dz - side * 0.38f), new Vector3(span + 15.9f, 0.17f, 0.40f), cmFacade, null, false);

            // —— 房间之间的实墙与壁柱，把单间连成一栋 ——
            for (int i = 0; i + 1 < zones.Length; i++)
            {
                float gx = (ZoneCenterX(zones[i]) + ZoneCenterX(zones[i + 1])) * 0.5f;
                BoxAt(root, "PartyWall", new Vector3(gx, 2.075f, dz), new Vector3(2.46f, 4.15f, 0.5f), cmFacade, null, true);
                BoxAt(root, "PartyBase", new Vector3(gx, 0.32f, dz - side * 0.30f), new Vector3(2.52f, 0.64f, 0.14f), cmStoneDark, null, false);
                BoxAt(root, "PartyPilaster", new Vector3(gx, 2.25f, dz - side * 0.32f), new Vector3(0.66f, 3.5f, 0.14f), cmBrick, null, false);
                BoxAt(root, "PartyPilasterCap", new Vector3(gx, 4.06f, dz - side * 0.40f), new Vector3(0.84f, 0.18f, 0.20f), cmFacade, null, false);
            }

            // —— 共享门廊：雨棚、铺地、柱列、筒灯、暖光 ——
            float porchZ = dz - side * 1.68f;
            BoxAt(root, "PorchCanopy", new Vector3(midX, 4.06f, porchZ), new Vector3(span + 16.2f, 0.18f, 3.0f), cmRoof, null, false);
            BoxAt(root, "PorchLip", new Vector3(midX, 3.98f, dz - side * 3.19f), new Vector3(span + 16.2f, 0.16f, 0.16f), cmFacade, null, false);
            BoxAt(root, "PorchPaving", new Vector3(midX, 0.064f, porchZ), new Vector3(span + 15.6f, 0.026f, 2.86f), cmStone, null, false);
            BoxAt(root, "PorchPavingEdge", new Vector3(midX, 0.070f, dz - side * 3.10f), new Vector3(span + 15.8f, 0.026f, 0.18f), cmStoneDark, null, true);

            var colXs = new List<float>();
            colXs.Add(minCx - 6.9f);
            colXs.Add(maxCx + 6.9f);
            foreach (int z in zones)
            {
                float cx = ZoneCenterX(z);
                colXs.Add(cx - 4.8f);
                colXs.Add(cx + 4.8f);
            }
            for (int i = 0; i + 1 < zones.Length; i++)
                colXs.Add((ZoneCenterX(zones[i]) + ZoneCenterX(zones[i + 1])) * 0.5f);
            colXs.Sort();
            float lastCol = -999f;
            foreach (float x in colXs)
            {
                if (x - lastCol < 1.6f) continue;
                PorchColumn(root, x, dz - side * 2.92f, shaftMat);
                lastCol = x;
            }

            foreach (int z in zones)
            {
                float cx = ZoneCenterX(z);
                float lightZ = dz - side * 1.55f;
                SphereAt(root, "PorchDownlight", new Vector3(cx, 3.965f, lightZ), 0.17f, cmWarmGlow, false);
                LightAt(root, "PorchLight", new Vector3(cx, 3.70f, lightZ), GameUtil.Hex("FFE3BD"), 0.55f, 6.5f, false, false);
            }

            // —— 楼名牌：架在正门廊上方的屋檐上 ——
            Quaternion rot = Quaternion.Euler(0f, side > 0 ? 0f : 180f, 0f);
            float plaqueZ = dz - side * 1.56f;
            BoxAt(root, "BuildingPlaque", new Vector3(midX, 5.38f, plaqueZ), new Vector3(4.9f, 0.84f, 0.14f), cmIron, null, false);
            BoxAt(root, "BuildingPlaqueTrimL", new Vector3(midX - 2.36f, 5.38f, plaqueZ - side * 0.05f), new Vector3(0.10f, 0.68f, 0.07f), accentMat, null, false);
            BoxAt(root, "BuildingPlaqueTrimR", new Vector3(midX + 2.36f, 5.38f, plaqueZ - side * 0.05f), new Vector3(0.10f, 0.68f, 0.07f), accentMat, null, false);
            BoxAt(root, "BuildingPlaqueTrimT", new Vector3(midX, 5.78f, plaqueZ - side * 0.05f), new Vector3(4.6f, 0.06f, 0.07f), accentMat, null, false);
            BoxAt(root, "BuildingPlaqueTrimB", new Vector3(midX, 4.98f, plaqueZ - side * 0.05f), new Vector3(4.6f, 0.06f, 0.07f), accentMat, null, false);
            MakeText3D("BuildingName", root, title, new Vector3(midX, 5.44f, plaqueZ - side * 0.10f), rot, 54f, 0.033f, accent, false);
            MakeText3D("BuildingSub", root, subtitle, new Vector3(midX, 5.10f, plaqueZ - side * 0.10f), rot, 22f, 0.016f, GameUtil.Hex("D8D0C2"), false);
        }

        private static void BuildGymBuilding()
        {
            int zone = 8;
            float cx = ZoneCenterX(zone);
            float dz = ZoneDoorZ(zone);
            int side = ZoneSide(zone);
            float zc = dz + side * 7.5f;
            var root = new GameObject("Building_Gymnasium").transform;
            root.SetParent(campusRoot, false);

            // 外圈大墙，把单间体育馆包成一座高大的独立场馆（正门处留 5.6m 宽、4.4m 高的入口）
            Material gymWall = MatBank.Lit("v5_gym_wall", Color.white, 0.14f, 0f, null, MatBank.MakeNoise(GameUtil.Hex("E9DDC7"), 0.05f, 861), new Vector2(5f, 3f));
            float xL = cx - 7.6f, xR = cx + 7.6f;
            float frontZ = dz - side * 0.66f;
            float backZ = dz + side * 15.7f;
            float wallH = 8.0f;
            // 正面左右墙体 + 门洞上方过梁
            BoxAt(root, "GymFrontL", new Vector3(xL + 2.4f, wallH * 0.5f, frontZ), new Vector3(4.8f, wallH, 0.62f), gymWall, null, true);
            BoxAt(root, "GymFrontR", new Vector3(xR - 2.4f, wallH * 0.5f, frontZ), new Vector3(4.8f, wallH, 0.62f), gymWall, null, true);
            BoxAt(root, "GymFrontTop", new Vector3(cx, (4.4f + wallH) * 0.5f, frontZ), new Vector3(5.6f, wallH - 4.4f, 0.62f), gymWall, null, true);
            // 后墙与两侧高墙
            BoxAt(root, "GymBackOuter", new Vector3(cx, wallH * 0.5f, backZ), new Vector3(15.8f, wallH, 0.62f), gymWall, null, true);
            BoxAt(root, "GymSideL", new Vector3(xL, wallH * 0.5f, zc), new Vector3(0.62f, wallH, 17.2f), gymWall, null, true);
            BoxAt(root, "GymSideR", new Vector3(xR, wallH * 0.5f, zc), new Vector3(0.62f, wallH, 17.2f), gymWall, null, true);
            // 正门两侧红砖壁柱与石质柱脚
            BoxAt(root, "GymPortalL", new Vector3(cx - 2.75f, 2.2f, frontZ - side * 0.36f), new Vector3(0.56f, 4.4f, 0.22f), cmBrick, null, true);
            BoxAt(root, "GymPortalR", new Vector3(cx + 2.75f, 2.2f, frontZ - side * 0.36f), new Vector3(0.56f, 4.4f, 0.22f), cmBrick, null, true);
            BoxAt(root, "GymPortalBaseL", new Vector3(cx - 2.75f, 0.3f, frontZ - side * 0.40f), new Vector3(0.72f, 0.6f, 0.3f), cmStoneDark, null, false);
            BoxAt(root, "GymPortalBaseR", new Vector3(cx + 2.75f, 0.3f, frontZ - side * 0.40f), new Vector3(0.72f, 0.6f, 0.3f), cmStoneDark, null, false);
            BoxAt(root, "GymLintelBand", new Vector3(cx, 4.48f, frontZ - side * 0.36f), new Vector3(15.9f, 0.2f, 0.22f), cmStone, null, false);

            // 大屋顶（更陡的双坡）
            float slope = 12.4f;
            float roofY = 9.32f;
            BoxAt(root, "GymRoofFront", new Vector3(cx, roofY, zc - 4.62f), new Vector3(18.6f, 0.26f, 9.6f), cmRoof, Quaternion.Euler(-slope, 0f, 0f), false);
            BoxAt(root, "GymRoofBack", new Vector3(cx, roofY, zc + 4.62f), new Vector3(18.6f, 0.26f, 9.6f), cmRoof, Quaternion.Euler(slope, 0f, 0f), false);
            BoxAt(root, "GymRoofRidge", new Vector3(cx, 10.34f, zc), new Vector3(18.7f, 0.2f, 0.5f), cmStoneDark, null, false);
            // 山墙端面（台阶式封口）
            for (int e = 0; e < 2; e++)
            {
                float ex = e == 0 ? xL - 0.31f : xR + 0.31f;
                BoxAt(root, "GymGableLow", new Vector3(ex, 8.5f, zc), new Vector3(0.28f, 1.0f, 17.2f), gymWall, null, false);
                BoxAt(root, "GymGableMid", new Vector3(ex, 9.35f, zc), new Vector3(0.28f, 0.72f, 11.6f), gymWall, null, false);
                BoxAt(root, "GymGableTop", new Vector3(ex, 9.92f, zc), new Vector3(0.28f, 0.58f, 5.4f), gymWall, null, false);
                BoxAt(root, "GymGableTrim", new Vector3(ex, 10.2f, zc), new Vector3(0.34f, 0.16f, 17.8f), cmStoneDark, null, false);
            }
            // 檐口
            BoxAt(root, "GymEaveFront", new Vector3(cx, 8.26f, frontZ - side * 0.92f), new Vector3(18.7f, 0.26f, 0.28f), cmStoneDark, null, false);
            BoxAt(root, "GymEaveBack", new Vector3(cx, 8.26f, backZ + side * 0.92f), new Vector3(18.7f, 0.26f, 0.28f), cmStoneDark, null, false);

            // 高窗（室内灯光从高窗透出）
            CampusWindowZ(root, cx - 5.8f, 6.55f, frontZ - side * 0.33f, 2.6f, 1.5f, cmWinWarm);
            CampusWindowZ(root, cx + 5.8f, 6.55f, frontZ - side * 0.33f, 2.6f, 1.5f, cmWinWarm);
            CampusWindowX(root, xL - 0.33f, 6.55f, zc - 4.0f, 2.8f, 1.5f, cmWinWarm);
            CampusWindowX(root, xL - 0.33f, 6.55f, zc + 4.0f, 2.8f, 1.5f, cmWinWarm);
            CampusWindowX(root, xR + 0.33f, 6.55f, zc - 4.0f, 2.8f, 1.5f, cmWinBlue);
            CampusWindowX(root, xR + 0.33f, 6.55f, zc + 4.0f, 2.8f, 1.5f, cmWinBlue);
            CampusWindowZ(root, cx - 3.6f, 6.0f, backZ + side * 0.33f, 3.0f, 1.3f, cmWinWarm);
            CampusWindowZ(root, cx + 3.6f, 6.0f, backZ + side * 0.33f, 3.0f, 1.3f, cmWinWarm);

            // 馆名大牌
            Quaternion rot = Quaternion.Euler(0f, side > 0 ? 0f : 180f, 0f);
            float signZ = frontZ - side * 0.40f;
            BoxAt(root, "GymNameBoard", new Vector3(cx, 5.52f, signZ), new Vector3(10.0f, 1.12f, 0.16f), cmIron, null, false);
            BoxAt(root, "GymNameTrimT", new Vector3(cx, 6.04f, signZ - side * 0.05f), new Vector3(9.6f, 0.07f, 0.08f), cmYellow, null, false);
            BoxAt(root, "GymNameTrimB", new Vector3(cx, 5.00f, signZ - side * 0.05f), new Vector3(9.6f, 0.07f, 0.08f), cmYellow, null, false);
            MakeText3D("GymName", root, "体 育 馆  ·  GYMNASIUM", new Vector3(cx, 5.58f, signZ - side * 0.11f), rot, 64f, 0.036f, GameUtil.Hex("FFF1D2"), false);
            MakeText3D("GymMotto", root, "健 康 · 拼 搏 · 超 越", new Vector3(cx, 5.20f, signZ - side * 0.11f), rot, 28f, 0.018f, GameUtil.Hex("E7C98A"), false);

            // 入口顶上与场馆两侧的暖光
            LightAt(root, "GymFacadeLight", new Vector3(cx, 6.2f, frontZ - side * 2.2f), GameUtil.Hex("FFE1B4"), 1.1f, 14f, false, false);
            LightAt(root, "GymFrontLightL", new Vector3(xL + 1.2f, 4.0f, frontZ - side * 1.4f), GameUtil.Hex("FFE1B4"), 0.7f, 8f, false, false);
            LightAt(root, "GymFrontLightR", new Vector3(xR - 1.2f, 4.0f, frontZ - side * 1.4f), GameUtil.Hex("FFE1B4"), 0.7f, 8f, false, false);
        }

        // ============================================================
        // 主题房间外壳
        // ============================================================
        private static Transform BuildCampusRoomShell(GameManager game, int zone)
        {
            ZoneInfo info = ZoneInfo.All[zone];
            float cx = ZoneCenterX(zone);
            int side = ZoneSide(zone);
            float dz = ZoneDoorZ(zone);
            float zc = dz + side * 7.5f;
            float backZ = dz + side * 15.2f;
            float height = CampusCeilingY;

            var zr = new GameObject("Room_" + (zone + 1).ToString("00") + "_" + info.name).transform;
            zr.SetParent(campusRoot, false);

            Texture2D floorTex = info.floorStyle == "tile"
                ? MatBank.MakeTiles(info.floor, GameUtil.Hex("252830"), 100 + zone + 40)
                : MatBank.MakePlanks(info.floor, GameUtil.Shade(info.floor, 0.55f), 100 + zone + 40);
            var floorMat = MatBank.Lit("v4_zone_floor_" + zone, Color.white, 0.28f, 0f, null, floorTex, new Vector2(3.6f, 4.2f));
            var wallTex = MatBank.MakeNoise(Color.white, 0.08f, 200 + zone + 40);
            var wallMat = MatBank.Lit("v4_zone_wall_" + zone, info.wall, 0.16f, 0f, null, wallTex, new Vector2(3f, 2f));
            var accentMat = MatBank.Lit("v4_zone_accent_" + zone, info.accent, 0.35f, 0.1f, info.accent * 0.35f);

            // 地板 / 天花 / 屋顶
            // 室内地板抬高 1.5cm，避免与 CampusGround 顶面共面产生 z-fighting（整间教室地板闪烁）
            BoxAt(zr, "RoomFloor", new Vector3(cx, -0.085f, zc), new Vector3(13.6f, 0.2f, 15.6f), floorMat);
            BoxAt(zr, "RoomCeiling", new Vector3(cx, height + 0.1f, zc), new Vector3(13.8f, 0.2f, 15.8f), cmCeilingLight);
            BoxAt(zr, "RoomRoof", new Vector3(cx, CampusRoofY, zc), new Vector3(15.2f, 0.34f, 17.2f), cmRoof, null, false);
            BoxAt(zr, "RoofFasciaN", new Vector3(cx, 4.55f, dz - side * 0.45f), new Vector3(15.2f, 0.42f, 0.2f), cmStoneDark, null, false);
            BoxAt(zr, "RoofFasciaS", new Vector3(cx, 4.55f, backZ + side * 0.7f), new Vector3(15.2f, 0.42f, 0.2f), cmStoneDark, null, false);
            BoxAt(zr, "RoofFasciaL", new Vector3(cx - 7.5f, 4.55f, zc), new Vector3(0.2f, 0.42f, 17.2f), cmStoneDark, null, false);
            BoxAt(zr, "RoofFasciaR", new Vector3(cx + 7.5f, 4.55f, zc), new Vector3(0.2f, 0.42f, 17.2f), cmStoneDark, null, false);

            // 墙
            BoxAt(zr, "BackWall", new Vector3(cx, height * 0.5f, backZ), new Vector3(13.6f, height, 0.42f), wallMat);
            BoxAt(zr, "SideWallA", new Vector3(cx - 6.8f, height * 0.5f, zc), new Vector3(0.45f, height, 15.6f), wallMat);
            BoxAt(zr, "SideWallB", new Vector3(cx + 6.8f, height * 0.5f, zc), new Vector3(0.45f, height, 15.6f), wallMat);
            // 前墙：门洞 2.6 宽 × 2.95 高
            BoxAt(zr, "FrontWallL", new Vector3(cx - 4.05f, height * 0.5f, dz), new Vector3(5.5f, height, 0.4f), wallMat);
            BoxAt(zr, "FrontWallR", new Vector3(cx + 4.05f, height * 0.5f, dz), new Vector3(5.5f, height, 0.4f), wallMat);
            BoxAt(zr, "FrontWallTop", new Vector3(cx, (2.95f + height) * 0.5f, dz), new Vector3(2.6f, height - 2.95f, 0.4f), wallMat);
            // 外墙饰带和檐下阴影
            BoxAt(zr, "FacadeBand", new Vector3(cx, 4.05f, dz - side * 0.28f), new Vector3(13.9f, 0.18f, 0.12f), cmFacade, null, false);
            BoxAt(zr, "FacadeBase", new Vector3(cx, 0.25f, dz - side * 0.24f), new Vector3(13.9f, 0.5f, 0.1f), cmStoneDark, null, false);
            BoxAt(zr, "BackBase", new Vector3(cx, 0.25f, backZ + side * 0.24f), new Vector3(13.9f, 0.5f, 0.1f), cmStoneDark, null, false);

            // 室内踢脚线与顶角线
            BoxAt(zr, "BaseBack", new Vector3(cx, 0.1f, backZ - side * 0.23f), new Vector3(13.2f, 0.2f, 0.08f), cmFacade, null, false);
            BoxAt(zr, "BaseSideA", new Vector3(cx - 6.55f, 0.1f, zc), new Vector3(0.08f, 0.2f, 15.0f), cmFacade, null, false);
            BoxAt(zr, "BaseSideB", new Vector3(cx + 6.55f, 0.1f, zc), new Vector3(0.08f, 0.2f, 15.0f), cmFacade, null, false);
            BoxAt(zr, "CrownBack", new Vector3(cx, height - 0.16f, backZ - side * 0.23f), new Vector3(13.2f, 0.12f, 0.08f), cmWoodDark, null, false);
            BoxAt(zr, "CrownA", new Vector3(cx - 6.55f, height - 0.16f, zc), new Vector3(0.08f, 0.12f, 15.0f), cmWoodDark, null, false);
            BoxAt(zr, "CrownB", new Vector3(cx + 6.55f, height - 0.16f, zc), new Vector3(0.08f, 0.12f, 15.0f), cmWoodDark, null, false);

            // 天花木梁
            for (int b = 0; b < 3; b++)
            {
                float t = 3.75f + b * 3.75f;
                BoxAt(zr, "CeilingBeam", new Vector3(cx, height - 0.12f, dz + side * t), new Vector3(13.2f, 0.2f, 0.24f), cmWoodDark, null, false);
            }

            // 门框与雨棚（在门外一侧）
            float outZ = dz - side * 0.24f;
            BoxAt(zr, "DoorFrameL", new Vector3(cx - 1.43f, 1.47f, outZ), new Vector3(0.14f, 2.95f, 0.28f), accentMat, null, false);
            BoxAt(zr, "DoorFrameR", new Vector3(cx + 1.43f, 1.47f, outZ), new Vector3(0.14f, 2.95f, 0.28f), accentMat, null, false);
            BoxAt(zr, "DoorFrameTop", new Vector3(cx, 2.98f, outZ), new Vector3(3.0f, 0.14f, 0.28f), accentMat, null, false);
            BoxAt(zr, "DoorAwning", new Vector3(cx, 3.08f, dz - side * 1.12f), new Vector3(4.1f, 0.1f, 1.9f), side == -1 ? cmRedTrack : cmSteelBlue, Quaternion.Euler(-side * 12f, 0f, 0f), false);
            BoxAt(zr, "AwningBracketL", new Vector3(cx - 1.85f, 2.82f, dz - side * 0.8f), new Vector3(0.08f, 0.5f, 1.5f), cmIron, Quaternion.Euler(-side * 25f, 0f, 0f), false);
            BoxAt(zr, "AwningBracketR", new Vector3(cx + 1.85f, 2.82f, dz - side * 0.8f), new Vector3(0.08f, 0.5f, 1.5f), cmIron, Quaternion.Euler(-side * 25f, 0f, 0f), false);

            // 门头招牌（拿掉编号里的“Zone”感，用校园里的房间名）
            float plaqueZ = dz - side * 0.34f;
            BoxAt(zr, "ZoneSignPlaque", new Vector3(cx, 3.56f, plaqueZ), new Vector3(4.2f, 0.62f, 0.1f), cmIron, null, false);
            BoxAt(zr, "ZoneSignAccentL", new Vector3(cx - 2.12f, 3.56f, plaqueZ - side * 0.04f), new Vector3(0.1f, 0.5f, 0.05f), accentMat, null, false);
            BoxAt(zr, "ZoneSignAccentR", new Vector3(cx + 2.12f, 3.56f, plaqueZ - side * 0.04f), new Vector3(0.1f, 0.5f, 0.05f), accentMat, null, false);
            Quaternion signRot = Quaternion.Euler(0f, side > 0 ? 0f : 180f, 0f);
            MakeText3D("ZoneSign", zr, info.name + "  ·  " + info.subtitle, new Vector3(cx - 0.05f, 3.60f, plaqueZ - side * 0.075f), signRot, 50f, 0.029f, Color.Lerp(Color.white, info.accent, 0.35f));
            MakeText3D("ZoneSubSign", zr, info.blurb, new Vector3(cx, 3.24f, plaqueZ - side * 0.075f), signRot, 26f, 0.014f, GameUtil.Hex("C9C2B6"));

            // 前立面窗（门两侧上方）
            CampusWindowZ(zr, cx - 4.3f, 3.45f, dz - side * 0.21f, 2.1f, 0.72f, WinMat(zone));
            CampusWindowZ(zr, cx + 4.3f, 3.45f, dz - side * 0.21f, 2.1f, 0.72f, WinMat(zone));
            // 背立面两扇大窗
            CampusWindowZ(zr, cx - 4.1f, 2.65f, backZ + side * 0.15f, 2.3f, 1.45f, WinMat(zone));
            CampusWindowZ(zr, cx + 4.1f, 2.65f, backZ + side * 0.15f, 2.3f, 1.45f, WinMat(zone));

            // 吊扇（保留生动动效）
            BuildCeilingFan(zr, new Vector3(cx, height - 0.32f, zc - side * 0.6f), zone);

            // 门：ZoneDoor
            var hinge = new GameObject("DoorHinge_" + zone).transform;
            hinge.SetParent(zr, false);
            hinge.position = new Vector3(cx - 1.25f, 0f, dz - side * 0.1f);
            Material doorPanelMat = MatBank.NewLit(Color.white, 0.3f, 0.05f, Color.black,
                MatBank.MakePlanks(GameUtil.Hex("4A3528"), GameUtil.Hex("24170F"), 61 + zone + 30), new Vector2(1f, 1f), "v4_door_" + zone);
            var panel = LocalBox(hinge, "DoorPanel", new Vector3(1.25f, 1.45f, 0f), new Vector3(2.5f, 2.9f, 0.16f), doorPanelMat, true);
            Material inlay = MatBank.NewLit(info.accent, 0.5f, 0.25f, info.accent * 0.25f, null, null, "v4_door_inlay_" + zone);
            LocalBox(panel.transform, "InlayT", new Vector3(0f, 1.05f, -side * 0.085f), new Vector3(1.9f, 0.06f, 0.02f), inlay, false);
            LocalBox(panel.transform, "InlayB", new Vector3(0f, -1.05f, -side * 0.085f), new Vector3(1.9f, 0.06f, 0.02f), inlay, false);
            LocalBox(panel.transform, "Handle", new Vector3(0.95f, 0f, -side * 0.12f), new Vector3(0.07f, 0.28f, 0.08f), matMetal, false);
            Material ledMat = MatBank.NewLit(UIFactory.Red, 0.5f, 0.1f, UIFactory.Red * 1.8f, null, null, "v4_door_led_" + zone);
            SphereAt(panel.transform, "DoorLED", Vector3.zero, 0.15f, ledMat, false).transform.localPosition = new Vector3(1.25f, 2.4f, -side * 0.14f);
            MakeText3D("DoorNumber", panel.transform, (zone + 1).ToString("00"), Vector3.zero, signRot, 56f, 0.035f, GameUtil.Hex("E8DCC6"));
            panel.transform.GetChild(panel.transform.childCount - 1).localPosition = new Vector3(0f, 0.45f, -side * 0.125f);
            var door = panel.AddComponent<ZoneDoor>();
            door.Setup(zone, side, hinge, ledMat, doorPanelMat);
            game.Doors.Add(door);

            // 建筑编号小牌（挂在墙侧、接近入口，比悬浮大招牌低调）
            BoxAt(zr, "AddrPlaque", new Vector3(cx + 6.55f, 2.2f, dz - side * 0.5f), new Vector3(0.08f, 0.36f, 0.62f), cmStone, null, false);
            MakeText3D("AddrText", zr, (zone + 1).ToString("00"), new Vector3(cx + 6.52f, 2.2f, dz - side * 0.5f), Quaternion.Euler(0f, 90f, 0f), 34f, 0.022f, GameUtil.Hex("3B2B20"));

            // 门口小盆栽与长椅，让立面更有生活感
            Plant(zr, new Vector3(cx - 5.4f, 0.05f, dz - side * 1.1f), 0.42f);
            Plant(zr, new Vector3(cx + 5.4f, 0.05f, dz - side * 1.1f), 0.42f);

            // 天文台顶部特征：分层圆顶鼓座与望远镜
            if (zone == 9)
            {
                var domeMat = MatBank.Lit("v4_dome", GameUtil.Hex("55657F"), 0.35f, 0.35f, null, MatBank.MakeNoise(Color.white, 0.06f, 877), new Vector2(4f, 2f));
                CylAt(zr, "ObservatoryDrum", new Vector3(cx, 5.15f, zc), 10.6f, 1.1f, domeMat, null, false);
                CylAt(zr, "ObservatoryDrum2", new Vector3(cx, 6.25f, zc), 6.8f, 1.1f, domeMat, null, false);
                CylAt(zr, "ObservatoryCap", new Vector3(cx, 6.95f, zc), 3.2f, 0.6f, domeMat, null, false);
                SphereAt(zr, "ObservatoryFinial", new Vector3(cx, 7.4f, zc), 0.3f, cmCoolGlow, false);
                // 望远镜镜筒
                CylAt(zr, "ObservatoryTelescope", new Vector3(cx + 3.2f, 6.05f, zc + 1.0f), 0.55f, 3.4f, cmSteel, Quaternion.Euler(38f, 0f, 48f), false);
                CylAt(zr, "ObservatoryTelescopeCap", new Vector3(cx + 4.45f, 6.95f, zc + 1.0f), 0.75f, 0.35f, cmSteelBlue, Quaternion.Euler(38f, 0f, 48f), false);
                MakeText3D("ObservatoryDomeSign", zr, "观 星 台", new Vector3(cx, 5.2f, dz - side * 0.4f), signRot, 60f, 0.035f, GameUtil.Hex("D7E8FF"));
            }
            else if (zone == 8)
            {
                // 体育馆立面上的大横幅
                BoxAt(zr, "GymBanner", new Vector3(cx, 3.7f, dz - side * 0.42f), new Vector3(8.0f, 0.6f, 0.08f), cmRedTrack, null, false);
                MakeText3D("GymBannerText", zr, "体 育 馆  ·  GYMNASIUM", new Vector3(cx, 3.7f, dz - side * 0.48f), signRot, 56f, 0.031f, GameUtil.Hex("FFF4DA"));
            }
            return zr;
        }

        // ============================================================
        // 房间光照
        // ============================================================
        private static void BuildCampusRoomLighting(Transform zr, int zone)
        {
            ZoneInfo info = ZoneInfo.All[zone];
            float cx = ZoneCenterX(zone), dz = ZoneDoorZ(zone);
            int side = ZoneSide(zone);
            float zc = dz + side * 7.5f;
            Color warm = Color.Lerp(GameUtil.Hex("FFE5C2"), info.accent, 0.26f);

            // 主光：暖色点光，部分房间偶发轻微闪烁
            LightAt(zr, "RoomKey", new Vector3(cx, 3.35f, zc), warm, 2.0f, 14f, false, zone % 4 == 2, 0.11f);
            // 入口补光
            LightAt(zr, "RoomEntryFill", new Vector3(cx, 2.7f, dz + side * 2.2f), warm, 0.85f, 7.5f, false, false);
            // 顶部聚光（无阴影），给地面一个更明确的光池
            SpotAt(zr, "RoomDownSpot", new Vector3(cx, CampusCeilingY - 0.1f, zc), Vector3.down, warm, 1.7f, 13f, 66f, false, false, false);

            // 吊灯（真实发光体）
            for (int i = 0; i < 2; i++)
            {
                Vector3 p = new Vector3(cx, 3.52f, dz + side * (3.9f + i * 7.0f));
                CylAt(zr, "RoomPendantRod", p + new Vector3(0f, 0.3f, 0f), 0.035f, 0.6f, cmIron, null, false);
                CylAt(zr, "RoomPendantShade", p, 0.62f, 0.26f, MatBank.Lit("v4_pendant_" + zone, info.accent, 0.4f, 0.15f, info.accent * 0.2f), null, false);
                SphereAt(zr, "RoomPendantBulb", p + new Vector3(0f, -0.12f, 0f), 0.2f, cmWarmGlow, false);
            }
            // 内外各一盏壁灯
            BoxAt(zr, "SconceInside", new Vector3(cx + 2.2f, 2.5f, dz + side * 0.32f), new Vector3(0.12f, 0.32f, 0.08f),
                MatBank.Lit("v4_sconce_" + zone, info.accent, 0.4f, 0f, info.accent * 1.25f), null, false);
            LightAt(zr, "SconceLight", new Vector3(cx + 2.2f, 2.5f, dz + side * 0.6f), info.accent, 0.55f, 4.2f, false, false);
        }

        // ============================================================
        // 朝 Z 轴 / X 轴立面的窗
        // ============================================================
        private static void CampusWindowZ(Transform parent, float x, float y, float z, float w, float h, Material glow)
        {
            BoxAt(parent, "WinFrame", new Vector3(x, y, z), new Vector3(w + 0.22f, h + 0.22f, 0.12f), cmWinFrame, null, false);
            BoxAt(parent, "WinPane", new Vector3(x, y, z), new Vector3(w, h, 0.14f), glow, null, false);
            BoxAt(parent, "WinBarV", new Vector3(x, y, z), new Vector3(0.07f, h, 0.16f), cmWinFrame, null, false);
            BoxAt(parent, "WinBarH", new Vector3(x, y + 0.12f, z), new Vector3(w, 0.07f, 0.16f), cmWinFrame, null, false);
            BoxAt(parent, "WinSill", new Vector3(x, y - h * 0.5f - 0.12f, z), new Vector3(w + 0.34f, 0.09f, 0.24f), cmWinFrame, null, false);
        }

        private static void CampusWindowX(Transform parent, float x, float y, float z, float w, float h, Material glow)
        {
            BoxAt(parent, "WinFrameX", new Vector3(x, y, z), new Vector3(0.12f, h + 0.22f, w + 0.22f), cmWinFrame, null, false);
            BoxAt(parent, "WinPaneX", new Vector3(x, y, z), new Vector3(0.14f, h, w), glow, null, false);
            BoxAt(parent, "WinBarVX", new Vector3(x, y, z), new Vector3(0.16f, h, 0.07f), cmWinFrame, null, false);
            BoxAt(parent, "WinBarHX", new Vector3(x, y + 0.12f, z), new Vector3(0.16f, 0.07f, w), cmWinFrame, null, false);
            BoxAt(parent, "WinSillX", new Vector3(x, y - h * 0.5f - 0.12f, z), new Vector3(0.24f, 0.09f, w + 0.34f), cmWinFrame, null, false);
        }
    }
}
