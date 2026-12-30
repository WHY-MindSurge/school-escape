using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SchoolEscape.EditorTools
{
    [InitializeOnLoad]
    public static class BuildTools
    {
        public const string ScenePath = "Assets/Scenes/Main.unity";

        static BuildTools()
        {
            EditorApplication.delayCall += AutoOpen;
        }

        static void AutoOpen()
        {
            if (Application.isBatchMode) return;
            if (!File.Exists(ScenePath))
            {
                EnsureScene();
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }
        }

        [MenuItem("校园逃脱/打开主场景")]
        public static void OpenMain()
        {
            EnsureScene();
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        [MenuItem("校园逃脱/构建 Windows 版本")]
        public static void BuildWindowsMenu()
        {
            BuildWindows();
        }

        public static void BuildWindows()
        {
            EnsureScene();
            // 关闭引擎启动 Logo（若编辑器许可证允许）；随后由游戏自己的“青藤高级中学”标题画面接管。
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.SplashScreen.showUnityLogo = false;
            PlayerSettings.companyName = "ClassAfterSchool";
            PlayerSettings.productName = "放学后的密室：校园逃脱";
            PlayerSettings.defaultScreenWidth = 1600;
            PlayerSettings.defaultScreenHeight = 900;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;
            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Standalone, "com.classafterschool.schoolecape");

            var root = Directory.GetParent(Application.dataPath).FullName;
            var outDir = Path.Combine(root, "Build");
            Directory.CreateDirectory(outDir);
            var exe = Path.Combine(outDir, "SchoolEscape.exe");
            var opts = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = exe,
                target = BuildTarget.StandaloneWindows64,
                targetGroup = BuildTargetGroup.Standalone,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(opts);
            Debug.Log("[SchoolEscape] Build result: " + report.summary.result + " size=" + report.summary.totalSize + " errors=" + report.summary.totalErrors);
            if (Application.isBatchMode) EditorApplication.Exit(report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded ? 0 : 1);
        }

        [MenuItem("校园逃脱/构建 Android 版本 (APK)")]
        public static void BuildAndroidMenu()
        {
            BuildAndroid();
        }

        private static void ApplyAndroidToolsFromEnv()
        {
            // 允许 CI/本机脚本通过环境变量指向已安装的 Android SDK / NDK / JDK / Gradle。
            string sdk = System.Environment.GetEnvironmentVariable("ANDROID_SDK_ROOT");
            string ndk = System.Environment.GetEnvironmentVariable("ANDROID_NDK_ROOT");
            string jdk = System.Environment.GetEnvironmentVariable("JAVA_HOME");
            string gradle = System.Environment.GetEnvironmentVariable("SCHOOL_ANDROID_GRADLE");
            if (!string.IsNullOrEmpty(sdk) && Directory.Exists(sdk)) EditorPrefs.SetString("AndroidSdkRoot", sdk);
            if (!string.IsNullOrEmpty(ndk) && Directory.Exists(ndk)) EditorPrefs.SetString("AndroidNdkRoot", ndk);
            if (!string.IsNullOrEmpty(jdk) && Directory.Exists(jdk)) EditorPrefs.SetString("JdkPath", jdk);
            if (!string.IsNullOrEmpty(gradle) && Directory.Exists(gradle)) EditorPrefs.SetString("AndroidGradlePath", gradle);
            Debug.Log("[SchoolEscape] Android tools -> sdk=" + sdk + " ndk=" + ndk + " jdk=" + jdk + " gradle=" + gradle);
        }

        public static void BuildAndroid()
        {
            EnsureScene();
            ApplyAndroidToolsFromEnv();

            // 必须先把活动构建目标切到 Android，再写入 Android 专属的架构/后端设置。
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.SplashScreen.showUnityLogo = false;
            PlayerSettings.companyName = "ClassAfterSchool";
            PlayerSettings.productName = "放学后的密室：校园逃脱";
            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.classafterschool.schoolecape");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.Android.bundleVersionCode = 1;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.forceInternetPermission = true;
            PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Android, ManagedStrippingLevel.Low);
            EditorUserBuildSettings.buildAppBundle = false;

            var root = Directory.GetParent(Application.dataPath).FullName;
            var outDir = Path.Combine(root, "BuildAndroid");
            Directory.CreateDirectory(outDir);
            var apk = Path.Combine(outDir, "SchoolEscape.apk");
            var opts = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = apk,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(opts);
            Debug.Log("[SchoolEscape] Android build result: " + report.summary.result + " size=" + report.summary.totalSize + " errors=" + report.summary.totalErrors);
            if (Application.isBatchMode) EditorApplication.Exit(report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded ? 0 : 1);
        }

        public static void EnsureScene()
        {
            Directory.CreateDirectory("Assets/Scenes");
            if (!File.Exists(ScenePath))
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                EditorSceneManager.SaveScene(scene, ScenePath);
                AssetDatabase.Refresh();
            }
            var list = EditorBuildSettings.scenes.ToList();
            if (!list.Any(s => s.path == ScenePath))
            {
                list.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
                EditorBuildSettings.scenes = list.ToArray();
            }
        }
    }
}
