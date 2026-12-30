using UnityEngine;

namespace SchoolEscape
{
    public static partial class WorldBuilder
    {
        private static void Easel(Kit k, float x, float t, Material canvas)
        {
            k.Box("EaselLegL", x - 0.34f, 0.74f, t, new Vector3(0.06f, 1.48f, 0.06f), k.woodLight, false);
            k.Box("EaselLegR", x + 0.34f, 0.74f, t, new Vector3(0.06f, 1.48f, 0.06f), k.woodLight, false);
            k.Box("EaselLegB", x, 0.68f, t - 0.24f, new Vector3(0.06f, 1.36f, 0.06f), k.woodLight, false);
            k.Box("EaselCanvas", x, 1.06f, t, new Vector3(0.95f, 1.1f, 0.05f), canvas, false);
            k.Box("EaselTray", x, 0.62f, t, new Vector3(1.0f, 0.05f, 0.14f), k.woodLight, false);
        }

        private static void BuildZone0(Kit k)
        {
            k.Rug(0f, 7.5f, 4.2f, 7.2f, k.fabric);
            k.Desk(-3.7f, 2.5f, 3.2f, 0.95f, 1.04f, k.wood, k.woodDark);
            k.Box("ReceptionDrawerFront", -2.07f, 0.82f, 2.5f, new Vector3(0.06f, 0.24f, 0.64f), k.woodLight, false);
            k.Pickup(0, -1.82f, 0.98f, 2.2f, 1.1f);
            k.Box("ReceptionBell", -4.7f, 1.11f, 2.4f, new Vector3(0.12f, 0.08f, 0.12f), k.brass, false);
            k.TokenAt(-3.7f, 1.09f, 2.42f, "登记簿", 1.0f);

            // 立式行李柜（开放格）
            k.Cabinet(4.95f, 0f, 1.75f, 1.15f, 2.1f, 0.55f, k.FFront, k.woodLight, k.wood, k.woodDark, 0);
            k.Box("LuggageShelf1", 4.95f, 0.55f, 1.95f, new Vector3(1.05f, 0.05f, 0.42f), k.woodLight, false);
            k.Box("LuggageShelf2", 4.95f, 1.2f, 1.95f, new Vector3(1.05f, 0.05f, 0.42f), k.woodLight, false);
            k.Box("OldSuitcaseBlue", 5.2f, 0.74f, 2.0f, new Vector3(0.42f, 0.30f, 0.30f), k.blue, false);
            k.Pickup(1, 4.6f, 1.36f, 1.98f, 1.0f);

            // 纪念品箱
            k.Desk(-4.4f, 4.0f, 1.8f, 0.95f, 0.76f, k.woodLight, k.woodDark);
            k.ChestPuzzle(2, -4.35f, 0.80f, 4.0f, Vector3.right, 0.55f, 0.36f, 0.42f, k.woodLight, k.brass);

            // 问询台与旧铁盒
            k.RoundTable(3.5f, 3.1f, 1.35f, 0.86f, k.wood, k.metalDark);
            k.ChestPuzzle(4, 3.5f, 0.90f, 3.1f, k.FFront, 0.46f, 0.28f, 0.36f, k.metal, k.brass);
            k.TokenAt(3.9f, 0.9f, 3.3f, "登记簿", 0.85f);

            // 失物招领柜
            k.Mechanism(3, -4.2f, 0f, 12.9f, k.FBack, 0, 0.62f, 0.50f, 2.2f, 2.2f, 0.65f, k.woodLight, k.metal);

            // 长椅与旧皮箱
            k.Bench(5.35f, 6.9f, 0.85f, 2.6f, 0.46f, k.woodLight, k.woodDark, true, true);
            k.Box("OldSuitcaseBrown", 5.42f, 0.63f, 7.45f, new Vector3(0.62f, 0.30f, 0.8f), k.cardboard, false);
            k.Box("SuitcaseStrap", 5.42f, 0.79f, 7.45f, new Vector3(0.64f, 0.02f, 0.07f), k.woodDark, false);
            k.Pickup(5, 5.28f, 0.60f, 6.1f, 1.05f);
            k.TokenAt(5.22f, 0.62f, 6.9f, "旧报纸", 0.8f);

            // 左墙报刊柜
            k.Mechanism(6, -5.0f, 0f, 7.6f, Vector3.right, 5, 0.55f, 0.42f, 2.0f, 1.8f, 0.55f, k.wood, k.metal);
            k.Desk(-4.2f, 8.1f, 1.1f, 0.8f, 0.95f, k.wood, k.woodDark);
            k.ChestPuzzle(7, -4.2f, 0.99f, 8.1f, Vector3.right, 0.44f, 0.28f, 0.34f, k.metalDark, k.metal);
            k.Cyl("CameraLens", -3.88f, 1.10f, 8.1f, 0.10f, 0.16f, k.black, false, new Vector3(0f, 0f, 90f));
            k.Box("CameraBackScreen", -4.1f, 1.28f, 8.1f, new Vector3(0.26f, 0.2f, 0.04f), k.metalDark, false);

            // 后墙铁皮箱
            k.Cabinet(0f, 0f, 14.35f, 1.7f, 0.85f, 0.55f, k.FBack, k.metal, k.metalDark, k.metalDark, 0);
            k.Pickup(8, 0f, 0.94f, 14.18f, 1.0f);

            // 照片墙下的木箱
            k.Mechanism(9, 0f, 0f, 11.4f, k.FBack, 4, 0.66f, 0.46f, 1.9f, 0.95f, 0.65f, k.wood, k.woodLight);
            float[] px = { -1.55f, -0.52f, 0.52f, 1.55f };
            Material[] pf = { k.cream, k.blue, k.green, k.orange };
            for (int i = 0; i < 4; i++)
                k.WallPoster(px[i], 2.55f, 14.95f, 0.68f, 0.9f, pf[i], true);

            k.Plant(-5.55f, 2.0f, 1.15f, k.metalDark);
            k.Plant(5.65f, 11.6f, 1.05f, k.woodDark);
            k.Lamp(-2.6f, 2.9f, 3.0f, new Color(1f, 0.84f, 0.58f), 0.8f, 6f);
            k.Lamp(2.4f, 2.9f, 9.5f, new Color(1f, 0.84f, 0.58f), 0.75f, 6.5f);
        }

