# 放学后的密室：校园逃脱

一款用 **团结引擎（Tuanjie Engine，Unity 2022.3 LTS 兼容）** 制作的 3D 校园探索解谜游戏。  
玩家在夜晚的校园里自由探索：三栋教学楼、体育馆、食堂、停车棚、操场与校门。100 道谜题分布在 10 间主题教室/场馆中，部分房间上锁，需要用解谜奖励或藏在校园各处的「必需品」才能打开。支持 **局域网联机**（创建房间可自定义房间名、自动搜索同一 Wi-Fi 下的房间、最多 40 人、全房间共享解谜/必需品/拾取进度）与 **第一/第三人称** 视角切换，另有 Android 触屏版。

| 校门 | 博雅楼 |
| --- | --- |
| ![校门](screenshots/01-gate.png) | ![博雅楼](screenshots/04-boya-building.png) |
| **音乐教室** | **背包 · 线索 · 必需品图鉴** |
| ![音乐教室](screenshots/06-music-classroom.png) | ![背包](screenshots/07-backpack-compendium.png) |
| **第三人称** | **教学楼主楼** |
| ![第三人称](screenshots/08-third-person.png) | ![明德楼](screenshots/03-mingde-building.png) |

更多截图见 [`screenshots/`](screenshots)：体育馆、操场、食堂、停车棚、化学实验室门前、移动端 HUD/背包，以及联机新界面 [`15-auto-search-menu.png`](screenshots/15-auto-search-menu.png)（自动搜索房间）和 [`16-custom-room-lobby.png`](screenshots/16-custom-room-lobby.png)（自定义房间名大厅）。

---

## 游戏特色

- **开放的校园，而不是一条走廊**：10 间功能房分属不同建筑——明德楼（门厅、教务处、高一(1)班）、科技楼（化学实验室、计算机房、天文台）、博雅楼（图书馆、美术教室、音乐教室）和体育馆；另有食堂、停车棚、操场看台、中央广场和校门。
- **100 道谜题**：每间房 10 题，共 12 类玩法——数字密码、记忆节奏、转盘锁、逻辑推理、排序、凯撒密码、知识问答、阀门、熄灯、单词重组，以及搜寻物品、使用物品。题目信息和机关都在场景物体里，不再在走廊里漂浮标题。
- **必需品与门禁**：只有少数房间上锁，解锁物品来自其他房间的全通奖励或隐藏拾取，并且永久保留、不会消耗，不会卡死。图鉴会提示用途和来源。
- **背包 / 线索笔记 / 必需品图鉴**：一页三栏，可查看物品详情、用途、来源，以及已解谜题自动记录的线索与答案（解过的谜题不用再背密码）。
- **生动的交互与镜头**：物件有转动、开合、灯光明暗、粒子等动画；一次交互即可完成或打开对应谜题；支持 `V` 键第一/第三人称平滑切换，第三人称镜头会避障。
- **程序化人物**：有完整身体、四肢摆动与待机呼吸的第一/第三人称角色；联机时其他玩家以角色模型显示。
- **局域网联机**：同一局域网内 TCP 直连，最多 **40 人**；全房间共享解谜进度、开门状态、必需品与校园拾取物；主菜单可**自定义房间名**、一键**自动搜索同一 Wi-Fi 下的房间**并点击加入，也支持手动填写 IP/端口；带聊天与三列成员列表，不需要外网服务器。
- **移动端触屏操作**：参照三角洲行动风格的圆形半透明按键布局——左下移动摇杆，右下主交互键、跳跃、背包、视角、手电，右上聊天与暂停；屏幕右半区滑动控制视角。
- **引擎启动闪屏**：保留团结引擎（Tuanjie Engine）启动闪屏——个人版许可证不允许把引擎名称改成 Unity，因此按原样保留。
- **纯程序化资源**：校园、家具、角色、图标、音效全部由 C# 代码和内置资源生成，不依赖外部素材包。

## 快速开始

### Windows

直接运行 [`Build/SchoolEscape.exe`](Build/SchoolEscape.exe)（Windows 10/11 x64，DirectX 11）。推荐 1920×1080 或更高分辨率。

### Android

安装 [`BuildAndroid/SchoolEscape.apk`](BuildAndroid/SchoolEscape.apk)。

- 包名 `com.classafterschool.schoolecape`，版本 `1.0.0`
- minSdk 26（Android 8.0+），targetSdk 36，arm64-v8a，IL2CPP
- 申请了 `INTERNET` 权限（用于局域网联机）
- 已用 `aapt2` 校验清单并完成构建；**尚未在真机上做最终回归测试**，如遇触屏或性能问题请反馈

### 局域网联机

