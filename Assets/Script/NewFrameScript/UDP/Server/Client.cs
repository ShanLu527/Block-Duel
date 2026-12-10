using System;
using System.Net;
using System.Threading;
using UnityEngine;

public class Client
{
    public IPEndPoint clientEndPoint;
    public string clientID;
    public long lastConnectedTime = -1;

    public Client(string ip, int port)
    {
        clientID = ip + port.ToString();
        IPEndPoint i = new IPEndPoint(IPAddress.Parse(ip), port);
        clientEndPoint = i;
    }

    public void ReciveMsg(byte[] bytes)
    {
        byte[] reciveMsg = new byte[512];
        bytes.CopyTo(reciveMsg, 0 );
        ThreadPool.QueueUserWorkItem(MsgHandle, reciveMsg);
    }

    public void MsgHandle(object reciveMsg)
    {
        try
        {
            byte[] handleBytes = reciveMsg as byte[];
            if (handleBytes == null || handleBytes.Length < 8) return;

            int nowIndex = 0;
            int MsgID = BitConverter.ToInt32(handleBytes, nowIndex);
            nowIndex += 4;

            switch (MsgID)
            {
                case 1001:
                    break;
                case 1002:
                    break;
                case 1003:
                    GameNetMgr.Instance.HostServer.CheckClientReady(clientID);
                    break;
                case 1005:
                    InputMsg inputMsg = new InputMsg(MsgID);
                    inputMsg.Reading(handleBytes, nowIndex);
                    GameNetMgr.Instance.HostServer.BroadCast(inputMsg);
                    break;
                default:
                    Debug.Log("未知消息类型: " + MsgID);
                    break;
            }
        }
        catch (Exception e)
        {
            Debug.Log("处理消息出错: " + e);
        }
    }
}
