using UnityEngine;

namespace SchoolEscape
{
    /// <summary>
    /// v2 房间内饰：每个房间是一间真正的功能教室（家具、设备、杂物、氛围光），
    /// 100 个谜题全部藏在对应的物件里（抽屉/柜门/仪器/箱子……），不再有悬浮标题与底座。
    /// </summary>
    public static partial class WorldBuilder
    {
        private static Color Hex(string hex) { return GameUtil.Hex(hex); }

        private static void BuildRoomInterior(GameManager game, Transform worldRoot, int zone)
        {
            var kit = new Kit(game, worldRoot, zone);
            switch (zone)
            {
                case 0: BuildZone0(kit); break;
                case 1: BuildZone1(kit); break;
                case 2: BuildZone2(kit); break;
                case 3: BuildZone3(kit); break;
                case 4: BuildZone4(kit); break;
                case 5: BuildZone5(kit); break;
                case 6: BuildZone6(kit); break;
                case 7: BuildZone7(kit); break;
                case 8: BuildZone8(kit); break;
                default: BuildZone9(kit); break;
            }
        }

        private static GameObject LPart(Transform parent, PrimitiveType type, string name, Vector3 pos, Vector3 scale, Material mat, Vector3? euler = null)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.transform.localRotation = euler.HasValue ? Quaternion.Euler(euler.Value) : Quaternion.identity;
            var r = go.GetComponent<Renderer>();
            if (r != null && mat != null) r.sharedMaterial = mat;
            var c = go.GetComponent<Collider>();
            if (c != null) Object.Destroy(c);
            return go;
        }

        /// <summary>房间搭建工具：统一坐标（x 为房间横向，t 为离走廊门洞的进深，y 为世界高度）。</summary>
        private sealed class Kit
        {
            public Transform root;
            public GameManager game;
            public int zone;
            public int side;
            public float cx;
            public float floorBase;
            public float doorZ;
            public Color accentColor;
            public Material wood, woodDark, woodLight, metal, metalDark, white, paper, black, accent, accentEm;
            public Material brass, copper, red, green, blue, cream, orange, cardboard, fabric, glass, darkFabric;

            public Kit(GameManager g, Transform worldRoot, int z)
            {
                game = g;
                zone = z;
                side = ZoneSide(z);
                cx = ZoneCenterX(z);
                floorBase = ZoneBaseY(z);
                doorZ = ZoneDoorZ(z);
                accentColor = ZoneInfo.All[z].accent;
                var go = new GameObject("Interior_" + z + "_" + ZoneInfo.All[z].name);
                root = go.transform;
                root.SetParent(worldRoot, false);

                wood = MatBank.Lit("kit_wood_" + z, new Color(0.36f, 0.24f, 0.15f), 0.30f, 0f);
                woodDark = MatBank.Lit("kit_wooddark_" + z, new Color(0.14f, 0.10f, 0.07f), 0.28f, 0f);
                woodLight = MatBank.Lit("kit_woodlight_" + z, new Color(0.62f, 0.45f, 0.27f), 0.30f, 0f);
                metal = MatBank.Lit("kit_metal_" + z, new Color(0.55f, 0.58f, 0.64f), 0.55f, 0.65f);
                metalDark = MatBank.Lit("kit_metaldark_" + z, new Color(0.11f, 0.13f, 0.16f), 0.50f, 0.50f);
                white = MatBank.Lit("kit_white_" + z, new Color(0.90f, 0.88f, 0.84f), 0.30f, 0f);
                paper = MatBank.Lit("kit_paper_" + z, new Color(0.88f, 0.83f, 0.70f), 0.18f, 0f);
                black = MatBank.Lit("kit_black_" + z, new Color(0.04f, 0.045f, 0.055f), 0.45f, 0f);
                accent = MatBank.Lit("kit_accent_" + z, accentColor, 0.40f, 0.10f);
                accentEm = MatBank.Lit("kit_accentem_" + z, accentColor, 0.40f, 0.05f, accentColor * 1.15f);
                brass = MatBank.Lit("kit_brass", new Color(0.80f, 0.62f, 0.26f), 0.55f, 0.70f);
                copper = MatBank.Lit("kit_copper", new Color(0.62f, 0.33f, 0.18f), 0.50f, 0.60f);
                red = MatBank.Lit("kit_red", new Color(0.55f, 0.10f, 0.10f), 0.38f, 0f);
                green = MatBank.Lit("kit_green", new Color(0.10f, 0.36f, 0.22f), 0.38f, 0f);
                blue = MatBank.Lit("kit_blue", new Color(0.12f, 0.28f, 0.55f), 0.40f, 0f);
                cream = MatBank.Lit("kit_cream", new Color(0.90f, 0.86f, 0.74f), 0.22f, 0f);
                orange = MatBank.Lit("kit_orange", new Color(0.78f, 0.36f, 0.10f), 0.36f, 0f);
                cardboard = MatBank.Lit("kit_cardboard_" + z, new Color(0.47f, 0.35f, 0.22f), 0.14f, 0f);
                fabric = MatBank.Lit("kit_fabric_" + z, Color.Lerp(accentColor, new Color(0.18f, 0.18f, 0.24f), 0.58f), 0.10f, 0f);
                glass = MatBank.Lit("kit_glass_" + z, new Color(0.52f, 0.70f, 0.78f), 0.86f, 0.15f);
                darkFabric = MatBank.Lit("kit_darkfabric", new Color(0.08f, 0.09f, 0.13f), 0.10f, 0f);
            }

            public Vector3 P(float x, float y, float t)
            {
                return new Vector3(cx + x, floorBase + y, doorZ + side * t);
            }

            public Vector3 FBack { get { return new Vector3(0f, 0f, -side); } }
            public Vector3 FFront { get { return new Vector3(0f, 0f, side); } }

