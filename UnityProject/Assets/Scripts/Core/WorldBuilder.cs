using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SchoolEscape
{
    /// <summary>
    /// 程序化生成整座学校：走廊 + 10 间主题教室 + 100 个谜题站点。
    /// 不依赖任何外部模型/贴图资源。
    /// </summary>
    public static partial class WorldBuilder
    {
        public const float CorridorHalf = 4.7f;
        public const float RoomCenterZ = 12.5f;
        public const float RoomHalfWidth = 6.7f;
        public static readonly float[] StationX = { -4.9f, -2.45f, 0f, 2.45f, 4.9f };

        // v4 开放校园布局：不再使用一条大走廊。每间教室都是校园里独立的建筑：
        // zone0 门厅、zone1 教务处、zone2 高一(1)班、zone3 化学实验室、zone4 图书馆、zone5 计算机房、
        // zone6 美术教室、zone7 音乐教室、zone8 体育馆、zone9 天文台。
        // 南排房间（side=-1）的门开在北侧、朝向中心广场；北排房间（side=+1）的门开在南侧、同样朝向广场。
        public const float FloorStep = 4.4f;   // 旧三层版本的常量，保留用于旧代码兼容
        public const int FloorCount = 1;
        // v5 按功能成栋布局：
        //  · 明德楼（西南，坐北朝南）  : 00 门厅 / 01 教务处 / 02 高一(1)班
        //  · 科技楼（东南，坐北朝南）  : 03 化学实验室 / 05 计算机房 / 09 天文台
        //  · 博雅楼（西北，坐南朝北）  : 04 图书馆 / 06 美术教室 / 07 音乐教室
        //  · 体育馆（东北，独立场馆）  : 08 体育馆
        // 每栋楼有共享的屋顶、门楣楼名、门廊、立柱和照明，房间不再是散落的小盒子。
        // 同一栋楼里的房间必须是相邻连续的坐标，这样共享屋顶和连续门廊才不会被拉出几十米的空档。
        // 索引就是 zone：0 门厅、1 教务处、2 高一(1)班 | 3 化学实验室、4 图书馆、5 计算机房、6 美术教室、7 音乐教室 | 8 体育馆、9 天文台
        private static readonly float[] ZoneXArr = { -46f, -32f, -18f, -14f, 32f, 0f, 46f, 60f, 44f, 14f };
        private static readonly float[] ZoneDoorZArr = { -12f, -12f, -12f, 18f, -12f, 18f, -12f, -12f, 18f, 18f };
        // side=-1 表示房间位于 -z 一侧（门朝向 +z）；side=+1 表示房间位于 +z 一侧（门朝向 -z）。必须与 DoorZ 一一对应！
        private static readonly int[] ZoneSideArr = { -1, -1, -1, 1, -1, 1, -1, -1, 1, 1 };
        private static readonly float[] ZoneBaseYArr = { 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f };

        public static float ZoneCenterX(int zone) { return ZoneXArr[zone]; }
        public static int ZoneSide(int zone) { return ZoneSideArr[zone]; }
        public static int ZoneFloor(int zone) { return 0; }
        public static float ZoneBaseY(int zone) { return ZoneBaseYArr[zone]; }
        public static float ZoneDoorZ(int zone) { return ZoneDoorZArr[zone]; }
        public static float FloorBaseY(int floor) { return 0f; }
        public static string FloorName(int floor) { return "校园"; }

        /// <summary>房间内一点的世界坐标（t=0 为门口平面，向房间里面递增）。</summary>
        public static Vector3 ZonePoint(int zone, float ox, float y, float t)
        {
            return new Vector3(ZoneCenterX(zone) + ox, ZoneBaseY(zone) + y, ZoneDoorZ(zone) + ZoneSide(zone) * t);
        }

        /// <summary>落在某个房间内部（含门口前后 0.6m）则返回 zone，否则 -1。</summary>
        public static int ZoneAtPoint(Vector3 p)
        {
            for (int z = 0; z < 10; z++)
            {
                float dx = p.x - ZoneCenterX(z);
                if (dx < -6.6f || dx > 6.6f) continue;
                float y0 = ZoneBaseY(z);
                if (p.y < y0 - 0.6f || p.y > y0 + 5.6f) continue;
                float t = (p.z - ZoneDoorZ(z)) * ZoneSide(z);
                if (t > -0.7f && t < 14.9f) return z;
            }
            return -1;
        }

        /// <summary>室外区域名（用于进入区域提示），不在任何指定区域返回 null。</summary>
        public static string OutdoorAreaName(Vector3 p)
        {
            if (p.z < -32f && p.z > -45f && p.x > -37f && p.x < -19f) return "停车棚";
            if (p.x > -73f && p.x < -49f && p.z > -7f && p.z < 13f) return "食堂";
            if (Mathf.Abs(p.x + 8f) < 6f && p.z < -33f) return "校门";
            // 建筑门前的区域优先于操场 / 广场判定，HUD 才会准确显示“博雅楼前”而不是“操场”。
            if (p.z > -13f && p.z < -6.5f && p.x > 24f && p.x < 68f) return "博雅楼前";
            if (p.z > -13f && p.z < -6.5f && p.x > -55f && p.x < -10f) return "明德楼前";
            if (p.z > 10f && p.z < 18f && p.x > -22f && p.x < 22f) return "科技楼前";
            if (p.x > 34f && p.x < 72f && p.z > -10f && p.z < 17f) return "操场";
            if (p.x > -8f && p.z < 17f) return "中央广场";
            return "校园";
        }

        public static Vector3 StationPosition(int zone, int slot)
        {
            float cx = ZoneCenterX(zone);
            int side = ZoneSide(zone);
            float ox = StationX[slot % 5];
            float t = (slot < 5) ? 3.7f : 12.2f;
            return new Vector3(cx + ox, ZoneBaseY(zone), ZoneDoorZ(zone) + side * t);
        }

        // 世界材质（按需缓存）
        private static Material matWallCorridor, matCeiling, matFloorCorridor, matTrim, matDark, matMetal, matWoodDark, matWhite;

        public static void Build(GameManager game)
        {
            MatBank.Init();
            BuildMaterials();
            BuildCampus(game);
        }

        private static void BuildMaterials()
        {
            matWallCorridor = MatBank.Lit("wall_corridor", GameUtil.Hex("93897F"), 0.16f, 0f, null, MatBank.MakeNoise(Color.white, 0.055f, 5), new Vector2(3f, 3f));
            matCeiling = MatBank.Lit("ceiling", GameUtil.Hex("303748"), 0.12f, 0f, null, MatBank.MakeNoise(Color.white, 0.08f, 6), new Vector2(4f, 4f));
            matFloorCorridor = MatBank.Lit("floor_corridor", Color.white, 0.38f, 0f, null, MatBank.MakeTiles(GameUtil.Hex("6B6570"), GameUtil.Hex("3D3B45"), 11), new Vector2(16f, 2.2f));
            matTrim = MatBank.Lit("trim", GameUtil.Hex("3E2F26"), 0.32f, 0.05f);
            matDark = MatBank.Lit("dark", GameUtil.Hex("141823"), 0.3f, 0.1f);
            matMetal = MatBank.Lit("metal", GameUtil.Hex("8993A6"), 0.55f, 0.65f);
            matWoodDark = MatBank.Lit("wood_dark", Color.white, 0.3f, 0f, null, MatBank.MakePlanks(GameUtil.Hex("5A3E2B"), GameUtil.Hex("2F2017"), 21), new Vector2(1f, 1f));
            matWhite = MatBank.Lit("white", GameUtil.Hex("E9E4DA"), 0.25f, 0f);
        }

        private static void SetupAtmosphere()
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.36f, 0.40f, 0.55f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = GameUtil.Hex("0A1222");
            RenderSettings.fogDensity = 0.0085f;

            if (MatBank.SkyShader != null)
            {
                var sky = new Material(MatBank.SkyShader);
                sky.SetColor("_Top", GameUtil.Hex("101A3A"));
                sky.SetColor("_Horizon", GameUtil.Hex("B4603C"));
                sky.SetColor("_Bottom", GameUtil.Hex("080B16"));
                sky.SetFloat("_StarDensity", 0.85f);
                RenderSettings.skybox = sky;
            }

            QualitySettings.shadows = ShadowQuality.All;
            QualitySettings.shadowResolution = ShadowResolution.Medium;
            QualitySettings.shadowDistance = 55f;
            QualitySettings.pixelLightCount = 4;

            var sunGo = new GameObject("DuskLight");
            sunGo.transform.SetParent(null, false);
            sunGo.transform.rotation = Quaternion.Euler(38f, -30f, 0f);
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = GameUtil.Hex("9EB8FF");
            sun.intensity = 0.45f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.55f;
        }

        private static Light LightAt(Transform parent, string name, Vector3 pos, Color color, float intensity, float range, bool shadows = false, bool flicker = false, float flickerAmount = 0.12f)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            var l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
            l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            l.renderMode = LightRenderMode.Auto;
            if (flicker)
            {
                var f = go.AddComponent<FlickerLight>();
                f.baseIntensity = intensity;
                f.amount = flickerAmount;
                f.speed = 0.9f + ((pos.x + 100f) % 1.7f);
            }
            return l;
        }

        // ---------- 基础几何体 ----------

        public static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 pos, Vector3 scale, Material mat, Quaternion? rot = null, bool collider = true)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.rotation = rot ?? Quaternion.identity;
            go.transform.localScale = scale;
            var r = go.GetComponent<Renderer>();
            if (r != null && mat != null) r.sharedMaterial = mat;
            if (!collider)
            {
                var col = go.GetComponent<Collider>();
                if (col != null) Object.Destroy(col);
            }
            return go;
        }

        public static GameObject BoxAt(Transform parent, string name, Vector3 pos, Vector3 size, Material mat, Quaternion? rot = null, bool collider = true)
        {
            return Prim(PrimitiveType.Cube, name, parent, pos, size, mat, rot, collider);
        }

        public static GameObject CylAt(Transform parent, string name, Vector3 pos, float diameter, float height, Material mat, Quaternion? rot = null, bool collider = true)
        {
            return Prim(PrimitiveType.Cylinder, name, parent, pos, new Vector3(diameter, height * 0.5f, diameter), mat, rot, collider);
        }

        public static GameObject SphereAt(Transform parent, string name, Vector3 pos, float diameter, Material mat, bool collider = false)
        {
            return Prim(PrimitiveType.Sphere, name, parent, pos, Vector3.one * diameter, mat, null, collider);
        }

        public static GameObject LocalBox(Transform parent, string name, Vector3 localPos, Vector3 size, Material mat, bool collider = true)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = size;
            var r = go.GetComponent<Renderer>();
            if (r != null && mat != null) r.sharedMaterial = mat;
            if (!collider)
            {
                var col = go.GetComponent<Collider>();
                if (col != null) Object.Destroy(col);
            }
            return go;
        }

        // ---------- 3D 文字 ----------

        private static Material worldTextMat;

        /// <summary>带深度测试的 3D 文字材质：字体渲染不再穿透墙壁/楼板（默认字体材质会无视遮挡显示）。</summary>
        private static Material WorldTextMaterial()
        {
            if (worldTextMat != null) return worldTextMat;
            Shader sh = Resources.Load<Shader>("WorldText");
            if (sh == null) sh = Shader.Find("SchoolEscape/WorldText");
            if (sh == null) return null;
            worldTextMat = new Material(sh);
            worldTextMat.hideFlags = HideFlags.HideAndDontSave;
            return worldTextMat;
        }

        public static TextMesh MakeText3D(string name, Transform parent, string text, Vector3 pos, Quaternion rot, float fontSize, float charSize, Color color, bool billboard = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.rotation = rot;
            var tm = go.AddComponent<TextMesh>();
            tm.font = UIFactory.Font;
            tm.text = text;
            tm.fontSize = Mathf.RoundToInt(fontSize);
            tm.characterSize = charSize;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = color;
            tm.lineSpacing = 1.12f;
            tm.richText = false;
            var mr = go.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                Material wt = WorldTextMaterial();
                if (wt != null && UIFactory.Font != null)
                {
                    wt.mainTexture = UIFactory.Font.material.mainTexture;
                    mr.sharedMaterial = wt;
                }
                else if (UIFactory.Font != null) mr.sharedMaterial = UIFactory.Font.material;
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = false;
            }
            if (billboard) go.AddComponent<Billboard>();
            return tm;
        }

        public static void SignOnBackWall(Transform parent, string name, string text, float cx, int side, float ox, float y, float dzOffset, float fontSize, float charSize, Color color)
        {
            // 贴在教室后墙内侧，面向房间内部
            float rz = side * RoomCenterZ;
            Vector3 pos = new Vector3(cx + ox, y, rz + side * dzOffset);
            Quaternion rot = Quaternion.Euler(0f, side > 0 ? 0f : 180f, 0f);
            MakeText3D(name, parent, text, pos, rot, fontSize, charSize, color);
        }

        private static void BuildCorridor(Transform root)
        {
            // 地面
            BoxAt(root, "CorridorFloor", new Vector3(0f, -0.1f, 0f), new Vector3(73.4f, 0.2f, 9.8f), matFloorCorridor);
            // 天花板
            // 走廊天花板由 WorldFloors 的三层楼板统一生成（带楼梯井洞口），这里不再重复搭建。
            // 两端端墙
            BoxAt(root, "WestEndWall", new Vector3(-36.85f, 1.85f, 0f), new Vector3(0.4f, 3.7f, 9.8f), matWallCorridor);
            BoxAt(root, "EastEndWall", new Vector3(36.85f, 1.85f, 0f), new Vector3(0.4f, 3.7f, 9.8f), matWallCorridor);

            float[] doorCenters = { -24f, -12f, 0f, 12f, 24f };
            for (int s = 0; s < 2; s++)
            {
                int side = s == 0 ? -1 : 1;
                float z = side * 4.85f;
                float start = -36.7f;
                foreach (float cx in doorCenters)
                {
                    float a = start, b = cx - 1.4f;
                    if (b > a + 0.01f)
                    {
                        BoxAt(root, "CorridorWall", new Vector3((a + b) * 0.5f, 1.8f, z), new Vector3(b - a, 3.6f, 0.3f), matWallCorridor);
                    }
                    // 门洞上方过梁
                    BoxAt(root, "DoorLintel", new Vector3(cx, 3.25f, z), new Vector3(2.8f, 0.7f, 0.3f), matWallCorridor);
                    start = cx + 1.4f;
                }
                if (36.7f > start + 0.01f)
                {
                    BoxAt(root, "CorridorWall", new Vector3((start + 36.7f) * 0.5f, 1.8f, z), new Vector3(36.7f - start, 3.6f, 0.3f), matWallCorridor);
                }

                // 走廊墙裙与顶角线，让墙面有层次
                float segStart = -36.7f;
                foreach (float cx in doorCenters)
                {
                    float a = segStart, b = cx - 1.4f;
                    if (b > a + 0.05f)
                    {
                        BoxAt(root, "Wainscot", new Vector3((a + b) * 0.5f, 0.62f, side * 4.665f), new Vector3(b - a, 1.24f, 0.07f), matTrim, null, false);
                        BoxAt(root, "Crown", new Vector3((a + b) * 0.5f, 3.36f, side * 4.67f), new Vector3(b - a, 0.1f, 0.08f), matTrim, null, false);
                    }
                    segStart = cx + 1.4f;
                }
                if (36.7f > segStart + 0.05f)
                {
                    BoxAt(root, "Wainscot", new Vector3((segStart + 36.7f) * 0.5f, 0.62f, side * 4.665f), new Vector3(36.7f - segStart, 1.24f, 0.07f), matTrim, null, false);
                    BoxAt(root, "Crown", new Vector3((segStart + 36.7f) * 0.5f, 3.36f, side * 4.67f), new Vector3(36.7f - segStart, 0.1f, 0.08f), matTrim, null, false);
                }
            }

            // 走廊地毯：一条暗红长毯引导视线
            var runner = MatBank.Lit("runner", GameUtil.Hex("6E2F35"), 0.12f, 0f, null, MatBank.MakeNoise(Color.white, 0.12f, 31), new Vector2(10f, 1f));
            BoxAt(root, "CorridorRunner", new Vector3(0f, 0.015f, 0f), new Vector3(48f, 0.02f, 1.7f), runner, null, false);
            BoxAt(root, "RunnerGoldA", new Vector3(0f, 0.03f, 0.88f), new Vector3(48f, 0.015f, 0.06f), MatBank.Lit("gold_runner", GameUtil.Hex("D9AE55"), 0.5f, 0.4f, GameUtil.Hex("3A2A0C")), null, false);
            BoxAt(root, "RunnerGoldB", new Vector3(0f, 0.03f, -0.88f), new Vector3(48f, 0.015f, 0.06f), MatBank.Lit("gold_runner", GameUtil.Hex("D9AE55"), 0.5f, 0.4f, GameUtil.Hex("3A2A0C")), null, false);
        }

        private static void BuildCorridorProps(Transform root)
        {
            // 公告栏
            var boardTex = MatBank.MakeNoise(GameUtil.Hex("2E5B4A"), 0.1f, 41);
            var boardMat = MatBank.Lit("corridor_board", Color.white, 0.2f, 0f, null, boardTex, new Vector2(2f, 1f));
            BoxAt(root, "NoticeBoardFrame", new Vector3(-31.2f, 2.1f, -4.66f), new Vector3(3.2f, 1.5f, 0.07f), matTrim);
            BoxAt(root, "NoticeBoard", new Vector3(-31.2f, 2.1f, -4.61f), new Vector3(3.0f, 1.3f, 0.05f), boardMat);
            for (int i = 0; i < 5; i++)
            {
                BoxAt(root, "Paper", new Vector3(-32.35f + i * 0.58f, 2.05f + (i % 2) * 0.18f, -4.57f), new Vector3(0.42f, 0.55f, 0.02f), MatBank.Lit("paper_a", GameUtil.Hex("E9E1C9"), 0.1f), Quaternion.Euler(0f, 0f, (i - 2) * 2.5f), false);
            }
            MakeText3D("NoticeTitle", root, "公 告 栏", new Vector3(-31.2f, 2.95f, -4.6f), Quaternion.Euler(0f, 180f, 0f), 62f, 0.03f, UIFactory.Gold);

            // 储物柜、长椅与绿植点缀走廊两侧
            float[] lockX = { -30.2f, -18f, 6f, 18f };
            int[] lockSide = { 1, -1, 1, -1 };
            for (int i = 0; i < lockX.Length; i++)
            {
                BuildLockers(root, lockX[i], lockSide[i]);
            }
            BuildBench(root, -6.2f, 1);
            BuildBench(root, 30.2f, -1);
            BuildBench(root, 30.2f, 1);
            BuildBench(root, -6.2f, -1);
            Plant(root, new Vector3(-35.4f, 0f, -4.0f), 1.15f);
            Plant(root, new Vector3(-35.4f, 0f, 4.0f), 1.0f);
            Plant(root, new Vector3(35.3f, 0f, -4.0f), 1.1f);
            Plant(root, new Vector3(35.3f, 0f, 4.0f), 1.05f);

            // 走廊挂画 / 锦旗
            for (int i = 0; i < 6; i++)
            {
                float x = -30f + i * 12f;
                int side = (i % 2 == 0) ? 1 : -1;
                var bannerMat = MatBank.Lit("banner_" + i, GameUtil.Hex(i % 2 == 0 ? "7D2E3C" : "2E4E6E"), 0.15f);
                BoxAt(root, "Banner", new Vector3(x, 2.55f, side * 4.62f), new Vector3(0.75f, 1.25f, 0.04f), bannerMat, null, false);
                BoxAt(root, "BannerRod", new Vector3(x, 3.2f, side * 4.6f), new Vector3(0.95f, 0.05f, 0.06f), MatBank.Lit("gold_runner", GameUtil.Hex("D9AE55"), 0.5f, 0.4f, GameUtil.Hex("3A2A0C")), null, false);
            }
        }

        private static void BuildLockers(Transform root, float x, int side)
        {
            var mat = MatBank.Lit("locker", GameUtil.Hex("50708A"), 0.4f, 0.35f);
            var dark = MatBank.Lit("locker_dark", GameUtil.Hex("1D2B3A"), 0.35f, 0.3f);
            float z = side * 4.36f;
            for (int i = 0; i < 3; i++)
            {
                float lx = x + (i - 1) * 0.68f;
                BoxAt(root, "Locker", new Vector3(lx, 1.05f, z), new Vector3(0.64f, 2.1f, 0.48f), mat);
                BoxAt(root, "LockerDoor", new Vector3(lx, 1.15f, z - side * 0.245f), new Vector3(0.56f, 1.85f, 0.03f), MatBank.Lit("locker_door", GameUtil.Hex("6487A3"), 0.45f, 0.4f), null, false);
                BoxAt(root, "LockerVent", new Vector3(lx, 1.9f, z - side * 0.265f), new Vector3(0.3f, 0.03f, 0.02f), dark, null, false);
                BoxAt(root, "LockerHandle", new Vector3(lx + 0.18f, 1.25f, z - side * 0.27f), new Vector3(0.05f, 0.16f, 0.04f), matMetal, null, false);
            }
        }

        private static void BuildBench(Transform root, float x, int side)
        {
            float z = side * 4.15f;
            BoxAt(root, "BenchSeat", new Vector3(x, 0.46f, z), new Vector3(2.4f, 0.09f, 0.52f), matWoodDark);
            BoxAt(root, "BenchBack", new Vector3(x, 0.88f, z + side * 0.23f), new Vector3(2.4f, 0.72f, 0.08f), matWoodDark);
            BoxAt(root, "BenchLegA", new Vector3(x - 1.0f, 0.23f, z), new Vector3(0.1f, 0.46f, 0.46f), matMetal);
            BoxAt(root, "BenchLegB", new Vector3(x + 1.0f, 0.23f, z), new Vector3(0.1f, 0.46f, 0.46f), matMetal);
        }

        public static void Plant(Transform root, Vector3 basePos, float scale)
        {
            var potMat = MatBank.Lit("pot", GameUtil.Hex("9A5B43"), 0.3f);
            var leafA = MatBank.Lit("leaf_a", GameUtil.Hex("3F7D5A"), 0.25f);
            var leafB = MatBank.Lit("leaf_b", GameUtil.Hex("5BA576"), 0.25f);
            float s = scale;
            CylAt(root, "Pot", basePos + new Vector3(0f, 0.25f * s, 0f), 0.58f * s, 0.5f * s, potMat, null, false);
            CylAt(root, "Trunk", basePos + new Vector3(0f, 0.72f * s, 0f), 0.11f * s, 0.55f * s, matWoodDark, null, false);
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI * 2f / 6f;
                Vector3 off = new Vector3(Mathf.Cos(a) * 0.34f * s, (1.02f + (i % 2) * 0.18f) * s, Mathf.Sin(a) * 0.34f * s);
                SphereAt(root, "Leaf", basePos + off, 0.48f * s, (i % 2 == 0) ? leafA : leafB, false).transform.localScale = new Vector3(0.6f * s, 0.42f * s, 0.6f * s);
            }
        }

        private static void BuildCorridorLights(Transform root)
        {
            for (int i = 0; i < 6; i++)
            {
                float x = -30f + i * 12f;
                VariantLight(root, x, i % 3 == 1);
            }
        }

        private static void VariantLight(Transform root, float x, bool flicker)
        {
            var lampMat = MatBank.Lit("lamp_warm", GameUtil.Hex("FFF0D0"), 0.4f, 0f, GameUtil.Hex("FFF0D0") * 1.4f);
            BoxAt(root, "CeilingLamp", new Vector3(x, 3.44f, 0f), new Vector3(1.5f, 0.1f, 0.34f), lampMat, null, false);
            BoxAt(root, "CeilingLampRod", new Vector3(x, 3.5f, 0f), new Vector3(0.08f, 0.14f, 0.08f), matMetal, null, false);
            LightAt(root, "CorridorLight", new Vector3(x, 3.1f, 0f), GameUtil.Hex("FFE2B8"), 1.35f, 11.5f, false, flicker, 0.2f);
        }

        // ---------- 房间外壳 ----------

        private static void BuildRoomShell(Transform root, int zone)
        {
            ZoneInfo info = ZoneInfo.All[zone];
            float cx = ZoneCenterX(zone);
            int side = ZoneSide(zone);
            float rz = side * RoomCenterZ;
            var zoneRoot = new GameObject("Zone_" + zone + "_" + info.name).transform;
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
            var wallTex = MatBank.MakeNoise(Color.white, 0.1f, 200 + zone);
            var wallMat = MatBank.Lit("zone_wall_" + zone, info.wall, 0.16f, 0f, null, wallTex, new Vector2(3f, 2f));
            var accentMat = MatBank.Lit("zone_accent_" + zone, info.accent, 0.35f, 0.1f, info.accent * 0.35f);

            // 地面与天花板
            BoxAt(zoneRoot, "RoomFloor", new Vector3(cx, -0.1f, rz), new Vector3(RoomHalfWidth * 2f, 0.2f, 15.4f), floorMat);
            BoxAt(zoneRoot, "RoomCeiling", new Vector3(cx, 3.9f, rz), new Vector3(RoomHalfWidth * 2f, 0.2f, 15.4f), matCeiling);
            // 后墙
            BoxAt(zoneRoot, "BackWall", new Vector3(cx, 1.9f, side * 20.2f), new Vector3(RoomHalfWidth * 2f, 3.8f, 0.4f), wallMat);
            // 侧墙
            BoxAt(zoneRoot, "SideWallA", new Vector3(cx - RoomHalfWidth, 1.9f, rz), new Vector3(0.4f, 3.8f, 15.2f), wallMat);
            BoxAt(zoneRoot, "SideWallB", new Vector3(cx + RoomHalfWidth, 1.9f, rz), new Vector3(0.4f, 3.8f, 15.2f), wallMat);
            // 前墙（走廊侧内表面）：门洞两侧 + 上方
            BoxAt(zoneRoot, "FrontWallL", new Vector3(cx - 4.05f, 1.9f, side * 5.0f), new Vector3(5.3f, 3.8f, 0.14f), wallMat);
            BoxAt(zoneRoot, "FrontWallR", new Vector3(cx + 4.05f, 1.9f, side * 5.0f), new Vector3(5.3f, 3.8f, 0.14f), wallMat);
            BoxAt(zoneRoot, "FrontWallTop", new Vector3(cx, 3.35f, side * 5.0f), new Vector3(2.8f, 0.9f, 0.14f), wallMat);

            // 踢脚线与顶角线
            BoxAt(zoneRoot, "BaseBack", new Vector3(cx, 0.1f, side * 19.96f), new Vector3(13.2f, 0.2f, 0.08f), matTrim, null, false);
            BoxAt(zoneRoot, "CrownBack", new Vector3(cx, 3.72f, side * 19.96f), new Vector3(13.2f, 0.12f, 0.08f), matTrim, null, false);
            BoxAt(zoneRoot, "BaseSideA", new Vector3(cx - 6.46f, 0.1f, rz), new Vector3(0.08f, 0.2f, 14.8f), matTrim, null, false);
            BoxAt(zoneRoot, "BaseSideB", new Vector3(cx + 6.46f, 0.1f, rz), new Vector3(0.08f, 0.2f, 14.8f), matTrim, null, false);

            // 门内框（强调入口）
            BoxAt(zoneRoot, "DoorFrameL", new Vector3(cx - 1.43f, 1.45f, side * 4.94f), new Vector3(0.12f, 2.9f, 0.2f), accentMat, null, false);
            BoxAt(zoneRoot, "DoorFrameR", new Vector3(cx + 1.43f, 1.45f, side * 4.94f), new Vector3(0.12f, 2.9f, 0.2f), accentMat, null, false);
            BoxAt(zoneRoot, "DoorFrameTop", new Vector3(cx, 2.95f, side * 4.94f), new Vector3(2.98f, 0.12f, 0.2f), accentMat, null, false);

            // 后墙两扇窗，透出傍晚的天色
            BuildWindow(zoneRoot, new Vector3(cx - 4.95f, 2.1f, rz + side * 7.42f), side, zone);
            BuildWindow(zoneRoot, new Vector3(cx + 4.95f, 2.1f, rz + side * 7.42f), side, zone);

            // 每间教室一台吊扇（动效）
            BuildCeilingFan(zoneRoot, new Vector3(cx, 3.42f, rz - side * 0.6f), zone);
        }

        private static void BuildWindow(Transform parent, Vector3 pos, int side, int zone, bool beam = false, float baseY = 0f)
        {
            var frameMat = MatBank.Lit("window_frame", GameUtil.Hex("E3D9C4"), 0.25f, 0.05f);
            var glowColor = (zone == 9) ? GameUtil.Hex("9FD0FF", 0.75f) : (zone % 3 == 0 ? GameUtil.Hex("7FA7D9", 0.7f) : GameUtil.Hex("E8A15E", 0.65f));
            var paneMat = MatBank.NewGlow(glowColor, false, "window_pane");
            BoxAt(parent, "WindowFrame", pos, new Vector3(1.32f, 2.1f, 0.1f), frameMat, null, false);
            // 发光玻璃朝向房间的一侧
            BoxAt(parent, "WindowPane", pos + new Vector3(0f, 0f, -side * 0.07f), new Vector3(1.08f, 1.86f, 0.04f), paneMat, null, false);
            BoxAt(parent, "WindowBarV", pos + new Vector3(0f, 0f, -side * 0.105f), new Vector3(0.07f, 1.9f, 0.03f), frameMat, null, false);
            BoxAt(parent, "WindowBarH", pos + new Vector3(0f, 0.15f, -side * 0.105f), new Vector3(1.1f, 0.07f, 0.03f), frameMat, null, false);
            BoxAt(parent, "WindowSill", pos + new Vector3(0f, -1.06f, -side * 0.13f), new Vector3(1.5f, 0.08f, 0.2f), frameMat, null, false);
            // 窗棂遮罩聚光灯：向教室地面投下窗格形状的光斑
            if (beam)
            {
                float cx = ZoneCenterX(zone);
                Vector3 dir = new Vector3((cx - pos.x) * 0.6f, -0.48f, -side * 0.72f);
                Vector3 lp = pos + new Vector3((cx - pos.x) * 0.06f, -0.05f, -side * 0.18f);
                SpotAt(parent, "WindowBeam_" + zone, lp, dir, GameUtil.WithA(glowColor, 1f), 1.55f, 9.5f, 62f, false, true, false);
            }
        }

        private static void BuildCeilingFan(Transform parent, Vector3 pos, int zone)
        {
            var pivot = new GameObject("CeilingFan");
            pivot.transform.SetParent(parent, false);
            pivot.transform.position = pos;
            var hubMat = MatBank.Lit("fan_hub", GameUtil.Hex("3A3F4D"), 0.4f, 0.4f);
            var bladeMat = MatBank.Lit("fan_blade", GameUtil.Hex("6B4F3A"), 0.28f, 0.05f);
            CylAt(pivot.transform, "FanHub", pos, 0.22f, 0.12f, hubMat, null, false);
            for (int i = 0; i < 3; i++)
            {
                float a = i * 120f;
                Quaternion r = Quaternion.Euler(0f, a, 0f);
                Vector3 off = r * Vector3.forward * 0.72f;
                var blade = Prim(PrimitiveType.Cube, "Blade", pivot.transform, pos + off, new Vector3(0.16f, 0.03f, 1.4f), bladeMat, r, false);
                // 把刀片挂在枢轴下，方便整体旋转
                blade.transform.SetParent(pivot.transform, true);
            }
            var spin = pivot.AddComponent<WorldSpin>();
            spin.axis = Vector3.up;
            spin.speed = 38f + zone * 4.5f;
        }

        private static void BuildRoomLighting(Transform root, int zone)
        {
            ZoneInfo info = ZoneInfo.All[zone];
            float cx = ZoneCenterX(zone);
            int side = ZoneSide(zone);
            float rz = side * RoomCenterZ;
            Color c = Color.Lerp(GameUtil.Hex("FFE6C4"), info.accent, 0.32f);
            LightAt(root, "RoomLight_" + zone, new Vector3(cx, 3.3f, rz), c, 1.55f, 11.5f, false, zone % 4 == 2, 0.14f);
            // 房间入口内侧的壁灯
            var sconceMat = MatBank.Lit("sconce_" + zone, info.accent, 0.4f, 0f, info.accent * 1.3f);
            BoxAt(root, "Sconce", new Vector3(cx + 2.05f, 2.35f, side * 5.06f), new Vector3(0.12f, 0.3f, 0.08f), sconceMat, null, false);
        }

        // ---------- 谜题站点 ----------

        private static void BuildStations(GameManager game, Transform root, int zone)
        {
            ZoneInfo info = ZoneInfo.All[zone];
            var zoneRoot = new GameObject("Stations_" + zone).transform;
            zoneRoot.SetParent(root, false);
            var pedestalMat = MatBank.Lit("pedestal_" + zone, GameUtil.Shade(info.wall, 0.55f), 0.3f, 0.05f, null, MatBank.MakeNoise(Color.white, 0.08f, 51 + zone), new Vector2(2f, 2f));
            var topMat = MatBank.Lit("station_top", GameUtil.Hex("2A2E3B"), 0.5f, 0.45f);
            var accentMat = MatBank.Lit("station_accent_" + zone, info.accent, 0.5f, 0.2f, info.accent * 0.9f);

            for (int i = 0; i < game.Puzzles.Length; i++)
            {
                PuzzleDef def = game.Puzzles[i];
                if (def.zone != zone) continue;
                Vector3 pos = StationPosition(zone, def.slot);
                int side = ZoneSide(zone);

                var st = new GameObject("Station_" + def.id + "_" + def.title);
                st.transform.SetParent(zoneRoot, false);
                st.transform.position = pos;
                var station = st.AddComponent<PuzzleStation>();
                var col = st.AddComponent<BoxCollider>();
                col.center = new Vector3(0f, 1.0f, 0f);
                col.size = new Vector3(1.02f, 2.0f, 1.02f);

                // 底座与台面
                LocalBox(st.transform, "Pedestal", new Vector3(0f, 0.46f, 0f), new Vector3(0.84f, 0.92f, 0.84f), pedestalMat, false);
                LocalBox(st.transform, "PedestalTrim", new Vector3(0f, 0.06f, 0f), new Vector3(0.96f, 0.12f, 0.96f), matMetal, false);
                LocalBox(st.transform, "PedestalTop", new Vector3(0f, 0.98f, 0f), new Vector3(1.0f, 0.1f, 1.0f), topMat, false);
                // 朝向走廊一侧的发光饰条
                LocalBox(st.transform, "PedestalGlow", new Vector3(0f, 0.8f, -side * 0.432f), new Vector3(0.46f, 0.08f, 0.03f), accentMat, false);

                // 发光核心
                Color kindColor = GameUtil.KindColor(def.kind);
                Material orbMat = MatBank.NewLit(GameUtil.Shade(kindColor, 0.85f), 0.62f, 0.15f, kindColor * 1.35f, null, null, "orb_" + def.id);
                var orb = SphereAt(st.transform, "Orb", pos + new Vector3(0f, 1.55f, 0f), 0.46f, orbMat, false);
                orb.transform.SetParent(st.transform, true);
                // 轨道环
                Material ringMat = MatBank.NewLit(kindColor, 0.6f, 0.4f, kindColor * 0.6f, null, null, "ring_" + def.id);
                var ring = CylAt(st.transform, "OrbitRing", pos + new Vector3(0f, 1.55f, 0f), 0.78f, 0.035f, ringMat, Quaternion.Euler(24f, 0f, 18f), false);
                ring.transform.SetParent(st.transform, true);
                // 底座小灯（无阴影）
                var lamp = LightAt(st.transform, "OrbLight", pos + new Vector3(0f, 1.72f, 0f), kindColor, 0.65f, 2.4f, false, false);
                // 悬浮标签
                TextMesh label = MakeText3D("StationLabel", zoneRoot, def.title, pos + new Vector3(0f, 2.18f, 0f), Quaternion.identity, 46f, 0.033f, new Color(0.95f, 0.95f, 0.98f), true);
                // 朝向走廊方向的小箭头
                LocalBox(st.transform, "PedestalArrow", new Vector3(0f, 1.2f, -side * 0.43f), new Vector3(0.22f, 0.05f, 0.06f), accentMat, false);

                station.Init(def, orb.transform, orb.transform.localPosition, orb.transform.localEulerAngles, orb.transform, orbMat);
                game.Stations.Add(station);
            }
        }

        // ---------- 门与区域招牌 ----------

        private static void BuildDoorsAndSigns(GameManager game, Transform root)
        {
            for (int zone = 0; zone < 10; zone++)
            {
                ZoneInfo info = ZoneInfo.All[zone];
                float cx = ZoneCenterX(zone);
                int side = ZoneSide(zone);

                // 走廊侧门头招牌
                BoxAt(root, "ZoneSignPlaque", new Vector3(cx, 3.16f, side * 4.655f), new Vector3(3.7f, 0.56f, 0.07f), MatBank.Lit("sign_plaque", GameUtil.Hex("1A2030"), 0.35f, 0.15f), null, false);
                BoxAt(root, "ZoneSignAccent", new Vector3(cx - 1.86f, 3.16f, side * 4.61f), new Vector3(0.09f, 0.42f, 0.04f), MatBank.NewLit(info.accent, 0.5f, 0.1f, info.accent * 1.1f, null, null, "sign_accent_" + zone), null, false);
                Quaternion rot = Quaternion.Euler(0f, side > 0 ? 0f : 180f, 0f);
                MakeText3D("ZoneSign", root, (zone + 1).ToString("00") + "  " + info.name + " · " + info.subtitle, new Vector3(cx - 0.06f, 3.16f, side * 4.605f), rot, 58f, 0.031f, Color.Lerp(Color.white, info.accent, 0.35f));

                // 门
                var hinge = new GameObject("DoorHinge_" + zone).transform;
                hinge.SetParent(root, false);
                hinge.position = new Vector3(cx - 1.25f, 0f, side * 4.9f);
                Material doorMat = MatBank.Lit("door_wood", Color.white, 0.3f, 0.05f, null, MatBank.MakePlanks(GameUtil.Hex("4A3528"), GameUtil.Hex("24170F"), 61 + zone), new Vector2(1f, 1f));
                // 每扇门独立材质，解锁时切换微弱自发光
                Material uniqueDoorMat = MatBank.NewLit(Color.white, 0.3f, 0.05f, Color.black, MatBank.MakePlanks(GameUtil.Hex("4A3528"), GameUtil.Hex("24170F"), 61 + zone), new Vector2(1f, 1f), "door_" + zone);

                var panel = LocalBox(hinge, "DoorPanel", new Vector3(1.25f, 1.45f, 0f), new Vector3(2.5f, 2.9f, 0.16f), uniqueDoorMat, true);
                // 门板装饰线
                Material inlay = MatBank.NewLit(info.accent, 0.5f, 0.25f, info.accent * 0.25f, null, null, "door_inlay_" + zone);
                LocalBox(panel.transform, "InlayT", new Vector3(0f, 1.05f, -side * 0.085f), new Vector3(1.9f, 0.06f, 0.02f), inlay, false);
                LocalBox(panel.transform, "InlayB", new Vector3(0f, -1.05f, -side * 0.085f), new Vector3(1.9f, 0.06f, 0.02f), inlay, false);
                LocalBox(panel.transform, "Handle", new Vector3(0.95f, 0.0f, -side * 0.12f), new Vector3(0.07f, 0.28f, 0.08f), matMetal, false);

                Material ledMat = MatBank.NewLit(UIFactory.Red, 0.5f, 0.1f, UIFactory.Red * 1.8f, null, null, "door_led_" + zone);
                SphereAt(panel.transform, "DoorLED", hinge.position + new Vector3(1.25f, 2.42f, 0f) + new Vector3(0f, 0f, -side * 0.12f), 0.15f, ledMat, false).transform.SetParent(panel.transform, true);
                MakeText3D("DoorNumber", panel.transform, (zone + 1).ToString("00"), hinge.position + new Vector3(1.25f, 2.0f, -side * 0.095f), rot, 56f, 0.035f, GameUtil.Hex("E8DCC6"));
                panel.transform.GetChild(panel.transform.childCount - 1).SetParent(panel.transform, true);

                var door = panel.AddComponent<ZoneDoor>();
                door.Setup(zone, side, hinge, ledMat, uniqueDoorMat);
                game.Doors.Add(door);
            }
        }

        private static void BuildExitGate(Transform root)
        {
            var gateMat = MatBank.Lit("exit_gate", GameUtil.Hex("243447"), 0.45f, 0.4f);
            var glowMat = MatBank.Lit("exit_glow", GameUtil.Hex("8FE3C0"), 0.5f, 0.2f, GameUtil.Hex("6FE0B0") * 1.4f);
            BoxAt(root, "ExitGateL", new Vector3(36.58f, 1.45f, -0.85f), new Vector3(0.12f, 2.9f, 1.55f), gateMat, null, false);
            BoxAt(root, "ExitGateR", new Vector3(36.58f, 1.45f, 0.85f), new Vector3(0.12f, 2.9f, 1.55f), gateMat, null, false);
            BoxAt(root, "ExitGateTop", new Vector3(36.58f, 3.05f, 0f), new Vector3(0.14f, 0.22f, 3.3f), glowMat, null, false);
            BoxAt(root, "ExitGateLamp", new Vector3(36.5f, 3.36f, 0f), new Vector3(0.2f, 0.18f, 1.6f), glowMat, null, false);
            MakeText3D("ExitSign", root, "E X I T", new Vector3(36.44f, 3.36f, 0f), Quaternion.Euler(0f, -90f, 0f), 70f, 0.04f, GameUtil.Hex("B9FFE3"));
            // 校门外的微光
            LightAt(root, "ExitLight", new Vector3(35.6f, 2.2f, 0f), GameUtil.Hex("8FE3C0"), 1.2f, 7f, false, false);

            // 互动触发区（位于校门正前方，不接受墙内）
            var zone = new GameObject("ExitGateTrigger");
            zone.transform.SetParent(root, false);
            zone.transform.position = new Vector3(35.55f, 1.2f, 0f);
            var col = zone.AddComponent<BoxCollider>();
            col.size = new Vector3(0.9f, 2.2f, 2.2f);
            col.isTrigger = false;
            zone.AddComponent<ExitGate>();
            MakeText3D("ExitPrompt3D", root, "校 门", new Vector3(35.95f, 2.55f, 0f), Quaternion.Euler(0f, -90f, 0f), 52f, 0.032f, GameUtil.Hex("E6FFF4"));
        }

        // ---------- 粒子 ----------

        private static void AddDust(Transform parent, Vector3 center, Vector3 size, float rate, int maxParticles)
        {
            var go = new GameObject("DustMotes");
            go.transform.SetParent(parent, false);
            go.transform.position = center;
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.prewarm = true;
            main.playOnAwake = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(7f, 12f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.01f, 0.05f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.025f, 0.06f);
            main.startColor = new ParticleSystem.MinMaxGradient(GameUtil.Hex("FFE8C2", 0.5f), GameUtil.Hex("FFFFFF", 0.25f));
            main.maxParticles = maxParticles;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = 0.004f;
            var em = ps.emission;
            em.enabled = true;
            em.rateOverTime = rate;
            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = size;
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                         new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.65f, 0.2f), new GradientAlphaKey(0.65f, 0.8f), new GradientAlphaKey(0f, 1f) });
            col.color = new ParticleSystem.MinMaxGradient(grad);
            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.12f;
            noise.frequency = 0.2f;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Billboard;
            r.sharedMaterial = MatBank.Glow("dust_material", GameUtil.Hex("FFE7C2", 0.7f), true);
            r.maxParticleSize = 0.15f;
            ps.Play();
        }

        public static void AddRoomDust(Transform parent, float cx, float rz)
        {
            AddDust(parent, new Vector3(cx, 2.0f, rz), new Vector3(11f, 2.6f, 12f), 12f, 35);
        }
    }
}