1. 两台设备连接同一局域网（同一路由器 / 手机热点）。
2. **创建房间**：主机在主菜单填写「你的名字」和「房间名称（最多 16 字，可留空）」，点击「创建房间」。大厅会显示房间名、首选局域网 IP 与 TCP 端口，房主可切换 50/100 题规模，再点击「开始探索」。
3. **自动搜索加入**：其他玩家在主菜单点击「自动搜索房间（同一 Wi-Fi）」，程序通过 UDP **7778** 广播搜索同一局域网内的房间，约 1 秒内列出「房间名 · 房主 · 人数/40 · IP:端口」，点击即可直接加入；也可在输入框手动填写主机 IP（默认端口 7777）后点「加入房间」。
4. 房间上限 **40 人**。同一房间内，**所有玩家的解谜结果、门禁解锁、解开的谜题奖励、必需品与校园拾取物（停车棚钥匙、体育馆门禁卡、天文台铜钥匙）全部由房主统一同步、全房间共享**。房主开始后新加入的玩家会立刻收到「房主已经开始探索」的提示。
5. 若提示「主机没有响应」：
   - 确认主机与客户端在同一 Wi-Fi / 热点下（部分校园网或路由器开启了“AP 隔离”会拦截设备互访，可改用同一手机热点测试）；
   - 确认填写的是房主大厅显示的 IP，TCP 端口一致；自动搜索未发现时请检查防火墙是否放行 UDP 7778；
   - 在 Windows 防火墙中放行 `SchoolEscape.exe` 的专用网络访问（TCP 7777 与 UDP 7778）；Android 端首次联机时允许本地网络权限；
   - 客户端连接时会重发握手，房主停留在房间大厅期间均可加入；房主开始游戏后加入会被明确告知原因，不会一直卡在“连接中”。
6. 联机验收命令行（可选）：
   - 主机：`SchoolEscape.exe -lanhost -lanport 7777 -lanusers 2 -lanroom "我的房间" -lanstart -lanhold 18 -lanlog host.log`（等多于 `-lanusers` 人后自动开局，留在大厅 `-lanhold` 秒供测试）
   - 客户端自动搜索并加入：`SchoolEscape.exe -lanfind -lanlog client.log`（只搜索不加入可加 `-lansearch`）
   - 共享进度测试：`-lanfind -lanplay`（进入游戏后由客户端拾取「停车棚钥匙」并解第 1 题，验证房主同步）
   - 最近一次实测：40 人满员/拒绝第 41 人、自定义房名「高二三班密室小队」、自动搜索发现并加入、客户端拾取停车棚钥匙 + 解第 1 题后 `hasKey=True solved0=True` 全部通过。

## 操作

| 功能 | 键盘 / 鼠标 | 触屏 |
| --- | --- | --- |
| 移动 | `W A S D` | 左下摇杆 |
| 视角 | 鼠标 | 屏幕右半区滑动 |
| 奔跑 | `Shift` | 摇杆推到底自动奔跑 |
| 交互 | `E` / 鼠标左键 | 右下主操作键（准星有目标时变「互动」）或点击目标 |
| 切换视角 | `V` | 右侧「视角」键 |
| 背包 / 图鉴 / 线索 | `B` 或 `I` | 右下「背包」键 |
| 手电 | `F` | 右侧「手电」键 |
| 跳跃 | `Space` | 右下「跳」键 |
| 聊天 | `Enter` | 右上「聊」键 |
| 菜单 / 关闭背包 | `Esc` | 右上「暂停」键 |
| 移动端关闭背包 | — | 背包右上角 × |

## 地图与房间

| 区域 | 建筑 / 位置 | 房间与谜题 |
| --- | --- | --- |
| 01 门厅 | 明德楼 | 10 题，全通奖励「门厅纪念章」 |
| 02 教务处 | 明德楼 | 10 题，全通奖励「教务处金钥匙」 |
| 03 高一(1)班 | 明德楼 | 10 题 |
| 04 化学实验室 | 科技楼 | 10 题，需「教务处金钥匙」 |
| 05 图书馆 | 博雅楼 | 10 题，需「门厅纪念章」 |
| 06 计算机房 | 科技楼 | 10 题 |
| 07 美术教室 | 博雅楼 | 10 题，全通奖励「美术教室徽章」 |
| 08 音乐教室 | 博雅楼 | 10 题，需「美术教室徽章」 |
| 09 体育馆 | 东侧体育馆 | 10 题，需「体育馆门禁卡」 |
| 10 天文台 | 科技楼顶层 | 10 题，需「天文台铜钥匙」 |

校园拾取：**体育馆门禁卡**（操场看台最后一排座椅）、**停车棚钥匙**（食堂打饭窗口挂钩）、**天文台铜钥匙**（用停车棚钥匙打开停车棚工具柜）。所有必需品只增不减。

## 工程结构

