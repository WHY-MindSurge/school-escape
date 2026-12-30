using UnityEngine;

namespace SchoolEscape
{
    /// <summary>
    /// 程序化人形角色：校服、衬衫领带、五官、发型、背包、四肢关节 + 走/跑/待机动画。
    /// 本地玩家与联机队友共用；联机队友由 RemoteAvatar 驱动，本地玩家由 PlayerController 驱动。
    /// </summary>
    public class AvatarRig : MonoBehaviour
    {
        private Transform visual;
        private GameObject headGroup;
        private Transform armL, armR, legL, legR, elbowL, elbowR, kneeL, kneeR;
        private Transform head;
        private Quaternion armLBase, armRBase, legLBase, legRBase, elbowLBase, elbowRBase, kneeLBase, kneeRBase;
        private float phase;
        private float idlePhase;
        private float speedSmooth;
        private bool moving;
        private float targetSpeed;

        public void SetHeadVisible(bool visible)
        {
            if (headGroup != null) headGroup.SetActive(visible);
        }

        /// <summary>第一人称时把本地角色模型整体隐藏，避免穿模挡住镜头；第三人称再显示。</summary>
        public void SetBodyVisible(bool visible)
        {
            if (visual != null) visual.gameObject.SetActive(visible);
        }

        public void SetMoving(bool isMoving, float speed)
        {
            moving = isMoving;
            targetSpeed = isMoving ? Mathf.Clamp(speed, 1.0f, 7.0f) : 0f;
        }

        public static AvatarRig Build(Transform parent, int seed, bool localPlayer)
        {
            var go = new GameObject("CharacterRig");
            go.transform.SetParent(parent, false);
            var rig = go.AddComponent<AvatarRig>();
            rig.Construct(seed, localPlayer);
            return rig;
        }

        private static GameObject Part(Transform parent, PrimitiveType type, string name, Vector3 pos, Vector3 scale, Material mat, Vector3 euler = default(Vector3))
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.transform.localRotation = Quaternion.Euler(euler);
            var r = go.GetComponent<Renderer>();
            if (r != null) r.sharedMaterial = mat;
            var c = go.GetComponent<Collider>();
            if (c != null) Destroy(c);
            return go;
        }

        private static Material M(string key, Color c, float smooth = 0.3f, float metal = 0f)
        {
            return MatBank.Lit("av_" + key + "_" + ColorUtility.ToHtmlStringRGB(c), c, smooth, metal);
        }

