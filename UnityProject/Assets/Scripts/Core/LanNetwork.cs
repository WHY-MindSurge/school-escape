using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

namespace SchoolEscape
{
    [Serializable]
    public class NetMessage
    {
        public string type;
        public int senderId;
        public string name;
        public string room;
        public string text;
        public int mode;
        public int puzzleId;
        public int[] players;
        public string[] names;
        public string solved;
        public float px, py, pz, yaw;
    }

    /// <summary>
    /// 局域网联机：主机内嵌 TCP 服务端（默认端口 7777），所有消息是一行 JSON。
    /// 网络线程只负责收发原始字符串，解析与业务逻辑统一在主线程 Pump() 中执行。
    /// </summary>
    public class LanNetwork : MonoBehaviour
    {
        public const int DefaultPort = 7777;
        public const int MaxPlayers = 40;

        private class ClientLink
        {
            public int id;
            public TcpClient client;
            public StreamReader reader;
            public StreamWriter writer;
            public Thread thread;
            public readonly object writeLock = new object();
        }

        private struct RawMsg
        {
            public int senderId;
            public string json;
        }

        private TcpListener listener;
        private TcpClient serverConn;
        private StreamReader serverReader;
        private StreamWriter serverWriter;
        private readonly object serverWriteLock = new object();
        private readonly Dictionary<int, ClientLink> clients = new Dictionary<int, ClientLink>();
        private readonly object clientsLock = new object();
        private Thread acceptThread;
        private Thread clientReadThread;
        private readonly ConcurrentQueue<RawMsg> inbox = new ConcurrentQueue<RawMsg>();
        private volatile bool stopping;
        private int nextId = 1;

        public bool Running { get; private set; }
        public bool IsHost { get; private set; }
        public int LocalId { get; private set; }
        public int Port { get; private set; }
        public string LastError { get; private set; }
        public int ClientCount { get { lock (clientsLock) return clients.Count; } }

        public event Action<NetMessage> MessageReceived;

        public bool StartHost(int port)
        {
            Stop();
            LastError = null;
            try
            {
                listener = new TcpListener(IPAddress.Any, port);
                listener.Start();
            }
            catch (Exception e)
            {
                LastError = "端口 " + port + " 无法监听：" + e.Message;
                if (listener != null) { try { listener.Stop(); } catch { } listener = null; }
                return false;
            }

            IsHost = true;
            Running = true;
            LocalId = 0;
            Port = port;
            stopping = false;
            nextId = 1;
            acceptThread = new Thread(AcceptLoop) { IsBackground = true, Name = "SE_Accept" };
            acceptThread.Start();
            return true;
        }

        public bool Join(string address, int port)
        {
            Stop();
            LastError = null;
            TcpClient c = null;
            try
            {
                c = new TcpClient();
                c.NoDelay = true;
                IAsyncResult ar = c.BeginConnect(address, port, null, null);
                if (!ar.AsyncWaitHandle.WaitOne(3500))
                {
                    LastError = "连接超时：请确认主机 IP、端口以及防火墙设置。";
                    try { c.Close(); } catch { }
                    return false;
                }
                c.EndConnect(ar);
                serverConn = c;
                var stream = c.GetStream();
                serverReader = new StreamReader(stream, new UTF8Encoding(false));
                serverWriter = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };
            }
            catch (Exception e)
            {
                LastError = "无法连接主机：" + e.Message;
                if (c != null) { try { c.Close(); } catch { } }
                return false;
            }

            IsHost = false;
            Running = true;
            LocalId = -1;
            Port = port;
            stopping = false;
            clientReadThread = new Thread(ClientReadLoop) { IsBackground = true, Name = "SE_ClientRead" };
            clientReadThread.Start();
            return true;
        }

