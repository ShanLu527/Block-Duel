using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameSetContorller : BaseController<GameSetContorller>
{
    public GameSetView GameSetView;
    int GoldNum = -1;
    int seed = -1;

    protected override void Awake()
    {
        base.Awake();
        GameSetView = GetComponent<GameSetView>();
        if (GameSetView == null)
        {
            Debug.LogError("GameSetView is null");
        }

        GameSetView.GoldInput.onEndEdit.AddListener(OnGoldEdit);
        GameSetView.SeedInput.onEndEdit.AddListener(OnSeedEdit);
    }

    public void OnGoldEdit(string newText)
    {
        if (int.TryParse(newText, out int GoldNum_Value))
        {
            GoldNum = GoldNum_Value;
        }
    }

    public void OnSeedEdit(string newText)
    {
        if (int.TryParse(newText, out int Seed_Value))
        {
            seed = Seed_Value;
        }
    }

    public void YepBtn()
    {
        ChangeUIMsg chanegMsg = new ChangeUIMsg(GoldNum, seed);
        GameNetMgr.Instance.HostServer.BroadCast(chanegMsg);
    }

    public void NextStep()
    {
        GameSetContorller.Instance.HideMe();
        PrepareController.ShowMe("UDPanel/PreparePanel");
    }
}
