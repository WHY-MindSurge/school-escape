using UnityEngine;

namespace SchoolEscape
{
    public class PlayerController : MonoBehaviour
    {
        public Camera cam;
        public Transform camT;
        public float eyeHeight = 1.62f;
        public float walkSpeed = 4.0f;
        public float sprintSpeed = 6.1f;
        public float mouseSensitivity = 2.1f;
        public float jumpSpeed = 6.0f;
        public float gravity = -22f;

        private CharacterController cc;
        private float yaw;
        private float pitch;
        private float verticalSpeed;
        private float bobTimer;
        private float stepTimer;
        private float fov = 68f;
        private float currentBob;
        private float roll;
        private AvatarRig rig;
        private GameObject fpHands;
        private bool thirdPerson;
        private CinematicPostFX camFx;
        private Light playerFill;
        private Vector3 camSmoothPos;
        private float camSmoothDist = 4.5f;
        private bool camSmoothReady;

        public bool ThirdPerson { get { return thirdPerson; } }

        public void SetZoneMood(int zone)
        {
            if (camFx != null) camFx.SetMood(zone);
        }

        public void Setup()
        {
            cc = GetComponent<CharacterController>();
            if (cc == null) cc = gameObject.AddComponent<CharacterController>();
            cc.height = 1.78f;
            cc.radius = 0.34f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            cc.stepOffset = 0.3f;
            cc.slopeLimit = 48f;
            cc.skinWidth = 0.04f;

            var camGo = new GameObject("PlayerCamera");
            camT = camGo.transform;
            camT.SetParent(transform, false);
            camT.localPosition = new Vector3(0f, eyeHeight, 0f);
            cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = fov;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 320f;
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.allowHDR = false;
            cam.depth = 1;
            camGo.AddComponent<AudioListener>();
            camFx = camGo.AddComponent<CinematicPostFX>();
            if (camFx != null) camFx.SetMood(-1);

            // 角色跟随补光：夜里第三人称也能看清校服与脸部，第一人称只保留很弱的一点环境补光。
            var fillGo = new GameObject("PlayerFillLight");
            fillGo.transform.SetParent(camT, false);
            fillGo.transform.localPosition = new Vector3(0.35f, 0.3f, 1.5f);
            playerFill = fillGo.AddComponent<Light>();
            playerFill.type = LightType.Point;
            playerFill.color = GameUtil.Hex("FFE4C4");
            playerFill.range = 8f;
            playerFill.intensity = 0.45f;
            playerFill.shadows = LightShadows.None;

            // 本地玩家模型：第一人称整体隐藏（不挡视野，也不再有穿模的手臂），按 V 切第三人称才显示
            rig = AvatarRig.Build(transform, 7, true);
            if (rig != null)
            {
                rig.SetHeadVisible(false);
                rig.SetBodyVisible(false);
            }
            fpHands = AvatarRig.BuildFirstPersonHands(camT, 7);
            fpHands.SetActive(false);
        }

        public void Teleport(Vector3 pos, float yawDegrees)
        {
            if (cc == null) cc = GetComponent<CharacterController>();
            cc.enabled = false;
            transform.position = pos;
            cc.enabled = true;
            yaw = yawDegrees;
            pitch = 0f;
            verticalSpeed = 0f;
            camSmoothReady = false;
            camSmoothDist = 4.5f;
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            if (camT != null)
            {
                camT.localPosition = new Vector3(0f, eyeHeight, 0f);
                camT.localRotation = Quaternion.identity;
            }
        }

        public float Yaw { get { return yaw; } }

        /// <summary>切换第一 / 第三人称（演示、自动化测试也可直接调用）。</summary>
        public void SetThirdPerson(bool on)
        {
            if (thirdPerson == on) return;
            thirdPerson = on;
            if (rig != null)
            {
                rig.SetBodyVisible(thirdPerson);
                rig.SetHeadVisible(thirdPerson);
            }
            if (fpHands != null) fpHands.SetActive(false);
            if (playerFill != null)
            {
                playerFill.intensity = thirdPerson ? 1.3f : 0.45f;
                playerFill.range = thirdPerson ? 9f : 8f;
            }
        }

