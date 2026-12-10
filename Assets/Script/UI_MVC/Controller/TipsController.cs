using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TipsController : BaseController<TipsController>
{
    public TipsView tipsView;

    protected override void Awake()
    {
        base.Awake();
        tipsView = this.GetComponent<TipsView>();
        if (tipsView != null)
        {
            Debug.Log("找不到组件");
        }
    }

    public void TipsSet(string text)
    {
        tipsView.TipsText.text = text;
    }

    public void YepBtnOrNopBtn()
    {
        TipsController.Instance.HideMe();
    }
}