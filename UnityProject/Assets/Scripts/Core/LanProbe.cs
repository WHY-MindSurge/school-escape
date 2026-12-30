using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace SchoolEscape
{
    /// <summary>
    /// 联机自动化验收（仅在命令行带 -lanhost / -lanjoin 时启用，正常游玩不触发）：
    ///   主机：SchoolEscape.exe -lanhost [-lanport 7777] [-lanusers 40] [-lanstart] -lanlog host.log
    ///   客户端：SchoolEscape.exe -lanjoin 127.0.0.1 [-lanport 7777] -lanlog client.log
    /// -lanusers N：主机在大厅等到 N 名玩家后判定通过（默认 2）。
    /// -lanstart：建房约 3 秒后自动点击“开始探索”，用于验证开局后的拒绝加入与联机游玩。
    /// </summary>
    public class LanProbe : MonoBehaviour
    {
        private GameManager gm;
        private bool host;
        private string address = "127.0.0.1";
        private int port = LanNetwork.DefaultPort;
        private int expectPlayers = 2;
        private bool autoStart;
        private float holdSeconds;
        private string shotPath;
        private string logPath;
        private string roomName;
        private bool autoFind;
        private bool searchOnly;
        private bool playTest;
        private bool done;
        private bool ok;

        public static void TryAttach(GameManager game)
        {
            string[] args = Environment.GetCommandLineArgs();
            bool h = Array.IndexOf(args, "-lanhost") >= 0;
            int joinAt = Array.IndexOf(args, "-lanjoin");
            bool autoFind = Array.IndexOf(args, "-lanfind") >= 0;
            bool searchOnly = Array.IndexOf(args, "-lansearch") >= 0;
            if (!h && joinAt < 0 && !autoFind && !searchOnly) return;

            var go = new GameObject("LanProbe");
            go.transform.SetParent(game.transform, false);
            var p = go.AddComponent<LanProbe>();
            p.gm = game;
            p.host = h;
            p.autoFind = autoFind;
            p.searchOnly = searchOnly;
            p.playTest = Array.IndexOf(args, "-lanplay") >= 0;
            int roomAt = Array.IndexOf(args, "-lanroom");
            if (roomAt >= 0 && roomAt + 1 < args.Length) p.roomName = args[roomAt + 1];
            p.autoStart = Array.IndexOf(args, "-lanstart") >= 0;
            if (joinAt >= 0 && joinAt + 1 < args.Length) p.address = args[joinAt + 1];
            int portAt = Array.IndexOf(args, "-lanport");
            if (portAt >= 0 && portAt + 1 < args.Length) int.TryParse(args[portAt + 1], out p.port);
            int usersAt = Array.IndexOf(args, "-lanusers");
            if (usersAt >= 0 && usersAt + 1 < args.Length) int.TryParse(args[usersAt + 1], out p.expectPlayers);
            p.expectPlayers = Mathf.Clamp(p.expectPlayers, 1, LanNetwork.MaxPlayers);
            int holdAt = Array.IndexOf(args, "-lanhold");
            if (holdAt >= 0 && holdAt + 1 < args.Length) float.TryParse(args[holdAt + 1], out p.holdSeconds);
            p.holdSeconds = Mathf.Clamp(p.holdSeconds, 0f, 60f);
            int shotAt = Array.IndexOf(args, "-lanshot");
            if (shotAt >= 0 && shotAt + 1 < args.Length) p.shotPath = args[shotAt + 1];
            int logAt = Array.IndexOf(args, "-lanlog");
            if (logAt >= 0 && logAt + 1 < args.Length) p.logPath = args[logAt + 1];
            if (string.IsNullOrEmpty(p.logPath))
                p.logPath = Path.Combine(Application.persistentDataPath, h ? "lanprobe_host.log" : "lanprobe_client.log");
        }

        private void Say(string s)
        {
            string line = DateTime.Now.ToString("HH:mm:ss.fff") + " [" + (host ? "HOST" : "CLIENT") + "] " + s;
            Debug.Log("[LANPROBE] " + s);
            try { File.AppendAllText(logPath, line + "\n"); } catch { }
        }

        private void Finish(bool success, string reason)
        {
            if (done) return;
            done = true;
            ok = success;
            Say((success ? "RESULT OK " : "RESULT FAIL ") + reason);
        }

        private IEnumerator Start()
        {
            Say("start addr=" + address + " port=" + port + " expect=" + expectPlayers + " autoStart=" + autoStart + " state=" + gm.state);
            yield return new WaitForSeconds(1.2f);

            if (host)
            {
                gm.UI.SetJoinPort(port);
                if (!string.IsNullOrEmpty(roomName)) gm.UI.SetRoomName(roomName);
                gm.CreateRoom();
                Say("CreateRoom -> state=" + gm.state + " role=" + gm.role + " err=" + (gm.Net != null ? gm.Net.LastError : "no-net"));
                float t = 0f;
                bool started = false;
                float startedAt = -1f;
                bool holding = false;
                float holdAtTime = -1f;
                bool shotTaken = false;
                while (t < 45f && !done)
                {
                    t += Time.unscaledDeltaTime;
                    if (autoStart && !started && t >= 3f && gm.players.Count >= expectPlayers)
                    {
                        gm.HostStartGame();
                        started = true;
                        startedAt = t;
                        Say("HostStartGame -> state=" + gm.state + " role=" + gm.role);
                    }
                    if (gm.players.Count >= expectPlayers)
                    {
                        if (!string.IsNullOrEmpty(shotPath) && !shotTaken)
                        {
                            shotTaken = true;
                            StartCoroutine(CaptureShot(shotPath));
                            Say("screenshot -> " + shotPath);
                        }
                        if (holdSeconds <= 0f)
                        {
                            Finish(true, "players=" + gm.players.Count + "/" + LanNetwork.MaxPlayers + " names=" + string.Join(",", Names()));
                            break;
                        }
                        if (!holding)
                        {
                            holding = true;
                            holdAtTime = t;
                            Say("reached " + gm.players.Count + "/" + LanNetwork.MaxPlayers + ", holding " + holdSeconds + "s");
                        }
                    }
                    if (holding && t - holdAtTime >= holdSeconds)
                    {
                        Finish(true, "players=" + gm.players.Count + "/" + LanNetwork.MaxPlayers + " names=" + string.Join(",", Names()));
                        break;
                    }
                    // 自动开局测试：保持房间运行 12 秒，期间如果有客户端尝试加入会被明确拒绝。
                    if (autoStart && started && t - startedAt >= 12f)
                    {
                        Finish(gm.state == AppState.Playing, "after auto-start state=" + gm.state + " players=" + gm.players.Count + " err=" + (gm.Net != null ? gm.Net.LastError : "no-net"));
                        break;
                    }
                    yield return null;
                }
                if (!done) Finish(false, "timeout; state=" + gm.state + " role=" + gm.role + " players=" + gm.players.Count + " err=" + (gm.Net != null ? gm.Net.LastError : "no-net"));
            }
            else
            {
                if (autoFind || searchOnly)
                {
                    gm.StartAutoSearch();
                    Say("StartAutoSearch ...");
                    float wait = 0f;
                    while (wait < 9f && gm.UI.GetFoundRoomCount() == 0 && !done)
                    {
                        wait += Time.unscaledDeltaTime;
                        yield return null;
                    }
                    int found = gm.UI.GetFoundRoomCount();
                    if (found > 0)
                    {
                        LanRoomInfo first = gm.UI.GetFoundRoom(0);
                        Say("AutoSearch found=" + found + " first=" + first.room + "@" + first.address + ":" + first.port
                            + " players=" + first.players + "/" + first.maxPlayers + " host=" + first.host);
                    }
                    else Say("AutoSearch found=0");
                    if (!string.IsNullOrEmpty(shotPath))
                    {
                        yield return CaptureShot(shotPath);
                    }
                    if (found == 0)
                    {
                        Finish(false, "autosearch found 0 rooms");
                    }
                    else if (searchOnly)
                    {
                        Finish(true, "autosearch found=" + found);
                    }
                    else
                    {
                        gm.JoinFoundRoom(gm.UI.GetFoundRoom(0));
                        Say("JoinFoundRoom -> state=" + gm.state + " role=" + gm.role + " err=" + (gm.Net != null ? gm.Net.LastError : "no-net"));
                    }
                }
                else
                {
                    gm.UI.SetJoinAddress(address);
                    gm.UI.SetJoinPort(port);
                    gm.JoinRoom();
                    Say("JoinRoom -> state=" + gm.state + " role=" + gm.role + " err=" + (gm.Net != null ? gm.Net.LastError : "no-net"));
                }
                if (!done && gm.state == AppState.Menu) Finish(false, "join rejected immediately: " + gm.UI.GetMenuStatusText() + " / " + gm.Net.LastError);
                float t = 0f;
                while (t < 25f && !done)
                {
                    t += Time.unscaledDeltaTime;
                    if (gm.state == AppState.Lobby && gm.myId >= 0)
                    {
                        if (!playTest) Finish(true, "myId=" + gm.myId + " players=" + gm.players.Count + "/" + LanNetwork.MaxPlayers + " names=" + string.Join(",", Names()));
                        break;
                    }
                    if (gm.state == AppState.Menu) { Finish(false, "back to menu after " + t.ToString("F1") + "s: " + gm.UI.GetMenuStatusText() + " / " + gm.Net.LastError); break; }
                    yield return null;
                }
                if (!done && !playTest) Finish(false, "timeout waiting welcome; state=" + gm.state + " role=" + gm.role + " myId=" + gm.myId);

                if (playTest && !done)
                {
                    float pt = 0f;
                    while (pt < 15f && gm.state != AppState.Playing) { pt += Time.unscaledDeltaTime; yield return null; }
                    if (gm.state != AppState.Playing)
                    {
                        Finish(false, "playtest never entered Playing; state=" + gm.state);
                    }
                    else
                    {
                        yield return new WaitForSeconds(1.5f);
                        CampusPickup keyPick = null;
                        foreach (CampusPickup cp in FindObjectsOfType<CampusPickup>())
                            if (cp != null && cp.item == "停车棚钥匙") keyPick = cp;
                        Say("playtest state=Playing keyPick=" + (keyPick != null) + " hasKeyBefore=" + gm.HasItem("停车棚钥匙")
                            + " solvedBefore=" + gm.SolvedTotal + " players=" + gm.players.Count);
                        if (keyPick != null) gm.RequestPickup(keyPick);
                        gm.RequestSolve(0);
                        float wt = 0f;
                        while (wt < 9f && !(gm.HasItem("停车棚钥匙") && gm.IsSolved(0)))
                        {
                            wt += Time.unscaledDeltaTime;
                            yield return null;
                        }
                        bool hasKey = gm.HasItem("停车棚钥匙");
                        bool solved0 = gm.IsSolved(0);
                        Say("playtest result hasKey=" + hasKey + " solved0=" + solved0 + " solvedTotal=" + gm.SolvedTotal + " state=" + gm.state);
                        Finish(hasKey && solved0, "shared pickup+solve hasKey=" + hasKey + " solved0=" + solved0 + " solvedTotal=" + gm.SolvedTotal);
                    }
                }
            }

            yield return new WaitForSeconds(0.4f);
            Application.Quit(ok ? 0 : 2);
        }

        /// <summary>用帧缓冲读回写 PNG（工程未包含 ScreenCapture 模块）。</summary>
        private IEnumerator CaptureShot(string path)
        {
            yield return new WaitForEndOfFrame();
            try
            {
                string dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                var tex = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0f, 0f, Screen.width, Screen.height), 0, 0);
                tex.Apply();
                File.WriteAllBytes(path, tex.EncodeToPNG());
                Destroy(tex);
                Say("screenshot saved " + Screen.width + "x" + Screen.height);
            }
            catch (Exception e)
            {
                Say("screenshot failed: " + e.Message);
            }
        }

        private string Names()
        {
            var names = new string[gm.players.Count];
            for (int i = 0; i < gm.players.Count; i++) names[i] = gm.players[i].name;
            return string.Join(",", names);
        }
    }
}