        private void Construct(int seed, bool localPlayer)
        {
            phase = seed * 1.73f;
            idlePhase = seed * 2.31f;
            visual = new GameObject("Visual").transform;
            visual.SetParent(transform, false);

            // ── 配色与体型变体 ──────────────────────────────
            Color[] blazerCols =
            {
                new Color(0.12f, 0.18f, 0.34f), new Color(0.22f, 0.15f, 0.31f),
                new Color(0.13f, 0.26f, 0.26f), new Color(0.32f, 0.18f, 0.17f),
                new Color(0.18f, 0.21f, 0.29f)
            };
            Color[] hairCols =
            {
                new Color(0.06f, 0.055f, 0.055f), new Color(0.15f, 0.095f, 0.06f),
                new Color(0.22f, 0.14f, 0.08f), new Color(0.09f, 0.07f, 0.06f)
            };
            Color[] tieCols =
            {
                new Color(0.55f, 0.10f, 0.12f), new Color(0.10f, 0.28f, 0.50f),
                new Color(0.10f, 0.33f, 0.24f), new Color(0.52f, 0.33f, 0.08f)
            };
            Color[] skinCols =
            {
                new Color(0.95f, 0.79f, 0.66f), new Color(0.88f, 0.70f, 0.56f),
                new Color(0.80f, 0.62f, 0.48f)
            };
            Color[] bagCols =
            {
                new Color(0.36f, 0.25f, 0.15f), new Color(0.13f, 0.27f, 0.38f),
                new Color(0.22f, 0.22f, 0.25f)
            };

            Color blazerCol = blazerCols[Mathf.Abs(seed) % blazerCols.Length];
            Color hairCol = hairCols[Mathf.Abs(seed / 2) % hairCols.Length];
            Color tieCol = tieCols[Mathf.Abs(seed / 3) % tieCols.Length];
            Color skinCol = skinCols[Mathf.Abs(seed / 5) % skinCols.Length];
            Color bagCol = bagCols[Mathf.Abs(seed / 7) % bagCols.Length];
            bool skirt = (Mathf.Abs(seed) % 3) != 1;
            bool hasGlasses = Mathf.Abs(seed) % 6 == 0;

            Material blazer = M("blazer", blazerCol, 0.32f);
            Material blazerDark = M("blazerdk", blazerCol * 0.86f, 0.32f);
            Material shirt = M("shirt", new Color(0.93f, 0.93f, 0.90f), 0.28f);
            Material tie = M("tie", tieCol, 0.38f);
            Material hair = M("hair", hairCol, 0.42f);
            Material hairLight = M("hairlight", Color.Lerp(hairCol, Color.white, 0.10f), 0.42f);
            Material skin = M("skin", skinCol, 0.34f);
            Material skinShade = M("skinshade", skinCol * 0.88f, 0.34f);
            Material white = M("white", new Color(0.96f, 0.96f, 0.95f), 0.5f);
            Material iris = M("iris", new Color(0.12f, 0.08f, 0.06f), 0.6f);
            Material lip = M("lip", new Color(0.62f, 0.30f, 0.28f), 0.32f);
            Material sock = M("sock", new Color(0.90f, 0.90f, 0.88f), 0.22f);
            Material shoe = M("shoe", new Color(0.07f, 0.06f, 0.06f), 0.48f);
            Material bag = M("bag", bagCol, 0.28f);
            Material bagDark = M("bagdk", bagCol * 0.72f, 0.28f);
            Material pants = M("pants", skirt ? new Color(0.12f, 0.14f, 0.22f) : Color.Lerp(blazerCol, new Color(0.15f, 0.15f, 0.18f), 0.5f), 0.3f);
            Material brass = M("brass", new Color(0.83f, 0.64f, 0.28f), 0.55f, 0.8f);

            // ── 躯干与校服 ──────────────────────────────
            Part(visual, PrimitiveType.Cube, "Shirt", new Vector3(0f, 1.30f, 0.005f), new Vector3(0.30f, 0.38f, 0.21f), shirt);
            Part(visual, PrimitiveType.Cube, "BlazerL", new Vector3(-0.185f, 1.30f, 0f), new Vector3(0.13f, 0.40f, 0.25f), blazer);
            Part(visual, PrimitiveType.Cube, "BlazerR", new Vector3(0.185f, 1.30f, 0f), new Vector3(0.13f, 0.40f, 0.25f), blazer);
            Part(visual, PrimitiveType.Cube, "BlazerBack", new Vector3(0f, 1.30f, -0.115f), new Vector3(0.46f, 0.40f, 0.055f), blazerDark);
            Part(visual, PrimitiveType.Cube, "Shoulders", new Vector3(0f, 1.49f, 0f), new Vector3(0.48f, 0.065f, 0.23f), blazer);
            Part(visual, PrimitiveType.Cube, "LapelL", new Vector3(-0.067f, 1.40f, 0.104f), new Vector3(0.09f, 0.17f, 0.03f), blazerDark, new Vector3(0f, 0f, -26f));
            Part(visual, PrimitiveType.Cube, "LapelR", new Vector3(0.067f, 1.40f, 0.104f), new Vector3(0.09f, 0.17f, 0.03f), blazerDark, new Vector3(0f, 0f, 26f));
            Part(visual, PrimitiveType.Cube, "Tie", new Vector3(0f, 1.33f, 0.112f), new Vector3(0.052f, 0.25f, 0.024f), tie);
            Part(visual, PrimitiveType.Cube, "TieKnot", new Vector3(0f, 1.452f, 0.115f), new Vector3(0.068f, 0.048f, 0.035f), tie, new Vector3(0f, 0f, 45f));
            Part(visual, PrimitiveType.Cube, "CollarL", new Vector3(-0.06f, 1.474f, 0.107f), new Vector3(0.09f, 0.055f, 0.04f), white, new Vector3(0f, 0f, -24f));
            Part(visual, PrimitiveType.Cube, "CollarR", new Vector3(0.06f, 1.474f, 0.107f), new Vector3(0.09f, 0.055f, 0.04f), white, new Vector3(0f, 0f, 24f));
            for (int i = 0; i < 3; i++)
                Part(visual, PrimitiveType.Sphere, "Button" + i, new Vector3(0f, 1.37f - i * 0.075f, 0.121f), new Vector3(0.026f, 0.026f, 0.02f), brass);
            Part(visual, PrimitiveType.Cube, "PocketL", new Vector3(-0.17f, 1.155f, 0.122f), new Vector3(0.10f, 0.018f, 0.012f), blazerDark);
            Part(visual, PrimitiveType.Cube, "PocketR", new Vector3(0.17f, 1.155f, 0.122f), new Vector3(0.10f, 0.018f, 0.012f), blazerDark);

            // ── 腰、裙/裤、双腿 ──────────────────────────────
            Part(visual, PrimitiveType.Cube, "Skirt", new Vector3(0f, 0.93f, 0f), new Vector3(0.37f, 0.26f, 0.29f), pants);
            Part(visual, PrimitiveType.Cube, "Belt", new Vector3(0f, 1.065f, 0f), new Vector3(0.345f, 0.05f, 0.27f), bagDark);
            Part(visual, PrimitiveType.Cube, "Buckle", new Vector3(0f, 1.065f, 0.138f), new Vector3(0.06f, 0.04f, 0.02f), brass);

            legL = MakePivot(visual, "LegL", new Vector3(-0.105f, 0.92f, 0f));
            legR = MakePivot(visual, "LegR", new Vector3(0.105f, 0.92f, 0f));
            kneeL = BuildLeg(legL, skirt, pants, skin, sock, shoe, false);
            kneeR = BuildLeg(legR, skirt, pants, skin, sock, shoe, true);

            // ── 背包 ──────────────────────────────
            Part(visual, PrimitiveType.Cube, "Backpack", new Vector3(0f, 1.31f, -0.215f), new Vector3(0.30f, 0.34f, 0.15f), bag);
            Part(visual, PrimitiveType.Cube, "BackpackFlap", new Vector3(0f, 1.42f, -0.225f), new Vector3(0.31f, 0.12f, 0.165f), bagDark);
            Part(visual, PrimitiveType.Cube, "BagStrapL", new Vector3(-0.145f, 1.34f, 0.123f), new Vector3(0.035f, 0.36f, 0.018f), bagDark);
            Part(visual, PrimitiveType.Cube, "BagStrapR", new Vector3(0.145f, 1.34f, 0.123f), new Vector3(0.035f, 0.36f, 0.018f), bagDark);
            Part(visual, PrimitiveType.Sphere, "BagButton", new Vector3(0f, 1.39f, -0.315f), new Vector3(0.035f, 0.035f, 0.02f), brass);

            // ── 手臂 ──────────────────────────────
            armL = MakePivot(visual, "ArmL", new Vector3(-0.275f, 1.44f, 0f));
            armR = MakePivot(visual, "ArmR", new Vector3(0.275f, 1.44f, 0f));
            elbowL = BuildArm(armL, -1, blazer, shirt, skin, brass);
            elbowR = BuildArm(armR, 1, blazer, shirt, skin, brass);
            armLBase = armL.localRotation;
            armRBase = armR.localRotation;
            legLBase = legL.localRotation;
            legRBase = legR.localRotation;
            elbowLBase = elbowL.localRotation;
            elbowRBase = elbowR.localRotation;
            kneeLBase = kneeL.localRotation;
            kneeRBase = kneeR.localRotation;

            // ── 脖子 ──────────────────────────────
            Part(visual, PrimitiveType.Cylinder, "Neck", new Vector3(0f, 1.545f, 0f), new Vector3(0.105f, 0.035f, 0.105f), skinShade);

            // ── 头 ──────────────────────────────
            head = MakePivot(visual, "HeadGroup", new Vector3(0f, 1.665f, 0f));
            headGroup = head.gameObject;
            var h = head;
            Part(h, PrimitiveType.Sphere, "Head", new Vector3(0f, 0f, 0f), new Vector3(0.265f, 0.305f, 0.265f), skin);
            Part(h, PrimitiveType.Sphere, "Jaw", new Vector3(0f, -0.075f, 0.015f), new Vector3(0.225f, 0.20f, 0.225f), skin);
            Part(h, PrimitiveType.Sphere, "EarL", new Vector3(-0.132f, -0.01f, 0f), new Vector3(0.05f, 0.07f, 0.045f), skinShade);
            Part(h, PrimitiveType.Sphere, "EarR", new Vector3(0.132f, -0.01f, 0f), new Vector3(0.05f, 0.07f, 0.045f), skinShade);

            // 头发：三个基础发型
            int hairStyle = Mathf.Abs(seed) % 3;
            Part(h, PrimitiveType.Sphere, "HairCap", new Vector3(0f, 0.070f, -0.028f), new Vector3(0.30f, 0.235f, 0.29f), hair);
            Part(h, PrimitiveType.Cube, "FringeL", new Vector3(-0.065f, 0.098f, 0.105f), new Vector3(0.125f, 0.055f, 0.065f), hairLight, new Vector3(-12f, 0f, -8f));
            Part(h, PrimitiveType.Cube, "FringeR", new Vector3(0.065f, 0.098f, 0.105f), new Vector3(0.125f, 0.055f, 0.065f), hairLight, new Vector3(-12f, 0f, 8f));
            Part(h, PrimitiveType.Cube, "SideHairL", new Vector3(-0.125f, 0.005f, -0.02f), new Vector3(0.04f, 0.16f, 0.17f), hair);
            Part(h, PrimitiveType.Cube, "SideHairR", new Vector3(0.125f, 0.005f, -0.02f), new Vector3(0.04f, 0.16f, 0.17f), hair);
            if (hairStyle == 0)
            {
                // 马尾
                Part(h, PrimitiveType.Capsule, "Ponytail", new Vector3(0f, -0.025f, -0.17f), new Vector3(0.12f, 0.17f, 0.12f), hair, new Vector3(24f, 0f, 0f));
                Part(h, PrimitiveType.Sphere, "HairTie", new Vector3(0f, 0.068f, -0.15f), new Vector3(0.11f, 0.06f, 0.07f), tie);
            }
            else if (hairStyle == 1)
            {
                // 短碎发
                Part(h, PrimitiveType.Sphere, "HairTop", new Vector3(0f, 0.115f, -0.005f), new Vector3(0.28f, 0.17f, 0.27f), hairLight);
                Part(h, PrimitiveType.Cube, "SideburnL", new Vector3(-0.128f, -0.04f, 0.055f), new Vector3(0.028f, 0.10f, 0.07f), hair);
                Part(h, PrimitiveType.Cube, "SideburnR", new Vector3(0.128f, -0.04f, 0.055f), new Vector3(0.028f, 0.10f, 0.07f), hair);
            }
            else
            {
                // 齐肩发
                Part(h, PrimitiveType.Cube, "BobL", new Vector3(-0.135f, -0.075f, -0.015f), new Vector3(0.05f, 0.22f, 0.20f), hair);
                Part(h, PrimitiveType.Cube, "BobR", new Vector3(0.135f, -0.075f, -0.015f), new Vector3(0.05f, 0.22f, 0.20f), hair);
                Part(h, PrimitiveType.Cube, "BobBack", new Vector3(0f, -0.06f, -0.125f), new Vector3(0.26f, 0.22f, 0.055f), hair);
            }

            // 五官
            for (int s = -1; s <= 1; s += 2)
            {
                Part(h, PrimitiveType.Sphere, "EyeWhite", new Vector3(0.055f * s, 0.006f, 0.121f), new Vector3(0.058f, 0.043f, 0.025f), white);
                Part(h, PrimitiveType.Sphere, "Iris", new Vector3(0.055f * s, 0.004f, 0.131f), new Vector3(0.028f, 0.030f, 0.016f), iris);
                Part(h, PrimitiveType.Sphere, "EyeGlint", new Vector3(0.055f * s + 0.006f, 0.010f, 0.137f), new Vector3(0.011f, 0.011f, 0.008f), white);
                Part(h, PrimitiveType.Cube, "Brow", new Vector3(0.055f * s, 0.055f, 0.121f), new Vector3(0.07f, 0.013f, 0.018f), hair, new Vector3(0f, 0f, -7f * s));
            }
            Part(h, PrimitiveType.Sphere, "Nose", new Vector3(0f, -0.02f, 0.13f), new Vector3(0.036f, 0.055f, 0.045f), skinShade);
            Part(h, PrimitiveType.Cube, "Mouth", new Vector3(0f, -0.072f, 0.123f), new Vector3(0.06f, 0.014f, 0.022f), lip);
            if (hasGlasses)
            {
                Material frame = M("glasses", new Color(0.08f, 0.08f, 0.09f), 0.5f, 0.4f);
                for (int s = -1; s <= 1; s += 2)
                {
                    Part(h, PrimitiveType.Cube, "GlassTop", new Vector3(0.055f * s, 0.034f, 0.142f), new Vector3(0.085f, 0.012f, 0.012f), frame);
                    Part(h, PrimitiveType.Cube, "GlassBot", new Vector3(0.055f * s, -0.024f, 0.142f), new Vector3(0.085f, 0.012f, 0.012f), frame);
                    Part(h, PrimitiveType.Cube, "GlassSide", new Vector3(0.055f * s + 0.042f * s, 0.005f, 0.142f), new Vector3(0.012f, 0.07f, 0.012f), frame);
                }
                Part(h, PrimitiveType.Cube, "GlassBridge", new Vector3(0f, 0.015f, 0.142f), new Vector3(0.045f, 0.011f, 0.012f), frame);
            }

            // 本地玩家第一人称时隐藏头部（眼睛、头发等），只留身体与手臂
            SetHeadVisible(!localPlayer);
        }