            public GameObject Shape(PrimitiveType type, string name, float x, float y, float t, Vector3 scale, Material mat, bool col = true, Vector3? euler = null)
            {
                return Prim(type, name, root, P(x, y, t), scale, mat, euler.HasValue ? Quaternion.Euler(euler.Value) : (Quaternion?)null, col);
            }

            public GameObject Box(string name, float x, float y, float t, Vector3 size, Material mat, bool col = true)
            {
                return Prim(PrimitiveType.Cube, name, root, P(x, y, t), size, mat, null, col);
            }

            public GameObject BoxW(string name, Vector3 worldPos, Vector3 size, Material mat, bool col = true, Quaternion? rot = null)
            {
                return Prim(PrimitiveType.Cube, name, root, worldPos, size, mat, rot, col);
            }

            public GameObject Cyl(string name, float x, float y, float t, float diameter, float height, Material mat, bool col = true, Vector3? euler = null)
            {
                return Prim(PrimitiveType.Cylinder, name, root, P(x, y, t), new Vector3(diameter, height * 0.5f, diameter), mat,
                    euler.HasValue ? Quaternion.Euler(euler.Value) : (Quaternion?)null, col);
            }

            public GameObject Sph(string name, float x, float y, float t, float diameter, Material mat, bool col = false)
            {
                return Prim(PrimitiveType.Sphere, name, root, P(x, y, t), Vector3.one * diameter, mat, null, col);
            }

            public Light Lamp(float x, float y, float t, Color color, float intensity, float range)
            {
                return LightAt(root, "RoomLamp_" + zone + "_" + Mathf.RoundToInt(x * 10f) + "_" + Mathf.RoundToInt(t * 10f), P(x, y, t), color, intensity, range, false, false);
            }

            // ─────────────── 家具 ───────────────

            public void Desk(float x, float t, float w, float d, float h, Material top, Material body, bool col = true)
            {
                Box("DeskTop", x, h, t, new Vector3(w, 0.08f, d), top, col);
                Box("DeskApron", x, h - 0.11f, t, new Vector3(w - 0.12f, 0.14f, d - 0.12f), body, col);
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    Box("DeskLeg", x + sx * (w * 0.5f - 0.07f), h * 0.5f, t + sx * 0.0f, new Vector3(0.09f, h, 0.09f), body, false);
                    Box("DeskLegBack", x + sx * (w * 0.5f - 0.07f), h * 0.5f, t + (d * 0.5f - 0.07f), new Vector3(0.09f, h, 0.09f), body, false);
                    Box("DeskLegFront", x + sx * (w * 0.5f - 0.07f), h * 0.5f, t - (d * 0.5f - 0.07f), new Vector3(0.09f, h, 0.09f), body, false);
                }
            }

            public void RoundTable(float x, float t, float diameter, float h, Material top, Material leg)
            {
                Cyl("RoundTop", x, h, t, diameter, 0.07f, top, true);
                Cyl("RoundLeg", x, h * 0.5f, t, 0.12f, h, leg, false);
                Cyl("RoundFoot", x, 0.04f, t, diameter * 0.55f, 0.08f, leg, false);
            }

            public void Chair(float x, float t, float backDz, Material seat, Material frame)
            {
                Box("ChairSeat", x, 0.46f, t, new Vector3(0.46f, 0.06f, 0.46f), seat, false);
                Box("ChairBack", x, 0.76f, t + backDz, new Vector3(0.44f, 0.46f, 0.05f), seat, false);
                for (int sx = -1; sx <= 1; sx += 2)
                    for (int sz = -1; sz <= 1; sz += 2)
                        Box("ChairLeg", x + sx * 0.19f, 0.23f, t + sz * 0.19f, new Vector3(0.045f, 0.46f, 0.045f), frame, false);
            }

            public void Bench(float x, float t, float w, float d, float seatY, Material seat, Material frame, bool back, bool backAtHighT)
            {
                Box("BenchSeat", x, seatY, t, new Vector3(w, 0.10f, d), seat, true);
                if (back)
                {
                    float dz = (backAtHighT ? 1f : -1f) * (d * 0.5f - 0.04f);
                    Box("BenchBack", x, seatY + 0.42f, t + dz, new Vector3(w, 0.62f, 0.08f), seat, false);
                }
                for (int sx = -1; sx <= 1; sx += 2)
                    Box("BenchLeg", x + sx * (w * 0.5f - 0.12f), seatY * 0.5f, t, new Vector3(0.10f, seatY, d * 0.72f), frame, false);
            }

            /// <summary>带正面的柜子：face 为正面朝向（世界方向，水平）。doors=0 为开放搁架。</summary>
            public void Cabinet(float x, float floorY, float t, float w, float h, float d, Vector3 face, Material body, Material front, Material trim, int doors, bool col = true)
            {
                face = new Vector3(face.x, 0f, face.z).normalized;
                bool alongX = Mathf.Abs(face.x) > 0.5f;
                Vector3 size = alongX ? new Vector3(d, h, w) : new Vector3(w, h, d);
                Box("CabinetBody", x, floorY + h * 0.5f, t, size, body, col);
                Box("CabinetPlinth", x, floorY + 0.05f, t, size + new Vector3(0.05f, 0.04f, 0.05f), trim, false);
                Box("CabinetTop", x, floorY + h + 0.025f, t, size + new Vector3(0.08f, 0.05f, 0.08f), trim, false);
                if (doors <= 0) return;
                Quaternion q = Quaternion.LookRotation(face, Vector3.up);
                Vector3 right = q * Vector3.right;
                float dw = (w - 0.08f) / doors;
                for (int i = 0; i < doors; i++)
                {
                    float lx = (i - (doors - 1) * 0.5f) * dw;
                    Vector3 wp = P(x, floorY + h * 0.52f, t) + face * (d * 0.5f + 0.018f) + right * lx;
                    Vector3 ps = alongX ? new Vector3(0.035f, h * 0.80f, dw - 0.035f) : new Vector3(dw - 0.035f, h * 0.80f, 0.035f);
                    Prim(PrimitiveType.Cube, "CabDoor", root, wp, ps, front, null, false);
                    Vector3 hp = P(x, floorY + h * 0.52f, t) + face * (d * 0.5f + 0.055f) + right * (lx + dw * 0.30f);
                    Prim(PrimitiveType.Sphere, "CabHandle", root, hp, Vector3.one * 0.055f, trim, null, false);
                }
            }

