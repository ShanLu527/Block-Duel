using System.Collections;
using System.Collections.Generic;
using System.Data;
using UnityEngine;

public class NetRoleMgr : MonoBehaviour
{
    private static NetRoleMgr instance;

    public static NetRoleMgr Instance => instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public int LocalPlayerId;
    public int OtherPlayerId;

    public enum NetRoleType
    {
        None,
        Host,
        Client
    }

    public NetRoleType MyNetRole;

    public bool IsHost => MyNetRole == NetRoleType.Host;
    public bool IsClient => MyNetRole == NetRoleType.Client;

    void Start()
    {
        LocalPlayerId = -1;
        MyNetRole = NetRoleType.None;
    }

    public void SetAsHost()
    {
        MyNetRole = NetRoleType.Host;
    }

    public void SetAsClient()
    {
        MyNetRole = NetRoleType.Client;
    }
}