        private static Transform MakePivot(Transform parent, string name, Vector3 localPos)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            return go.transform;
        }

        private static Transform BuildLeg(Transform leg, bool skirt, Material pants, Material skin, Material sock, Material shoe, bool right)
        {
            // 大腿
            Part(leg, PrimitiveType.Capsule, "Thigh", new Vector3(0f, -0.21f, 0f), new Vector3(0.12f, 0.21f, 0.13f), skirt ? skin : pants);
            if (!skirt) Part(leg, PrimitiveType.Cube, "TrouserCrease", new Vector3(0f, -0.20f, 0.065f), new Vector3(0.02f, 0.34f, 0.01f), pants);
            var knee = MakePivot(leg, "Knee", new Vector3(0f, -0.42f, 0f));
            Part(knee, PrimitiveType.Capsule, "Shin", new Vector3(0f, -0.19f, 0f), new Vector3(0.10f, 0.20f, 0.11f), skirt ? skin : pants);
            // 白色短袜
            Part(knee, PrimitiveType.Cylinder, "Sock", new Vector3(0f, -0.345f, 0f), new Vector3(0.105f, 0.055f, 0.115f), sock);
            // 黑色皮鞋
            Part(knee, PrimitiveType.Cube, "Shoe", new Vector3(0f, -0.425f, 0.045f), new Vector3(0.125f, 0.085f, 0.25f), shoe);
            Part(knee, PrimitiveType.Cube, "ShoeSole", new Vector3(0f, -0.465f, 0.045f), new Vector3(0.132f, 0.018f, 0.26f), M("sole", new Color(0.02f, 0.02f, 0.02f), 0.2f));
            Part(knee, PrimitiveType.Sphere, "ShoeToe", new Vector3(0f, -0.425f, 0.16f), new Vector3(0.13f, 0.085f, 0.10f), shoe);
            return knee;
        }

        private static Transform BuildArm(Transform arm, int side, Material blazer, Material shirt, Material skin, Material brass)
        {
            Part(arm, PrimitiveType.Sphere, "Shoulder", new Vector3(0f, 0f, 0f), new Vector3(0.15f, 0.15f, 0.15f), blazer);
            Part(arm, PrimitiveType.Capsule, "UpperArm", new Vector3(0f, -0.15f, 0f), new Vector3(0.115f, 0.17f, 0.12f), blazer);
            var elbow = MakePivot(arm, "Elbow", new Vector3(0f, -0.30f, 0f));
            Part(elbow, PrimitiveType.Capsule, "Forearm", new Vector3(0f, -0.125f, 0f), new Vector3(0.10f, 0.15f, 0.105f), blazer);
            Part(elbow, PrimitiveType.Cylinder, "Cuff", new Vector3(0f, -0.262f, 0f), new Vector3(0.102f, 0.024f, 0.106f), shirt);
            Part(elbow, PrimitiveType.Sphere, "Hand", new Vector3(0f, -0.32f, 0.005f), new Vector3(0.085f, 0.10f, 0.075f), skin);
            Part(elbow, PrimitiveType.Sphere, "Thumb", new Vector3(-0.03f * side, -0.31f, 0.04f), new Vector3(0.035f, 0.06f, 0.04f), skin);
            // 袖口小铜扣
            Part(elbow, PrimitiveType.Sphere, "SleeveButton", new Vector3(0.045f * side, -0.22f, 0.03f), new Vector3(0.02f, 0.02f, 0.02f), brass);
            return elbow;
        }

        /// <summary>第一人称相机前的手部（校服袖口 + 手），只在第一人称显示。</summary>
        public static GameObject BuildFirstPersonHands(Transform cam, int seed)
        {
            var root = new GameObject("FPHands");
            root.transform.SetParent(cam, false);
            Color[] blazerCols =
            {
                new Color(0.09f, 0.13f, 0.26f), new Color(0.18f, 0.11f, 0.25f),
                new Color(0.10f, 0.20f, 0.20f), new Color(0.26f, 0.14f, 0.13f)
            };
            Color skinCol = Color.Lerp(new Color(0.95f, 0.79f, 0.66f), new Color(0.80f, 0.62f, 0.48f), Mathf.Abs(seed / 5) % 3 * 0.5f);
            Material blazer = M("fp_blazer", blazerCols[Mathf.Abs(seed) % blazerCols.Length], 0.32f);
            Material skin = M("fp_skin", skinCol, 0.34f);
            Material cuff = M("fp_cuff", new Color(0.93f, 0.93f, 0.90f), 0.28f);

            for (int s = -1; s <= 1; s += 2)
            {
                var arm = MakePivot(root.transform, s < 0 ? "FPArmL" : "FPArmR", new Vector3(0.30f * s, -0.34f, 0.46f));
                Part(arm, PrimitiveType.Capsule, "Sleeve", new Vector3(0.02f * s, 0.02f, -0.10f), new Vector3(0.10f, 0.22f, 0.105f), blazer, new Vector3(58f, -18f * s, -22f * s));
                Part(arm, PrimitiveType.Cylinder, "Cuff", new Vector3(-0.075f * s, 0.105f, 0.035f), new Vector3(0.105f, 0.024f, 0.11f), cuff, new Vector3(58f, -18f * s, -22f * s));
                Part(arm, PrimitiveType.Sphere, "Hand", new Vector3(-0.115f * s, 0.16f, 0.10f), new Vector3(0.085f, 0.10f, 0.075f), skin);
                Part(arm, PrimitiveType.Sphere, "Thumb", new Vector3(-0.15f * s, 0.14f, 0.10f), new Vector3(0.04f, 0.07f, 0.045f), skin, new Vector3(0f, 0f, 30f * s));
            }
            var sway = root.AddComponent<FPHandsSway>();
            sway.Init();
            return root;
        }

        void Update()
        {
            if (visual == null) return;
            float target = moving ? targetSpeed : 0f;
            speedSmooth = Mathf.MoveTowards(speedSmooth, target, Time.deltaTime * 9f);
            float amp = Mathf.Clamp(speedSmooth * 3.4f, 0f, 34f);
            if (speedSmooth > 0.12f)
                phase += Time.deltaTime * (4.4f + speedSmooth * 0.9f);
            float s = Mathf.Sin(phase) * amp;
            if (legL != null) legL.localRotation = legLBase * Quaternion.Euler(s, 0f, 0f);
            if (legR != null) legR.localRotation = legRBase * Quaternion.Euler(-s, 0f, 0f);
            if (armL != null) armL.localRotation = armLBase * Quaternion.Euler(-s * 0.85f, 0f, -4f);
            if (armR != null) armR.localRotation = armRBase * Quaternion.Euler(s * 0.85f, 0f, 4f);
            // 肘/膝随步态自然弯曲：手臂前摆时肘部收拢，支撑腿落地时膝盖微屈
            float bend = Mathf.Abs(Mathf.Sin(phase));
            if (elbowL != null) elbowL.localRotation = elbowLBase * Quaternion.Euler(-8f - bend * 18f, 0f, 0f);
            if (elbowR != null) elbowR.localRotation = elbowRBase * Quaternion.Euler(-8f - bend * 18f, 0f, 0f);
            if (kneeL != null) kneeL.localRotation = kneeLBase * Quaternion.Euler(Mathf.Max(0f, s) * 0.55f + bend * 8f, 0f, 0f);
            if (kneeR != null) kneeR.localRotation = kneeRBase * Quaternion.Euler(Mathf.Max(0f, -s) * 0.55f + bend * 8f, 0f, 0f);

            float bob = Mathf.Abs(Mathf.Sin(phase)) * 0.032f * Mathf.Clamp01(speedSmooth / 1.5f);
            float breath = Mathf.Sin(Time.time * 1.6f + idlePhase) * 0.006f;
            visual.localPosition = new Vector3(0f, bob + breath, 0f);
            if (head != null && headGroup != null && headGroup.activeSelf)
                head.localRotation = Quaternion.Euler(Mathf.Sin(Time.time * 0.7f + idlePhase) * 1.4f, Mathf.Sin(Time.time * 0.45f + idlePhase) * 3f, 0f);
        }
    }

    /// <summary>第一人称手部的轻微呼吸摆动。</summary>
    public class FPHandsSway : MonoBehaviour
    {
        private Vector3 basePos;
        private float seed;
        public void Init()
        {
            basePos = transform.localPosition;
            seed = Random.value * 6f;
        }
        void Update()
        {
            float y = Mathf.Sin(Time.time * 1.5f + seed) * 0.006f;
            float x = Mathf.Sin(Time.time * 0.9f + seed * 1.7f) * 0.004f;
            transform.localPosition = basePos + new Vector3(x, y, 0f);
        }
    }
}