            public void ShelfBooks(float x, float floorY, float t, float w, float h, float d, Vector3 face, Material body)
            {
                face = new Vector3(face.x, 0f, face.z).normalized;
                bool alongX = Mathf.Abs(face.x) > 0.5f;
                Vector3 right = Quaternion.LookRotation(face, Vector3.up) * Vector3.right;
                Cabinet(x, floorY, t, w, h, d, face, body, body, woodDark, 0, true);
                int rows = Mathf.Max(2, Mathf.RoundToInt(h / 0.45f));
                Material[] cols = { red, green, blue, cream, orange, paper };
                for (int r = 0; r < rows; r++)
                {
                    float sy = floorY + 0.10f + r * ((h - 0.2f) / rows) + 0.18f;
                    int n = Mathf.FloorToInt(w / 0.10f) - 1;
                    for (int i = 0; i < n; i++)
                    {
                        float hsh = Mathf.Sin((i + 1) * 12.9898f + r * 78.233f + zone * 3.7f) * 43758.5453f;
                        float nrm = hsh - Mathf.Floor(hsh);
                        float bw = 0.045f + nrm * 0.035f;
                        float bh = 0.18f + nrm * 0.16f;
                        float lx = (i - (n - 1) * 0.5f) * 0.10f;
                        Vector3 wp = P(x, sy - 0.18f + bh * 0.5f, t) + face * (d * 0.5f + 0.02f) + right * lx;
                        Vector3 bs = alongX ? new Vector3(0.08f, bh, bw) : new Vector3(bw, bh, 0.08f);
                        Prim(PrimitiveType.Cube, "Book", root, wp, bs, cols[(i * 3 + r + zone) % cols.Length], null, false);
                    }
                }
            }

            public void Rug(float x, float t, float w, float d, Material mat)
            {
                Box("Rug", x, 0.012f, t, new Vector3(w, 0.02f, d), mat, false);
            }

            public void Plant(float x, float t, float scale, Material potMat)
            {
                Cyl("PlantPot", x, 0.22f * scale, t, 0.42f * scale, 0.44f * scale, potMat, true);
                Cyl("PlantStem", x, 0.62f * scale, t, 0.06f * scale, 0.5f * scale, woodDark, false);
                for (int i = 0; i < 5; i++)
                {
                    float a = i * 1.257f;
                    Sph("Leaf", x + Mathf.Cos(a) * 0.20f * scale, (0.72f + 0.06f * i) * scale, t + Mathf.Sin(a) * 0.20f * scale, 0.34f * scale,
                        MatBank.Lit("kit_leaf", new Color(0.12f, 0.36f, 0.18f), 0.25f));
                }
            }

            public void WallPoster(float x, float y, float t, float w, float h, Material face, bool facingBackWall, float frameT = 0.035f)
            {
                Quaternion rot = Quaternion.Euler(0f, facingBackWall ? (side > 0 ? 180f : 0f) : (side > 0 ? 0f : 180f), 0f);
                Vector3 wp = P(x, y, t);
                Vector3 size = new Vector3(w, h, 0.035f);
                BoxW("PosterFrame", wp - rot * Vector3.forward * 0.01f, size + new Vector3(0.07f, 0.07f, 0.01f), woodDark, false, rot);
                BoxW("PosterFace", wp, size, face, false, rot);
            }

            // ─────────────── 小物件（钥匙/纸条/瓶子/仪器…） ───────────────

            public void TokenAt(float x, float y, float t, string token, float scale = 1f)
            {
                var go = new GameObject("Clutter");
                go.transform.SetParent(root, false);
                go.transform.position = P(x, y, t);
                go.transform.rotation = Quaternion.Euler(0f, side > 0 ? 20f : -20f, 0f);
                Token(go.transform, token, scale);
            }

