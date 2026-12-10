using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class NetSetCotroller : BaseController<NetSetCotroller>
{
    private NetSetView netSetView;

    protected override void Awake()
    {
        base.Awake();
        netSetView = this.GetComponent<NetSetView>();
        if (netSetView == null)
        {
            Debug.LogError("NetSetView×é¼þÎ´ÕÒµ½");
        }
    }

    public void HostBtn()
    {
        NetSetCotroller.Instance.HideMe();
        HostContorller.ShowMe("UIPanel/HostPanel");
        GameNetMgr.Instance.BeHost();
    }

    public void ClientBtn()
    {
        NetSetCotroller.Instance.HideMe();
        ClientController.ShowMe("UIPanel/ClientPanel");
        NetRoleMgr.Instance.MyNetRole = NetRoleMgr.NetRoleType.Client;
    }

    public void ReturnBtn()
    {
        NetSetCotroller.Instance.HideMe();
    }
}
