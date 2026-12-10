using System;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UDPClient : MonoBehaviour
{
    public double rttMs;

    #region 单例
    private static UDPClient instance;
    public static UDPClient Instance => instance;

    public string ClientID;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }
    #endregion

    #region 服务器信息
    private Socket socket;
    private volatile bool isClosed = true;
    private IPEndPoint serverIpPoint;
    private byte[] receiveBuffer = new byte[4096];
    #endregion

    #region 消息队列
    private ConcurrentQueue<BaseMsg> receiveQueue = new ConcurrentQueue<BaseMsg>();
    private ConcurrentQueue<BaseMsg> sendQueue = new ConcurrentQueue<BaseMsg>();
    #endregion

    public void SetClientID(string id)
    {
        ClientID = id;
    }

    public void ClientSocket(string ip, int port)
    {
        if (socket != null) return; // 已经初始化过
        try
        {
            serverIpPoint = new IPEndPoint(IPAddress.Parse(ip), port);
            IPEndPoint clientIpPoint = new IPEndPoint(IPAddress.Any, 0);

            socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            socket.Bind(clientIpPoint);
            SetClientID(clientIpPoint.Address.ToString() + " " + port);

            isClosed = false;
            ThreadPool.QueueUserWorkItem(ReciveMsg);
            ThreadPool.QueueUserWorkItem(SendMsg);
        }
        catch (System.Exception e)
        {
            Debug.LogException(e);
            Close();
        }
    }

    public void ReciveMsg(object obj)
    {
        EndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
        while (!isClosed)
        {
            try
            {
                if (socket == null) break;

                int received = 0;
                try
                {
                    // 阻塞接收或立即返回视 socket 状态（保留原逻辑），这里用 ReceiveFrom
                    if (socket.Available <= 0)
                    {
                        Thread.Sleep(1);
                        continue;
                    }
                    received = socket.ReceiveFrom(receiveBuffer, ref remoteEP);
                }
                catch (SocketException se)
                {
                    Debug.LogWarning($"Socket 接收异常 {se.SocketErrorCode} {se.Message}");
                    Thread.Sleep(10);
                    continue;
                }

                if (received <= 0) continue;

                var remoteIPEnd = remoteEP as IPEndPoint;
                if (remoteIPEnd == null) continue;

                // 校验来源（如果已设定 serverIpPoint）
                // 放宽校验：只比较服务器 IP（端口在不同网络环境下可能不一致）
                if (serverIpPoint != null &&
                    !remoteIPEnd.Address.Equals(serverIpPoint.Address))
                {
                    // 不一致时记录日志，便于排查真实来源
                    Debug.LogWarning($"丢弃来自未知地址的数据包，来自 {remoteIPEnd.Address}:{remoteIPEnd.Port}，期望服务器 IP {serverIpPoint.Address}:{serverIpPoint.Port}");
                    continue;
                }

                // 将有效字节复制到 real，避免旧数据污染
                byte[] real = new byte[received];
                System.Array.Copy(receiveBuffer, real, received);

                // 至少要有 MsgID（4 字节）
                if (real.Length < 4) continue;

                int msgId = System.BitConverter.ToInt32(real, 0);
                int payloadOffset = 4; // 只把前 4 字节作为 MsgID，剩余全部交给 Reading 解析

                BaseMsg msg = null;
                switch (msgId)
                {
                    case 1001:
                        msg = new PlayerMsg();
                        msg.Reading(real, payloadOffset);
                        break;
                    case 1002:
                        msg = new ChangeUIMsg();
                        msg.Reading(real, payloadOffset);
                        break;
                    case 1004:
                        msg = new ChangeMsg();
                        msg.Reading(real, payloadOffset);
                        break;
                    case 1005:
                        Debug.Log("当前客户端信息：" + ClientID + "消息：" + msg + "大成功，也许。。");
                        msg = new InputMsg();
                        msg.Reading(real, payloadOffset);
                        break;
                    default:
                        Debug.Log("未知消息类型: " + msgId);
                        break;
                }

                if (msg != null)
                {
                    receiveQueue.Enqueue(msg);
                }
            }
            catch (SocketException se)
            {
                Debug.LogWarning($"Socket错误 {se.SocketErrorCode} {se.Message}");
                Thread.Sleep(10);
            }
            catch (System.Exception e)
            {
                Debug.LogException(e);
            }
        }
    }

    public void SendMsg(object obj)
    {
        while (!isClosed)
        {
            try
            {
                if (socket == null) break;

                if (sendQueue.TryDequeue(out BaseMsg msg))
                {
                    var data = msg.Writing();
                    if (data != null && serverIpPoint != null)
                    {
                        socket.SendTo(data, serverIpPoint);
                    }
                }
                else
                {
                    Thread.Sleep(1);
                }
            }
            catch (SocketException se)
            {
                Debug.LogWarning($"发送消息出错：{se.SocketErrorCode} {se.Message}");
                Thread.Sleep(5);
            }
            catch (System.Exception e)
            {
                Debug.LogException(e);
            }
        }
    }

    public void Send(BaseMsg baseMsg)
    {
        if (baseMsg == null) return;
        Debug.Log(2);
        sendQueue.Enqueue(baseMsg);
    }

    public void Close()
    {
        if (socket != null)
        {
            isClosed = true;
            try
            {
                Send(new QuitMsg());
            }
            catch { }

            try
            {
                socket.Shutdown(SocketShutdown.Both);
            }
            catch { }
            try
            {
                socket.Close();
            }
            catch { }
            socket = null;
        }
    }

    void OnApplicationQuit()
    {
        Close();
    }

    void Update()
    {
        while (receiveQueue.TryDequeue(out BaseMsg baseMsg))
        {
            Debug.Log(3);
            switch (baseMsg.GetMsgID())
            {
                case 1001:
                    break;
                case 1002:
                    ChangeUIMsg changeMsg = baseMsg as ChangeUIMsg;
                    if (NetRoleMgr.Instance.MyNetRole == NetRoleMgr.NetRoleType.Host)
                    {
                        GameSetContorller.Instance.HideMe();
                    }
                    else if(NetRoleMgr.Instance.MyNetRole == NetRoleMgr.NetRoleType.Client)
                    {
                        ClientController.Instance.HideMe();
                    }
                    PlayerModel.Instance.ChangeGoldValue(changeMsg.GoldNum);
                    PlayerModel.Instance.ChangeSeedValue(changeMsg.seed);
                    PrepareController.ShowMe("UIPanel/PreParePanel");
                    break;
                case 1003:
                    break;
                case 1004:
                    SceneManager.LoadScene("GameScene");
                    break;
                case 1005:
                    InputMsg data = baseMsg as InputMsg;
                    long nowTicks = DateTime.UtcNow.Ticks;
                    long rttTicks = nowTicks - data.sendTimeTicks;
                    rttMs = rttTicks / (double)TimeSpan.TicksPerMillisecond;
                    
                    BattleMgr.Instance.inputBufferList.Add(data.inputData);
                    break;
                default:
                    Debug.Log("未知消息！");
                    break;
            }
        }
    }
}