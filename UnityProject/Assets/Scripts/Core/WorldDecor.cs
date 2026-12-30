using System.Collections.Generic;
using UnityEngine;

namespace SchoolEscape
{
    public static partial class WorldBuilder
    {
        private static void BuildZoneDecor(Transform root, int zone)
        {
            float cx = ZoneCenterX(zone);
            int side = ZoneSide(zone);
            float rz = side * RoomCenterZ;
            ZoneInfo info = ZoneInfo.All[zone];
            var zoneRoot = new GameObject("Decor_" + zone + "_" + info.name).transform;
            zoneRoot.SetParent(root, false);

            System.Func<float, float, float, Vector3> V = (ox, y, dz) => new Vector3(cx + ox, y, rz + side * dz);

            switch (zone)
            {
                case 0: DecorateLobby(zoneRoot, V, cx, side, rz); break;
                case 1: DecorateAdmin(zoneRoot, V, cx, side, rz); break;
                case 2: DecorateClassroom(zoneRoot, V, cx, side, rz); break;
                case 3: DecorateLab(zoneRoot, V, cx, side, rz); break;
                case 4: DecorateLibrary(zoneRoot, V, cx, side, rz); break;
                case 5: DecorateComputer(zoneRoot, V, cx, side, rz); break;
                case 6: DecorateArt(zoneRoot, V, cx, side, rz); break;
                case 7: DecorateMusic(zoneRoot, V, cx, side, rz); break;
                case 8: DecorateGym(zoneRoot, V, cx, side, rz); break;
                default: DecorateObservatory(zoneRoot, V, cx, side, rz); break;
            }

            AddRoomDust(zoneRoot, cx, rz);
        }

        // ---------- 通用装饰构件 ----------

        private static void WallBoard(Transform parent, float cx, int side, float ox, float y, float dz, float w, float h, Material bg, string text, Color textColor, int fontSize = 54, float charSize = 0.033f, bool frame = true)
        {
            float rz = side * RoomCenterZ;
            Vector3 pos = new Vector3(cx + ox, y, rz + side * dz);
            BoxAt(parent, "WallBoard", pos, new Vector3(w, h, 0.08f), bg, null, false);
            if (frame)
            {
                float t = 0.09f;
                BoxAt(parent, "FrameT", new Vector3(cx + ox, y + h * 0.5f + t * 0.5f, rz + side * (dz - 0.02f)), new Vector3(w + t * 2f, t, 0.12f), matTrim, null, false);
                BoxAt(parent, "FrameB", new Vector3(cx + ox, y - h * 0.5f - t * 0.5f, rz + side * (dz - 0.02f)), new Vector3(w + t * 2f, t, 0.12f), matTrim, null, false);
                BoxAt(parent, "FrameL", new Vector3(cx + ox - w * 0.5f - t * 0.5f, y, rz + side * (dz - 0.02f)), new Vector3(t, h, 0.12f), matTrim, null, false);
                BoxAt(parent, "FrameR", new Vector3(cx + ox + w * 0.5f + t * 0.5f, y, rz + side * (dz - 0.02f)), new Vector3(t, h, 0.12f), matTrim, null, false);
            }
            Vector3 textPos = new Vector3(cx + ox, y, rz + side * (dz - 0.07f));
            Quaternion rot = Quaternion.Euler(0f, side > 0 ? 0f : 180f, 0f);
            MakeText3D("WallBoardText", parent, text, textPos, rot, fontSize, charSize, textColor);
        }

        private static void StudentDesk(Transform parent, Vector3 pos, Material wood, Material metal)
        {
            BoxAt(parent, "DeskTop", pos + new Vector3(0f, 0.74f, 0f), new Vector3(0.86f, 0.05f, 0.62f), wood);
            BoxAt(parent, "DeskBody", pos + new Vector3(0f, 0.38f, 0f), new Vector3(0.76f, 0.66f, 0.52f), wood);
            BoxAt(parent, "DeskLegA", pos + new Vector3(-0.34f, 0.02f, -0.24f), new Vector3(0.07f, 0.04f, 0.07f), metal, null, false);
            BoxAt(parent, "DeskLegB", pos + new Vector3(0.34f, 0.02f, -0.24f), new Vector3(0.07f, 0.04f, 0.07f), metal, null, false);
            // 椅子
            Vector3 cp = pos + new Vector3(0f, 0f, -0.62f);
            BoxAt(parent, "ChairSeat", cp + new Vector3(0f, 0.44f, 0f), new Vector3(0.46f, 0.06f, 0.44f), wood);
            BoxAt(parent, "ChairBack", cp + new Vector3(0f, 0.72f, -0.21f), new Vector3(0.46f, 0.48f, 0.05f), wood);
            BoxAt(parent, "ChairLeg", cp + new Vector3(0f, 0.21f, 0f), new Vector3(0.07f, 0.42f, 0.07f), metal, null, false);
        }

        private static void Bookshelf(Transform parent, Vector3 basePos, float depth, float height, int seed, Material frameMat)
        {
            var rnd = new System.Random(seed);
            Color[] palette =
            {
                GameUtil.Hex("8E3B46"), GameUtil.Hex("2E5E74"), GameUtil.Hex("C9A45C"), GameUtil.Hex("4F7A5B"),
                GameUtil.Hex("6D4C7D"), GameUtil.Hex("B96A3E"), GameUtil.Hex("D7CDBA"), GameUtil.Hex("3D4C7A")
            };
            BoxAt(parent, "ShelfBack", basePos + new Vector3(0f, height * 0.5f, 0f), new Vector3(0.12f, height, depth), frameMat);
            BoxAt(parent, "ShelfTop", basePos + new Vector3(0f, height, 0f), new Vector3(0.7f, 0.09f, depth + 0.08f), frameMat);
            BoxAt(parent, "ShelfBottom", basePos + new Vector3(0f, 0.08f, 0f), new Vector3(0.7f, 0.16f, depth + 0.08f), frameMat);
            BoxAt(parent, "ShelfSideA", basePos + new Vector3(0f, height * 0.5f, -depth * 0.5f), new Vector3(0.7f, height, 0.08f), frameMat);
            BoxAt(parent, "ShelfSideB", basePos + new Vector3(0f, height * 0.5f, depth * 0.5f), new Vector3(0.7f, height, 0.08f), frameMat);
            int levels = 4;
            float usable = height - 0.35f;
            for (int l = 0; l < levels; l++)
            {
                float shelfY = 0.3f + l * (usable / levels);
                BoxAt(parent, "ShelfBoard", basePos + new Vector3(0.02f, shelfY - 0.05f, 0f), new Vector3(0.68f, 0.05f, depth), frameMat, null, false);
                float z = -depth * 0.5f + 0.16f;
                while (z < depth * 0.5f - 0.14f)
                {
                    float thick = 0.055f + (float)rnd.NextDouble() * 0.055f;
                    float bh = 0.3f + (float)rnd.NextDouble() * 0.18f;
                    Color bc = palette[rnd.Next(palette.Length)];
                    Material bm = MatBank.Lit("book_" + bc.ToString("F2"), bc, 0.18f);
                    BoxAt(parent, "Book", basePos + new Vector3(0.24f, shelfY + bh * 0.5f, z + thick * 0.5f), new Vector3(0.46f, bh, thick), bm, null, false);
                    z += thick + 0.012f;
                }
            }
        }