            /// <summary>在 pivot 下生成可辨识的小道具，全部无碰撞。</summary>
            public void Token(Transform pivot, string raw, float scale)
            {
                string s = raw ?? "";
                float k = scale;
                Material gold = brass;
                if (s.Contains("钥匙"))
                {
                    LPart(pivot, PrimitiveType.Cylinder, "KeyShaft", new Vector3(0.02f, 0f, 0f) * k, new Vector3(0.035f, 0.15f, 0.035f) * k, gold, new Vector3(0f, 0f, 90f));
                    LPart(pivot, PrimitiveType.Sphere, "KeyHead", new Vector3(-0.14f, 0f, 0f) * k, new Vector3(0.11f, 0.11f, 0.045f) * k, gold);
                    LPart(pivot, PrimitiveType.Cube, "KeyTooth1", new Vector3(0.06f, -0.045f, 0f) * k, new Vector3(0.03f, 0.07f, 0.035f) * k, gold);
                    LPart(pivot, PrimitiveType.Cube, "KeyTooth2", new Vector3(0.11f, -0.035f, 0f) * k, new Vector3(0.025f, 0.05f, 0.035f) * k, gold);
                    return;
                }
                if (s.Contains("胶卷") || s.Contains("磁带") || s.Contains("胶片"))
                {
                    LPart(pivot, PrimitiveType.Cube, "Cassette", Vector3.zero, new Vector3(0.22f, 0.05f, 0.30f) * k, black);
                    LPart(pivot, PrimitiveType.Cube, "CassetteLabel", new Vector3(0f, 0.028f, 0f) * k, new Vector3(0.16f, 0.012f, 0.17f) * k, cream);
                    LPart(pivot, PrimitiveType.Cylinder, "ReelL", new Vector3(-0.045f, 0.035f, 0f) * k, new Vector3(0.055f, 0.02f, 0.055f) * k, metalDark);
                    LPart(pivot, PrimitiveType.Cylinder, "ReelR", new Vector3(0.045f, 0.035f, 0f) * k, new Vector3(0.055f, 0.02f, 0.055f) * k, metalDark);
                    return;
                }
                if (s.Contains("试剂") || s.Contains("颜料") || s.Contains("溶") || s.Contains("水") || s.Contains("滴管") || s.Contains("胶水"))
                {
                    Color c = Hex("5B8FE8");
                    if (s.Contains("紫")) c = Hex("9A5BD6");
                    else if (s.Contains("红")) c = Hex("D64545");
                    else if (s.Contains("白")) c = Hex("F0EEE6");
                    else if (s.Contains("绿")) c = Hex("55B26B");
                    else if (s.Contains("松节油")) c = Hex("D9C27A");
                    Material liq = MatBank.Lit("kit_liq_" + ColorUtility.ToHtmlStringRGB(c), c, 0.55f, 0f, c * 0.55f);
                    LPart(pivot, PrimitiveType.Cylinder, "BottleBody", new Vector3(0f, 0.09f, 0f) * k, new Vector3(0.12f, 0.09f, 0.12f) * k, liq);
                    LPart(pivot, PrimitiveType.Cylinder, "BottleNeck", new Vector3(0f, 0.21f, 0f) * k, new Vector3(0.06f, 0.035f, 0.06f) * k, glass);
                    LPart(pivot, PrimitiveType.Cylinder, "BottleCap", new Vector3(0f, 0.255f, 0f) * k, new Vector3(0.07f, 0.018f, 0.07f) * k, metalDark);
                    return;
                }
                if (s.Contains("电池"))
                {
                    for (int i = -1; i <= 1; i += 2)
                    {
                        LPart(pivot, PrimitiveType.Cylinder, "Battery", new Vector3(i * 0.04f, 0.08f, 0f) * k, new Vector3(0.055f, 0.09f, 0.055f) * k, metalDark);
                        LPart(pivot, PrimitiveType.Cylinder, "BatteryCap", new Vector3(i * 0.04f, 0.177f, 0f) * k, new Vector3(0.035f, 0.012f, 0.035f) * k, brass);
                    }
                    return;
                }
                if (s.Contains("书"))
                {
                    Material cover = s.Contains("漫画") ? orange : blue;
                    LPart(pivot, PrimitiveType.Cube, "BookCover", Vector3.zero, new Vector3(0.24f, 0.055f, 0.32f) * k, cover);
                    LPart(pivot, PrimitiveType.Cube, "BookPages", new Vector3(0.012f, 0f, 0f) * k, new Vector3(0.225f, 0.038f, 0.30f) * k, paper);
                    return;
                }
                if (s.Contains("粉笔") || s.Contains("笔") || s.Contains("棒"))
                {
                    Material body = s.Contains("粉笔") ? white : (s.Contains("鼓") ? woodLight : metal);
                    LPart(pivot, PrimitiveType.Cylinder, "Stick", Vector3.zero, new Vector3(0.035f, 0.16f, 0.035f) * k, body, new Vector3(0f, 0f, 88f));
                    if (s.Contains("画笔") || s.Contains("钢笔"))
                    {
                        LPart(pivot, PrimitiveType.Cylinder, "Tip", new Vector3(0.16f, 0f, 0f) * k, new Vector3(0.04f, 0.04f, 0.04f) * k, s.Contains("画笔") ? red : metalDark, new Vector3(0f, 0f, 88f));
                    }
                    return;
                }
                if (s.Contains("扳手") || s.Contains("螺丝刀") || s.Contains("铲"))
                {
                    LPart(pivot, PrimitiveType.Cube, "ToolHandle", new Vector3(-0.06f, 0f, 0f) * k, new Vector3(0.20f, 0.05f, 0.05f) * k, woodLight);
                    LPart(pivot, PrimitiveType.Cube, "ToolHead", new Vector3(0.09f, 0f, 0f) * k, s.Contains("扳手") ? new Vector3(0.12f, 0.11f, 0.035f) * k : new Vector3(0.16f, 0.03f, 0.03f) * k, metal);
                    return;
                }
                if (s.Contains("结晶") || s.Contains("陨石") || s.Contains("晶体") || s.Contains("徽章") || s.Contains("纪念章"))
                {
                    if (s.Contains("徽章") || s.Contains("纪念章"))
                    {
                        LPart(pivot, PrimitiveType.Cylinder, "Medal", Vector3.zero, new Vector3(0.22f, 0.022f, 0.22f) * k, gold, new Vector3(90f, 0f, 0f));
                    }
                    else
                    {
                        Color gemCol = s.Contains("结晶") ? Hex("6FA8FF") : (s.Contains("陨石") ? Hex("E08A3C") : Hex("D9A441"));
                        Material gemMat = MatBank.Lit("kit_gem_" + raw, gemCol, 0.6f, 0.2f, gemCol * 0.7f);
                        LPart(pivot, PrimitiveType.Sphere, "Crystal", Vector3.zero, new Vector3(0.20f, 0.26f, 0.18f) * k, gemMat, new Vector3(12f, 20f, 8f));
                    }
                    return;
                }
                if (s.Contains("U盘"))
                {
                    LPart(pivot, PrimitiveType.Cube, "UsbBody", new Vector3(-0.02f, 0f, 0f) * k, new Vector3(0.20f, 0.04f, 0.10f) * k, metalDark);
                    LPart(pivot, PrimitiveType.Cube, "UsbPlug", new Vector3(0.11f, 0f, 0f) * k, new Vector3(0.07f, 0.025f, 0.07f) * k, metal);
                    return;
                }
                if (s.Contains("内存"))
                {
                    LPart(pivot, PrimitiveType.Cube, "RamStick", Vector3.zero, new Vector3(0.36f, 0.035f, 0.12f) * k, green);
                    for (int i = -2; i <= 2; i++)
                        LPart(pivot, PrimitiveType.Cube, "RamChip", new Vector3(i * 0.055f, 0.025f, 0f) * k, new Vector3(0.035f, 0.02f, 0.07f) * k, black);
                    return;
                }
                if (s.Contains("曲别针") || s.Contains("图钉") || s.Contains("气针") || s.Contains("螺丝") || s.Contains("挂钩"))
                {
                    Material m = s.Contains("螺丝") || s.Contains("气针") ? metal : (s.Contains("图钉") || s.Contains("挂钩") ? red : metal);
                    LPart(pivot, PrimitiveType.Cube, "SmallPartA", new Vector3(0f, 0.02f, 0f) * k, new Vector3(0.22f, 0.025f, 0.025f) * k, m);
                    if (s.Contains("曲别针")) LPart(pivot, PrimitiveType.Cube, "SmallPartB", new Vector3(0.09f, 0.06f, 0f) * k, new Vector3(0.025f, 0.10f, 0.025f) * k, m);
                    else if (s.Contains("图钉")) LPart(pivot, PrimitiveType.Cylinder, "PinHead", new Vector3(0f, 0.05f, 0f) * k, new Vector3(0.08f, 0.025f, 0.08f) * k, red);
                    else if (s.Contains("挂钩")) LPart(pivot, PrimitiveType.Cube, "Hook", new Vector3(0.09f, 0.05f, 0f) * k, new Vector3(0.025f, 0.09f, 0.025f) * k, m);
                    else LPart(pivot, PrimitiveType.Cylinder, "SmallHead", new Vector3(-0.12f, 0f, 0f) * k, new Vector3(0.08f, 0.03f, 0.08f) * k, m, new Vector3(0f, 0f, 90f));
                    return;
                }
                if (s.Contains("巧克力"))
                {
                    LPart(pivot, PrimitiveType.Cube, "Chocolate", new Vector3(0f, 0.03f, 0f) * k, new Vector3(0.20f, 0.05f, 0.12f) * k, MatBank.Lit("kit_choco", new Color(0.30f, 0.16f, 0.09f), 0.35f));
                    LPart(pivot, PrimitiveType.Cube, "ChocoWrap", new Vector3(-0.04f, 0.03f, 0f) * k, new Vector3(0.09f, 0.058f, 0.13f) * k, red);
                    return;
                }
                if (s.Contains("照片"))
                {
                    LPart(pivot, PrimitiveType.Cube, "Photo", new Vector3(0f, 0.02f, 0f) * k, new Vector3(0.26f, 0.016f, 0.19f) * k, paper);
                    LPart(pivot, PrimitiveType.Cube, "PhotoImage", new Vector3(0f, 0.032f, 0f) * k, new Vector3(0.20f, 0.008f, 0.13f) * k, blue);
                    return;
                }
                // 便签、卡片、证件、地图、记录、页面等纸张类
                Material paperMat = s.Contains("旧") || s.Contains("泛黄") ? cream : paper;
                LPart(pivot, PrimitiveType.Cube, "Card", new Vector3(0f, 0.02f, 0f) * k, new Vector3(0.27f, 0.018f, 0.19f) * k, paperMat, new Vector3(0f, 12f, 0f));
                LPart(pivot, PrimitiveType.Cube, "CardMark", new Vector3(-0.05f, 0.035f, 0.02f) * k, new Vector3(0.09f, 0.012f, 0.03f) * k, red, new Vector3(0f, 12f, 0f));
            }