        private static void BuildZone1(Kit k)
        {
            k.Rug(0f, 6.6f, 3.2f, 5.2f, MatBank.Lit("rug_office", new Color(0.24f, 0.10f, 0.10f), 0.10f));

            // 教务主任办公桌
            k.Desk(-3.8f, 2.6f, 3.0f, 1.0f, 0.96f, k.wood, k.woodDark);
            k.Box("DeskDrawerOpen", -2.24f, 0.72f, 2.35f, new Vector3(0.36f, 0.2f, 0.5f), k.woodLight, false);
            k.Pickup(0, -2.0f, 0.95f, 2.3f, 1.1f);
            k.Sph("DeskLampBase", -4.9f, 1.05f, 2.55f, 0.18f, k.brass, false);
            k.Cyl("DeskLampStem", -4.9f, 1.26f, 2.55f, 0.035f, 0.4f, k.brass, false);
            k.Box("DeskLampShade", -4.9f, 1.48f, 2.55f, new Vector3(0.28f, 0.16f, 0.28f), k.fabric, false);

            // 铁皮文件柜（开放格）
            k.Cabinet(5.45f, 0f, 2.8f, 1.3f, 2.1f, 0.5f, Vector3.left, k.metal, k.metalDark, k.metalDark, 0);
            for (int i = 0; i < 3; i++)
                k.Box("FileShelf", 5.45f, 0.55f + i * 0.55f, 2.8f, new Vector3(0.5f, 0.04f, 1.2f), k.metalDark, false);
            k.Box("FileBox1", 5.3f, 0.78f, 2.95f, new Vector3(0.32f, 0.3f, 0.35f), k.cream, false);
            k.Box("FileBox2", 5.3f, 1.34f, 2.55f, new Vector3(0.30f, 0.28f, 0.36f), k.cardboard, false);
            k.Pickup(1, 5.08f, 1.36f, 2.75f, 0.9f);

            // 左墙钥匙柜
            k.DoorPuzzle(2, -6.1f, 1.05f, 6.2f, Vector3.right, 1.1f, 1.05f, 0.34f, 0.82f, 0.85f, k.woodDark, k.woodLight, k.brass, false);
            // 学籍档案柜
            k.Mechanism(3, -4.1f, 0f, 13.0f, k.FBack, 0, 0.6f, 0.5f, 2.1f, 2.25f, 0.65f, k.metal, k.metalDark);

            // 碎纸机
            k.Desk(3.5f, 2.8f, 1.7f, 0.85f, 0.9f, k.wood, k.woodDark);
            k.ChestPuzzle(4, 3.5f, 0.94f, 2.8f, k.FFront, 0.42f, 0.5f, 0.34f, k.metalDark, k.metal);
            k.TokenAt(4.0f, 0.94f, 2.7f, "旧档案", 0.8f);

            // 待客沙发
            k.Bench(4.9f, 7.2f, 0.95f, 2.6f, 0.44f, k.fabric, k.woodDark, true, true);
            k.Box("SofaArmA", 4.9f, 0.62f, 5.95f, new Vector3(0.95f, 0.36f, 0.22f), k.fabric, false);
            k.Box("SofaArmB", 4.9f, 0.62f, 8.45f, new Vector3(0.95f, 0.36f, 0.24f), k.fabric, false);
            k.Box("SofaCushion", 4.82f, 0.52f, 7.2f, new Vector3(0.84f, 0.1f, 2.0f), k.accent, false);
            k.Pickup(5, 4.8f, 0.62f, 7.2f, 0.95f);
            k.Desk(4.9f, 5.0f, 0.8f, 0.6f, 0.5f, k.woodDark, k.woodDark); // 茶几
            k.TokenAt(4.9f, 0.58f, 5.0f, "茶杯", 0.9f);

            // 保险箱
            k.Mechanism(6, -4.55f, 0f, 10.0f, Vector3.right, 5, 0.52f, 0.44f, 1.2f, 1.1f, 0.62f, k.metalDark, k.metal);
            // 复印机
            k.Desk(4.3f, 9.8f, 1.3f, 0.9f, 0.68f, k.metal, k.metalDark);
            k.ChestPuzzle(7, 4.3f, 0.72f, 9.8f, Vector3.left, 0.62f, 0.72f, 0.5f, k.white, k.metalDark);
            k.Box("CopierPaperTray", 4.95f, 0.84f, 9.55f, new Vector3(0.28f, 0.05f, 0.32f), k.metalDark, false);

            // 后墙电箱
            k.Cabinet(1.6f, 0.6f, 14.45f, 1.0f, 1.0f, 0.35f, k.FBack, k.metal, k.metalDark, k.metalDark, 0);
            k.Pickup(8, 1.45f, 0.92f, 14.2f, 1.1f);

            // 中央公文箱
            k.Mechanism(9, 0f, 0f, 10.8f, k.FBack, 2, 0.62f, 0.52f, 1.5f, 0.9f, 0.6f, k.woodDark, k.wood);
            k.Plant(5.9f, 4.8f, 1.0f, k.metalDark);
            k.Lamp(-2.5f, 2.9f, 3.0f, new Color(1f, 0.84f, 0.6f), 0.8f, 5.8f);
            k.Lamp(2.0f, 2.9f, 9.5f, new Color(1f, 0.84f, 0.6f), 0.72f, 6.2f);
        }

        private static void BuildZone2(Kit k)
        {
            // 讲台
            k.Desk(-3.9f, 3.0f, 2.3f, 0.85f, 1.0f, k.wood, k.woodDark);
            k.Box("PodiumFront", -3.9f, 0.72f, 2.58f, new Vector3(1.9f, 0.5f, 0.05f), k.woodLight, false);
            k.Pickup(0, -3.15f, 1.08f, 2.85f, 1.1f);
            k.ChestPuzzle(9, -4.35f, 1.04f, 3.02f, k.FFront, 0.5f, 0.32f, 0.36f, k.woodLight, k.brass);

            // 书柜（开放格带书）
            k.Cabinet(5.55f, 0f, 3.1f, 1.9f, 2.2f, 0.55f, Vector3.left, k.woodLight, k.wood, k.woodDark, 0);
            float[] shelfY = { 0.58f, 1.12f, 1.66f };
            for (int r = 0; r < 3; r++)
            {
                k.Box("BookShelfBoard", 5.52f, shelfY[r], 3.1f, new Vector3(0.5f, 0.04f, 1.78f), k.woodDark, false);
                for (int i = 0; i < 7; i++)
                {
                    float h = 0.2f + (i * 7 + r * 3) % 4 * 0.035f;
                    k.Box("BookSpine", 5.26f, shelfY[r] + 0.03f + h * 0.5f, 2.36f + i * 0.23f, new Vector3(0.09f, h, 0.10f),
                        (i + r) % 3 == 0 ? k.red : ((i + r) % 3 == 1 ? k.blue : k.cream), false);
                }
            }
            k.Pickup(1, 5.06f, 1.26f, 3.3f, 0.9f);
            k.Mechanism(2, -4.0f, 0f, 13.0f, k.FBack, 0, 0.6f, 0.5f, 2.1f, 2.1f, 0.6f, k.woodLight, k.metal);
            k.DoorPuzzle(3, 4.25f, 0f, 13.0f, k.FBack, 1.15f, 2.0f, 0.58f, 0.92f, 1.85f, k.wood, k.woodLight, k.woodDark, false);
            k.TokenAt(4.05f, 1.2f, 12.55f, "扫帚", 1.0f); // 清洁柜旁

            // 图书角纸箱
            k.Box("CardboardBox", -5.0f, 0.26f, 4.9f, new Vector3(0.62f, 0.5f, 0.52f), k.cardboard, true);
            k.Box("BoxFlapA", -5.0f, 0.55f, 4.68f, new Vector3(0.62f, 0.03f, 0.28f), k.cardboard, false);
            k.Box("BoxFlapB", -5.28f, 0.55f, 4.95f, new Vector3(0.26f, 0.03f, 0.55f), k.cardboard, false);
            k.Pickup(4, -4.86f, 0.57f, 4.98f, 1.15f);
            k.TokenAt(-5.2f, 0.56f, 5.05f, "旧书", 1.0f);

            // 学生课桌
            for (int i = 0; i < 4; i++)
            {
                float x = (i % 2 == 0) ? -1.85f : 1.85f;
                float t = (i < 2) ? 7.8f : 10.6f;
                k.Desk(x, t, 1.25f, 0.55f, 0.74f, k.woodLight, k.metalDark);
                k.Chair(x, t - 0.55f, -0.2f, k.woodLight, k.metalDark);
                if (i == 0) k.TokenAt(x - 0.3f, 0.8f, t, "课本", 0.75f);
                if (i == 2) k.TokenAt(x + 0.25f, 0.8f, t, "试卷", 0.8f);
                if (i == 3) k.TokenAt(x - 0.25f, 0.8f, t, "旧书", 0.7f);
            }
            k.Pickup(5, 2.25f, 0.80f, 7.65f, 1.05f);

            // 广播喇叭控制盒
            k.Box("SpeakerStand", 4.9f, 0.45f, 10.8f, new Vector3(0.7f, 0.9f, 0.6f), k.metalDark, true);
            k.Mechanism(6, 4.9f, 0.9f, 10.8f, Vector3.left, 1, 0.5f, 0.45f, 1.05f, 0.95f, 0.42f, k.metalDark, k.metal);
            k.Box("WallSpeaker", 4.6f, 2.95f, 14.75f, new Vector3(0.7f, 0.7f, 0.3f), k.metalDark, false);
            k.Cyl("SpeakerCone", 4.6f, 2.95f, 14.55f, 0.45f, 0.08f, k.black, false, new Vector3(90f, 0f, 0f));

            // 录音机
            k.Desk(4.9f, 8.2f, 1.25f, 0.8f, 0.78f, k.wood, k.woodDark);
            k.ChestPuzzle(7, 4.9f, 0.82f, 8.2f, Vector3.left, 0.52f, 0.26f, 0.38f, k.metalDark, k.metal);
            k.Cyl("RecorderSpeaker", 4.68f, 0.95f, 8.34f, 0.18f, 0.04f, k.black, false, new Vector3(0f, 0f, 90f));

            // 黑板、挂钟与螺丝刀
            k.Box("Blackboard", -0.9f, 2.3f, 14.93f, new Vector3(3.2f, 1.4f, 0.05f), MatBank.Lit("chalkboard", new Color(0.07f, 0.20f, 0.15f), 0.25f), false);
            k.Box("BlackboardFrameT", -0.9f, 3.04f, 14.9f, new Vector3(3.36f, 0.08f, 0.08f), k.woodDark, false);
            k.Box("BlackboardFrameB", -0.9f, 1.56f, 14.88f, new Vector3(3.36f, 0.08f, 0.14f), k.woodDark, false);
            k.Cyl("WallClockBody", 1.8f, 2.35f, 14.74f, 0.72f, 0.1f, k.black, false, new Vector3(90f, 0f, 0f));
            k.Cyl("WallClockFace", 1.8f, 2.35f, 14.66f, 0.62f, 0.03f, k.cream, false, new Vector3(90f, 0f, 0f));
            k.Box("ClockHandH", 1.8f, 2.4f, 14.62f, new Vector3(0.04f, 0.22f, 0.03f), k.black, false);
            k.Box("ClockHandM", 1.94f, 2.35f, 14.62f, new Vector3(0.18f, 0.035f, 0.03f), k.black, false);
            k.Pickup(8, 1.8f, 1.86f, 14.42f, 0.9f);

            k.Plant(5.9f, 5.0f, 1.0f, k.woodDark);
            k.Lamp(-2.6f, 2.9f, 3.2f, new Color(0.9f, 0.94f, 1f), 0.8f, 6f);
            k.Lamp(2.5f, 2.9f, 9.2f, new Color(0.9f, 0.94f, 1f), 0.75f, 6.8f);
        }

