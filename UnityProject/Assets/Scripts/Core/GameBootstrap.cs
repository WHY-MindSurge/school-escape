using UnityEngine;

namespace SchoolEscape
{
    /// <summary>
    /// 场景里不需要摆放任何物体：进入 Play 模式后自动创建 GameManager，
    /// 校舍、角色、界面、音效都由代码生成。
    /// </summary>
    public static class GameBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Object.FindObjectOfType<GameManager>() != null) return;
            var go = new GameObject("GameManager");
            var gm = go.AddComponent<GameManager>();
            Application.targetFrameRate = 60;
            Application.runInBackground = true;
            DevSelfTest.TryAttach(gm);
            LanProbe.TryAttach(gm);
        }
    }
}
