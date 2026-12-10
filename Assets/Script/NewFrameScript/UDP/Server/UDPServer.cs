
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using UnityEngine;
using UnityEngine.Rendering;

[SerializeField]
public class UDPServer
{
    private bool isStop = false;
    public bool isGameStart = false;

    private Socket socket;
    private Dictionary<string, Client> ConnectedClientDic = new Dictionary<string, Client>();

    public void StartServer(string ip, int port)
    {
        socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        IPEndPoint ipPoint = new IPEndPoint(IPAddress.Parse(ip), port);
        try
        {
            socket.Bind(ipPoint);
            ThreadPool.QueueUserWorkItem(ReciveMsg);
            ThreadPool.QueueUserWorkItem(ClientTimeCheck);
        }
        catch (Exception e)
        {
            Debug.Log("UDP开启报错" + e);
        }
    }

    public void ClientTimeCheck(object obj)
    {
        if (true) return;
        long nowTime = -1;
        while (true)
        {
            Thread.Sleep(30000);
            nowTime = DateTime.Now.Ticks / TimeSpan.TicksPerSecond;
            List<string> delList = new List<string>();
            foreach (Client client in ConnectedClientDic.Values)
            {
                // 当最后连接时间超过阈值时移除
                if (nowTime - client.lastConnectedTime >= 30)
                {
                    delList.Add(client.clientID);
                }
            }
            for (int i = 0; i < delList.Count; i++)
            {
                if(ConnectedClientDic.ContainsKey(delList[i]))
                {
                    ConnectedClientDic.Remove(delList[i]);
                }
            }
        }
    }

    public void ReciveMsg(object obj)
    {
        byte[] buffer = new byte[512];
        EndPoint reciveIP = new IPEndPoint(IPAddress.Any, 0);
        string reciveClientKey;
        IPAddress reciveIPAddres;
        int recivePort;

        while (!isStop)
        {
            int count = 0;
            try
            {
                count = socket.ReceiveFrom(buffer, ref reciveIP);
            }
            catch (ObjectDisposedException)
            {
                // socket 已被关闭，退出接收循环
                break;
            }
            catch (SocketException se)
            {
                // 常见原因：另一个线程关闭了 socket（WSACancelBlockingCall）
                Debug.Log("ReceiveFrom 异常: " + se.SocketErrorCode + " - " + se.Message);
                // 如果是主动停止，则退出循环；否则短暂等待并继续
                if (isStop) break;
                Thread.Sleep(50);
                continue;
            }
            catch (Exception ex)
            {
                Debug.Log("Unexpected receive error: " + ex);
                if (isStop) break;
                Thread.Sleep(50);
                continue;
            }
            Debug.Log("服务器收到的字节数：" + count);
            // 如果收到 0 字节，跳过
            if (count <= 0) continue;
            reciveIPAddres = ((IPEndPoint)reciveIP).Address;
            recivePort = ((IPEndPoint)reciveIP).Port;
            reciveClientKey = reciveIPAddres.ToString() + recivePort.ToString();
            Client client;
            lock (ConnectedClientDic)
            {
                if (!ConnectedClientDic.TryGetValue(reciveClientKey, out client))
                {
                    client = new Client(reciveIPAddres.ToString(), recivePort);
                    Debug.Log("当前客户端信息：" + reciveIPAddres.ToString() + recivePort);
                    ConnectedClientDic.Add(reciveClientKey, client);
                    ReadyDic.Add(reciveClientKey, false);
                    Debug.Log($"已记录发送信息的客户端：{client.clientID}");
                }
                else
                {
                    client = ConnectedClientDic[reciveClientKey];
                }
            }
            byte[] real = new byte[count];
            Debug.Log("客户端ID：" + client.clientID + "  " + real);
            Array.Copy(buffer, real, count);
            if(client == null)
            {
                client = ConnectedClientDic[reciveClientKey];
            }
            client.ReciveMsg(real);
            client.lastConnectedTime = DateTime.Now.Ticks / TimeSpan.TicksPerSecond;
        }
    }

    public void SendMsg(BaseMsg msg, IPEndPoint ipPoint)
    {
        try
        {
            socket.SendTo(msg.Writing(), ipPoint);
        }
        catch (SocketException s)
        {
            Debug.Log(s.SocketErrorCode + ": " + s.Message);
        }
        catch (Exception e)
        {
            Debug.Log(e.Message);
            throw;
        }
    }

    public void BroadCast(BaseMsg msg)
    {
        if(ConnectedClientDic.Count == 0)   return;
        foreach (var client in ConnectedClientDic.Values)
        {
            SendMsg(msg, client.clientEndPoint);
        }
    }

    public void Close()
    {
        if(socket != null)
        {
            isStop = true;
            try
            {
                socket.Shutdown(SocketShutdown.Both);
            }
            catch {}
            socket.Close();
        }
    }

    public int CheckConnected()
    {
        return ConnectedClientDic.Count;//一个Host自身，一个Client;
    }

    [SerializeField]
    public Dictionary<string, bool> ReadyDic = new Dictionary<string, bool>();
    public void CheckClientReady(string clientID)
    {
        if(ReadyDic.ContainsKey(clientID))
        {
            ReadyDic[clientID] = true;
        }
        bool isStartGame = true;
        foreach (var item in ReadyDic)
        {
            if(item.Value == false)
            {
                isStartGame = false;
            }
        }
        if(isStartGame)
        {
            ChangeMsg chanegSceneMsg = new ChangeMsg();
            BroadCast(chanegSceneMsg);
        }
        return;
    }
}