        private static void BuildZone3(Kit k)
        {
            // 前方实验台
            k.Desk(-4.0f, 2.8f, 2.8f, 1.0f, 0.9f, k.metalDark, k.woodDark);
            k.Pickup(0, -3.45f, 0.98f, 2.8f, 1.05f);
            for (int i = 0; i < 3; i++)
                k.TokenAt(-4.8f + i * 0.35f, 0.98f, 2.95f, i == 0 ? "蓝色试剂" : (i == 1 ? "红色试剂" : "蒸馏水"), 0.85f);
            // 白大褂
            k.Cyl("CoatRack", 4.95f, 1.15f, 2.5f, 0.08f, 2.3f, k.woodDark, true);
            k.Box("LabCoatBody", 4.95f, 1.38f, 2.42f, new Vector3(0.56f, 0.95f, 0.26f), k.white, false);
            k.Box("LabCoatArmL", 4.62f, 1.45f, 2.42f, new Vector3(0.18f, 0.64f, 0.2f), k.white, false);
            k.Box("LabCoatArmR", 5.28f, 1.45f, 2.42f, new Vector3(0.18f, 0.64f, 0.2f), k.white, false);
            k.Box("LabCoatPocket", 4.8f, 1.18f, 2.28f, new Vector3(0.16f, 0.16f, 0.04f), k.paper, false);
            k.Pickup(1, 4.8f, 1.19f, 2.2f, 0.9f);

            // 实验台
            k.Desk(-3.9f, 8.0f, 3.1f, 1.05f, 0.92f, k.metalDark, k.woodDark);
            k.Desk(3.9f, 8.0f, 3.1f, 1.05f, 0.92f, k.metalDark, k.woodDark);
            k.Desk(3.9f, 11.0f, 3.1f, 1.05f, 0.92f, k.metalDark, k.woodDark);
            for (int i = 0; i < 3; i++)
            {
                k.TokenAt(-4.9f + i * 0.45f, 1.0f, 8.15f, i == 0 ? "蓝色试剂" : (i == 1 ? "蒸馏水" : "白大褂"), 0.85f);
                k.TokenAt(4.7f + i * 0.3f, 1.0f, 8.2f, i == 0 ? "红色试剂" : (i == 1 ? "蒸馏水" : "蓝色试剂"), 0.8f);
            }
            k.ChestPuzzle(4, -3.9f, 0.96f, 8.0f, k.FBack, 0.58f, 0.24f, 0.34f, k.woodLight, k.metal);
            k.Box("EquipCrate", 3.5f, 0.99f, 7.78f, new Vector3(0.55f, 0.22f, 0.35f), k.cardboard, false);
            k.Pickup(5, 3.5f, 1.17f, 7.78f, 0.9f);

            // 危险品保险箱
            k.Mechanism(6, -4.55f, 0f, 10.2f, Vector3.right, 5, 0.5f, 0.42f, 1.15f, 1.05f, 0.6f, k.metalDark, k.metal);
            // 药品柜 / 危险品柜
            k.Mechanism(3, -4.05f, 0f, 13.0f, k.FBack, 0, 0.6f, 0.5f, 2.0f, 2.2f, 0.6f, k.white, k.metalDark);
            k.DoorPuzzle(2, 4.25f, 0f, 13.0f, k.FBack, 1.25f, 1.9f, 0.6f, 0.98f, 1.6f, k.orange, k.orange, k.white, false);

            // 通风橱
            k.Cabinet(-1.4f, 0f, 14.35f, 2.3f, 2.2f, 0.6f, k.FBack, k.metal, k.metalDark, k.metalDark, 0);
            k.Box("FumeGlass", -1.4f, 1.65f, 14.03f, new Vector3(1.8f, 1.0f, 0.04f), k.glass, false);
            k.Box("FumeHoodTop", -1.4f, 2.36f, 14.05f, new Vector3(2.5f, 0.32f, 0.85f), k.metalDark, false);
            k.Box("FumeShelf", -1.4f, 1.05f, 14.0f, new Vector3(2.1f, 0.05f, 0.5f), k.metalDark, false);
            k.Pickup(8, -1.55f, 1.16f, 13.76f, 1.05f);
            k.Cyl("FumeFlask", -0.85f, 1.2f, 13.92f, 0.16f, 0.24f, k.glass, false);

            // 紧急喷淋箱（后墙右侧）
            k.DoorPuzzle(7, 5.55f, 1.15f, 14.5f, k.FBack, 0.72f, 0.86f, 0.26f, 0.60f, 0.72f, k.red, k.red, k.white, false);
            k.Cyl("ShowerPipe", 5.55f, 2.7f, 14.75f, 0.05f, 2.3f, k.metal, false);
            k.Cyl("ShowerHead", 5.55f, 3.7f, 14.45f, 0.3f, 0.08f, k.metal, false, new Vector3(90f, 0f, 0f));

            // 气体阀门箱
            k.Mechanism(9, 0.2f, 0f, 11.3f, k.FBack, 3, 0.62f, 0.5f, 1.75f, 1.1f, 0.62f, k.metal, k.metalDark);

            // 墙上的元素周期表风格海报
            k.WallPoster(-0.9f, 2.75f, 14.94f, 1.0f, 0.7f, k.accent, true);
            k.Lamp(-2.6f, 2.9f, 2.8f, new Color(0.86f, 0.93f, 1f), 0.85f, 6f);
            k.Lamp(2.6f, 2.9f, 8.6f, new Color(0.86f, 0.93f, 1f), 0.8f, 7f);
            k.Lamp(0f, 2.9f, 12.0f, new Color(0.86f, 0.93f, 1f), 0.65f, 6f);
        }