            // ─────────────── 谜题站点 ───────────────

            public Material Led(int slot)
            {
                Color c = Hex("E6A93C");
                return MatBank.Lit("led_" + zone + "_" + slot, c, 0.55f, 0.1f, c * 1.25f);
            }

            private PuzzleStation BeginWorld(int slot, string name, Vector3 worldPos, Vector3 face, Vector3 colSize, Vector3 colCenter)
            {
                var go = new GameObject("P_" + slot + "_" + name);
                go.transform.SetParent(root, false);
                go.transform.position = worldPos;
                if (face != Vector3.zero) go.transform.rotation = Quaternion.LookRotation(face.normalized, Vector3.up);
                var bc = go.AddComponent<BoxCollider>();
                bc.size = colSize;
                bc.center = colCenter;
                return go.AddComponent<PuzzleStation>();
            }

            private void Done(PuzzleStation st, int slot, Transform motion, Vector3 openPos, Vector3 openEuler, Transform spark, Material led)
            {
                st.Init(game.Puzzles[zone * 10 + slot], motion, openPos, openEuler, spark, led);
                game.Stations.Add(st);
            }

            /// <summary>可拾取线索：一个小道具直接藏在场景里，E 搜索后收走。</summary>
            public void Pickup(int slot, float x, float y, float t, float scale = 1f)
            {
                PuzzleDef def = game.Puzzles[zone * 10 + slot];
                var st = BeginWorld(slot, def.objectName, P(x, y, t), Vector3.zero, new Vector3(0.42f, 0.42f, 0.42f) * Mathf.Max(0.85f, scale), Vector3.zero);
                var motion = new GameObject("PickupItem").transform;
                motion.SetParent(st.transform, false);
                motion.localRotation = Quaternion.Euler(0f, side > 0 ? 18f : -18f, 0f);
                Token(motion, def.rewardItem, scale);
                Done(st, slot, motion, Vector3.zero, Vector3.zero, null, null);
            }