        private static void Splat(Transform parent, Vector3 pos, float diameter, Color color)
        {
            CylAt(parent, "PaintSplat", pos + new Vector3(0f, 0.012f, 0f), diameter, 0.02f, MatBank.Lit("splat_" + color.ToString("F2"), color, 0.25f), null, false);
        }

        private static void MakeRim(Transform parent, Vector3 center, float radius, float tube, Material mat)
        {
            int seg = 10;
            float len = 2f * Mathf.PI * radius / seg + 0.02f;
            for (int i = 0; i < seg; i++)
            {
                float a = i * Mathf.PI * 2f / seg;
                Vector3 p = center + new Vector3(Mathf.Sin(a) * radius, 0f, Mathf.Cos(a) * radius);
                BoxAt(parent, "Rim", p, new Vector3(tube, tube, len), mat, Quaternion.Euler(0f, a * Mathf.Rad2Deg, 0f), false);
            }
        }

        private static void MakePlanet(Transform parent, Vector3 pos, float diameter, Color color, bool ring)
        {
            var mat = MatBank.Lit("planet_" + color.ToString("F2"), color, 0.35f, 0.05f, color * 0.35f);
            var planet = SphereAt(parent, "Planet", pos, diameter, mat, false);
            float stringTop = 3.78f;
            if (pos.y < stringTop - 0.1f)
            {
                float h = stringTop - pos.y;
                CylAt(parent, "PlanetString", pos + new Vector3(0f, diameter * 0.5f + h * 0.5f, 0f), 0.012f, h, MatBank.Lit("string_mat", GameUtil.Hex("808899"), 0.2f), null, false);
            }
            var spin = planet.AddComponent<WorldSpin>();
            spin.axis = Vector3.up; spin.speed = 14f;
            if (ring)
            {
                var ringMat = MatBank.Lit("planet_ring", GameUtil.Hex("E8C98E"), 0.5f, 0.1f, GameUtil.Hex("4A3418"));
                CylAt(parent, "PlanetRing", pos, diameter * 2.02f, 0.025f, ringMat, Quaternion.Euler(18f, 0f, 14f), false);
            }
        }

        // ---------- 各区域装饰 ----------

        private static void DecorateLobby(Transform p, System.Func<float, float, float, Vector3> V, float cx, int side, float rz)
        {
            var boardMat = MatBank.Lit("lobby_board", GameUtil.Hex("13223B"), 0.25f, 0f, GameUtil.Hex("13223B") * 0.25f);
            WallBoard(p, cx, side, 0f, 2.15f, 7.45f, 4.2f, 2.1f, boardMat, "欢迎来到\n放学后的校园\n\n解开谜题，找到离开的门", GameUtil.Hex("F4D58A"), 56, 0.035f);

            // 接待台（靠左墙）
            var counter = MatBank.Lit("lobby_counter", GameUtil.Hex("4A3329"), 0.3f, 0.05f);
            BoxAt(p, "Counter", V(-5.95f, 0.5f, -0.3f), new Vector3(0.95f, 1.0f, 2.8f), counter);
            BoxAt(p, "CounterTop", V(-5.95f, 1.04f, -0.3f), new Vector3(1.06f, 0.08f, 2.92f), matWoodDark);
            BoxAt(p, "CounterAccent", V(-5.46f, 0.62f, -0.3f), new Vector3(0.03f, 0.12f, 2.5f), MatBank.Lit("lobby_accent", ZoneInfo.All[0].accent, 0.4f, 0.1f, ZoneInfo.All[0].accent * 0.7f), null, false);
            SphereAt(p, "DeskBell", V(-5.8f, 1.19f, 0.3f), 0.2f, MatBank.Lit("gold_runner", GameUtil.Hex("D9AE55"), 0.5f, 0.4f, GameUtil.Hex("3A2A0C")), false);
            BoxAt(p, "DeskPapers", V(-5.85f, 1.1f, -0.7f), new Vector3(0.4f, 0.04f, 0.55f), MatBank.Lit("paper_a", GameUtil.Hex("E9E1C9"), 0.1f), null, false);
            BoxAt(p, "DeskPapers2", V(-5.88f, 1.14f, -0.68f), new Vector3(0.36f, 0.03f, 0.5f), MatBank.Lit("paper_b", GameUtil.Hex("D9D0B8"), 0.1f), Quaternion.Euler(0f, 8f, 0f), false);

            // 奖杯陈列柜（右后角）
            BoxAt(p, "TrophyCabinet", V(5.55f, 0.98f, 6.4f), new Vector3(1.35f, 1.9f, 0.42f), matWoodDark);
            BoxAt(p, "TrophyGlass", V(5.55f, 1.06f, 6.16f), new Vector3(1.15f, 1.55f, 0.03f), MatBank.NewGlow(GameUtil.Hex("A6C8FF", 0.18f), false, "trophy_glass"), null, false);
            var gold = MatBank.Lit("trophy_gold", GameUtil.Hex("E7BC4F"), 0.62f, 0.55f, GameUtil.Hex("4A3208"));
            for (int i = 0; i < 3; i++)
            {
                float ox = 5.15f + i * 0.4f;
                CylAt(p, "TrophyBase", V(ox, 0.58f, 6.4f), 0.18f, 0.14f, matDark, null, false);
                SphereAt(p, "TrophyCup", V(ox, 0.86f + (i % 2) * 0.12f, 6.4f), 0.22f, gold, false);
            }
            // 等候长椅
            BoxAt(p, "LobbyBenchSeat", V(5.75f, 0.47f, -0.7f), new Vector3(0.7f, 0.08f, 2.4f), matWoodDark);
            BoxAt(p, "LobbyBenchLegA", V(5.75f, 0.22f, -1.65f), new Vector3(0.5f, 0.45f, 0.1f), matMetal, null, false);
            BoxAt(p, "LobbyBenchLegB", V(5.75f, 0.22f, 0.25f), new Vector3(0.5f, 0.45f, 0.1f), matMetal, null, false);
            Plant(p, V(-5.9f, 0f, 6.55f), 0.9f);
            Plant(p, V(5.7f, 0f, -6.55f), 0.75f);
        }