        private static void BuildZone4(Kit k)
        {
            k.Rug(0f, 7.0f, 3.6f, 6.2f, k.fabric);
            k.Desk(-3.7f, 2.6f, 2.8f, 0.9f, 1.0f, k.wood, k.woodDark);
            k.Pickup(0, -3.15f, 1.08f, 2.6f, 1.05f);
            k.TokenAt(-4.4f, 1.09f, 2.6f, "旧书", 0.8f);
            k.TokenAt(-4.6f, 1.02f, 2.6f, "旧书", 0.65f);

            // 报架
            k.Cabinet(5.35f, 0f, 2.9f, 1.6f, 1.9f, 0.5f, Vector3.left, k.woodDark, k.wood, k.woodDark, 0);
            for (int i = 0; i < 3; i++)
                k.Box("RackShelf", 5.32f, 0.5f + i * 0.5f, 2.9f, new Vector3(0.46f, 0.04f, 1.5f), k.wood, false);
            k.Box("Magazine1", 5.08f, 0.64f, 3.25f, new Vector3(0.3f, 0.03f, 0.42f), k.woodLight, false);
            k.Box("OldBook", 5.08f, 1.14f, 2.6f, new Vector3(0.3f, 0.22f, 0.36f), k.blue, false);
            k.Pickup(1, 4.98f, 1.33f, 2.55f, 0.9f);

            // 两侧书架
            float[] st = { 6.2f, 8.4f, 10.6f };
            for (int i = 0; i < st.Length; i++)
            {
                k.ShelfBooks(-5.75f, 0f, st[i], 1.8f, 2.3f, 0.6f, Vector3.right, k.woodDark);
                k.ShelfBooks(5.75f, 0f, st[i], 1.8f, 2.3f, 0.6f, Vector3.left, k.woodDark);
            }

            // 馆藏室门禁与珍本玻璃柜
            k.Mechanism(2, 4.2f, 0f, 13.0f, k.FBack, 0, 0.6f, 0.5f, 1.7f, 2.2f, 0.6f, k.woodDark, k.metal);
            k.DoorPuzzle(3, -4.05f, 0f, 13.0f, k.FBack, 1.9f, 2.1f, 0.6f, 1.4f, 1.8f, k.woodDark, k.glass, k.brass, false);
            k.TokenAt(-3.6f, 1.35f, 12.55f, "旧书", 1.1f);

            // 还书箱
            k.Box("ReturnBin", -4.5f, 0.38f, 4.8f, new Vector3(0.75f, 0.76f, 0.6f), k.wood, true);
            k.Box("BinRim", -4.5f, 0.77f, 4.8f, new Vector3(0.82f, 0.05f, 0.67f), k.woodDark, false);
            k.Pickup(4, -4.45f, 0.83f, 4.8f, 0.95f);
            k.TokenAt(-4.7f, 0.82f, 4.7f, "旧书", 0.8f);

            // 窗边软垫箱
            k.Box("CushionBox", 2.7f, 0.3f, 13.6f, new Vector3(0.8f, 0.6f, 0.6f), k.fabric, true);
            k.Box("CushionLid", 2.7f, 0.63f, 13.6f, new Vector3(0.84f, 0.05f, 0.64f), k.wood, false);
            k.Pickup(5, 2.7f, 0.70f, 13.56f, 1.0f);

            // 微缩胶片阅读器
            k.Desk(3.6f, 8.4f, 1.4f, 0.85f, 0.78f, k.wood, k.woodDark);
            k.ChestPuzzle(6, 3.6f, 0.82f, 8.4f, Vector3.left, 0.55f, 0.4f, 0.45f, k.metalDark, k.metal);
            k.Box("ReaderScreen", 3.38f, 1.12f, 8.4f, new Vector3(0.04f, 0.2f, 0.3f), k.accentEm, false);

            // 乱架图书
            k.Mechanism(7, 0f, 0f, 10.8f, k.FBack, 4, 0.62f, 0.46f, 1.6f, 1.15f, 0.55f, k.wood, k.woodLight);

            // 旧地球仪与印泥
            k.Box("GlobeStand", 1.4f, 0.5f, 14.25f, new Vector3(0.5f, 1.0f, 0.5f), k.woodDark, true);
            k.Sph("Globe", 1.4f, 1.35f, 14.25f, 0.62f, k.blue, false);
            k.Pickup(8, 1.78f, 0.95f, 14.08f, 0.95f);

            // 中央禁书匣
            k.Box("RelicPedestal", 0f, 0.4f, 6.4f, new Vector3(0.8f, 0.8f, 0.8f), k.woodDark, true);
            k.ChestPuzzle(9, 0f, 0.825f, 6.4f, k.FBack, 0.55f, 0.35f, 0.42f, k.woodDark, k.brass);

            k.Plant(-4.7f, 12.0f, 1.0f, k.metalDark);
            k.Lamp(-2.6f, 2.9f, 2.9f, new Color(1f, 0.82f, 0.55f), 0.85f, 6f);
            k.Lamp(2.3f, 2.9f, 8.5f, new Color(1f, 0.82f, 0.55f), 0.8f, 7f);
            k.Lamp(0f, 2.9f, 12.6f, new Color(1f, 0.82f, 0.55f), 0.65f, 6f);
        }

        private static void BuildZone5(Kit k)
        {
            // 教师机桌
            k.Desk(-3.8f, 2.6f, 2.9f, 1.0f, 0.82f, k.wood, k.metalDark);
            k.Pickup(0, -2.95f, 0.9f, 2.6f, 0.95f);
            k.ChestPuzzle(2, -4.4f, 0.86f, 2.6f, k.FFront, 0.36f, 0.5f, 0.45f, k.metalDark, k.metal);
            k.Box("TeacherMonitor", -3.8f, 1.18f, 2.75f, new Vector3(0.7f, 0.44f, 0.06f), k.metalDark, false);
            k.Box("TeacherScreen", -3.8f, 1.18f, 2.7f, new Vector3(0.6f, 0.34f, 0.02f), k.accentEm, false);

            // 拆开的主机箱
            k.Box("OpenPCCase", 4.8f, 0.42f, 2.6f, new Vector3(0.55f, 0.8f, 0.75f), k.metalDark, true);
            k.Box("PCCasePanel", 4.52f, 0.42f, 2.6f, new Vector3(0.04f, 0.7f, 0.65f), k.metal, false);
            k.Pickup(1, 4.34f, 0.78f, 2.6f, 0.95f);

            // 学生电脑桌
            for (int row = 0; row < 2; row++)
            {
                float t = row == 0 ? 7.4f : 10.3f;
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    float dx = sx * 3.85f;
                    k.Desk(dx, t, 3.1f, 1.0f, 0.78f, k.woodDark, k.metalDark);
                    k.Chair(dx + 0.8f, t - 0.62f, -0.2f, k.fabric, k.metalDark);
                    for (int i = -1; i <= 1; i++)
                    {
                        k.Box("MonitorBody", dx + i * 1.0f, 1.13f, t + 0.15f, new Vector3(0.42f, 0.34f, 0.06f), k.metalDark, false);
                        k.Box("MonitorScreen", dx + i * 1.0f, 1.13f, t + 0.11f, new Vector3(0.36f, 0.28f, 0.02f), k.accentEm, false);
                        k.Box("MonitorStand", dx + i * 1.0f, 0.9f, t + 0.15f, new Vector3(0.06f, 0.16f, 0.06f), k.metalDark, false);
                    }
                }
            }