            /// <summary>带翻盖的箱子/仪器（UseItem 目标）：解开后盖子向上翻开，里面露出微光。</summary>
            public void ChestPuzzle(int slot, float x, float yBase, float t, Vector3 face, float w, float h, float d, Material bodyMat, Material trimMat)
            {
                PuzzleDef def = game.Puzzles[zone * 10 + slot];
                face = new Vector3(face.x, 0f, face.z).normalized;
                var st = BeginWorld(slot, def.objectName, P(x, yBase + h * 0.5f, t), face, new Vector3(w * 1.08f, h * 1.06f, d * 1.1f), Vector3.zero);
                Transform rt = st.transform;
                LPart(rt, PrimitiveType.Cube, "ChestBase", new Vector3(0f, -h * 0.27f, 0f), new Vector3(w, h * 0.46f, d), bodyMat);
                LPart(rt, PrimitiveType.Cube, "ChestBaseTrim", new Vector3(0f, -h * 0.03f, 0f), new Vector3(w * 1.03f, h * 0.055f, d * 1.03f), trimMat);
                LPart(rt, PrimitiveType.Cube, "ChestLatch", new Vector3(0f, -h * 0.05f, d * 0.5f + 0.02f), new Vector3(0.10f, 0.13f, 0.04f), trimMat);
                Material glow = MatBank.Lit("chest_glow_" + zone + "_" + slot, accentColor, 0.4f, 0f, accentColor * 1.25f);
                LPart(rt, PrimitiveType.Sphere, "InnerGlow", new Vector3(0f, 0.08f, 0f), new Vector3(w * 0.48f, h * 0.23f, d * 0.55f), glow);
                var lid = new GameObject("Lid").transform;
                lid.SetParent(rt, false);
                lid.localPosition = new Vector3(0f, 0f, -d * 0.5f);
                LPart(lid, PrimitiveType.Cube, "LidPanel", new Vector3(0f, h * 0.19f, d * 0.5f), new Vector3(w, h * 0.36f, d), bodyMat);
                LPart(lid, PrimitiveType.Cube, "LidTrim", new Vector3(0f, h * 0.10f, d * 0.5f), new Vector3(w * 1.03f, h * 0.05f, d * 1.03f), trimMat);
                LPart(lid, PrimitiveType.Cube, "LidTop", new Vector3(0f, h * 0.38f, d * 0.5f), new Vector3(w * 0.88f, 0.03f, d * 0.84f), trimMat);
                Material led = Led(slot);
                var ledGo = LPart(rt, PrimitiveType.Sphere, "StatusLight", new Vector3(w * 0.5f - 0.035f, h * 0.5f + 0.02f, d * 0.5f + 0.02f), Vector3.one * 0.065f, led);
                Done(st, slot, lid, lid.localPosition, new Vector3(-100f, 0f, 0f), ledGo.transform, led);
            }

            /// <summary>带单扇柜门的柜子（UseItem 目标）：解开后柜门向外旋转打开。</summary>
            public void DoorPuzzle(int slot, float xCenter, float floorY, float tCenter, Vector3 face, float cabW, float cabH, float cabD, float leafW, float leafH, Material bodyMat, Material doorMat, Material trimMat, bool hingeRight = false)
            {
                PuzzleDef def = game.Puzzles[zone * 10 + slot];
                face = new Vector3(face.x, 0f, face.z).normalized;
                bool alongX = Mathf.Abs(face.x) > 0.5f;
                Vector3 center = P(xCenter, floorY + cabH * 0.5f, tCenter);
                Vector3 bodySize = alongX ? new Vector3(cabD, cabH, cabW) : new Vector3(cabW, cabH, cabD);
                Box("DoorCabBody", xCenter, floorY + cabH * 0.5f, tCenter, bodySize, bodyMat, true);
                Box("DoorCabTop", xCenter, floorY + cabH + 0.025f, tCenter, bodySize + new Vector3(0.07f, 0.05f, 0.07f), trimMat, false);
                Quaternion q = Quaternion.LookRotation(face, Vector3.up);
                Vector3 right = q * Vector3.right;
                float hingeSide = hingeRight ? 1f : -1f;
                float dirX = -hingeSide;
                Vector3 hingeWorld = center + face * (cabD * 0.5f + 0.03f) + right * (hingeSide * (cabW * 0.5f - 0.03f)) + Vector3.up * (cabH * 0.04f);
                var st = BeginWorld(slot, def.objectName, hingeWorld, face, new Vector3(leafW, leafH, 0.16f), new Vector3(dirX * leafW * 0.5f, leafH * 0.5f, 0.02f));
                Transform rt = st.transform;
                var leaf = new GameObject("Leaf").transform;
                leaf.SetParent(rt, false);
                LPart(leaf, PrimitiveType.Cube, "LeafPanel", new Vector3(dirX * leafW * 0.5f, leafH * 0.5f, 0.035f), new Vector3(leafW, leafH, 0.055f), doorMat);
                LPart(leaf, PrimitiveType.Cube, "LeafTrimT", new Vector3(dirX * leafW * 0.5f, leafH - 0.05f, 0.07f), new Vector3(leafW, 0.07f, 0.03f), trimMat);
                LPart(leaf, PrimitiveType.Cube, "LeafTrimB", new Vector3(dirX * leafW * 0.5f, 0.05f, 0.07f), new Vector3(leafW, 0.07f, 0.03f), trimMat);
                LPart(leaf, PrimitiveType.Cube, "LeafHandle", new Vector3(dirX * (leafW - 0.10f), leafH * 0.47f, 0.095f), new Vector3(0.035f, 0.16f, 0.05f), trimMat);
                Material led = Led(slot);
                var ledGo = LPart(leaf, PrimitiveType.Sphere, "StatusLight", new Vector3(dirX * (leafW - 0.09f), leafH - 0.09f, 0.085f), Vector3.one * 0.07f, led);
                Done(st, slot, leaf, leaf.localPosition, new Vector3(0f, -105f * dirX, 0f), ledGo.transform, led);
            }