        public void ToggleView()
        {
            SetThirdPerson(!thirdPerson);
            if (GameManager.I != null && GameManager.I.UI != null)
            {
                if (TouchControls.Active)
                    GameManager.I.UI.ShowToast(thirdPerson ? "视角：第三人称" : "视角：第一人称");
                else
                    GameManager.I.UI.ShowToast(thirdPerson ? "视角：第三人称（按 V 切回第一人称）" : "视角：第一人称（按 V 切到第三人称）");
            }
        }

        void Update()
        {
            GameManager g = GameManager.I;
            if (g == null || !g.CanControlPlayer) return;
            if (cc == null || !cc.enabled) return;

            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            if (TouchControls.Active)
            {
                // 触屏：右半屏空白处拖动观察
                Vector2 look = TouchControls.ConsumeLookDelta();
                yaw += look.x * 0.13f * mouseSensitivity;
                pitch = Mathf.Clamp(pitch - look.y * 0.13f * mouseSensitivity, -82f, 82f);
            }
            else
            {
                float mouseX = Input.GetAxisRaw("Mouse X");
                float mouseY = Input.GetAxisRaw("Mouse Y");
                yaw += mouseX * mouseSensitivity;
                pitch = Mathf.Clamp(pitch - mouseY * mouseSensitivity, -82f, 82f);
                if (Input.GetKeyDown(KeyCode.V)) ToggleView();
            }
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            float h = (Input.GetKey(KeyCode.D) ? 1f : 0f) - (Input.GetKey(KeyCode.A) ? 1f : 0f);
            float v = (Input.GetKey(KeyCode.W) ? 1f : 0f) - (Input.GetKey(KeyCode.S) ? 1f : 0f);
            Vector2 joy = TouchControls.Move;
            h += joy.x;
            v += joy.y;
            Vector3 input = new Vector3(h, 0f, v);
            if (input.sqrMagnitude > 1f) input.Normalize();

            bool wantSprint = Input.GetKey(KeyCode.LeftShift) || (TouchControls.Active && TouchControls.Sprinting);
            bool sprinting = wantSprint && v > 0.1f && !thirdPerson;
            float speed = sprinting ? sprintSpeed : walkSpeed;
            Vector3 move = transform.TransformDirection(input) * speed;
            if (cc.isGrounded)
            {
                if (verticalSpeed < 0f) verticalSpeed = -2f;
                if (Input.GetKeyDown(KeyCode.Space) || TouchControls.ConsumeJumpTap()) verticalSpeed = jumpSpeed;
            }
            verticalSpeed += gravity * dt;
            move.y = verticalSpeed;
            cc.Move(move * dt);

            // 行走 / 奔跑 / 待机动画
            float speedFactor = new Vector3(cc.velocity.x, 0f, cc.velocity.z).magnitude;
            bool movingOnGround = cc.isGrounded && speedFactor > 0.6f;
            if (rig != null) rig.SetMoving(movingOnGround, sprinting ? 6.0f : Mathf.Min(speedFactor, 4.2f));

            // 头部轻微晃动，增强行走时的临场感（仅第一人称）
            if (movingOnGround && !thirdPerson)
            {
                bobTimer += dt * (sprinting ? 12.5f : 9.5f);
                float targetBob = Mathf.Sin(bobTimer) * (sprinting ? 0.055f : 0.038f);
                currentBob = Mathf.Lerp(currentBob, targetBob, dt * 12f);
                roll = Mathf.Lerp(roll, Mathf.Cos(bobTimer * 0.5f) * (sprinting ? 0.7f : 0.4f), dt * 6f);
            }
            else
            {
                currentBob = Mathf.Lerp(currentBob, 0f, dt * 8f);
                roll = Mathf.Lerp(roll, 0f, dt * 8f);
            }

            if (movingOnGround)
            {
                stepTimer -= dt * (sprinting ? 1.55f : 1f);
                if (stepTimer <= 0f)
                {
                    stepTimer = 0.46f;
                    if (g.Audio != null) g.Audio.PlayFootstep(sprinting ? 0.9f : 0.6f);
                }
            }
            else
            {
                stepTimer = Mathf.Min(stepTimer, 0.18f);
            }

            float targetFov = thirdPerson ? (sprinting ? 68f : 64f) : (sprinting ? 73f : 68f);
            fov = Mathf.Lerp(fov, targetFov, dt * 5f);
            if (cam != null) cam.fieldOfView = fov;

            if (thirdPerson)
            {
                // 越肩第三人称：摄像机绕角色旋转，撞墙时自动拉近；位置与距离带阻尼，转身/上下台阶不再生硬。
                Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
                Vector3 pivot = transform.position + new Vector3(0f, 1.88f, 0f);
                Vector3 dir = rot * Vector3.back;
                Vector3 shoulder = rot * Vector3.right * 0.58f;
                float targetDist = 4.5f;
                RaycastHit hit;
                Vector3 rayStart = pivot + shoulder * 0.55f + Vector3.up * 0.08f;
                if (Physics.SphereCast(rayStart, 0.2f, dir, out hit, targetDist, ~0, QueryTriggerInteraction.Ignore))
                {
                    if (!(hit.collider is CharacterController && hit.collider.transform == transform))
                        targetDist = Mathf.Clamp(hit.distance - 0.12f, 0.85f, targetDist);
                }
                camSmoothDist = Mathf.Lerp(camSmoothDist, targetDist, dt * 9f);
                Vector3 desired = pivot + dir * camSmoothDist + shoulder;
                if (!camSmoothReady)
                {
                    camSmoothReady = true;
                    camSmoothPos = desired;
                }
                camSmoothPos = Vector3.Lerp(camSmoothPos, desired, 1f - Mathf.Exp(-dt * 14f));
                camT.position = camSmoothPos;
                camT.rotation = rot;
            }
            else if (camT != null)
            {
                camT.localPosition = new Vector3(0f, eyeHeight + currentBob, 0f);
                camT.localRotation = Quaternion.Euler(pitch, 0f, roll);
            }
        }
    }