            // 服务器机柜
            k.Mechanism(3, -4.1f, 0f, 13.0f, k.FBack, 0, 0.58f, 0.5f, 1.6f, 2.5f, 0.75f, k.black, k.metalDark);
            // 打印机
            k.Desk(4.8f, 5.5f, 1.3f, 0.8f, 0.74f, k.woodDark, k.metalDark);
            k.ChestPuzzle(4, 4.8f, 0.78f, 5.6f, Vector3.left, 0.58f, 0.36f, 0.48f, k.white, k.metalDark);
            // 椅垫下的内存条
            k.Chair(-1.75f, 6.85f, -0.2f, k.fabric, k.metalDark);
            k.Box("SeatCushion", -1.75f, 0.52f, 6.85f, new Vector3(0.44f, 0.08f, 0.44f), k.fabric, false);
            k.Pickup(5, -1.75f, 0.62f, 6.85f, 0.9f);

            // 主板维修台
            k.Desk(0.3f, 10.9f, 2.2f, 1.0f, 0.86f, k.metalDark, k.metalDark);
            k.ChestPuzzle(6, 0.3f, 0.90f, 10.9f, k.FBack, 0.65f, 0.18f, 0.46f, k.green, k.metal);
            k.TokenAt(0.75f, 0.9f, 10.75f, "螺丝", 0.9f);

            // 机房保险箱
            k.Box("SafeStand", 5.55f, 0.275f, 12.0f, new Vector3(0.6f, 0.55f, 1.1f), k.woodDark, true);
            k.Mechanism(7, 5.55f, 0.55f, 12.0f, Vector3.left, 5, 0.5f, 0.42f, 1.1f, 1.0f, 0.6f, k.metalDark, k.metal);

            // 后墙白板与电池
            k.Box("Whiteboard", 2.0f, 2.3f, 14.93f, new Vector3(3.2f, 1.5f, 0.05f), k.white, false);
            k.Box("WhiteboardTray", 2.0f, 1.5f, 14.8f, new Vector3(3.0f, 0.05f, 0.12f), k.metal, false);
            k.Pickup(8, 2.3f, 1.58f, 14.76f, 1.0f);

            // 核心控制箱
            k.Mechanism(9, 0f, 0f, 13.0f, k.FBack, 2, 0.62f, 0.5f, 1.6f, 1.3f, 0.55f, k.black, k.metalDark);

            k.Plant(5.9f, 4.9f, 0.95f, k.metalDark);
            k.Lamp(-2.6f, 2.9f, 2.9f, new Color(0.68f, 0.80f, 1f), 0.9f, 6f);
            k.Lamp(2.6f, 2.9f, 8.4f, new Color(0.68f, 0.80f, 1f), 0.85f, 7f);
            k.Lamp(0f, 2.9f, 12.3f, new Color(0.68f, 0.80f, 1f), 0.6f, 6f);
        }

        private static void BuildZone6(Kit k)
        {
            k.Rug(0f, 7.3f, 3.2f, 4.6f, k.fabric);
            Easel(k, -4.2f, 2.9f, k.cream);
            k.Pickup(0, -4.06f, 0.86f, 2.78f, 0.95f);

            // 颜料柜
            k.Cabinet(5.35f, 0f, 2.9f, 1.7f, 1.9f, 0.5f, Vector3.left, k.woodLight, k.woodLight, k.woodDark, 0);
            for (int i = 0; i < 3; i++)
                k.Box("PaintShelf", 5.35f, 0.52f + i * 0.46f, 2.9f, new Vector3(0.47f, 0.04f, 1.6f), k.woodDark, false);
            Material[] paints = { k.red, k.blue, k.green, k.orange, k.cream };
            for (int i = 0; i < 5; i++)
            {
                float row = i % 3;
                float zt = 2.3f + (i / 3) * 0.55f + i * 0.21f;
                k.Cyl("PaintCan", 5.11f, 0.66f + row * 0.46f, zt, 0.15f, 0.2f, paints[i], false);
            }
            k.Pickup(1, 4.95f, 1.17f, 2.55f, 0.95f);

            // 调色盘与墙柜
            k.Desk(-4.95f, 6.0f, 1.3f, 0.9f, 0.84f, k.wood, k.woodDark);
            k.ChestPuzzle(2, -4.95f, 0.88f, 6.0f, Vector3.right, 0.5f, 0.16f, 0.42f, k.woodLight, k.brass);
            k.Box("WallPaintShelf", -6.15f, 1.5f, 6.0f, new Vector3(0.3f, 0.06f, 1.1f), k.woodDark, false);

            // 左墙倾斜油画
            k.DoorPuzzle(6, -6.15f, 1.1f, 11.0f, Vector3.right, 1.0f, 1.35f, 0.2f, 0.9f, 1.2f, k.woodDark, k.accent, k.brass, false);
            k.Box("CanvasLeaning", -6.2f, 0.65f, 10.5f, new Vector3(0.2f, 1.1f, 0.9f), k.cream, true);

            // 颜料储藏柜
            k.Mechanism(3, -4.1f, 0f, 13.0f, k.FBack, 0, 0.62f, 0.5f, 2.2f, 2.2f, 0.6f, k.cream, k.woodLight);

            // 中央两张美术桌
            k.Desk(-3.4f, 9.4f, 2.4f, 1.0f, 0.78f, k.wood, k.woodDark);
            k.Chair(-3.4f, 8.82f, -0.2f, k.woodLight, k.woodDark);
            k.ChestPuzzle(4, -3.7f, 0.82f, 9.4f, k.FBack, 0.38f, 0.3f, 0.34f, k.metal, k.metalDark);
            k.TokenAt(-2.8f, 0.83f, 9.3f, "白纸", 0.9f);
            k.TokenAt(-4.2f, 0.9f, 9.5f, "红色颜料", 0.8f);
            k.Desk(2.4f, 9.2f, 2.0f, 1.0f, 0.78f, k.wood, k.woodDark);
            k.Box("BustPlinth", 2.5f, 0.88f, 9.2f, new Vector3(0.4f, 0.18f, 0.4f), k.white, false);
            k.Sph("BustHead", 2.5f, 1.17f, 9.2f, 0.3f, k.white, false);
            k.Box("BustShoulders", 2.5f, 1.0f, 9.2f, new Vector3(0.42f, 0.1f, 0.26f), k.white, false);
            k.Pickup(5, 1.98f, 0.9f, 9.2f, 0.9f);
            k.TokenAt(1.7f, 0.83f, 9.0f, "白纸", 0.85f);

            // 右墙射灯控制盒
            k.Mechanism(7, 5.75f, 1.15f, 9.8f, Vector3.left, 1, 0.5f, 0.45f, 1.1f, 0.9f, 0.4f, k.metalDark, k.metal);
            k.Cyl("TrackLight", 4.6f, 3.3f, 9.8f, 0.16f, 0.22f, k.metalDark, false);
            k.Cyl("TrackLightGlow", 4.6f, 3.17f, 9.8f, 0.12f, 0.04f, k.accentEm, false, new Vector3(90f, 0f, 0f));

            // 后墙储物铁柜
            k.Cabinet(4.5f, 0f, 14.35f, 1.8f, 2.0f, 0.55f, k.FBack, k.metal, k.metalDark, k.metalDark, 3);
            k.Pickup(8, 3.9f, 0.95f, 14.05f, 0.9f);

            // 中央画框修复箱
            k.Mechanism(9, 0f, 0f, 11.2f, k.FBack, 4, 0.62f, 0.46f, 1.8f, 1.0f, 0.65f, k.woodDark, k.woodLight);
            k.Box("BigGoldFrame", 0f, 2.5f, 14.9f, new Vector3(1.8f, 1.3f, 0.08f), k.brass, false);
            k.Box("BigCanvas", 0f, 2.5f, 14.85f, new Vector3(1.5f, 1.0f, 0.03f), k.accent, false);

            k.Lamp(-2.6f, 2.9f, 3.1f, new Color(1f, 0.86f, 0.58f), 0.85f, 6f);
            k.Lamp(2.4f, 2.9f, 8.6f, new Color(1f, 0.86f, 0.58f), 0.8f, 6.8f);
            k.Lamp(0f, 2.9f, 12.2f, new Color(1f, 0.86f, 0.58f), 0.6f, 6f);
        }

