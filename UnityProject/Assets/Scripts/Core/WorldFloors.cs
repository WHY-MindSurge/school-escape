using System.Collections.Generic;
using UnityEngine;

namespace SchoolEscape
{
    /// <summary>
    /// v3 教学楼结构：三层走廊 + 两部交错楼梯 + 楼梯井护栏、窗光、管线与吊灯。
    /// 1F：门厅 / 教务处 / 高一(1)班 / 化学实验室
    /// 2F：图书馆 / 计算机房 / 体育馆
    /// 3F：美术教室 / 音乐教室 / 天文台
    /// </summary>
    public static partial class WorldBuilder
    {
        private const float XMin = -34.8f;
        private const float XMax = 36.7f;
        private const float ZH = 4.9f;
        private const float CeilRel = 3.74f;
        private const float StairRun = 0.275f;
        private const int StairSteps = 24;
        private const float StairWidth = 2.4f;
        // 楼梯 A：1F -> 2F，沿 -X 上行；楼梯 B：2F -> 3F，沿 +X 上行
        private const float FlightAStart = -26.0f;
        private const float FlightBStart = -33.5f;
        private const float FlightBZ = 2.8f;

        private static Material mStair, mStairNose, mRail, mPipe, mBeam, mRunner, mGold, mWestPane, mBoard, mBoardFrame, mCorridorCeil, mRoomCeil;
        private static Texture2D mWindowCookie;

        private static void EnsureFloorMaterials()
        {
            if (mStair != null) return;
            mStair = MatBank.Lit("v3_stair", GameUtil.Hex("5C5A63"), 0.28f, 0.04f, null, MatBank.MakeTiles(GameUtil.Hex("6C6770"), GameUtil.Hex("47444E"), 301), new Vector2(1.4f, 2.2f));
            mStairNose = MatBank.Lit("v3_stair_nose", GameUtil.Hex("B59A62"), 0.55f, 0.35f);
            mRail = MatBank.Lit("v3_rail", GameUtil.Hex("3A2B22"), 0.34f, 0.08f);
            mPipe = MatBank.Lit("v3_pipe", GameUtil.Hex("56606A"), 0.48f, 0.55f);
            mBeam = MatBank.Lit("v3_beam", GameUtil.Hex("3F3A45"), 0.18f, 0f);
            mRunner = MatBank.Lit("v3_runner", GameUtil.Hex("6E2F35"), 0.12f, 0f, null, MatBank.MakeNoise(Color.white, 0.12f, 31), new Vector2(10f, 1f));
            mGold = MatBank.Lit("v3_gold", GameUtil.Hex("D9AE55"), 0.5f, 0.4f, GameUtil.Hex("3A2A0C"));
            mBoard = MatBank.Lit("v3_board", Color.white, 0.2f, 0f, null, MatBank.MakeNoise(GameUtil.Hex("2E5B4A"), 0.1f, 41), new Vector2(2f, 1f));
            mBoardFrame = MatBank.Lit("v3_boardframe", GameUtil.Hex("2A2018"), 0.25f, 0f);
            mWestPane = MatBank.NewGlow(GameUtil.Hex("8FB2E8", 0.8f), false, "v3_west_pane");
            // v3 浅色天花板：旧版的深蓝天花板在夜间几乎全黑，压抑且吃掉所有反弹光
            // 带少量自发光模拟天花板漫反射，避免走廊顶面因灯罩遮挡而发黑
            mCorridorCeil = MatBank.Lit("v3_corridor_ceiling", GameUtil.Hex("C4C6D4"), 0.06f, 0f, GameUtil.Hex("4A4C5A"), MatBank.MakeNoise(Color.white, 0.035f, 51), new Vector2(4f, 4f));
            mRoomCeil = MatBank.Lit("v3_room_ceiling", GameUtil.Hex("BDB6A8"), 0.08f, 0f, GameUtil.Hex("26231D"), MatBank.MakeNoise(Color.white, 0.035f, 52), new Vector2(3f, 3f));
        }