    /// <summary>主菜单 / 大厅背景：相机在走廊里缓慢平移，制造“夜深校园”的氛围。</summary>
    public class MenuCameraDrift : MonoBehaviour
    {
        public Camera cam;

        public void Setup()
        {
            cam = GetComponent<Camera>();
            if (cam == null) cam = gameObject.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.fieldOfView = 60f;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 320f;
            cam.depth = 0;
            if (GetComponent<AudioListener>() == null) gameObject.AddComponent<AudioListener>();
        }

        void LateUpdate()
        {
            float t = Time.unscaledTime;
            float x = -33f + 13f * (0.5f + 0.5f * Mathf.Sin(t * 0.055f));
            float z = Mathf.Sin(t * 0.13f) * 1.15f;
            transform.position = new Vector3(x, 2.1f + Mathf.Sin(t * 0.4f) * 0.06f, z);
            float lookY = 82f + Mathf.Sin(t * 0.09f) * 16f;
            transform.rotation = Quaternion.Euler(0f + Mathf.Sin(t * 0.21f) * 2f, lookY, 0f);
        }
    }

    /// <summary>联机队友的模型代理：驱动人形骨架的走/待机动画。</summary>
    public class RemoteAvatar : MonoBehaviour
    {
        public Transform model;
        public bool moving;
        private AvatarRig rig;

        public void Init(Transform modelRoot)
        {
            model = modelRoot;
            rig = modelRoot != null ? modelRoot.GetComponentInChildren<AvatarRig>() : null;
        }

        void Update()
        {
            if (rig != null) rig.SetMoving(moving, moving ? 4.2f : 0f);
        }
    }
}