        private static void BuildZone7(Kit k)
        {
            k.Rug(0f, 7.2f, 4.0f, 5.0f, MatBank.Lit("rug_music", new Color(0.25f, 0.07f, 0.10f), 0.10f));

            // 钢琴凳
            k.Bench(-4.2f, 2.7f, 1.3f, 0.5f, 0.46f, k.woodLight, k.woodDark, false, false);
            k.Box("BenchDrawer", -4.2f, 0.22f, 2.7f, new Vector3(1.0f, 0.14f, 0.36f), k.wood, false);
            k.Pickup(0, -4.2f, 0.33f, 2.82f, 0.95f);

            // 谱架柜
            k.Cabinet(5.35f, 0f, 2.9f, 1.7f, 1.9f, 0.5f, Vector3.left, k.wood, k.woodLight, k.woodDark, 0);
            for (int i = 0; i < 3; i++)
                k.Box("ScoreShelf", 5.32f, 0.52f + i * 0.46f, 2.9f, new Vector3(0.46f, 0.04f, 1.6f), k.wood, false);
            k.TokenAt(5.1f, 0.66f, 3.3f, "乐谱", 0.9f);
            k.TokenAt(5.1f, 1.12f, 2.5f, "乐谱", 0.85f);
            k.Pickup(1, 4.98f, 1.14f, 2.65f, 0.95f);

            // 乐器柜
            k.DoorPuzzle(2, -4.1f, 0f, 13.0f, k.FBack, 2.0f, 2.3f, 0.6f, 1.4f, 2.05f, k.woodDark, k.wood, k.brass, false);

            // 立式电子琴
            k.Box("KeyboardStandL", 4.4f, 0.43f, 5.3f, new Vector3(0.1f, 0.86f, 0.4f), k.metalDark, false);
            k.Box("KeyboardStandR", 5.2f, 0.43f, 5.3f, new Vector3(0.1f, 0.86f, 0.4f), k.metalDark, false);
            k.Mechanism(3, 4.8f, 0.85f, 5.3f, Vector3.left, 1, 0.55f, 0.42f, 1.35f, 0.75f, 0.42f, k.metalDark, k.black);
            k.Box("Keys", 4.57f, 1.0f, 5.3f, new Vector3(0.06f, 0.08f, 1.1f), k.white, false);

            // 定音鼓
            k.Desk(-3.2f, 7.6f, 1.3f, 0.9f, 0.78f, k.wood, k.woodDark);
            k.ChestPuzzle(4, -3.2f, 0.82f, 7.6f, Vector3.right, 0.5f, 0.4f, 0.46f, k.copper, k.brass);
            // 合唱台
            for (int i = 0; i < 3; i++)
            {
                float bx = 4.0f + i * 0.45f;
                float h = 0.36f * (i + 1);
                k.Box("ChoirRiser", bx, h * 0.5f, 10.9f, new Vector3(0.46f, h, 3.0f), k.wood, true);
            }
            k.Pickup(5, 4.04f, 0.42f, 9.7f, 0.9f);

            // 谱柜
            k.Mechanism(6, 2.6f, 0f, 13.2f, k.FBack, 5, 0.52f, 0.42f, 1.5f, 2.0f, 0.55f, k.wood, k.woodLight);
            // 留声机
            k.Desk(0f, 7.2f, 1.5f, 1.0f, 0.76f, k.wood, k.woodDark);
            k.ChestPuzzle(7, 0f, 0.80f, 7.2f, k.FBack, 0.55f, 0.34f, 0.45f, k.woodDark, k.brass);
            k.Cyl("GramophoneHornNeck", 0.1f, 1.24f, 6.92f, 0.06f, 0.35f, k.brass, false, new Vector3(35f, 0f, 25f));
            k.Sph("GramophoneHornBell", 0.22f, 1.42f, 6.82f, 0.32f, k.brass, false);

            // 后墙乐器挂架
            k.Box("InstRack", -1.0f, 2.2f, 14.85f, new Vector3(1.8f, 1.2f, 0.1f), k.woodDark, false);
            k.Sph("HangingGuitarBody", -1.4f, 2.15f, 14.72f, 0.42f, k.woodLight, false);
            k.Box("HangingGuitarNeck", -1.4f, 2.55f, 14.72f, new Vector3(0.07f, 0.6f, 0.06f), k.woodDark, false);
            k.Cyl("HangingFlute", -0.6f, 2.2f, 14.7f, 0.05f, 0.7f, k.metal, false);
            k.Pickup(8, -1.0f, 1.45f, 14.15f, 0.95f);

            // 中央立式钢琴
            k.ChestPuzzle(9, -0.5f, 0f, 11.0f, k.FBack, 1.9f, 1.25f, 0.72f, k.woodDark, k.woodLight);
            k.Box("PianoKeys", -0.5f, 0.82f, 10.56f, new Vector3(1.5f, 0.07f, 0.2f), k.white, false);
            for (int i = 0; i < 5; i++)
                k.Box("PianoBlackKey", -1.15f + i * 0.3f, 0.865f, 10.55f, new Vector3(0.08f, 0.04f, 0.14f), k.black, false);

            k.Lamp(-2.6f, 2.9f, 3.0f, new Color(1f, 0.84f, 0.58f), 0.85f, 6f);
            k.Lamp(2.3f, 2.9f, 8.6f, new Color(1f, 0.84f, 0.58f), 0.78f, 6.3f);
            k.Lamp(0f, 2.9f, 12.4f, new Color(1f, 0.84f, 0.58f), 0.55f, 6f);
        }

