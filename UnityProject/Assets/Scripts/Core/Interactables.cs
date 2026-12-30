using System.Collections;
using UnityEngine;

namespace SchoolEscape
{
    public class WorldSpin : MonoBehaviour
    {
        public Vector3 axis = Vector3.up;
        public float speed = 30f;
        void Update()
        {
            transform.Rotate(axis, speed * Time.deltaTime, Space.Self);
        }
    }

    public class FlickerLight : MonoBehaviour
    {
        public float baseIntensity = 1.6f;
        public float amount = 0.18f;
        public float speed = 1.3f;
        public bool occasionalDip = true;
        private Light lamp;
        private float seed;

        void Awake()
        {
            lamp = GetComponent<Light>();
            seed = Random.value * 50f;
            if (lamp != null && baseIntensity <= 0f) baseIntensity = lamp.intensity;
        }

        void Update()
        {
            if (lamp == null) return;
            float n = Mathf.PerlinNoise(seed + Time.time * speed, seed * 0.31f);
            float mul = 1f - amount * (1f - n);
            if (occasionalDip)
            {
                float dip = Mathf.PerlinNoise(seed * 1.7f, Time.time * 8f);
                if (dip > 0.82f) mul *= 0.72f;
            }
            lamp.intensity = baseIntensity * mul;
        }
    }

    /// <summary>让 TextMesh 始终面向当前相机，保证任何角度都能读。</summary>
    public class Billboard : MonoBehaviour
    {
        void LateUpdate()
        {
            Camera cam = Camera.main;
            if (cam == null) return;
            transform.rotation = Quaternion.LookRotation(transform.position - cam.transform.position, Vector3.up);
        }
    }

    public class Interactable : MonoBehaviour
    {
        public string prompt = "互动";
        public virtual string GetPrompt() { return prompt; }
        public virtual void Interact() { }
    }

    /// <summary>
    /// 一件普通的家具/物件（抽屉、立柜、挂柜、盒子、保险箱、木箱……）。
    /// 世界里没有悬浮标题，也没有光球；玩家靠近并瞄准后才会看到「E 搜索 · 接待台抽屉」这类提示。
    /// 解开后家具会开合，里面的物品通过全息提示与聊天记录交给玩家。
    /// </summary>
    public class PuzzleStation : Interactable
    {
        public PuzzleDef def;
        public bool solved;
        private Transform motion;
        private Vector3 closedPos;
        private Vector3 closedEuler;
        private Vector3 openPos;
        private Vector3 openEuler;
        private Vector3 closedScale = Vector3.one;
        private Material ledMat;
        private Transform spark;
        private Vector3 sparkBaseScale;
        private float phase;
        private Color baseColor;
        private bool initialized;
        private Coroutine moveRoutine;

        /// <summary>
        /// openLocalPos/openLocalEuler 是开合部件的目标局部坐标/欧拉角（绝对目标，不是增量）。
        /// </summary>
        public void Init(PuzzleDef puzzle, Transform motionTransform, Vector3 openLocalPos, Vector3 openLocalEuler,
            Transform sparkTransform, Material ledMaterial)
        {
            def = puzzle;
            motion = motionTransform;
            openPos = openLocalPos;
            openEuler = openLocalEuler;
            if (motion != null)
            {
                closedPos = motion.localPosition;
                closedEuler = motion.localEulerAngles;
                closedScale = motion.localScale;
            }
            spark = sparkTransform;
            if (spark != null) sparkBaseScale = spark.localScale;
            ledMat = ledMaterial;
            phase = (puzzle.id * 0.73f) % 6.28f;
            baseColor = GameUtil.KindColor(puzzle.kind);
            initialized = true;
            solved = false;
            ApplyVisual(true);
        }

        private bool IsDirect
        {
            get { return def.kind == PuzzleKind.Search || def.kind == PuzzleKind.UseItem; }
        }

        public override string GetPrompt()
        {
            if (def == null) return "";
            if (solved) return def.objectName + " · 已打开";
            string verb;
            if (def.kind == PuzzleKind.Search) verb = "搜索";
            else if (def.kind == PuzzleKind.UseItem) verb = "使用";
            else if (!string.IsNullOrEmpty(def.needItem))
                verb = GameManager.I != null && GameManager.I.HasItem(def.needItem) ? "使用 " + def.needItem : "查看";
            else verb = "查看";
            return "E  " + verb + " · " + def.objectName;
        }

        public override void Interact()
        {
            if (GameManager.I == null || def == null) return;
            if (solved)
            {
                GameManager.I.UI.ShowToast("「" + def.objectName + "」已经打开了。");
                return;
            }
            if (!string.IsNullOrEmpty(def.needItem) && !GameManager.I.HasItem(def.needItem))
            {
                GameManager.I.UI.ShowToast("「" + def.objectName + "」还打不开：需要「" + def.needItem + "」。");
                GameManager.I.Audio.PlayError();
                return;
            }
            if (IsDirect)
            {
                // 搜寻/使用物品不弹面板：直接请求解开，由 GameManager.ApplySolved 给物品并播放开合动画。
                GameManager.I.RequestSolve(def.id);
                return;
            }
            GameManager.I.OpenPuzzle(this);
        }

        public void ResetState()
        {
            StopAllCoroutines();
            moveRoutine = null;
            solved = false;
            if (motion != null)
            {
                motion.gameObject.SetActive(true);
                motion.localScale = closedScale;
                motion.localPosition = closedPos;
                motion.localRotation = Quaternion.Euler(closedEuler);
            }
            ApplyVisual(true);
        }