        private static void DecorateAdmin(Transform p, System.Func<float, float, float, Vector3> V, float cx, int side, float rz)
        {
            var cork = MatBank.Lit("admin_cork", Color.white, 0.15f, 0f, null, MatBank.MakeNoise(GameUtil.Hex("B88A5A"), 0.18f, 51), new Vector2(2f, 1f));
            WallBoard(p, cx, side, 0f, 2.15f, 7.45f, 4.2f, 1.9f, cork, "教务处公告\n\n① 放学后请勿逗留\n② 档案一律不得外借\n③ 谜题答案请自行寻找", GameUtil.Hex("2A1D12"), 52, 0.032f);

            // 公告栏上的便签
            var paperA = MatBank.Lit("paper_a", GameUtil.Hex("E9E1C9"), 0.1f);
            var paperB = MatBank.Lit("paper_b", GameUtil.Hex("D9D0B8"), 0.1f);
            float rz0 = side * RoomCenterZ;
            for (int i = 0; i < 6; i++)
            {
                float ox = (i % 2 == 0) ? -1.72f : 1.72f;
                float y = 1.55f + (i / 2) * 0.52f;
                BoxAt(p, "PinnedPaper", new Vector3(cx + ox, y, rz0 + side * 7.38f), new Vector3(0.36f, 0.42f, 0.015f), (i % 2 == 0) ? paperA : paperB, Quaternion.Euler(0f, 0f, (i - 2) * 3.2f), false);
            }

            // 档案柜（左墙）
            var cabMat = MatBank.Lit("filing_cabinet", GameUtil.Hex("6C7890"), 0.38f, 0.45f);
            var cabDark = MatBank.Lit("filing_dark", GameUtil.Hex("39465A"), 0.35f, 0.35f);
            float[] dzs = { -1.8f, -0.55f, 0.7f };
            for (int i = 0; i < dzs.Length; i++)
            {
                BoxAt(p, "FilingCabinet", V(-6.0f, 0.95f, dzs[i]), new Vector3(0.72f, 1.85f, 1.1f), cabMat);
                for (int d = 0; d < 3; d++)
                {
                    BoxAt(p, "Drawer", V(-5.63f, 0.48f + d * 0.58f, dzs[i]), new Vector3(0.03f, 0.48f, 0.96f), cabDark, null, false);
                    BoxAt(p, "DrawerHandle", V(-5.6f, 0.58f + d * 0.58f, dzs[i]), new Vector3(0.04f, 0.05f, 0.28f), matMetal, null, false);
                }
            }

            // 教师办公桌（右墙）
            BoxAt(p, "TeacherDeskTop", V(5.85f, 0.82f, 0.0f), new Vector3(0.95f, 0.08f, 2.4f), matWoodDark);
            BoxAt(p, "TeacherDeskBody", V(5.88f, 0.4f, 0.0f), new Vector3(0.82f, 0.76f, 2.1f), matWoodDark);
            // 显示器
            BoxAt(p, "AdminMonitor", V(5.95f, 1.12f, 0.42f), new Vector3(0.08f, 0.46f, 0.72f), matDark);
            BoxAt(p, "AdminScreen", V(5.9f, 1.12f, 0.42f), new Vector3(0.02f, 0.36f, 0.6f), MatBank.Lit("admin_screen", GameUtil.Hex("173B63"), 0.4f, 0f, GameUtil.Hex("2E79C9") * 0.9f), null, false);
            BoxAt(p, "AdminKeyboard", V(5.72f, 0.89f, 0.42f), new Vector3(0.34f, 0.04f, 0.48f), matDark, null, false);
            BoxAt(p, "AdminPrinter", V(5.8f, 0.98f, -0.55f), new Vector3(0.5f, 0.25f, 0.6f), MatBank.Lit("printer", GameUtil.Hex("D5D5D0"), 0.35f, 0.1f));
            CylAt(p, "CoffeeCup", V(5.72f, 0.95f, 1.25f), 0.13f, 0.16f, matWhite, null, false);
            // 椅子
            BoxAt(p, "AdminChairSeat", V(4.85f, 0.46f, 0.1f), new Vector3(0.52f, 0.08f, 0.52f), matDark);
            BoxAt(p, "AdminChairBack", V(5.08f, 0.82f, 0.1f), new Vector3(0.08f, 0.62f, 0.5f), matDark);
            BoxAt(p, "AdminChairLeg", V(4.85f, 0.23f, 0.1f), new Vector3(0.08f, 0.46f, 0.08f), matMetal, null, false);
            Plant(p, V(-5.9f, 0f, 6.55f), 0.82f);
        }

        private static void DecorateClassroom(Transform p, System.Func<float, float, float, Vector3> V, float cx, int side, float rz)
        {
            var chalk = MatBank.Lit("chalkboard", Color.white, 0.12f, 0f, null, MatBank.MakeChalkboard(), new Vector2(2f, 1f));
            WallBoard(p, cx, side, 0f, 2.1f, 7.45f, 4.2f, 1.95f, chalk, "放学了……\n但门还锁着。\n解开谜题，找到出口。", GameUtil.Hex("ECEDE4"), 56, 0.034f);
            BoxAt(p, "ChalkTray", V(0f, 1.02f, 7.3f), new Vector3(4.4f, 0.06f, 0.16f), matTrim, null, false);
            BoxAt(p, "ChalkA", V(-0.9f, 1.07f, 7.3f), new Vector3(0.1f, 0.03f, 0.03f), matWhite, Quaternion.Euler(0f, 30f, 0f), false);
            BoxAt(p, "ChalkB", V(0.4f, 1.07f, 7.3f), new Vector3(0.08f, 0.03f, 0.03f), MatBank.Lit("chalk_yellow", GameUtil.Hex("F1DC8A"), 0.2f), Quaternion.Euler(0f, -20f, 0f), false);

            // 教师讲台
            BoxAt(p, "TeacherDeskBody", V(0.2f, 0.42f, 6.6f), new Vector3(1.8f, 0.78f, 0.55f), matWoodDark);
            BoxAt(p, "TeacherDeskTop", V(0.2f, 0.85f, 6.6f), new Vector3(2.0f, 0.08f, 0.66f), matWoodDark);
            BoxAt(p, "TeacherBookA", V(-0.25f, 0.94f, 6.6f), new Vector3(0.42f, 0.07f, 0.3f), MatBank.Lit("book_red", GameUtil.Hex("8E3B46"), 0.2f), Quaternion.Euler(0f, 12f, 0f), false);
            BoxAt(p, "TeacherBookB", V(-0.25f, 1.0f, 6.6f), new Vector3(0.38f, 0.06f, 0.28f), MatBank.Lit("book_blue", GameUtil.Hex("2E5E74"), 0.2f), Quaternion.Euler(0f, -8f, 0f), false);
            SphereAt(p, "TeacherApple", V(0.55f, 0.98f, 6.55f), 0.17f, MatBank.Lit("apple", GameUtil.Hex("C94A45"), 0.45f, 0f, GameUtil.Hex("3A0808")), false);
            // 粉笔盒
            BoxAt(p, "ChalkBox", V(0.95f, 0.93f, 6.58f), new Vector3(0.28f, 0.1f, 0.2f), MatBank.Lit("chalk_box", GameUtil.Hex("D9C79A"), 0.2f), null, false);

            // 两侧的学生课桌
            Material deskWood = MatBank.Lit("student_desk", Color.white, 0.3f, 0f, null, MatBank.MakePlanks(GameUtil.Hex("8A5F3D"), GameUtil.Hex("4E3320"), 72), new Vector2(0.6f, 0.4f));
            float[] dzs = { -1.3f, 0.75f };
            for (int s = 0; s < 2; s++)
            {
                float ox = s == 0 ? -5.6f : 5.6f;
                for (int i = 0; i < dzs.Length; i++)
                {
                    StudentDesk(p, V(ox, 0f, dzs[i]), deskWood, matMetal);
                    // 桌上放本书
                    BoxAt(p, "StudentBook", V(ox + (i == 0 ? 0.12f : -0.1f), 0.81f, dzs[i] + 0.05f), new Vector3(0.34f, 0.05f, 0.26f), MatBank.Lit("student_book", GameUtil.Hex("557A9B"), 0.2f), Quaternion.Euler(0f, i * 14f - 7f, 0f), false);
                }
            }

            // 后墙挂钟
            CylAt(p, "ClockRim", V(0f, 3.42f, 7.45f), 0.72f, 0.06f, matDark, Quaternion.Euler(90f, 0f, 0f), false);
            CylAt(p, "ClockFace", V(0f, 3.42f, 7.39f), 0.62f, 0.05f, matWhite, Quaternion.Euler(90f, 0f, 0f), false);
            BoxAt(p, "ClockHandH", V(0f, 3.42f, 7.34f), new Vector3(0.035f, 0.26f, 0.02f), matDark, Quaternion.Euler(0f, 0f, 238f), false);
            BoxAt(p, "ClockHandM", V(0f, 3.42f, 7.33f), new Vector3(0.025f, 0.36f, 0.02f), matDark, Quaternion.Euler(0f, 0f, 130f), false);

            // 书包
            BoxAt(p, "Backpack", V(2.7f, 0.32f, -6.6f), new Vector3(0.42f, 0.56f, 0.24f), MatBank.Lit("backpack", GameUtil.Hex("B04A4A"), 0.2f), Quaternion.Euler(0f, 20f, 0f));
            BoxAt(p, "BackpackStrap", V(2.7f, 0.32f, -6.72f), new Vector3(0.08f, 0.5f, 0.04f), matDark, null, false);
            Plant(p, V(-5.85f, 0f, 6.55f), 0.7f);
        }