        private static void BuildZone8(Kit k)
        {
            Material courtMat = MatBank.Lit("gym_court", Color.white, 0.36f, 0f, null, MatBank.MakePlanks(GameUtil.Hex("9A6A3C"), GameUtil.Hex("6A4424"), 31), new Vector2(2f, 2f));
            k.Box("CourtFloor", 0f, 0.008f, 7.6f, new Vector3(13.0f, 0.012f, 14.8f), courtMat, false);
            k.Box("CourtLine1", 0f, 0.03f, 9.6f, new Vector3(8.2f, 0.01f, 0.1f), k.white, false);
            k.Box("CourtLine2", 0f, 0.03f, 5.6f, new Vector3(8.2f, 0.01f, 0.1f), k.white, false);
            k.Box("CourtLine3", -4.1f, 0.03f, 7.6f, new Vector3(0.1f, 0.01f, 7.4f), k.white, false);
            k.Box("CourtLine4", 4.1f, 0.03f, 7.6f, new Vector3(0.1f, 0.01f, 7.4f), k.white, false);

            k.Bench(-4.2f, 2.6f, 2.4f, 0.55f, 0.42f, k.woodLight, k.metalDark, false, false);
            k.Box("DuffelBag", -4.4f, 0.6f, 2.65f, new Vector3(0.7f, 0.28f, 0.36f), k.blue, false);
            k.Pickup(0, -4.15f, 0.78f, 2.6f, 0.9f);

            // 器材架
            k.Cabinet(5.35f, 0f, 2.9f, 1.7f, 1.9f, 0.5f, Vector3.left, k.metal, k.metalDark, k.metalDark, 0);
            for (int i = 0; i < 3; i++)
                k.Box("EquipShelf", 5.35f, 0.52f + i * 0.46f, 2.9f, new Vector3(0.47f, 0.04f, 1.6f), k.metal, false);
            k.Sph("SpareBall", 5.1f, 0.76f, 3.35f, 0.28f, k.orange, false);
            k.Sph("SpareBall2", 5.1f, 0.76f, 3.05f, 0.26f, k.orange, false);
            k.Pickup(1, 5.02f, 1.15f, 2.55f, 0.9f);

            // 更衣柜组
            k.DoorPuzzle(2, -4.4f, 0f, 13.0f, k.FBack, 1.1f, 2.1f, 0.55f, 0.9f, 1.9f, k.metal, k.blue, k.metal, false);
            k.Cabinet(-5.55f, 0f, 13.0f, 1.0f, 2.1f, 0.55f, k.FBack, k.metal, k.blue, k.metal, 1);
            k.Cabinet(-3.25f, 0f, 13.0f, 1.0f, 2.1f, 0.55f, k.FBack, k.metal, k.blue, k.metal, 1);
            k.Mechanism(3, 4.25f, 0f, 13.0f, k.FBack, 0, 0.6f, 0.5f, 1.6f, 2.3f, 0.6f, k.metal, k.metalDark);

            // 跳马箱
            k.Desk(4.1f, 8.4f, 1.4f, 0.9f, 0.82f, k.woodLight, k.metalDark);
            k.ChestPuzzle(4, 4.1f, 0.86f, 8.4f, Vector3.left, 0.68f, 0.45f, 0.5f, k.woodLight, k.woodDark);

            // 篮球架模型与气针
            k.Desk(1.8f, 10.7f, 1.3f, 0.8f, 0.84f, k.woodLight, k.metalDark);
            k.Cyl("HoopPole", 2.25f, 1.28f, 10.9f, 0.07f, 0.88f, k.metalDark, false);
            k.Box("Backboard", 2.25f, 1.74f, 10.9f, new Vector3(0.42f, 0.3f, 0.05f), k.white, false);
            k.Cyl("HoopRing", 1.92f, 1.63f, 10.9f, 0.28f, 0.05f, k.orange, false);
            k.Pickup(5, 1.55f, 0.93f, 10.7f, 0.9f);

            // 瘪了的篮球
            k.Box("BallStand", -4.8f, 0.45f, 8.2f, new Vector3(0.8f, 0.9f, 0.8f), k.woodDark, true);
            Vector3 ballWorld = k.P(-4.8f, 1.04f, 8.2f);
            k.CustomPuzzle(6, ballWorld, Vector3.right, new Vector3(0.5f, 0.5f, 0.5f), new Vector3(0f, 0.12f, 0f), new Vector3(0f, 80f, 0f), false,
                m =>
                {
                    LPart(m, PrimitiveType.Sphere, "DeflatedBall", Vector3.zero, new Vector3(0.38f, 0.26f, 0.38f), k.orange);
                    LPart(m, PrimitiveType.Sphere, "BallBand", new Vector3(0f, 0f, 0f), new Vector3(0.39f, 0.05f, 0.39f), k.black);
                });

            // 冠军奖杯
            k.Mechanism(7, 0f, 0f, 9.8f, k.FBack, 4, 0.62f, 0.46f, 1.9f, 1.05f, 0.65f, k.woodLight, k.wood);
            k.Cabinet(0f, 0f, 14.35f, 2.4f, 1.1f, 0.55f, k.FBack, k.woodDark, k.woodLight, k.brass, 0);
            for (int i = 0; i < 4; i++)
            {
                float tx = -0.9f + i * 0.6f;
                k.Cyl("TrophyBase", tx, 1.17f, 14.25f, 0.16f, 0.12f, k.brass, false);
                k.Sph("TrophyCup", tx, 1.33f, 14.25f, 0.22f, k.brass, false);
            }

            // 记分牌与螺丝
            k.Box("ScoreTrunk", -2.0f, 0.35f, 14.35f, new Vector3(1.2f, 0.7f, 0.5f), k.metalDark, true);
            k.Box("Scoreboard", -2.0f, 2.6f, 14.92f, new Vector3(2.4f, 1.0f, 0.08f), k.black, false);
            k.Box("ScoreDigits", -2.0f, 2.65f, 14.85f, new Vector3(1.2f, 0.28f, 0.03f), k.accentEm, false);
            k.Pickup(8, -2.0f, 0.86f, 14.08f, 0.9f);

            // 计分牌控制箱
            k.DoorPuzzle(9, 2.6f, 1.1f, 14.55f, k.FBack, 0.85f, 0.95f, 0.3f, 0.72f, 0.82f, k.metalDark, k.red, k.metal, false);

            // 两侧横幅
            k.Box("GymBannerL", -6.42f, 2.7f, 7.2f, new Vector3(0.06f, 1.1f, 3.2f), k.blue, false);
            k.Box("GymBannerR", 6.42f, 2.7f, 7.2f, new Vector3(0.06f, 1.1f, 3.2f), k.red, false);
            k.Lamp(-2.6f, 3.1f, 3.0f, new Color(0.92f, 0.96f, 1f), 0.95f, 8f);
            k.Lamp(2.4f, 3.1f, 8.8f, new Color(0.92f, 0.96f, 1f), 0.9f, 9f);
        }