            /// <summary>面板类机关（数字锁/四色按钮/灯阵/阀门/排序/拨轮）+ 可开合的小仓门。</summary>
            public void Mechanism(int slot, float xCenter, float floorY, float tCenter, Vector3 face, int style, float panelW, float panelH, float cabW, float cabH, float cabD, Material bodyMat, Material panelMat)
            {
                PuzzleDef def = game.Puzzles[zone * 10 + slot];
                face = new Vector3(face.x, 0f, face.z).normalized;
                bool alongX = Mathf.Abs(face.x) > 0.5f;
                Vector3 center = P(xCenter, floorY + cabH * 0.5f, tCenter);
                Vector3 bodySize = alongX ? new Vector3(cabD, cabH, cabW) : new Vector3(cabW, cabH, cabD);
                Box("MechCab_" + slot, xCenter, floorY + cabH * 0.5f, tCenter, bodySize, bodyMat, true);
                Box("MechCabTop_" + slot, xCenter, floorY + cabH + 0.03f, tCenter, bodySize + new Vector3(0.08f, 0.06f, 0.08f), woodDark, false);
                Vector3 panelWorld = center + face * (cabD * 0.5f + 0.055f) + Vector3.up * (cabH * 0.14f);
                var st = BeginWorld(slot, def.objectName, panelWorld, face, new Vector3(Mathf.Max(panelW + 0.3f, 0.9f), panelH + 0.8f, 0.30f), new Vector3(0f, -0.10f, 0f));
                Transform rt = st.transform;

                LPart(rt, PrimitiveType.Cube, "PanelFrame", Vector3.zero, new Vector3(panelW + 0.09f, panelH + 0.09f, 0.075f), metalDark);
                LPart(rt, PrimitiveType.Cube, "PanelFace", new Vector3(0f, 0f, 0.04f), new Vector3(panelW, panelH, 0.035f), panelMat);

                // 下方暗格与小仓门：解开后仓门上滑，露出微光
                float hy = -panelH * 0.5f - 0.19f;
                LPart(rt, PrimitiveType.Cube, "HatchBack", new Vector3(0f, hy, -0.10f), new Vector3(panelW * 0.72f, 0.24f, 0.03f), metalDark);
                Material glow = MatBank.Lit("hatch_glow_" + zone + "_" + slot, accentColor, 0.4f, 0f, accentColor * 1.3f);
                LPart(rt, PrimitiveType.Sphere, "HatchGlow", new Vector3(0f, hy, -0.045f), new Vector3(0.14f, 0.14f, 0.08f), glow);
                var cover = new GameObject("HatchCover").transform;
                cover.SetParent(rt, false);
                cover.localPosition = new Vector3(0f, hy, 0f);
                float cw = Mathf.Min(panelW * 0.74f, 0.5f);
                LPart(cover, PrimitiveType.Cube, "Cover", Vector3.zero, new Vector3(cw, 0.23f, 0.05f), metalDark);
                LPart(cover, PrimitiveType.Cube, "CoverLine", new Vector3(0f, 0f, 0.03f), new Vector3(cw * 0.75f, 0.02f, 0.015f), accent);
                LPart(rt, PrimitiveType.Cube, "HatchSill", new Vector3(0f, hy - 0.14f, 0.05f), new Vector3(panelW * 0.86f, 0.03f, 0.12f), metalDark);

                Material led = Led(slot);
                var ledGo = LPart(rt, PrimitiveType.Sphere, "StatusLight", new Vector3(panelW * 0.5f - 0.03f, panelH * 0.5f + 0.055f, 0.075f), Vector3.one * 0.075f, led);

                float zf = 0.068f;
                if (style == 0) // 数字键盘
                {
                    Material screen = MatBank.Lit("keypad_screen", Hex("4FB58A"), 0.5f, 0f, Hex("2F8E6B") * 1.1f);
                    LPart(rt, PrimitiveType.Cube, "Display", new Vector3(0f, panelH * 0.27f, zf), new Vector3(panelW * 0.55f, 0.10f, 0.025f), screen);
                    for (int r = 0; r < 4; r++)
                        for (int c = 0; c < 3; c++)
                            LPart(rt, PrimitiveType.Cube, "Key", new Vector3((c - 1) * panelW * 0.24f, panelH * 0.06f - r * 0.085f, zf), new Vector3(0.085f, 0.055f, 0.022f), (r == 3 && c == 1) ? accent : cream);
                }
                else if (style == 1) // 四色按钮
                {
                    Material r = MatBank.Lit("simon_red", new Color(0.65f, 0.12f, 0.12f), 0.45f, 0f, new Color(0.35f, 0.04f, 0.04f));
                    Material g = MatBank.Lit("simon_green", new Color(0.12f, 0.55f, 0.25f), 0.45f, 0f, new Color(0.05f, 0.25f, 0.09f));
                    Material b = MatBank.Lit("simon_blue", new Color(0.12f, 0.32f, 0.68f), 0.45f, 0f, new Color(0.04f, 0.12f, 0.32f));
                    Material y = MatBank.Lit("simon_yellow", new Color(0.72f, 0.58f, 0.10f), 0.45f, 0f, new Color(0.30f, 0.22f, 0.03f));
                    float dx = panelW * 0.21f, dy = panelH * 0.20f;
                    LPart(rt, PrimitiveType.Cylinder, "BtnR", new Vector3(-dx, dy, zf + 0.01f), new Vector3(0.16f, 0.018f, 0.16f), r, new Vector3(90f, 0f, 0f));
                    LPart(rt, PrimitiveType.Cylinder, "BtnG", new Vector3(dx, dy, zf + 0.01f), new Vector3(0.16f, 0.018f, 0.16f), g, new Vector3(90f, 0f, 0f));
                    LPart(rt, PrimitiveType.Cylinder, "BtnB", new Vector3(-dx, -dy, zf + 0.01f), new Vector3(0.16f, 0.018f, 0.16f), b, new Vector3(90f, 0f, 0f));
                    LPart(rt, PrimitiveType.Cylinder, "BtnY", new Vector3(dx, -dy, zf + 0.01f), new Vector3(0.16f, 0.018f, 0.16f), y, new Vector3(90f, 0f, 0f));
                    LPart(rt, PrimitiveType.Cube, "CenterScreen", new Vector3(0f, 0f, zf), new Vector3(0.10f, 0.08f, 0.02f), screenOrDark());
                }
                else if (style == 2) // 九宫灯阵
                {
                    Material on = MatBank.Lit("lamp_on", Hex("FFC85A"), 0.45f, 0f, Hex("E8A53A") * 1.4f);
                    string bits = (def.data != null && def.data.Length > 0) ? def.data[0] : "000000000";
                    for (int i = 0; i < 9; i++)
                    {
                        int r = i / 3, c = i % 3;
                        LPart(rt, PrimitiveType.Cube, "Lamp", new Vector3((c - 1) * 0.13f, (1 - r) * 0.13f + 0.01f, zf), new Vector3(0.10f, 0.10f, 0.022f), (i < bits.Length && bits[i] == '1') ? on : metalDark);
                    }
                }
                else if (style == 3) // 四个阀门与压力表
                {
                    for (int i = 0; i < 4; i++)
                    {
                        float lx = (i - 1.5f) * panelW * 0.21f;
                        LPart(rt, PrimitiveType.Cylinder, "Gauge", new Vector3(lx, panelH * 0.16f, zf + 0.005f), new Vector3(0.14f, 0.02f, 0.14f), cream, new Vector3(90f, 0f, 0f));
                        LPart(rt, PrimitiveType.Cube, "Needle", new Vector3(lx, panelH * 0.16f, zf + 0.035f), new Vector3(0.015f, 0.075f, 0.015f), red, new Vector3(0f, 0f, -20f - i * 28f));
                        LPart(rt, PrimitiveType.Cylinder, "Wheel", new Vector3(lx, -panelH * 0.18f, zf + 0.018f), new Vector3(0.11f, 0.022f, 0.11f), accent, new Vector3(90f, 0f, 0f));
                        LPart(rt, PrimitiveType.Cube, "SpokeH", new Vector3(lx, -panelH * 0.18f, zf + 0.045f), new Vector3(0.13f, 0.018f, 0.015f), metalDark);
                        LPart(rt, PrimitiveType.Cube, "SpokeV", new Vector3(lx, -panelH * 0.18f, zf + 0.045f), new Vector3(0.018f, 0.13f, 0.015f), metalDark);
                    }
                }
                else if (style == 4) // 四张排序卡片
                {
                    Material[] cards = { cream, paper, cream, paper };
                    for (int i = 0; i < 4; i++)
                    {
                        float lx = (i - 1.5f) * panelW * 0.19f;
                        LPart(rt, PrimitiveType.Cube, "Card", new Vector3(lx, 0.04f, zf), new Vector3(0.115f, 0.20f, 0.025f), cards[i]);
                        LPart(rt, PrimitiveType.Cube, "CardLine", new Vector3(lx, 0.06f, zf + 0.018f), new Vector3(0.075f, 0.035f, 0.012f), accent);
                        LPart(rt, PrimitiveType.Cube, "CardLine2", new Vector3(lx, -0.01f, zf + 0.018f), new Vector3(0.075f, 0.018f, 0.012f), metalDark);
                    }
                    LPart(rt, PrimitiveType.Cube, "CardRail", new Vector3(0f, -0.12f, zf + 0.01f), new Vector3(panelW * 0.84f, 0.03f, 0.06f), metalDark);
                }
                else // 三位拨轮
                {
                    for (int i = -1; i <= 1; i++)
                    {
                        LPart(rt, PrimitiveType.Cylinder, "Dial", new Vector3(i * 0.17f, 0.04f, zf + 0.02f), new Vector3(0.16f, 0.03f, 0.16f), metal, new Vector3(90f, 0f, 0f));
                        LPart(rt, PrimitiveType.Cube, "DialNotch", new Vector3(i * 0.17f, 0.09f, zf + 0.06f), new Vector3(0.028f, 0.07f, 0.025f), red);
                        LPart(rt, PrimitiveType.Cube, "DialSkirt", new Vector3(i * 0.17f, -0.10f, zf + 0.02f), new Vector3(0.17f, 0.025f, 0.06f), metalDark);
                    }
                    LPart(rt, PrimitiveType.Cube, "DialWindow", new Vector3(0f, 0.22f, zf), new Vector3(panelW * 0.55f, 0.07f, 0.022f), cream);
                }

                Done(st, slot, cover, cover.localPosition + new Vector3(0f, 0.27f, 0f), Vector3.zero, ledGo.transform, led);
            }