```
game-escape/
├─ Build/                         Windows 64 位可执行版本
├─ BuildAndroid/SchoolEscape.apk  Android 安装包
├─ screenshots/                   实际运行截图
├─ tools/
│  ├─ build.ps1                   一键 Windows 构建脚本
│  └─ build-android.ps1           一键 Android 构建脚本
└─ UnityProject/
   ├─ Assets/
   │  ├─ Editor/BuildTools.cs     编辑器构建入口
   │  ├─ Resources/               Shader（天空、世界文字、后期）
   │  ├─ Scenes/SchoolEscape.unity 空场景（进入即由代码生成全部内容）
   │  └─ Scripts/
   │     ├─ Core/                 核心玩法、世界生成、联机
   │     │  ├─ GameManager.cs         状态机、进度、门禁、背包、局域网
   │     │  ├─ PlayerController.cs    第一/第三人称控制器
   │     │  ├─ AvatarRig.cs           程序化人物
   │     │  ├─ WorldCampus.cs         校园总体与建筑
   │     │  ├─ WorldBuilder.cs        楼群布局、门窗、道路
   │     │  ├─ WorldRoomLayouts.cs    10 间房的家具与题目摆放
   │     │  ├─ WorldRooms.cs          房间外壳与主题
   │     │  ├─ PuzzleCatalog.cs       100 道题目的定义
   │     │  ├─ NecessityCatalog.cs    6 件必需品（用途/来源）
   │     │  ├─ CampusPickup.cs        校园拾取物
   │     │  ├─ Interactables.cs       门、谜题台、出口门
   │     │  ├─ LanNetwork.cs          TCP 局域网联机（最多 40 人）
   │     │  ├─ AudioManager.cs        程序化音效
   │     │  ├─ CinematicPostFX.cs     暗角/颗粒/调色后期
   │     │  └─ DevSelfTest.cs         自动化巡场 + 逻辑自检
   │     └─ UI/
   │        ├─ UIScreens.cs           菜单、HUD、背包、大厅、结算
   │        ├─ PuzzlePanelUI.cs       10 类谜题交互面板
   │        ├─ TouchControls.cs       移动端虚拟摇杆与按键
   │        └─ UIFactory.cs           UGUI 控件与圆形按钮工厂
   ├─ Packages/manifest.json
   └─ ProjectSettings/
```

## 从源码构建

环境：**团结引擎 2022.3.62t21（Tuanjie 1.11.4）**，Windows 编辑器并安装 Windows Build Support；Android 另需 Android Support 模块。

```powershell
# Windows：把 UnityProject/Assets 同步到影子工程 .tools/shadow-project 后批次构建
pwsh -File tools\build.ps1 -LogName 'my-build.log'

# Android：SDK / NDK 23.1.7779620 (r23b) / JDK 17 / Gradle 8.11.1，可用环境变量覆盖
$env:SCHOOL_ANDROID_SDK='D:\App\AS'
$env:SCHOOL_ANDROID_NDK='D:\App\AS\ndk\23.1.7779620'
$env:SCHOOL_ANDROID_JDK='D:\App\AS\jdk-17'
pwsh -File tools\build-android.ps1 -LogName 'my-android.log'
```

也可以用团结 Hub 直接打开 `UnityProject`，通过菜单 `校园逃脱 → 构建 Windows / 构建 Android` 构建。构建前请确保环境变量里没有残留代理（脚本会自动清除常见大小写形式）。

> 运行游戏后，所有内容由 `GameBootstrap` 与 `GameManager` 在空场景中生成，场景里不需要手动摆任何物体。

## 自动化自检

```powershell
# 巡场截图（25 张）+ 逻辑自检，输出到 LocalLow 的 selftest 目录
Build\SchoolEscape.exe -screen-fullscreen 0 -screen-width 1440 -screen-height 900 -selftest-tour -selftest-logic
```

最近一次构建自检：`stations=100、campusPickups=3、gateItems=6、allSolved=True (100/100)、unlocked=6/6、finish state=Ended`；联机自检见上文局域网联机第 6 条。

## 已知限制

- 画面为**纯程序化几何体建模**，没有使用外部高模/贴图素材；人物与场景风格偏简约，但结构完整、可玩。
- 手机端目前只在 Windows 上以 `-touchui` 模式验证了界面与触控布局，并成功构建 APK，**未在实体 Android 设备上回归**。
- 联机为局域网 TCP 直连（默认端口 7777），需要知道主机内网 IP；跨网段/公网需自行做端口映射并放行防火墙，本作不提供公网服务器或内网穿透。
- 启动闪屏保留团结引擎（Tuanjie Engine）原样：个人版许可证无法将引擎启动文字改成 Unity。
- 同一 Wi-Fi 下自动搜索依赖 UDP 广播；若路由器/校园网屏蔽广播或开启 AP 隔离，请改用手动填写 IP 加入，或使用手机热点。
- 本项目未附带开源许可证文件，代码与资源仅供学习交流。