        private static void DecorateLab(Transform p, System.Func<float, float, float, Vector3> V, float cx, int side, float rz)
        {
            var chalk = MatBank.Lit("chalkboard_green", Color.white, 0.14f, 0f, null, MatBank.MakeNoise(GameUtil.Hex("173B33"), 0.16f, 133), new Vector2(2f, 1f));
            WallBoard(p, cx, side, 0f, 2.12f, 7.45f, 4.2f, 1.9f, chalk, "实验守则\n\n① 护目镜必须佩戴\n② 试剂不可随意混合\n③ H₂O 不是最终答案", GameUtil.Hex("D7F3E4"), 50, 0.031f);

            // 两侧实验台 + 彩色试剂瓶
            Color[] liquidColors = { GameUtil.Hex("5BD38A"), GameUtil.Hex("57B7E8"), GameUtil.Hex("F0A35E"), GameUtil.Hex("B58BE0"), GameUtil.Hex("E86A6A"), GameUtil.Hex("6FD6C8") };
            var topMat = MatBank.Lit("lab_top", GameUtil.Hex("2A333A"), 0.4f, 0.2f);
            var cabMat = MatBank.Lit("lab_cab", GameUtil.Hex("9AA7A2"), 0.3f, 0.2f);
            for (int s = 0; s < 2; s++)
            {
                float ox = s == 0 ? -5.85f : 5.85f;
                BoxAt(p, "LabBenchTop", V(ox, 0.94f, -0.4f), new Vector3(1.0f, 0.08f, 2.8f), topMat);
                BoxAt(p, "LabBenchBase", V(ox, 0.45f, -0.4f), new Vector3(0.85f, 0.9f, 2.55f), cabMat);
                for (int b = 0; b < 5; b++)
                {
                    float dz = -1.55f + b * 0.55f;
                    float dx = ox + (b % 2 == 0 ? -0.12f : 0.14f);
                    float h = 0.26f + (b % 3) * 0.07f;
                    Color lc = liquidColors[(b + s * 3) % liquidColors.Length];
                    var glass = MatBank.Lit("lab_glass", GameUtil.Hex("27313B", 0.85f), 0.6f, 0.2f);
                    CylAt(p, "BottleBody", V(dx, 0.98f + 0.34f, dz), 0.17f, 0.68f, glass, null, false);
                    CylAt(p, "BottleLiquid", V(dx, 0.98f + h * 0.5f + 0.03f, dz), 0.18f, h, MatBank.Lit("liquid_" + lc.ToString("F2"), lc, 0.5f, 0f, lc * 0.45f), null, false);
                    CylAt(p, "BottleCap", V(dx, 1.36f, dz), 0.1f, 0.08f, matDark, null, false);
                }
            }

            // 通风橱（右后角）
            BoxAt(p, "FumeHoodBody", V(5.4f, 1.1f, 6.45f), new Vector3(1.5f, 2.2f, 0.8f), MatBank.Lit("fumehood", GameUtil.Hex("5B6B6A"), 0.35f, 0.25f));
            BoxAt(p, "FumeHoodGlass", V(5.4f, 1.55f, 6.02f), new Vector3(1.2f, 0.95f, 0.04f), MatBank.NewGlow(GameUtil.Hex("8FE0C0", 0.28f), false, "fume_glass"), null, false);
            BoxAt(p, "FumeHoodFrame", V(5.4f, 2.08f, 6.0f), new Vector3(1.3f, 0.08f, 0.08f), matMetal, null, false);
            BoxAt(p, "FumeHoodVent", V(5.4f, 2.3f, 6.45f), new Vector3(0.55f, 0.22f, 0.55f), matMetal, null, false);

            // 水槽（左后角）
            BoxAt(p, "SinkCabinet", V(-5.4f, 0.45f, 6.45f), new Vector3(1.45f, 0.9f, 0.72f), cabMat);
            BoxAt(p, "SinkTop", V(-5.4f, 0.93f, 6.45f), new Vector3(1.55f, 0.06f, 0.8f), topMat);
            BoxAt(p, "SinkBasin", V(-5.4f, 0.965f, 6.45f), new Vector3(0.9f, 0.02f, 0.45f), matDark, null, false);
            CylAt(p, "FaucetStem", V(-5.4f, 1.16f, 6.68f), 0.06f, 0.36f, matMetal, null, false);
            BoxAt(p, "FaucetArm", V(-5.4f, 1.34f, 6.56f), new Vector3(0.06f, 0.06f, 0.26f), matMetal, null, false);

            // 墙上的元素周期表风格海报
            var poster = MatBank.Lit("periodic", Color.white, 0.15f, 0f, null, MatBank.MakeTiles(GameUtil.Hex("3C6E8F"), GameUtil.Hex("152C3D"), 177), new Vector2(1f, 1f));
            BoxAt(p, "PeriodicTable", V(-6.42f, 2.2f, -0.5f), new Vector3(0.05f, 1.25f, 2.2f), poster, null, false);
        }