        public void MarkSolved(bool animate = true)
        {
            if (solved) return;
            solved = true;
            ApplyVisual(false);
            if (motion != null)
            {
                if (moveRoutine != null) StopCoroutine(moveRoutine);
                if (animate) moveRoutine = StartCoroutine(MoveMotion());
                else { ApplyMotion(1f); moveRoutine = null; }
            }
            if (GameManager.I != null) GameManager.I.Audio.PlaySolveChime(transform.position);
        }

        private IEnumerator MoveMotion()
        {
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / 0.55f;
                float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));
                ApplyMotion(k);
                yield return null;
            }
            ApplyMotion(1f);
            moveRoutine = null;
        }

        private void ApplyMotion(float k)
        {
            if (motion == null) return;
            motion.localPosition = Vector3.LerpUnclamped(closedPos, openPos, k);
            motion.localRotation = Quaternion.SlerpUnclamped(Quaternion.Euler(closedEuler), Quaternion.Euler(openEuler), k);
            if (def.kind == PuzzleKind.Search)
            {
                // 搜到的线索被玩家收走：缩小消失；使用道具的机关则按 openPos/openEuler 打开
                float s = Mathf.Lerp(1f, 0.02f, k);
                motion.localScale = closedScale * s;
                if (k >= 0.999f) motion.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// v3：未解开时没有任何呼吸/发光/旋转提示，只有物体本身；
        /// 解开后才点亮绿色状态灯。silent = 未解开状态（保留旧签名）。
        /// </summary>
        public void ApplyVisual(bool silent)
        {
            if (ledMat != null)
            {
                if (solved)
                {
                    ledMat.SetColor("_Color", GameUtil.Shade(UIFactory.Green, 0.85f));
                    ledMat.SetColor("_EmissionColor", UIFactory.Green * 1.85f);
                }
                else
                {
                    ledMat.SetColor("_Color", GameUtil.Shade(baseColor, 0.18f));
                    ledMat.SetColor("_EmissionColor", Color.black);
                }
            }
            if (spark != null)
            {
                spark.gameObject.SetActive(solved);
                spark.localScale = sparkBaseScale;
            }
        }
    }

    public class ZoneDoor : Interactable
    {
        public int zone;
        public int side; // -1 南侧，+1 北侧
        public Transform pivot;
        public Material ledMaterial;
        public Material panelMaterial;
        public bool unlocked;
        public bool opened;

        private bool moving;
        private float angle;

        public void Setup(int zoneIndex, int sideSign, Transform hinge, Material led, Material panel)
        {
            zone = zoneIndex;
            side = sideSign;
            pivot = hinge;
            ledMaterial = led;
            panelMaterial = panel;
            prompt = "推开房门";
            RefreshLockState();
        }

        public void RefreshLockState()
        {
            bool can = GameManager.I == null || GameManager.I.CanAccessZone(zone);
            unlocked = can;
            if (ledMaterial != null)
            {
                Color c = can ? UIFactory.Green : UIFactory.Red;
                ledMaterial.SetColor("_Color", c * 0.8f);
                ledMaterial.SetColor("_EmissionColor", c * 1.8f);
            }
            if (panelMaterial != null && !opened)
            {
                if (can) panelMaterial.SetColor("_EmissionColor", GameUtil.WithA(ZoneInfo.All[zone].accent, 0f));
                else panelMaterial.SetColor("_EmissionColor", new Color(0f, 0f, 0f, 1f));
            }
        }

        public void ResetDoor()
        {
            StopAllCoroutines();
            moving = false;
            opened = false;
            angle = 0f;
            if (pivot != null) pivot.localRotation = Quaternion.identity;
            RefreshLockState();
        }

        public override string GetPrompt()
        {
            if (opened) return "已打开 · " + ZoneInfo.All[zone].name;
            if (!unlocked)
            {
                if (GameManager.I != null) return GameManager.I.GetDoorLockText(zone);
                return "门锁着";
            }
            return "E  推开 · " + ZoneInfo.All[zone].name;
        }

        public override void Interact()
        {
            if (GameManager.I == null) return;
            RefreshLockState();
            if (!unlocked)
            {
                GameManager.I.UI.ShowToast(GameManager.I.GetDoorLockText(zone));
                GameManager.I.Audio.PlayError();
                return;
            }
            if (opened || moving) return;
            StartCoroutine(OpenRoutine());
        }

        private IEnumerator OpenRoutine()
        {
            moving = true;
            opened = true;
            GameManager.I.Audio.PlayDoor();
            GameManager.I.UI.ShowToast("通往【" + ZoneInfo.All[zone].name + "】的门打开了。");
            float target = side < 0 ? 102f : -102f;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / 1.15f;
                float e = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));
                angle = Mathf.Lerp(0f, target, e);
                if (pivot != null) pivot.localRotation = Quaternion.Euler(0f, angle, 0f);
                yield return null;
            }
            if (pivot != null) pivot.localRotation = Quaternion.Euler(0f, target, 0f);
            moving = false;
        }
    }

    /// <summary>走廊东端的校门：所有谜题解开后，互动即可离开校园。</summary>
    public class ExitGate : Interactable
    {
        public override string GetPrompt()
        {
            if (GameManager.I == null) return "校门";
            if (GameManager.I.AllSolved) return "E  推开校门，离开校园";
            int left = GameManager.I.RemainingCount;
            return "校门锁着 · 还有 " + left + " 件事没解决";
        }

        public override void Interact()
        {
            if (GameManager.I == null) return;
            if (!GameManager.I.AllSolved)
            {
                GameManager.I.UI.ShowToast("校门还锁着：先解决全部 " + GameManager.I.ActiveCount + " 件事。");
                GameManager.I.Audio.PlayError();
                return;
            }
            GameManager.I.RequestFinish();
        }
    }
}
