using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BeginCotroller : BaseController<BeginCotroller>
{
    private BeginView beginView;

    protected override void Awake()
    {
        base.Awake();
        beginView = this.GetComponent<BeginView>();
        if(beginView == null)
        {
            Debug.LogError("BeginView组件未找到");
        }

        GameObject.Instantiate(Resources.Load("Net/NetworkBridge"));

        BagMgr.Instance.bagData_SO.ClearBagList();
    }

    public void StartBtn()
    {
        NetSetCotroller.ShowMe("UIPanel/NetSetPanel");
    }

    public void SettingsBtn()
    {
        Debug.Log("点击设置按钮");
        //隐藏此界面
        //跳转到设置界面
    }

    public void HelpBtn()
    {
        TipsController.ShowMe("UIPanel/TipsPanel");
        TipsController.Instance.TipsSet("本游戏为1v1公平竞技，双方根据开局房主设置的金币数量合理设置背包道具，活下来的人获胜");
    }

    public void QuitBtn()
    {
        Debug.Log("点击退出按钮");
        //退出游戏
        Application.Quit();
    }
}
