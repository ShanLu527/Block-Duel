using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameNetMgr : MonoBehaviour
{
    private static GameNetMgr instance;
    public static GameNetMgr Instance => instance;

    #region 服务器端变量
    string ip;
    int port;
    [SerializeField]
    public UDPServer HostServer;

    public bool isStart = false;
    #endregion

    public void Awake()
    {
        if(instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void  BeHost()
    {
        if (HostServer != null) return;
        NetRoleMgr.Instance.MyNetRole = NetRoleMgr.NetRoleType.Host;
        ip = "127.0.0.1";
        port = 8081;
        HostServer = new UDPServer();
        UDPClient.Instance.ClientSocket(ip, port);
        HostServer.StartServer(ip, port);
        ConnectedMsg connectedMsg = new ConnectedMsg();
        UDPClient.Instance.Send(connectedMsg);
    }

    public void BeClient(string ip_input, int port_input)
    {
        UDPClient.Instance.ClientSocket(ip_input, port_input);
        ConnectedMsg connectedMsg = new ConnectedMsg();
        UDPClient.Instance.Send(connectedMsg);
    }

    public void Update()
    {
        if (isStart) return;
        if(HostServer != null)
        {
            if (HostServer.CheckConnected() == 1)
            {
            }
            if(HostServer.CheckConnected() == 2)
            {
                isStart = true;
                HostContorller.Instance.NextStep();
            }
        }
    }

}