        private void AcceptLoop()
        {
            while (!stopping)
            {
                TcpClient c;
                try
                {
                    c = listener.AcceptTcpClient();
                }
                catch
                {
                    break;
                }

                try
                {
                    c.NoDelay = true;
                    ClientLink link = new ClientLink();
                    link.client = c;
                    var stream = c.GetStream();
                    link.reader = new StreamReader(stream, new UTF8Encoding(false));
                    link.writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };
                    lock (clientsLock)
                    {
                        link.id = nextId++;
                        clients[link.id] = link;
                    }
                    link.thread = new Thread(() => HostReadLoop(link)) { IsBackground = true, Name = "SE_Client_" + link.id };
                    link.thread.Start();
                    inbox.Enqueue(new RawMsg { senderId = link.id, json = "{\"type\":\"__connected\",\"senderId\":" + link.id + "}" });
                }
                catch
                {
                    try { c.Close(); } catch { }
                }
            }
        }

        private void HostReadLoop(ClientLink link)
        {
            try
            {
                string line;
                while (!stopping && (line = link.reader.ReadLine()) != null)
                {
                    if (line.Length > 0) inbox.Enqueue(new RawMsg { senderId = link.id, json = line });
                }
            }
            catch
            {
                // 连接中断，按断开处理。
            }

            bool removed = false;
            lock (clientsLock)
            {
                ClientLink existing;
                if (clients.TryGetValue(link.id, out existing) && existing == link)
                {
                    clients.Remove(link.id);
                    removed = true;
                }
            }
            try { link.client.Close(); } catch { }
            if (removed || !stopping)
            {
                inbox.Enqueue(new RawMsg { senderId = link.id, json = "{\"type\":\"__disconnected\",\"senderId\":" + link.id + "}" });
            }
        }

        private void ClientReadLoop()
        {
            try
            {
                string line;
                while (!stopping && serverReader != null && (line = serverReader.ReadLine()) != null)
                {
                    if (line.Length > 0) inbox.Enqueue(new RawMsg { senderId = 0, json = line });
                }
            }
            catch
            {
                // 主机断开或网络错误。
            }
            if (!stopping)
            {
                inbox.Enqueue(new RawMsg { senderId = 0, json = "{\"type\":\"__disconnected\",\"senderId\":-1}" });
            }
        }

        /// <summary>每帧由 GameManager 调用：在主线程解析并派发所有收到的消息。</summary>
        public void Pump()
        {
            RawMsg raw;
            while (inbox.TryDequeue(out raw))
            {
                NetMessage msg = null;
                try { msg = JsonUtility.FromJson<NetMessage>(raw.json); } catch { }
                if (msg == null || string.IsNullOrEmpty(msg.type)) continue;
                // 主机收到的消息以真实连接 ID 为准，客户端上报的 senderId 不可信；
                // 客户端收到的消息保留主机在消息体内转发的原始发送者 ID。
                if (IsHost || msg.type == "__connected" || msg.type == "__disconnected")
                {
                    msg.senderId = raw.senderId;
                }
                if (MessageReceived != null)
                {
                    try { MessageReceived(msg); }
                    catch (Exception e) { Debug.LogWarning("[SchoolEscape] Net handler error: " + e); }
                }
            }
        }

        /// <summary>客户端发给主机。</summary>
        public void SendToHost(NetMessage msg)
        {
            if (IsHost || !Running || serverWriter == null) return;
            try
            {
                string json = JsonUtility.ToJson(msg);
                lock (serverWriteLock) { serverWriter.WriteLine(json); }
            }
            catch (Exception e)
            {
                LastError = e.Message;
            }
        }

        public void SendTo(int id, NetMessage msg)
        {
            if (!IsHost) return;
            string json = JsonUtility.ToJson(msg);
            ClientLink link = null;
            lock (clientsLock) { clients.TryGetValue(id, out link); }
            if (link != null) WriteLink(link, json);
        }

        public void Broadcast(NetMessage msg, int exceptId = -1)
        {
            if (!IsHost) return;
            string json = JsonUtility.ToJson(msg);
            List<ClientLink> copy = new List<ClientLink>();
            lock (clientsLock)
            {
                foreach (var kv in clients) if (kv.Key != exceptId) copy.Add(kv.Value);
            }
            foreach (var link in copy) WriteLink(link, json);
        }

        private void WriteLink(ClientLink link, string json)
        {
            try
            {
                lock (link.writeLock)
                {
                    if (link.writer != null) link.writer.WriteLine(json);
                }
            }
            catch
            {
                // 写入失败由读取线程负责断开与清理。
            }
        }

        public void Kick(int id)
        {
            if (!IsHost) return;
            ClientLink link = null;
            lock (clientsLock)
            {
                if (clients.TryGetValue(id, out link)) clients.Remove(id);
            }
            if (link != null)
            {
                try { link.client.Close(); } catch { }
            }
        }

        public void Stop()
        {
            stopping = true;
            Running = false;
            try { if (listener != null) listener.Stop(); } catch { }
            listener = null;
            try { if (serverConn != null) serverConn.Close(); } catch { }
            serverConn = null;
            serverReader = null;
            serverWriter = null;
            lock (clientsLock)
            {
                foreach (var kv in clients) { try { kv.Value.client.Close(); } catch { } }
                clients.Clear();
            }
            RawMsg trash;
            while (inbox.TryDequeue(out trash)) { }
            IsHost = false;
            LocalId = -1;
        }

        /// <summary>
        /// 按“真实局域网优先”的顺序返回本机 IPv4 地址：先返回带默认网关的物理网卡地址，
        /// 再返回其他物理网卡，最后才列出虚拟机 / 容器 / VPN 等虚拟网卡，避免房主把虚拟网卡 IP 报给同学。
        /// </summary>
        public static List<string> GetLocalAddresses()
        {
            var primary = new List<string>();
            var secondary = new List<string>();
            var virtuals = new List<string>();
            try
            {
                NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
                for (int i = 0; i < nics.Length; i++)
                {
                    NetworkInterface ni = nics[i];
                    if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                    if (ni.OperationalStatus != OperationalStatus.Up) continue;
                    string desc = ((ni.Name ?? "") + " " + (ni.Description ?? "")).ToLowerInvariant();
                    bool virt = desc.Contains("virtual") || desc.Contains("vmware") || desc.Contains("vbox")
                        || desc.Contains("hyper-v") || desc.Contains("vethernet") || desc.Contains("wsl")
                        || desc.Contains("docker") || desc.Contains("tap") || desc.Contains("tun")
                        || desc.Contains("zerotier") || desc.Contains("tailscale") || desc.Contains("wireguard")
                        || desc.Contains("vpn") || desc.Contains("clash") || desc.Contains("radmin")
                        || desc.Contains("npcap") || desc.Contains("bluetooth") || desc.Contains("loopback");
                    bool gateway = false;
                    try
                    {
                        foreach (GatewayIPAddressInformation gw in ni.GetIPProperties().GatewayAddresses)
                        {
                            if (gw.Address.AddressFamily == AddressFamily.InterNetwork && !gw.Address.Equals(IPAddress.Any)) { gateway = true; break; }
                        }
                    }
                    catch { }
                    try
                    {
                        foreach (UnicastIPAddressInformation ua in ni.GetIPProperties().UnicastAddresses)
                        {
                            if (ua.Address.AddressFamily != AddressFamily.InterNetwork) continue;
                            string s = ua.Address.ToString();
                            if (s.StartsWith("169.254.") || s.StartsWith("127.")) continue;
                            if (primary.Contains(s) || secondary.Contains(s) || virtuals.Contains(s)) continue;
                            if (virt) virtuals.Add(s);
                            else if (gateway) primary.Add(s);
                            else secondary.Add(s);
                        }
                    }
                    catch { }
                }
            }
            catch { }

            if (primary.Count + secondary.Count + virtuals.Count == 0)
            {
                try
                {
                    IPAddress[] addrs = Dns.GetHostEntry(Dns.GetHostName()).AddressList;
                    for (int i = 0; i < addrs.Length; i++)
                    {
                        if (addrs[i].AddressFamily != AddressFamily.InterNetwork) continue;
                        string s = addrs[i].ToString();
                        if (s.StartsWith("169.254.") || s.StartsWith("127.") || secondary.Contains(s)) continue;
                        secondary.Add(s);
                    }
                }
                catch { }
            }

            var result = new List<string>();
            result.AddRange(primary);
            result.AddRange(secondary);
            result.AddRange(virtuals);
            if (result.Count == 0) result.Add("127.0.0.1");
            return result;
        }
    }
}