        private static void DecorateLibrary(Transform p, System.Func<float, float, float, Vector3> V, float cx, int side, float rz)
        {
            var board = MatBank.Lit("library_board", GameUtil.Hex("2B1D15"), 0.3f, 0.1f, GameUtil.Hex("1B0F08") * 0.4f);
            WallBoard(p, cx, side, 0f, 2.15f, 7.45f, 4.2f, 1.95f, board, "借 阅 须 知\n\n安静。\n每本书都记得\n被翻开的顺序。", GameUtil.Hex("E9D8B4"), 52, 0.033f);

            var frameMat = MatBank.Lit("shelf_wood", Color.white, 0.3f, 0.05f, null, MatBank.MakePlanks(GameUtil.Hex("4A2E1E"), GameUtil.Hex("23140B"), 144), new Vector2(1f, 1f));
            for (int s = 0; s < 2; s++)
            {
                float ox = s == 0 ? -6.02f : 6.02f;
                Bookshelf(p, V(ox, 0f, -1.85f), 1.75f, 2.55f, 300 + s * 10 + 1, frameMat);
                Bookshelf(p, V(ox, 0f, 0.45f), 1.75f, 2.55f, 300 + s * 10 + 2, frameMat);
            }

            // 后角阅读桌 + 台灯
            CylAt(p, "ReadingTableTop", V(4.5f, 0.77f, 6.3f), 1.35f, 0.08f, matWoodDark);
            CylAt(p, "ReadingTableLeg", V(4.5f, 0.4f, 6.3f), 0.14f, 0.76f, matWoodDark);
            CylAt(p, "ReadingLampBase", V(4.5f, 0.84f, 6.3f), 0.22f, 0.06f, matMetal, null, false);
            CylAt(p, "ReadingLampStem", V(4.5f, 1.08f, 6.3f), 0.05f, 0.44f, matMetal, null, false);
            var lampC = GameUtil.Hex("FFE2A8");
            SphereAt(p, "ReadingLampBulb", V(4.5f, 1.34f, 6.3f), 0.24f, MatBank.Lit("reading_bulb", lampC, 0.4f, 0f, lampC * 1.5f), false);
            LightAt(p, "ReadingLampLight", V(4.5f, 1.55f, 6.1f), lampC, 0.8f, 3.6f, false, false);
            SphereAt(p, "LibraryGlobe", V(4.25f, 1.03f, 6.15f), 0.32f, MatBank.Lit("globe", GameUtil.Hex("3E7B9E"), 0.4f, 0.1f, GameUtil.Hex("0F2838")), false);
            BoxAt(p, "OpenBook", V(4.82f, 0.84f, 6.35f), new Vector3(0.38f, 0.03f, 0.28f), matWhite, Quaternion.Euler(0f, 23f, 0f), false);
            // 地上的书堆
            for (int i = 0; i < 3; i++)
            {
                BoxAt(p, "FloorBook", V(-4.9f, 0.06f + i * 0.085f, -6.05f), new Vector3(0.42f, 0.075f, 0.3f), MatBank.Lit("floor_book_" + i, GameUtil.Hex(i % 2 == 0 ? "7A4A35" : "395A72"), 0.2f), Quaternion.Euler(0f, i * 14f, 0f));
            }
            Plant(p, V(5.6f, 0f, -6.55f), 0.8f);
        }

        private static void DecorateComputer(Transform p, System.Func<float, float, float, Vector3> V, float cx, int side, float rz)
        {
            var bg = MatBank.Lit("computer_board", GameUtil.Hex("0A1A2A"), 0.35f, 0.1f, GameUtil.Hex("15385A") * 0.7f, MatBank.MakeScreen(), new Vector2(2f, 1f));
            WallBoard(p, cx, side, 0f, 2.1f, 7.45f, 4.2f, 1.95f, bg, "FIREWALL // LEVEL 04\n\n> ACCESS: LOCKED\n> HINT: 10101 = ?\n> 输入密码，继续前进", GameUtil.Hex("9AD8FF"), 50, 0.031f);

            var screenMat = MatBank.Lit("pc_screen", GameUtil.Hex("0B2438"), 0.4f, 0f, GameUtil.Hex("3D8FD1") * 0.9f, MatBank.MakeScreen(), new Vector2(1f, 1f));
            var deskMat = MatBank.Lit("pc_desk", GameUtil.Hex("2B3440"), 0.35f, 0.15f);
            for (int s = 0; s < 2; s++)
            {
                float ox = s == 0 ? -5.88f : 5.88f;
                float[] dzs = { -1.4f, 0.45f };
                for (int i = 0; i < dzs.Length; i++)
                {
                    float dz = dzs[i];
                    BoxAt(p, "ComputerDesk", V(ox, 0.78f, dz), new Vector3(0.95f, 0.07f, 1.25f), deskMat);
                    BoxAt(p, "ComputerDeskLegA", V(ox, 0.38f, dz - 0.52f), new Vector3(0.8f, 0.76f, 0.08f), deskMat);
                    BoxAt(p, "ComputerDeskLegB", V(ox, 0.38f, dz + 0.52f), new Vector3(0.8f, 0.76f, 0.08f), deskMat);
                    BoxAt(p, "MonitorBack", V(ox + (s == 0 ? -0.05f : 0.05f), 1.14f, dz + 0.08f), new Vector3(0.1f, 0.46f, 0.72f), matDark);
                    BoxAt(p, "MonitorStand", V(ox, 0.89f, dz + 0.08f), new Vector3(0.2f, 0.18f, 0.16f), matDark, null, false);
                    BoxAt(p, "MonitorScreen", V(ox + (s == 0 ? 0.015f : -0.015f), 1.14f, dz + 0.08f), new Vector3(0.02f, 0.36f, 0.62f), screenMat, null, false);
                    BoxAt(p, "Keyboard", V(ox + (s == 0 ? 0.22f : -0.22f), 0.84f, dz + 0.08f), new Vector3(0.16f, 0.04f, 0.48f), matDark, null, false);
                    // 机箱
                    BoxAt(p, "PCTower", V(ox, 0.42f, dz + 0.5f), new Vector3(0.38f, 0.74f, 0.4f), matDark);
                    BoxAt(p, "PCTowerGlow", V(ox + (s == 0 ? 0.2f : -0.2f), 0.55f, dz + 0.5f), new Vector3(0.02f, 0.06f, 0.26f), MatBank.Lit("pc_glow_cyan", GameUtil.Hex("5DD5FF"), 0.4f, 0f, GameUtil.Hex("5DD5FF") * 1.2f), null, false);
                }
            }

            // 服务器机柜（右后角）
            BoxAt(p, "ServerRack", V(5.35f, 1.1f, 6.45f), new Vector3(1.15f, 2.2f, 0.75f), MatBank.Lit("server_rack", GameUtil.Hex("101722"), 0.45f, 0.4f));
            BoxAt(p, "ServerRackFront", V(5.35f, 1.1f, 6.05f), new Vector3(0.98f, 1.95f, 0.03f), MatBank.Lit("server_front", GameUtil.Hex("1C2633"), 0.3f, 0.2f), null, false);
            for (int i = 0; i < 7; i++)
            {
                Color ledColor = i % 3 == 0 ? GameUtil.Hex("67E39A") : (i % 3 == 1 ? GameUtil.Hex("58BFF0") : GameUtil.Hex("F07171"));
                BoxAt(p, "ServerLED", V(5.05f + (i % 3) * 0.28f, 1.85f - (i / 3) * 0.42f, 6.02f), new Vector3(0.12f, 0.035f, 0.02f), MatBank.Lit("server_led_" + i % 3, ledColor, 0.4f, 0f, ledColor * 1.6f), null, false);
                BoxAt(p, "ServerSlot", V(5.15f, 1.68f - (i / 3) * 0.42f, 6.025f), new Vector3(0.7f, 0.05f, 0.02f), matDark, null, false);
            }
            LightAt(p, "ServerGlow", V(5.2f, 1.85f, 5.55f), GameUtil.Hex("58BFF0"), 0.8f, 3.8f, false, false);
        }

