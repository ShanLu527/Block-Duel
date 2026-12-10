using Newtonsoft.Json.Bson;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndCotroller : BaseController<EndCotroller>
{
    private EndView endView;

    protected override void Awake()
    {
        base.Awake();
        endView = GetComponent<EndView>();
        
    }

    public void UpdateUI(string WinnerName, float time)
    {
        endView.WinnerNameText.text = WinnerName;
        endView.TimerText.text = time.ToString();
    }

    public void ReturnBtn()
    {
        //场景跳转
        StopNet();
        SceneManager.LoadScene("StartScene");
    }

    public void EndBtn()
    {
        //结束游戏
        StopNet();
        Application.Quit();
    }

    private void StopNet()
    {
        if (NetworkManager.Singleton != null)
        {
            // 2. 调用 Shutdown 来停止所有网络连接（Host, Server, Client 通用）
            NetworkManager.Singleton.Shutdown();
            //NetworkBridge.Instance.DestroyMe();
            Debug.Log("[Disconnect] NetworkManager 已关闭。");
        }
    }
}