        private static void BuildZone9(Kit k)
        {
            k.Rug(0f, 7.5f, 4.2f, 5.6f, MatBank.Lit("rug_astro", new Color(0.06f, 0.08f, 0.20f), 0.10f));

            // 后墙星图
            k.Box("StarMapBoard", 0f, 2.55f, 14.93f, new Vector3(5.0f, 1.6f, 0.05f), MatBank.Lit("astro_board", new Color(0.03f, 0.05f, 0.12f), 0.4f), false);
            Material starMat = MatBank.Lit("astro_star", new Color(0.9f, 0.9f, 0.8f), 0.3f, 0f, new Color(0.85f, 0.85f, 0.7f) * 1.5f);
            for (int i = 0; i < 14; i++)
            {
                float sx = Mathf.Sin(i * 2.3f) * 2.1f;
                float sy = 2.55f + Mathf.Cos(i * 1.7f) * 0.58f;
                k.Sph("StarDot", sx, sy, 14.86f, 0.05f + (i % 3) * 0.02f, starMat, false);
            }

            // 观测日志架
            k.Desk(-4.0f, 2.7f, 2.4f, 0.9f, 0.9f, k.woodDark, k.metalDark);
            k.Box("LogRackL", -4.75f, 1.1f, 2.7f, new Vector3(0.05f, 0.36f, 0.5f), k.wood, false);
            k.Box("LogRackR", -3.25f, 1.1f, 2.7f, new Vector3(0.05f, 0.36f, 0.5f), k.wood, false);
            k.TokenAt(-3.9f, 1.0f, 2.75f, "观测日志", 0.9f);
            k.Pickup(0, -3.45f, 0.99f, 2.7f, 1.05f);

            // 望远镜箱
            k.Box("TelescopeCase", 4.6f, 0.32f, 2.95f, new Vector3(1.1f, 0.64f, 0.5f), k.woodDark, true);
            k.Box("CaseLidOpen", 4.6f, 0.66f, 2.68f, new Vector3(1.1f, 0.04f, 0.5f), k.woodDark, false);
            k.Pickup(1, 4.18f, 0.78f, 2.92f, 0.95f);
            k.Cyl("SpareLens", 4.85f, 0.74f, 3.02f, 0.16f, 0.08f, k.brass, false);

            // 主望远镜（三脚架 + 铜镜筒）
            k.Cyl("ScopeLegA", -4.05f, 0.62f, 8.75f, 0.07f, 1.24f, k.metalDark, false, new Vector3(22f, 0f, 24f));
            k.Cyl("ScopeLegB", -3.55f, 0.62f, 8.75f, 0.07f, 1.24f, k.metalDark, false, new Vector3(-22f, 0f, 24f));
            k.Cyl("ScopeLegC", -3.8f, 0.62f, 8.95f, 0.07f, 1.24f, k.metalDark, false, new Vector3(0f, 0f, 0f));
            k.Sph("ScopeMount", -3.8f, 1.22f, 8.8f, 0.22f, k.metalDark, false);
            Vector3 scopeWorld = k.P(-3.8f, 1.5f, 8.8f);
            k.CustomPuzzle(2, scopeWorld, k.FFront, new Vector3(1.0f, 1.0f, 1.4f), new Vector3(0f, 0.1f, 0f), new Vector3(12f, 0f, 0f), true,
                m =>
                {
                    LPart(m, PrimitiveType.Cylinder, "ScopeTube", Vector3.zero, new Vector3(0.34f, 0.7f, 0.34f), k.copper, new Vector3(58f, 0f, -32f));
                    LPart(m, PrimitiveType.Cylinder, "ScopeBandA", new Vector3(-0.25f, 0.2f, 0f), new Vector3(0.37f, 0.05f, 0.37f), k.brass, new Vector3(58f, 0f, -32f));
                    LPart(m, PrimitiveType.Cylinder, "ScopeBandB", new Vector3(0.20f, -0.15f, 0f), new Vector3(0.37f, 0.05f, 0.37f), k.brass, new Vector3(58f, 0f, -32f));
                    LPart(m, PrimitiveType.Cylinder, "ScopeLens", new Vector3(0.52f, -0.08f, 0.19f), new Vector3(0.26f, 0.015f, 0.26f), k.glass, new Vector3(58f, 0f, -32f));
                });

            // 穹顶控制台
            k.Mechanism(3, -4.05f, 0f, 13.0f, k.FBack, 0, 0.62f, 0.5f, 2.1f, 1.25f, 0.7f, k.metalDark, k.metal);
            k.Box("StarScreen", -4.05f, 2.35f, 14.9f, new Vector3(2.0f, 0.8f, 0.05f), k.accentEm, false);

            // 穹顶手动转盘
            k.Box("DomeWheelBase", -1.5f, 0.45f, 6.9f, new Vector3(1.0f, 0.9f, 0.9f), k.woodDark, true);
            Vector3 wheelWorld = k.P(-1.5f, 1.3f, 6.72f);
            k.CustomPuzzle(4, wheelWorld, k.FBack, new Vector3(0.85f, 0.85f, 0.28f), new Vector3(0f, 0f, 0.12f), new Vector3(0f, 0f, 90f), true,
                m =>
                {
                    LPart(m, PrimitiveType.Cylinder, "WheelDisc", Vector3.zero, new Vector3(0.66f, 0.035f, 0.66f), k.brass, new Vector3(90f, 0f, 0f));
                    LPart(m, PrimitiveType.Cylinder, "WheelHub", new Vector3(0f, 0f, 0.05f), new Vector3(0.16f, 0.04f, 0.16f), k.metalDark, new Vector3(90f, 0f, 0f));
                    for (int i = 0; i < 3; i++)
                        LPart(m, PrimitiveType.Cube, "WheelSpoke", new Vector3(0f, 0f, 0.02f), new Vector3(0.035f, 0.6f, 0.025f), k.metalDark, new Vector3(0f, 0f, i * 60f));
                });

            // 行星模型
            k.Desk(2.6f, 8.9f, 1.7f, 1.0f, 0.84f, k.woodDark, k.metalDark);
            k.Cyl("SunModel", 2.1f, 1.0f, 8.9f, 0.22f, 0.24f, MatBank.Lit("sun_model", GameUtil.Hex("FFC24D"), 0.4f, 0f, GameUtil.Hex("FFB13A") * 1.4f), false);
            for (int i = 0; i < 3; i++)
                k.Sph("PlanetModel", 2.1f + Mathf.Sin(i * 2.1f) * 0.45f, 1.25f + i * 0.12f, 8.9f + Mathf.Cos(i * 2.1f) * 0.32f, 0.11f, i == 0 ? k.blue : (i == 1 ? k.red : k.cream), false);
            k.Pickup(5, 2.95f, 0.96f, 8.86f, 1.05f);

            // 星图投影台
            k.Desk(0.3f, 10.8f, 1.4f, 0.9f, 0.82f, k.woodDark, k.metalDark);
            k.ChestPuzzle(6, 0.3f, 0.86f, 10.8f, k.FBack, 0.6f, 0.35f, 0.5f, k.metalDark, k.brass);

            // 星轨仪保险箱
            k.Box("AstroSafeStand", 5.55f, 0.325f, 11.3f, new Vector3(0.6f, 0.65f, 1.15f), k.woodDark, true);
            k.Mechanism(7, 5.55f, 0.65f, 11.3f, Vector3.left, 5, 0.5f, 0.42f, 1.15f, 1.1f, 0.6f, k.metalDark, k.metal);

            // 观测记录柜与扳手
            k.Cabinet(3.9f, 0f, 14.35f, 1.8f, 1.9f, 0.55f, k.FBack, k.woodDark, k.wood, k.woodDark, 2);
            k.Pickup(8, 3.65f, 1.02f, 14.04f, 0.9f);

            // 中央星轨终端
            k.Mechanism(9, 0f, 0f, 13.0f, k.FBack, 2, 0.66f, 0.55f, 2.1f, 1.35f, 0.6f, k.metalDark, k.metal);

            k.Lamp(0f, 3.1f, 7.2f, new Color(0.55f, 0.65f, 1f), 0.7f, 11f);
            k.Lamp(-2.4f, 2.9f, 4.2f, new Color(1f, 0.82f, 0.58f), 0.75f, 6f);
            k.Lamp(2.8f, 2.9f, 10.5f, new Color(1f, 0.82f, 0.58f), 0.65f, 6f);
        }
    }
}