        private static void DecorateArt(Transform p, System.Func<float, float, float, Vector3> V, float cx, int side, float rz)
        {
            var canvasTex = MatBank.MakeCanvas(GameUtil.Hex("EBDFCB"), GameUtil.Hex("E5899D"), GameUtil.Hex("6FB4D8"), 88);
            var boardMat = MatBank.Lit("art_board", Color.white, 0.2f, 0f, null, canvasTex, new Vector2(2f, 2f));
            WallBoard(p, cx, side, 0f, 2.12f, 7.45f, 4.2f, 1.95f, boardMat, "美术教室\n\n颜色不会说谎\n把看见的\n按顺序放好", GameUtil.Hex("2A2330"), 54, 0.034f);

            // 画架（左右后角）
            Vector3[] easelPos = { V(-4.35f, 0f, 6.35f), V(4.35f, 0f, 6.35f) };
            Color[][] paints =
            {
                new[] { GameUtil.Hex("E9A0A8"), GameUtil.Hex("F4CE73"), GameUtil.Hex("6C8FC9") },
                new[] { GameUtil.Hex("79C6B0"), GameUtil.Hex("C69BDC"), GameUtil.Hex("F0A35E") }
            };
            for (int e = 0; e < 2; e++)
            {
                Vector3 b = easelPos[e];
                var ctex = MatBank.MakeCanvas(GameUtil.Hex("EFE4D0"), paints[e][0], paints[e][1], 500 + e);
                var cmat = MatBank.Lit("easel_canvas_" + e, Color.white, 0.18f, 0f, null, ctex);
                Quaternion lean = Quaternion.Euler(side * 8f, 0f, 0f);
                BoxAt(p, "EaselCanvas", b + new Vector3(0f, 1.45f, 0f), new Vector3(1.05f, 1.35f, 0.06f), cmat, lean, false);
                BoxAt(p, "EaselBoard", b + new Vector3(0f, 1.45f, side * 0.02f), new Vector3(1.2f, 1.5f, 0.05f), matWoodDark, lean, false);
                BoxAt(p, "EaselLegL", b + new Vector3(-0.36f, 0.8f, 0.05f), new Vector3(0.06f, 1.6f, 0.06f), matWoodDark, null, false);
                BoxAt(p, "EaselLegR", b + new Vector3(0.36f, 0.8f, 0.05f), new Vector3(0.06f, 1.6f, 0.06f), matWoodDark, null, false);
                BoxAt(p, "EaselCross", b + new Vector3(0f, 0.72f, -side * 0.02f), new Vector3(0.95f, 0.07f, 0.07f), matWoodDark, null, false);
                BoxAt(p, "EaselTray", b + new Vector3(0f, 0.82f, -side * 0.1f), new Vector3(1.15f, 0.06f, 0.16f), matWoodDark, null, false);
            }

            // 地上的颜料渍
            Splat(p, V(3.35f, 0f, 6.1f), 1.05f, GameUtil.Hex("E88AA0"));
            Splat(p, V(-3.3f, 0f, 6.05f), 0.85f, GameUtil.Hex("70B8D8"));
            Splat(p, V(-5.3f, 0f, -5.95f), 0.7f, GameUtil.Hex("F2C85E"));
            Splat(p, V(5.3f, 0f, -6.0f), 0.6f, GameUtil.Hex("8FCFAF"));

            // 颜料罐矮柜
            BoxAt(p, "PaintCabinet", V(-5.82f, 0.38f, -6.35f), new Vector3(0.85f, 0.76f, 0.95f), matWoodDark);
            BoxAt(p, "PaintCabinetTop", V(-5.82f, 0.78f, -6.35f), new Vector3(0.95f, 0.06f, 1.05f), matWoodDark);
            Color[] jarColors = { GameUtil.Hex("E86A6A"), GameUtil.Hex("F2C85E"), GameUtil.Hex("6DB7E0"), GameUtil.Hex("76D29B"), GameUtil.Hex("BD8FE0"), GameUtil.Hex("F19AB4") };
            for (int i = 0; i < 6; i++)
            {
                CylAt(p, "PaintJar", V(-5.58f - (i % 2) * 0.38f, 0.94f, -6.68f + (i / 2) * 0.3f), 0.16f, 0.24f, MatBank.Lit("paint_jar_" + i, jarColors[i], 0.35f, 0f, jarColors[i] * 0.25f), null, false);
            }

            // 石膏像
            BoxAt(p, "SculpturePedestal", V(2.95f, 0.5f, -6.55f), new Vector3(0.62f, 1.0f, 0.62f), MatBank.Lit("sculpture_pedestal", GameUtil.Hex("D8D2C5"), 0.25f));
            BoxAt(p, "SculptureShoulders", V(2.95f, 1.17f, -6.55f), new Vector3(0.58f, 0.3f, 0.36f), MatBank.Lit("sculpture", GameUtil.Hex("E7E1D4"), 0.3f));
            SphereAt(p, "SculptureHead", V(2.95f, 1.44f, -6.55f), 0.34f, MatBank.Lit("sculpture", GameUtil.Hex("E7E1D4"), 0.3f), false);
            // 墙上的素描
            for (int i = 0; i < 3; i++)
            {
                BoxAt(p, "Sketch", V(6.42f, 1.85f + i * 0.06f, -2.4f + i * 0.75f), new Vector3(0.04f, 0.55f, 0.42f), MatBank.Lit("sketch", GameUtil.Hex("E9E0CD"), 0.15f), Quaternion.Euler(0f, 0f, (i - 1) * 4f), false);
            }
        }

