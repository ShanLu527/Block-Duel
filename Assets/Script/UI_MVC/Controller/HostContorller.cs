using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class HostContorller : BaseController<HostContorller>
{
    private HostView hostView;

    override protected void Awake()
    {
        base.Awake();
        hostView = this.GetComponent<HostView>();
        if (hostView == null)
        {
            Debug.LogError("HostView组件未找到");
        }

        hostView.StartGameBtn.gameObject.SetActive(false);
    }

    private void Start()
    {
        GameNetMgr.Instance.BeHost();
    }

    public void NextStep()
    {
        //跳转金币配置界面
        HostContorller.Instance.HideMe();
        GameSetContorller.ShowMe("UIPanel/GameSetPanel",false);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
}