        private static Texture2D WindowCookie()
        {
            if (mWindowCookie != null) return mWindowCookie;
            int s = 128;
            var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
            var px = new Color[s * s];
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float u = (x + 0.5f) / s * 2f - 1f;
                    float v = (y + 0.5f) / s * 2f - 1f;
                    float m = 0f;
                    if (u > -0.94f && u < 0.94f && v > -0.92f && v < 0.92f)
                    {
                        bool bar = Mathf.Abs(u) < 0.075f || Mathf.Abs(v) < 0.06f || Mathf.Abs(u) > 0.90f || Mathf.Abs(v) > 0.88f;
                        m = bar ? 0f : 1f;
                    }
                    float radial = Mathf.Clamp01(1.2f - 0.65f * (u * u + v * v));
                    px[y * s + x] = new Color(1f, 1f, 1f, m * radial);
                }
            }
            t.SetPixels(px);
            t.Apply();
            t.wrapMode = TextureWrapMode.Clamp;
            t.filterMode = FilterMode.Bilinear;
            mWindowCookie = t;
            return t;
        }

        private static Light SpotAt(Transform parent, string name, Vector3 pos, Vector3 dir, Color color, float intensity, float range, float angle, bool shadows, bool cookie, bool flicker = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            Vector3 d = dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector3.down;
            go.transform.rotation = Quaternion.LookRotation(new Vector3(d.x, Mathf.Min(d.y, -0.05f), d.z), Vector3.up);
            var l = go.AddComponent<Light>();
            l.type = LightType.Spot;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
            l.spotAngle = angle;
            l.innerSpotAngle = angle * 0.62f;
            l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            l.shadowStrength = 0.7f;
            l.shadowNearPlane = 0.25f;
            l.renderMode = LightRenderMode.Auto;
            if (cookie) { l.cookie = WindowCookie(); l.cookieSize = 8f; }
            if (flicker)
            {
                var f = go.AddComponent<FlickerLight>();
                f.baseIntensity = intensity;
                f.amount = 0.12f;
                f.speed = 1.05f;
            }
            return l;
        }

        private static void SlabRect(Transform root, string name, float yTop, float thick, Material mat, float x0, float x1, float z0, float z1)
        {
            if (x1 - x0 < 0.03f || z1 - z0 < 0.03f) return;
            BoxAt(root, name, new Vector3((x0 + x1) * 0.5f, yTop - thick * 0.5f, (z0 + z1) * 0.5f), new Vector3(x1 - x0, thick, z1 - z0), mat);
        }

        private static void SlabWithHole(Transform root, string name, float yTop, float thick, Material mat,
            float x0, float x1, float z0, float z1, float hx0, float hx1, float hz0, float hz1)
        {
            SlabRect(root, name + "_W", yTop, thick, mat, x0, hx0, z0, z1);
            SlabRect(root, name + "_E", yTop, thick, mat, hx1, x1, z0, z1);
            SlabRect(root, name + "_N", yTop, thick, mat, hx0, hx1, z0, hz0);
            SlabRect(root, name + "_S", yTop, thick, mat, hx0, hx1, hz1, z1);
        }

        private static void BuildCorridorFloorAndCeiling(Transform root, int floor)
        {
            EnsureFloorMaterials();
            float b = FloorBaseY(floor);
            const float ax0 = FlightAStart - 6.6f, ax1 = FlightAStart, az = 1.3f;
            const float bx0 = FlightBStart, bx1 = FlightBStart + 6.6f, bz0 = FlightBZ - 1.25f, bz1 = FlightBZ + 1.25f;

            if (floor == 1) SlabWithHole(root, "Floor_" + floor, b, 0.2f, matFloorCorridor, XMin, XMax, -ZH, ZH, ax0, ax1, -az, az);
            else if (floor == 2) SlabWithHole(root, "Floor_" + floor, b, 0.2f, matFloorCorridor, XMin, XMax, -ZH, ZH, bx0, bx1, bz0, bz1);
            else SlabRect(root, "Floor_" + floor, b, 0.2f, matFloorCorridor, XMin, XMax, -ZH, ZH);

            if (floor == 0) SlabWithHole(root, "Ceil_" + floor, b + CeilRel, 0.24f, mCorridorCeil, XMin, XMax, -ZH, ZH, ax0, ax1, -az, az);
            else if (floor == 1) SlabWithHole(root, "Ceil_" + floor, b + CeilRel, 0.24f, mCorridorCeil, XMin, XMax, -ZH, ZH, bx0, bx1, bz0, bz1);
            else SlabRect(root, "Ceil_" + floor, b + CeilRel, 0.24f, mCorridorCeil, XMin, XMax, -ZH, ZH);

            // 长毯与金属压条
            float rx0 = -24.6f, rx1 = 34.6f;
            BoxAt(root, "Runner_" + floor, new Vector3((rx0 + rx1) * 0.5f, b + 0.014f, 0f), new Vector3(rx1 - rx0, 0.016f, 1.8f), mRunner, null, false);
            BoxAt(root, "RunnerEdgeA_" + floor, new Vector3((rx0 + rx1) * 0.5f, b + 0.024f, 0.92f), new Vector3(rx1 - rx0, 0.012f, 0.05f), mGold, null, false);
            BoxAt(root, "RunnerEdgeB_" + floor, new Vector3((rx0 + rx1) * 0.5f, b + 0.024f, -0.92f), new Vector3(rx1 - rx0, 0.012f, 0.05f), mGold, null, false);
            BoxAt(root, "FloorInlayA_" + floor, new Vector3((rx0 + rx1) * 0.5f, b + 0.006f, 4.25f), new Vector3(rx1 - rx0, 0.01f, 0.07f), matTrim, null, false);
            BoxAt(root, "FloorInlayB_" + floor, new Vector3((rx0 + rx1) * 0.5f, b + 0.006f, -4.25f), new Vector3(rx1 - rx0, 0.01f, 0.07f), matTrim, null, false);

            // 顶部横梁（避开楼梯井）
            float[] beams = { -23.5f, -17f, -10.5f, -4f, 2.5f, 9f, 15.5f, 22f, 28.5f, 34.4f };
            for (int i = 0; i < beams.Length; i++)
                BoxAt(root, "CeilingBeam_" + floor + "_" + i, new Vector3(beams[i], b + 3.36f, 0f), new Vector3(0.22f, 0.26f, 9.4f), mBeam, null, false);
        }

        private static void BuildCorridorWalls(Transform root, int floor)
        {
            EnsureFloorMaterials();
            float b = FloorBaseY(floor);
            for (int si = 0; si < 2; si++)
            {
                int side = si == 0 ? -1 : 1;
                var doors = new List<float>();
                for (int z = 0; z < 10; z++)
                    if (ZoneFloor(z) == floor && ZoneSide(z) == side) doors.Add(ZoneCenterX(z));
                doors.Sort();

                float start = XMin;
                for (int di = 0; di <= doors.Count; di++)
                {
                    float segEnd = di < doors.Count ? doors[di] - 1.4f : XMax;
                    if (segEnd > start + 0.03f)
                    {
                        float mid = (start + segEnd) * 0.5f, len = segEnd - start;
                        BoxAt(root, "Wall_" + floor + "_" + side, new Vector3(mid, b + 1.8f, side * 4.85f), new Vector3(len, 3.6f, 0.3f), matWallCorridor);
                        BoxAt(root, "Wainscot_" + floor, new Vector3(mid, b + 0.64f, side * 4.665f), new Vector3(len, 1.28f, 0.07f), matTrim, null, false);
                        BoxAt(root, "WainTop_" + floor, new Vector3(mid, b + 1.31f, side * 4.65f), new Vector3(len, 0.06f, 0.10f), mGold, null, false);
                        BoxAt(root, "Crown_" + floor, new Vector3(mid, b + 3.34f, side * 4.665f), new Vector3(len, 0.12f, 0.10f), matTrim, null, false);
                        BoxAt(root, "Skirt_" + floor, new Vector3(mid, b + 0.12f, side * 4.655f), new Vector3(len, 0.24f, 0.09f), matWoodDark, null, false);
                    }
                    if (di < doors.Count)
                    {
                        float cx = doors[di];
                        BoxAt(root, "Lintel_" + floor, new Vector3(cx, b + 3.25f, side * 4.85f), new Vector3(2.8f, 0.7f, 0.3f), matWallCorridor);
                        BoxAt(root, "DoorTrimL_" + floor + "_" + di, new Vector3(cx - 1.48f, b + 1.45f, side * 4.615f), new Vector3(0.14f, 2.9f, 0.12f), matWoodDark, null, false);
                        BoxAt(root, "DoorTrimR_" + floor + "_" + di, new Vector3(cx + 1.48f, b + 1.45f, side * 4.615f), new Vector3(0.14f, 2.9f, 0.12f), matWoodDark, null, false);
                        BoxAt(root, "DoorTrimT_" + floor + "_" + di, new Vector3(cx, b + 2.95f, side * 4.615f), new Vector3(3.1f, 0.14f, 0.12f), matWoodDark, null, false);
                    }
                    start = di < doors.Count ? doors[di] + 1.4f : XMax;
                }

                // 壁柱：打破长走廊的单调，同时给墙灯、班级牌提供层次
                float[] pilX = { -24.2f, -10.5f, 5.5f, 11.5f, 17.5f, 23.5f, 29.5f, 33.5f };
                for (int pi = 0; pi < pilX.Length; pi++)
                {
                    float px = pilX[pi];
                    bool blocked = false;
                    for (int k = 0; k < doors.Count; k++) if (Mathf.Abs(doors[k] - px) < 2.05f) blocked = true;
                    if (blocked) continue;
                    BoxAt(root, "Pilaster_" + floor, new Vector3(px, b + 1.8f, side * 4.61f), new Vector3(0.30f, 3.6f, 0.14f), matTrim, null, false);
                    BoxAt(root, "PilasterCap_" + floor, new Vector3(px, b + 3.28f, side * 4.58f), new Vector3(0.44f, 0.14f, 0.20f), matTrim, null, false);
                    BoxAt(root, "PilasterBase_" + floor, new Vector3(px, b + 0.34f, side * 4.58f), new Vector3(0.42f, 0.68f, 0.20f), matTrim, null, false);
                }
            }

            BoxAt(root, "WestEndWall_" + floor, new Vector3(XMin - 0.2f, b + 1.87f, 0f), new Vector3(0.4f, 3.74f, ZH * 2f), matWallCorridor);
            BoxAt(root, "EastEndWall_" + floor, new Vector3(XMax + 0.2f, b + 1.87f, 0f), new Vector3(0.4f, 3.74f, ZH * 2f), matWallCorridor);

            // 西端楼梯间大窗（发光窗格 + 窗棂）
            float wz = FlightBZ;
            BoxAt(root, "WestWindowFrame_" + floor, new Vector3(XMin + 0.035f, b + 2.32f, wz), new Vector3(0.08f, 2.5f, 3.0f), MatBank.Lit("v3_winframe", GameUtil.Hex("D8CEBB"), 0.25f, 0.05f), null, false);
            BoxAt(root, "WestWindowPane_" + floor, new Vector3(XMin + 0.085f, b + 2.32f, wz), new Vector3(0.03f, 2.2f, 2.7f), mWestPane, null, false);
            for (int i = -1; i <= 1; i += 2)
                BoxAt(root, "WestWindowMullionV_" + floor, new Vector3(XMin + 0.11f, b + 2.32f, wz + i * 0.68f), new Vector3(0.05f, 2.2f, 0.07f), mBoardFrame, null, false);
            BoxAt(root, "WestWindowMullionH_" + floor, new Vector3(XMin + 0.11f, b + 2.32f, wz), new Vector3(0.05f, 0.07f, 2.7f), mBoardFrame, null, false);
            BoxAt(root, "WestWindowSill_" + floor, new Vector3(XMin + 0.18f, b + 1.12f, wz), new Vector3(0.32f, 0.12f, 3.2f), mBoardFrame, null, false);

            // 上层东端窗
            if (floor > 0)
            {
                BoxAt(root, "EastWindowFrame_" + floor, new Vector3(XMax - 0.035f, b + 2.25f, 0f), new Vector3(0.08f, 2.4f, 2.6f), mBoardFrame, null, false);
                BoxAt(root, "EastWindowPane_" + floor, new Vector3(XMax - 0.085f, b + 2.25f, 0f), new Vector3(0.03f, 2.1f, 2.3f), mWestPane, null, false);
                BoxAt(root, "EastWindowMullion_" + floor, new Vector3(XMax - 0.11f, b + 2.25f, 0f), new Vector3(0.05f, 2.1f, 0.07f), mBoardFrame, null, false);
                BoxAt(root, "EastWindowSill_" + floor, new Vector3(XMax - 0.18f, b + 1.06f, 0f), new Vector3(0.3f, 0.12f, 2.8f), mBoardFrame, null, false);
            }
        }

        private static void BuildCorridorDressing(Transform root, int floor)
        {
            EnsureFloorMaterials();
            float b = FloorBaseY(floor);

            // 公告栏（南墙）
            float bx = 8f;
            BoxAt(root, "NoticeFrame", new Vector3(bx, b + 2.16f, -4.60f), new Vector3(2.8f, 1.46f, 0.08f), mBoardFrame, null, false);
            BoxAt(root, "NoticeBoard", new Vector3(bx, b + 2.16f, -4.55f), new Vector3(2.56f, 1.22f, 0.04f), mBoard, null, false);
            for (int i = 0; i < 5; i++)
                BoxAt(root, "NoticePaper", new Vector3(bx - 0.96f + i * 0.48f, b + 2.12f + (i % 2) * 0.14f, -4.51f), new Vector3(0.36f, 0.48f, 0.02f), MatBank.Lit("v3_paper", GameUtil.Hex("E7DFC7"), 0.12f), Quaternion.Euler(0f, 0f, (i - 2) * 2.2f), false);
            MakeText3D("NoticeTitle", root, "公 告 栏", new Vector3(bx, b + 2.98f, -4.57f), Quaternion.Euler(0f, 180f, 0f), 52f, 0.03f, UIFactory.Gold);

            // 储物柜（北墙）
            BuildLockersAt(root, 26f, 1, b);
            BuildLockersAt(root, 32f, 1, b);

            // 长椅与盆栽
            int benchSide = floor == 1 ? 1 : -1;
            BuildBenchAt(root, 13f, benchSide, b);
            BuildBenchAt(root, 22.5f, benchSide == 1 ? -1 : 1, b);
            Plant(root, new Vector3(-24.2f, b, 3.75f), 1.02f);
            Plant(root, new Vector3(34.9f, b, -3.75f), 1.06f);

            // 挂幅与墙灯
            float[] banX = { -23.4f, 11.6f, 17.6f, 29.6f };
            int[] banSide = { 1, -1, 1, -1 };
            for (int i = 0; i < banX.Length; i++)
            {
                int s = banSide[i];
                Material cloth = MatBank.Lit("v3_banner_" + (i % 2), GameUtil.Hex(i % 2 == 0 ? "7D2E3C" : "2E4E6E"), 0.15f);
                BoxAt(root, "Banner", new Vector3(banX[i], b + 2.42f, s * 4.61f), new Vector3(0.78f, 1.22f, 0.04f), cloth, null, false);
                BoxAt(root, "BannerTrim", new Vector3(banX[i], b + 1.84f, s * 4.58f), new Vector3(0.82f, 0.07f, 0.05f), mGold, null, false);
                BoxAt(root, "BannerRod", new Vector3(banX[i], b + 3.07f, s * 4.58f), new Vector3(1.0f, 0.05f, 0.07f), mGold, null, false);
            }

            // 暖气片
            BuildRadiatorAt(root, 11.5f, -1, b);

            // 沿顶管线
            for (int s = -1; s <= 1; s += 2)
            {
                CylAt(root, "PipeMain", new Vector3(-0.2f, b + 3.38f, s * 4.44f), 0.085f, 68f, mPipe, Quaternion.Euler(0f, 0f, 90f), false);
                for (int x = -24; x <= 35; x += 7)
                    BoxAt(root, "PipeBracket", new Vector3(x, b + 3.40f, s * 4.55f), new Vector3(0.08f, 0.16f, 0.24f), mBoardFrame, null, false);
            }
        }

        private static void BuildLockersAt(Transform root, float x, int side, float b)
        {
            var mat = MatBank.Lit("locker", GameUtil.Hex("50708A"), 0.4f, 0.35f);
            var doorMat = MatBank.Lit("locker_door", GameUtil.Hex("6487A3"), 0.45f, 0.4f);
            var dark = MatBank.Lit("locker_dark", GameUtil.Hex("1D2B3A"), 0.35f, 0.3f);
            float z = side * 4.34f;
            for (int i = 0; i < 3; i++)
            {
                float lx = x + (i - 1) * 0.68f;
                BoxAt(root, "Locker", new Vector3(lx, b + 1.05f, z), new Vector3(0.64f, 2.1f, 0.48f), mat);
                BoxAt(root, "LockerDoor", new Vector3(lx, b + 1.15f, z - side * 0.245f), new Vector3(0.56f, 1.85f, 0.03f), doorMat, null, false);
                BoxAt(root, "LockerVent", new Vector3(lx, b + 1.9f, z - side * 0.265f), new Vector3(0.3f, 0.03f, 0.02f), dark, null, false);
                BoxAt(root, "LockerHandle", new Vector3(lx + 0.18f, b + 1.25f, z - side * 0.27f), new Vector3(0.05f, 0.16f, 0.04f), matMetal, null, false);
            }
        }

        private static void BuildBenchAt(Transform root, float x, int side, float b)
        {
            float z = side * 4.18f;
            BoxAt(root, "BenchSeat", new Vector3(x, b + 0.46f, z), new Vector3(2.4f, 0.09f, 0.52f), matWoodDark);
            BoxAt(root, "BenchBack", new Vector3(x, b + 0.88f, z + side * 0.23f), new Vector3(2.4f, 0.72f, 0.08f), matWoodDark);
            BoxAt(root, "BenchLegA", new Vector3(x - 1.0f, b + 0.23f, z), new Vector3(0.1f, 0.46f, 0.46f), matMetal);
            BoxAt(root, "BenchLegB", new Vector3(x + 1.0f, b + 0.23f, z), new Vector3(0.1f, 0.46f, 0.46f), matMetal);
        }

        private static void BuildRadiatorAt(Transform root, float x, int side, float b)
        {
            var rad = MatBank.Lit("v3_radiator", GameUtil.Hex("7A746D"), 0.35f, 0.25f);
            float z = side * 4.58f;
            BoxAt(root, "RadiatorTop", new Vector3(x, b + 0.86f, z - side * 0.02f), new Vector3(2.2f, 0.06f, 0.18f), rad, null, false);
            for (int i = 0; i < 11; i++)
                CylAt(root, "RadiatorFin", new Vector3(x - 1.0f + i * 0.2f, b + 0.46f, z - side * 0.02f), 0.12f, 0.74f, rad, null, false);
        }

        private static void BuildCorridorLightsAndBeams(Transform root, int floor)
        {
            EnsureFloorMaterials();
            float b = FloorBaseY(floor);
            Color warm = floor == 0 ? GameUtil.Hex("FFD9A8") : (floor == 1 ? GameUtil.Hex("F2E6D0") : GameUtil.Hex("C9DEFF"));
            Material bulb = MatBank.NewGlow(warm, false, "v3_bulb_" + floor);

            float[] lx = { -21.5f, -7f, 7.5f, 21.5f, 33.5f };
            for (int i = 0; i < lx.Length; i++)
            {
                float x = lx[i];
                BoxAt(root, "PendantRod", new Vector3(x, b + 3.33f, 0f), new Vector3(0.06f, 0.34f, 0.06f), matMetal, null, false);
                CylAt(root, "PendantShade", new Vector3(x, b + 3.12f, 0f), 0.74f, 0.16f, matMetal, null, false);
                SphereAt(root, "PendantBulb", new Vector3(x, b + 2.98f, 0f), 0.17f, bulb, false);
                bool shadow = (floor == 1 && i == 2);
                bool flick = (i == 1) || (floor == 2 && i == 3);
                LightAt(root, "CorridorLight", new Vector3(x, b + 2.85f, 0f), warm, 1.45f, 11.5f, shadow, flick, 0.14f);
                // 灯罩挡住向上光，补一盏贴顶的反射光，让浅色走廊天花板真正被照亮
                LightAt(root, "CeilingBounce", new Vector3(x, b + 3.46f, 0f), warm, 0.62f, 7.0f, false, false);
            }

            // 墙灯
            float[] sx = { -24.8f, -10.5f, 5.2f, 20.5f, 31.5f };
            int[] ss = { -1, 1, -1, 1, -1 };
            for (int i = 0; i < sx.Length; i++)
            {
                float x = sx[i]; int s = ss[i];
                BoxAt(root, "SconcePlate", new Vector3(x, b + 2.28f, s * 4.57f), new Vector3(0.24f, 0.4f, 0.06f), matMetal, null, false);
                BoxAt(root, "SconceGlass", new Vector3(x, b + 2.24f, s * 4.48f), new Vector3(0.16f, 0.26f, 0.12f), bulb, null, false);
                LightAt(root, "SconceLight", new Vector3(x, b + 2.24f, s * 4.18f), warm, 0.85f, 5.0f, false, false);
            }

            // 楼梯间冷光 + 西窗体积感光束（带窗棂遮罩的聚光灯）
            LightAt(root, "StairwellFill", new Vector3(-30.2f, b + 2.7f, 0f), GameUtil.Hex("A9C4F0"), 0.95f, 9f, false, false);
            SpotAt(root, "WestWindowBeam_" + floor, new Vector3(XMin + 0.25f, b + 3.2f, FlightBZ), new Vector3(1f, -0.42f, -0.42f),
                GameUtil.Hex("9FBFFF"), 2.6f, 16f, 64f, floor == 1, true, false);
            if (floor > 0)
                SpotAt(root, "EastWindowBeam_" + floor, new Vector3(XMax - 0.25f, b + 3.0f, 0f), new Vector3(-1f, -0.45f, 0.08f),
                    GameUtil.Hex("A8C6FF"), 1.8f, 11f, 58f, false, true, false);
        }

        private static void BuildStaircases(Transform root)
        {
            EnsureFloorMaterials();
            BuildStairFlight(root, "StairA", 0f, FlightAStart, -1, 0f, StairWidth);
            BuildStairFlight(root, "StairB", FloorStep, FlightBStart, 1, FlightBZ, StairWidth);

            // 2F 楼梯井 A 两侧护栏（中间留出上下楼梯的通道）
            float y1 = FloorBaseY(1) + 0.96f;
            for (int s = -1; s <= 1; s += 2)
            {
                BoxAt(root, "GuardA", new Vector3(-29.2f, y1, s * 1.38f), new Vector3(6.3f, 0.07f, 0.07f), mRail);
                BoxAt(root, "GuardAPostW", new Vector3(-32.3f, FloorBaseY(1) + 0.5f, s * 1.38f), new Vector3(0.08f, 0.95f, 0.08f), mRail, null, false);
                BoxAt(root, "GuardAPostE", new Vector3(-26.1f, FloorBaseY(1) + 0.5f, s * 1.38f), new Vector3(0.08f, 0.95f, 0.08f), mRail, null, false);
            }
            // 3F 楼梯井 B 内缘护栏
            float y2 = FloorBaseY(2) + 0.96f;
            BoxAt(root, "GuardB", new Vector3(-30.15f, y2, 1.5f), new Vector3(6.1f, 0.07f, 0.07f), mRail);
            BoxAt(root, "GuardBPostW", new Vector3(-33.2f, FloorBaseY(2) + 0.5f, 1.5f), new Vector3(0.08f, 0.95f, 0.08f), mRail, null, false);
            BoxAt(root, "GuardBPostE", new Vector3(-27.1f, FloorBaseY(2) + 0.5f, 1.5f), new Vector3(0.08f, 0.95f, 0.08f), mRail, null, false);
        }

        private static void BuildStairFlight(Transform root, string name, float baseY, float startX, int dir, float zCenter, float width)
        {
            float rise = FloorStep / StairSteps;
            float run = StairRun;
            for (int i = 0; i < StairSteps; i++)
            {
                float xa = startX + dir * i * run;
                float xb = startX + dir * (i + 1) * run;
                float top = baseY + (i + 1) * rise;
                float cx = (xa + xb) * 0.5f;
                BoxAt(root, name + "_Step_" + i, new Vector3(cx, baseY + (top - baseY) * 0.5f, zCenter),
                    new Vector3(run + 0.018f, top - baseY, width), mStair);
                BoxAt(root, name + "_Nose_" + i, new Vector3(xb - dir * 0.025f, top + 0.012f, zCenter),
                    new Vector3(0.055f, 0.024f, width + 0.03f), mStairNose, null, false);
            }

            float ang = Mathf.Atan2(rise, run) * Mathf.Rad2Deg;
            float len = Mathf.Sqrt(StairRun * StairSteps * StairRun * StairSteps + FloorStep * FloorStep);
            float midX = startX + dir * (run * StairSteps * 0.5f);
            float midY = baseY + FloorStep * 0.5f + 0.93f;
            for (int s = -1; s <= 1; s += 2)
            {
                float z = zCenter + s * (width * 0.5f - 0.06f);
                int[] posts = { 0, 5, 11, 17, 23 };
                for (int pi = 0; pi < posts.Length; pi++)
                {
                    int i = posts[pi];
                    float px = startX + dir * (i + 0.5f) * run;
                    float py = baseY + (i + 1) * rise;
                    BoxAt(root, name + "_Post", new Vector3(px, py + 0.47f, z), new Vector3(0.055f, 0.94f, 0.055f), mRail, null, false);
                }
                BoxAt(root, name + "_Handrail", new Vector3(midX, midY, z), new Vector3(len + 0.12f, 0.065f, 0.075f), mRail, Quaternion.Euler(0f, 0f, dir * ang), false);
            }
        }

        private static void BuildRoomShell3(Transform root, int zone)
        {
            ZoneInfo info = ZoneInfo.All[zone];
            float cx = ZoneCenterX(zone);
            int side = ZoneSide(zone);
            float baseY = ZoneBaseY(zone);
            float rz = side * RoomCenterZ;
            var zoneRoot = new GameObject("ZoneShell_" + zone + "_" + info.name).transform;
            zoneRoot.SetParent(root, false);

            Texture2D floorTex;
            Vector2 floorTiling;
            if (info.floorStyle == "tile")
            {
                floorTex = MatBank.MakeTiles(info.floor, GameUtil.Hex("252830"), 100 + zone);
                floorTiling = new Vector2(3.6f, 4.2f);
            }
            else
            {
                floorTex = MatBank.MakePlanks(info.floor, GameUtil.Shade(info.floor, 0.55f), 100 + zone);
                floorTiling = new Vector2(3.8f, 4.2f);
            }
            var floorMat = MatBank.Lit("zone_floor_" + zone, Color.white, 0.28f, 0f, null, floorTex, floorTiling);
            var wallTex = MatBank.MakeNoise(Color.white, 0.045f, 200 + zone);
            var wallMat = MatBank.Lit("zone_wall_" + zone, info.wall, 0.16f, 0f, null, wallTex, new Vector2(3f, 2f));
            var accentMat = MatBank.Lit("zone_accent_" + zone, info.accent, 0.35f, 0.1f, info.accent * 0.35f);

            BoxAt(zoneRoot, "RoomFloor", new Vector3(cx, baseY - 0.1f, rz), new Vector3(RoomHalfWidth * 2f, 0.2f, 15.4f), floorMat);
            BoxAt(zoneRoot, "RoomCeiling", new Vector3(cx, baseY + 3.9f, rz), new Vector3(RoomHalfWidth * 2f, 0.2f, 15.4f), mRoomCeil);
            BoxAt(zoneRoot, "BackWall", new Vector3(cx, baseY + 1.9f, side * 20.2f), new Vector3(RoomHalfWidth * 2f, 3.8f, 0.4f), wallMat);
            BoxAt(zoneRoot, "SideWallA", new Vector3(cx - RoomHalfWidth, baseY + 1.9f, rz), new Vector3(0.4f, 3.8f, 15.2f), wallMat);
            BoxAt(zoneRoot, "SideWallB", new Vector3(cx + RoomHalfWidth, baseY + 1.9f, rz), new Vector3(0.4f, 3.8f, 15.2f), wallMat);
            BoxAt(zoneRoot, "FrontWallL", new Vector3(cx - 4.05f, baseY + 1.9f, side * 5.0f), new Vector3(5.3f, 3.8f, 0.14f), wallMat);
            BoxAt(zoneRoot, "FrontWallR", new Vector3(cx + 4.05f, baseY + 1.9f, side * 5.0f), new Vector3(5.3f, 3.8f, 0.14f), wallMat);
            BoxAt(zoneRoot, "FrontWallTop", new Vector3(cx, baseY + 3.35f, side * 5.0f), new Vector3(2.8f, 0.9f, 0.14f), wallMat);

            BoxAt(zoneRoot, "BaseBack", new Vector3(cx, baseY + 0.1f, side * 19.96f), new Vector3(13.2f, 0.2f, 0.08f), matTrim, null, false);
            BoxAt(zoneRoot, "CrownBack", new Vector3(cx, baseY + 3.72f, side * 19.96f), new Vector3(13.2f, 0.12f, 0.08f), matTrim, null, false);
            BoxAt(zoneRoot, "BaseSideA", new Vector3(cx - 6.46f, baseY + 0.1f, rz), new Vector3(0.08f, 0.2f, 14.8f), matTrim, null, false);
            BoxAt(zoneRoot, "BaseSideB", new Vector3(cx + 6.46f, baseY + 0.1f, rz), new Vector3(0.08f, 0.2f, 14.8f), matTrim, null, false);
            BoxAt(zoneRoot, "CrownSideA", new Vector3(cx - 6.46f, baseY + 3.72f, rz), new Vector3(0.08f, 0.12f, 14.8f), matTrim, null, false);
            BoxAt(zoneRoot, "CrownSideB", new Vector3(cx + 6.46f, baseY + 3.72f, rz), new Vector3(0.08f, 0.12f, 14.8f), matTrim, null, false);

            BoxAt(zoneRoot, "DoorFrameL", new Vector3(cx - 1.43f, baseY + 1.45f, side * 4.94f), new Vector3(0.12f, 2.9f, 0.2f), accentMat, null, false);
            BoxAt(zoneRoot, "DoorFrameR", new Vector3(cx + 1.43f, baseY + 1.45f, side * 4.94f), new Vector3(0.12f, 2.9f, 0.2f), accentMat, null, false);
            BoxAt(zoneRoot, "DoorFrameTop", new Vector3(cx, baseY + 2.95f, side * 4.94f), new Vector3(2.98f, 0.12f, 0.2f), accentMat, null, false);

            BuildWindow(zoneRoot, new Vector3(cx - 4.95f, baseY + 2.1f, rz + side * 7.42f), side, zone, true, baseY);
            BuildWindow(zoneRoot, new Vector3(cx + 4.95f, baseY + 2.1f, rz + side * 7.42f), side, zone, false, baseY);
            BuildCeilingFan(zoneRoot, new Vector3(cx, baseY + 3.42f, rz - side * 0.6f), zone);
        }

        private static void BuildRoomLighting3(Transform root, int zone)
        {
            ZoneInfo info = ZoneInfo.All[zone];
            float cx = ZoneCenterX(zone);
            int side = ZoneSide(zone);
            float baseY = ZoneBaseY(zone);
            float rz = side * RoomCenterZ;
            Color c = Color.Lerp(GameUtil.Hex("FFE6C4"), info.accent, 0.30f);
            bool shadow = zone == 0 || zone == 4 || zone == 7;
            LightAt(root, "RoomLight_" + zone, new Vector3(cx, baseY + 3.22f, rz), c, 1.95f, 13.5f, shadow, zone % 4 == 2, 0.12f);
            var sconceMat = MatBank.Lit("sconce_" + zone, info.accent, 0.4f, 0f, info.accent * 1.3f);
            BoxAt(root, "SconceBack", new Vector3(cx + 2.05f, baseY + 2.38f, side * 5.05f), new Vector3(0.2f, 0.36f, 0.05f), matMetal, null, false);
            BoxAt(root, "Sconce", new Vector3(cx + 2.05f, baseY + 2.33f, side * 4.99f), new Vector3(0.14f, 0.24f, 0.14f), sconceMat, null, false);
            LightAt(root, "DoorSconceLight_" + zone, new Vector3(cx + 2.05f, baseY + 2.35f, side * 4.5f), info.accent, 0.7f, 5f, false, false);
        }

        private static void BuildDoorsAndSigns3(GameManager game, Transform root)
        {
            for (int zone = 0; zone < 10; zone++)
            {
                ZoneInfo info = ZoneInfo.All[zone];
                float cx = ZoneCenterX(zone);
                int side = ZoneSide(zone);
                float baseY = ZoneBaseY(zone);

                BoxAt(root, "ZoneSignPlaque", new Vector3(cx, baseY + 3.16f, side * 4.655f), new Vector3(3.7f, 0.56f, 0.07f), MatBank.Lit("sign_plaque", GameUtil.Hex("1A2030"), 0.35f, 0.15f), null, false);
                BoxAt(root, "ZoneSignAccent", new Vector3(cx - 1.86f, baseY + 3.16f, side * 4.61f), new Vector3(0.09f, 0.42f, 0.04f), MatBank.NewLit(info.accent, 0.5f, 0.1f, info.accent * 1.1f, null, null, "sign_accent_" + zone), null, false);
                Quaternion rot = Quaternion.Euler(0f, side > 0 ? 0f : 180f, 0f);
                MakeText3D("ZoneSign", root, (zone + 1).ToString("00") + "  " + info.name + " · " + info.subtitle, new Vector3(cx - 0.06f, baseY + 3.16f, side * 4.605f), rot, 58f, 0.031f, Color.Lerp(Color.white, info.accent, 0.35f));

                var hinge = new GameObject("DoorHinge_" + zone).transform;
                hinge.SetParent(root, false);
                hinge.position = new Vector3(cx - 1.25f, baseY, side * 4.9f);
                Material uniqueDoorMat = MatBank.NewLit(Color.white, 0.3f, 0.05f, Color.black, MatBank.MakePlanks(GameUtil.Hex("4A3528"), GameUtil.Hex("24170F"), 61 + zone), new Vector2(1f, 1f), "door_" + zone);

                var panel = LocalBox(hinge, "DoorPanel", new Vector3(1.25f, 1.45f, 0f), new Vector3(2.5f, 2.9f, 0.16f), uniqueDoorMat, true);
                Material inlay = MatBank.NewLit(info.accent, 0.5f, 0.25f, info.accent * 0.25f, null, null, "door_inlay_" + zone);
                LocalBox(panel.transform, "InlayT", new Vector3(0f, 1.05f, -side * 0.085f), new Vector3(1.9f, 0.06f, 0.02f), inlay, false);
                LocalBox(panel.transform, "InlayB", new Vector3(0f, -1.05f, -side * 0.085f), new Vector3(1.9f, 0.06f, 0.02f), inlay, false);
                LocalBox(panel.transform, "InlayM", new Vector3(0f, 0f, -side * 0.085f), new Vector3(0.07f, 1.55f, 0.02f), inlay, false);
                LocalBox(panel.transform, "Handle", new Vector3(0.95f, 0.0f, -side * 0.12f), new Vector3(0.07f, 0.28f, 0.08f), matMetal, false);

                Material ledMat = MatBank.NewLit(UIFactory.Red, 0.5f, 0.1f, UIFactory.Red * 1.8f, null, null, "door_led_" + zone);
                SphereAt(panel.transform, "DoorLED", hinge.position + new Vector3(1.25f, 2.42f, -side * 0.12f), 0.15f, ledMat, false);
                var num = MakeText3D("DoorNumber", panel.transform, (zone + 1).ToString("00"), hinge.position + new Vector3(1.25f, 2.0f, -side * 0.095f), rot, 56f, 0.035f, GameUtil.Hex("E8DCC6"));
                num.transform.SetParent(panel.transform, true);

                var door = panel.AddComponent<ZoneDoor>();
                door.Setup(zone, side, hinge, ledMat, uniqueDoorMat);
                game.Doors.Add(door);
            }
        }
    }
}