        private static void DecorateMusic(Transform p, System.Func<float, float, float, Vector3> V, float cx, int side, float rz)
        {
            var board = MatBank.Lit("music_board", GameUtil.Hex("2A2038"), 0.18f, 0f, GameUtil.Hex("1A1228") * 0.4f);
            WallBoard(p, cx, side, 0f, 2.12f, 7.45f, 4.2f, 1.95f, board, "♪ 下课铃之后 ♪\n\n1 1 5 5 | 6 6 5 —\n最后一个音落下，\n门就会打开。", GameUtil.Hex("F3E4FF"), 52, 0.033f);

            // 钢琴（左墙）
            var pianoMat = MatBank.Lit("piano", GameUtil.Hex("15141A"), 0.62f, 0.2f);
            BoxAt(p, "PianoBody", V(-5.86f, 0.7f, -0.4f), new Vector3(0.9f, 1.2f, 2.1f), pianoMat);
            BoxAt(p, "PianoLid", V(-5.86f, 1.33f, -0.4f), new Vector3(1.0f, 0.07f, 2.2f), pianoMat);
            BoxAt(p, "PianoLegA", V(-5.86f, 0.08f, -1.32f), new Vector3(0.75f, 0.16f, 0.14f), matDark);
            BoxAt(p, "PianoLegB", V(-5.86f, 0.08f, 0.52f), new Vector3(0.75f, 0.16f, 0.14f), matDark);
            BoxAt(p, "KeyboardShelf", V(-5.32f, 0.95f, -0.4f), new Vector3(0.35f, 0.1f, 1.76f), pianoMat, null, false);
            BoxAt(p, "WhiteKeys", V(-5.25f, 1.0f, -0.4f), new Vector3(0.3f, 0.035f, 1.7f), matWhite, null, false);
            for (int k = 0; k < 11; k++)
            {
                if (k % 7 == 2 || k % 7 == 6) continue;
                BoxAt(p, "BlackKey", V(-5.2f, 1.035f, -1.15f + k * 0.15f), new Vector3(0.14f, 0.045f, 0.065f), matDark, null, false);
            }
            BoxAt(p, "PianoBenchSeat", V(-4.62f, 0.48f, -0.4f), new Vector3(0.46f, 0.07f, 1.0f), matWoodDark);
            BoxAt(p, "PianoBenchLegA", V(-4.62f, 0.24f, -0.8f), new Vector3(0.36f, 0.46f, 0.06f), matDark, null, false);
            BoxAt(p, "PianoBenchLegB", V(-4.62f, 0.24f, 0.0f), new Vector3(0.36f, 0.46f, 0.06f), matDark, null, false);
            BoxAt(p, "SheetMusic", V(-5.18f, 1.1f, -0.55f), new Vector3(0.04f, 0.44f, 0.34f), MatBank.Lit("sheet_music", GameUtil.Hex("EFE8D8"), 0.12f), Quaternion.Euler(0f, 0f, -12f), false);

            // 谱架（右墙）
            for (int i = 0; i < 2; i++)
            {
                float dz = -1.55f + i * 1.9f;
                CylAt(p, "StandBase", V(5.75f, 0.04f, dz), 0.38f, 0.06f, matDark, null, false);
                CylAt(p, "StandPole", V(5.75f, 0.72f, dz), 0.05f, 1.3f, matDark, null, false);
                BoxAt(p, "StandSheet", V(5.72f, 1.44f, dz), new Vector3(0.04f, 0.56f, 0.48f), MatBank.Lit("sheet_music", GameUtil.Hex("EFE8D8"), 0.12f), Quaternion.Euler(0f, 0f, -20f), false);
            }

            // 鼓与镲（右后角）
            var drumMat = MatBank.Lit("drum", GameUtil.Hex("7B3E63"), 0.45f, 0.15f, GameUtil.Hex("2B1022"));
            CylAt(p, "DrumBody", V(4.55f, 0.55f, 6.35f), 1.0f, 0.52f, drumMat);
            CylAt(p, "DrumHead", V(4.55f, 0.83f, 6.35f), 0.94f, 0.04f, MatBank.Lit("drum_head", GameUtil.Hex("E8DFD0"), 0.25f), null, false);
            BoxAt(p, "DrumStickA", V(4.48f, 0.94f, 6.3f), new Vector3(0.035f, 0.035f, 0.8f), matWoodDark, Quaternion.Euler(0f, 28f, 0f), false);
            BoxAt(p, "DrumStickB", V(4.64f, 0.97f, 6.34f), new Vector3(0.035f, 0.035f, 0.74f), matWoodDark, Quaternion.Euler(0f, -16f, 0f), false);
            CylAt(p, "CymbalStand", V(5.72f, 0.8f, 6.35f), 0.05f, 1.6f, matDark, null, false);
            CylAt(p, "Cymbal", V(5.72f, 1.62f, 6.35f), 1.05f, 0.035f, MatBank.Lit("cymbal", GameUtil.Hex("D9B25A"), 0.7f, 0.7f, GameUtil.Hex("3B2B0E")), Quaternion.Euler(14f, 0f, 8f), false);

            // 乐器盒
            BoxAt(p, "InstrumentCase", V(5.8f, 0.16f, -6.3f), new Vector3(0.55f, 0.3f, 1.15f), MatBank.Lit("instrument_case", GameUtil.Hex("2E2D38"), 0.25f));
            BoxAt(p, "CaseLatch", V(5.75f, 0.32f, -6.3f), new Vector3(0.08f, 0.04f, 0.14f), matMetal, null, false);
        }

        private static void DecorateGym(Transform p, System.Func<float, float, float, Vector3> V, float cx, int side, float rz)
        {
            var score = MatBank.Lit("scoreboard", GameUtil.Hex("0C141C"), 0.3f, 0.05f, GameUtil.Hex("15251F") * 0.5f);
            WallBoard(p, cx, side, 0f, 2.2f, 7.45f, 4.2f, 2.0f, score, "HOME 50 : 50 GUEST\n终场前一秒 · 比赛暂停\n\n找到 10 个答案\n才能吹响终场哨", GameUtil.Hex("F3D469"), 50, 0.031f);

            // 左侧看台
            Material bleacher = MatBank.Lit("bleacher", GameUtil.Hex("7A5A3A"), 0.28f, 0f, null, MatBank.MakePlanks(GameUtil.Hex("7A5A3A"), GameUtil.Hex("3E2A18"), 233), new Vector2(1f, 1f));
            for (int s = 0; s < 3; s++)
            {
                float h = 0.34f + s * 0.32f;
                float ox = -6.22f + s * 0.32f;
                BoxAt(p, "BleacherStep", V(ox, h * 0.5f, -0.5f), new Vector3(0.34f, h, 2.9f), bleacher);
            }
            BoxAt(p, "BleacherRail", V(-5.56f, 1.15f, -0.5f), new Vector3(0.06f, 0.06f, 2.9f), matMetal, null, false);
            for (int i = 0; i < 4; i++)
            {
                CylAt(p, "BleacherPost", V(-5.56f, 1.1f, -1.8f + i * 0.86f), 0.05f, 1.0f, matMetal, null, false);
            }

            // 右侧垫子
            for (int i = 0; i < 5; i++)
            {
                BoxAt(p, "GymMat", V(5.95f, 0.12f + i * 0.24f, -1.0f), new Vector3(0.8f, 0.22f, 2.3f), MatBank.Lit("gym_mat_" + (i % 2), GameUtil.Hex(i % 2 == 0 ? "3F6B8A" : "8A5A3F"), 0.18f));
            }
            BoxAt(p, "GymMatSecond", V(5.95f, 0.16f, 1.3f), new Vector3(0.8f, 0.3f, 1.3f), MatBank.Lit("gym_mat_y", GameUtil.Hex("B4973E"), 0.18f));

            // 篮球架
            BoxAt(p, "Backboard", V(3.3f, 3.02f, 7.42f), new Vector3(1.8f, 1.05f, 0.06f), matWhite, null, false);
            BoxAt(p, "BackboardInner", V(3.3f, 2.9f, 7.38f), new Vector3(0.85f, 0.55f, 0.02f), MatBank.Lit("backboard_square", GameUtil.Hex("C84D4A"), 0.2f), null, false);
            var orange = MatBank.Lit("hoop_orange", GameUtil.Hex("E06A3B"), 0.42f, 0.35f, GameUtil.Hex("5A1C08"));
            MakeRim(p, V(3.3f, 2.58f, 6.9f), 0.28f, 0.045f, orange);
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI * 2f / 8f;
                Vector3 s1 = V(3.3f + Mathf.Sin(a) * 0.3f, 2.28f, 6.95f + Mathf.Cos(a) * 0.3f);
                BoxAt(p, "Net", s1 + new Vector3(0f, 0f, 0f), new Vector3(0.02f, 0.34f, 0.02f), matWhite, Quaternion.Euler(Mathf.Cos(a) * 10f, 0f, Mathf.Sin(a) * 10f), false);
            }
            SphereAt(p, "Basketball", V(2.4f, 0.14f, 6.15f), 0.28f, MatBank.Lit("basketball", GameUtil.Hex("D2713B"), 0.25f), true);
            // 雪糕筒
            var coneMat = MatBank.Lit("cone_orange", GameUtil.Hex("E8793A"), 0.25f);
            CylAt(p, "ConeA", V(4.8f, 0.2f, -6.15f), 0.28f, 0.4f, coneMat);
            CylAt(p, "ConeB", V(5.4f, 0.2f, -5.95f), 0.28f, 0.4f, coneMat);
            BoxAt(p, "ConeStripeA", V(4.8f, 0.28f, -6.15f), new Vector3(0.25f, 0.05f, 0.25f), matWhite, null, false);
        }