            private static Material screenOrDark()
            {
                return MatBank.Lit("screen_dark", new Color(0.04f, 0.10f, 0.08f), 0.6f, 0f);
            }

            /// <summary>自定义机关/仪器：在本地坐标（正面为 +Z）里用 buildMotion 搭出可动部分。</summary>
            public void CustomPuzzle(int slot, Vector3 worldPos, Vector3 face, Vector3 colSize, Vector3 openPos, Vector3 openEuler, bool withLed, System.Action<Transform> buildMotion)
            {
                PuzzleDef def = game.Puzzles[zone * 10 + slot];
                var st = BeginWorld(slot, def.objectName, worldPos, new Vector3(face.x, 0f, face.z).normalized, colSize, Vector3.zero);
                var motion = new GameObject("Motion").transform;
                motion.SetParent(st.transform, false);
                if (buildMotion != null) buildMotion(motion);
                Material led = null;
                Transform spark = null;
                if (withLed)
                {
                    led = Led(slot);
                    var ledGo = LPart(st.transform, PrimitiveType.Sphere, "StatusLight", new Vector3(colSize.x * 0.5f - 0.04f, colSize.y * 0.5f - 0.04f, colSize.z * 0.5f + 0.02f), Vector3.one * 0.07f, led);
                    spark = ledGo.transform;
                }
                Done(st, slot, motion, openPos, openEuler, spark, led);
            }
        }
    }
}