        private static void DecorateObservatory(Transform p, System.Func<float, float, float, Vector3> V, float cx, int side, float rz)
        {
            var map = MatBank.Lit("starmap", Color.white, 0.2f, 0f, GameUtil.Hex("1E335C") * 0.6f, MatBank.MakeStarMap(), new Vector2(1f, 1f));
            WallBoard(p, cx, side, 0f, 1.98f, 7.45f, 4.2f, 1.85f, map, "天文台观测日志\n\n第 42 夜 · 晴\n星轨正在闭合\n出口在最后一道题里", GameUtil.Hex("DCEBFF"), 50, 0.031f);

            // 望远镜（右后角）
            Vector3 tp = V(4.55f, 0f, 6.2f);
            CylAt(p, "TelescopeBase", tp + new Vector3(0f, 0.08f, 0f), 0.6f, 0.16f, matDark);
            for (int i = 0; i < 3; i++)
            {
                float a = i * 120f;
                Quaternion r = Quaternion.Euler(18f, a, 0f);
                Vector3 legPos = tp + new Vector3(Mathf.Sin(a * Mathf.Deg2Rad) * 0.22f, 0.55f, Mathf.Cos(a * Mathf.Deg2Rad) * 0.22f);
                CylAt(p, "TripodLeg", legPos, 0.07f, 1.2f, matMetal, r, false);
            }
            var scopeMat = MatBank.Lit("telescope", GameUtil.Hex("4A5C7A"), 0.55f, 0.6f);
            Quaternion tubeRot = Quaternion.Euler(58f, 35f, 0f);
            CylAt(p, "TelescopeTube", tp + new Vector3(0f, 1.5f, 0f), 0.34f, 2.3f, scopeMat, tubeRot, false);
            CylAt(p, "TelescopeLens", tp + new Vector3(0f, 1.5f, 0f) + tubeRot * new Vector3(0f, 1.0f, 0f), 0.44f, 0.12f, MatBank.Lit("lens", GameUtil.Hex("2B6A9C"), 0.7f, 0.3f, GameUtil.Hex("0F3B5E")), tubeRot, false);
            CylAt(p, "TelescopeEyepiece", tp + new Vector3(0f, 1.5f, 0f) + tubeRot * new Vector3(0f, -1.0f, 0f), 0.16f, 0.4f, matDark, tubeRot, false);

            // 天花板下悬挂的星球
            MakePlanet(p, V(-2.2f, 3.3f, 6.5f), 0.46f, GameUtil.Hex("E8A15E"), false);
            MakePlanet(p, V(-1.1f, 3.46f, 6.75f), 0.3f, GameUtil.Hex("7FC6E8"), false);
            MakePlanet(p, V(0.1f, 3.2f, 6.6f), 0.56f, GameUtil.Hex("D9A066"), true);
            MakePlanet(p, V(1.3f, 3.44f, 6.75f), 0.32f, GameUtil.Hex("F08A8A"), false);
            MakePlanet(p, V(2.3f, 3.3f, 6.5f), 0.4f, GameUtil.Hex("8F86E8"), false);

            // 控制台（左墙）
            var consoleMat = MatBank.Lit("console", GameUtil.Hex("2E3A52"), 0.45f, 0.4f);
            BoxAt(p, "ConsoleBody", V(-5.88f, 0.45f, -0.4f), new Vector3(0.85f, 0.9f, 2.4f), consoleMat);
            BoxAt(p, "ConsoleTop", V(-5.84f, 0.93f, -0.4f), new Vector3(0.95f, 0.07f, 2.5f), matDark);
            BoxAt(p, "ConsoleScreenBack", V(-5.95f, 1.3f, -0.4f), new Vector3(0.08f, 0.62f, 1.6f), matDark, Quaternion.Euler(0f, 0f, -12f), false);
            BoxAt(p, "ConsoleScreen", V(-5.89f, 1.3f, -0.4f), new Vector3(0.02f, 0.5f, 1.42f), MatBank.Lit("console_screen", GameUtil.Hex("12324F"), 0.4f, 0f, GameUtil.Hex("3F8FD0") * 0.9f, MatBank.MakeScreen(), new Vector2(2f, 1f)), Quaternion.Euler(0f, 0f, -12f), false);
            for (int i = 0; i < 6; i++)
            {
                Color bc = i % 3 == 0 ? GameUtil.Hex("7DE0B4") : (i % 3 == 1 ? GameUtil.Hex("6DBCEC") : GameUtil.Hex("F3CF6C"));
                BoxAt(p, "ConsoleButton", V(-5.52f, 0.99f, -1.35f + i * 0.3f), new Vector3(0.12f, 0.04f, 0.16f), MatBank.Lit("console_btn_" + i % 3, bc, 0.4f, 0f, bc * 1.2f), null, false);
            }
            // 控制台椅子上坐着一个“观测员”的轮廓（无碰撞装饰）：一件外套搭在椅背
            BoxAt(p, "ObserverChair", V(-4.85f, 0.5f, -0.3f), new Vector3(0.46f, 0.08f, 0.5f), matDark);
            BoxAt(p, "ObserverChairBack", V(-5.05f, 0.86f, -0.3f), new Vector3(0.08f, 0.66f, 0.48f), matDark);
            BoxAt(p, "ObserverCoat", V(-5.1f, 0.99f, -0.3f), new Vector3(0.18f, 0.55f, 0.46f), MatBank.Lit("coat", GameUtil.Hex("4F3C63"), 0.2f), null, false);

            // 浑天仪（左前角）
            Vector3 arm = V(-4.8f, 0f, -6.25f);
            CylAt(p, "ArmillaryBase", arm + new Vector3(0f, 0.08f, 0f), 0.38f, 0.16f, matDark, null, false);
            CylAt(p, "ArmillaryPole", arm + new Vector3(0f, 0.6f, 0f), 0.05f, 1.1f, matMetal, null, false);
            var armRoot = new GameObject("ArmillarySpinner");
            armRoot.transform.SetParent(p, false);
            armRoot.transform.position = arm + new Vector3(0f, 1.2f, 0f);
            var armMat = MatBank.Lit("armillary", GameUtil.Hex("D6B15E"), 0.6f, 0.6f, GameUtil.Hex("3A2C0E"));
            CylAt(armRoot.transform, "ArmRingA", arm + new Vector3(0f, 1.2f, 0f), 0.7f, 0.035f, armMat, Quaternion.Euler(70f, 0f, 0f), false);
            CylAt(armRoot.transform, "ArmRingB", arm + new Vector3(0f, 1.2f, 0f), 0.55f, 0.035f, armMat, Quaternion.Euler(12f, 40f, 0f), false);
            SphereAt(armRoot.transform, "ArmSphere", arm + new Vector3(0f, 1.2f, 0f), 0.26f, MatBank.Lit("arm_sphere", GameUtil.Hex("4182B5"), 0.5f, 0.2f, GameUtil.Hex("143B57")), false);
            var spin = armRoot.AddComponent<WorldSpin>(); spin.axis = new Vector3(0.1f, 1f, 0.15f); spin.speed = 24f;
        }
    }
}
