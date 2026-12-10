using DG.Tweening;
using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public enum E_ITEM_TYPE
{
        Weapon,//武器（可持有）
        Block,//方块（可放置）
        prop,//道具（一次性）
        tile,//地形（不可持有）
}

public class PrepareController : BaseController<PrepareController>
{
    public int nowGoldNum;

    public PrepareView prepareView;
    public E_ITEM_TYPE nowItemType;

    protected override void Awake()
    {
        base.Awake();
        prepareView = GetComponent<PrepareView>();
        if(prepareView == null)
        {
            Debug.LogError("PrepareView component not found on PrepareController GameObject.");
        }

        PlayerModel.Instance.AddUpdateListener(InitGoldUI);
        nowItemType = E_ITEM_TYPE.Weapon;
        InitGoldUI(PlayerModel.Instance);
        UpdateWareHouseUI();
        nowGoldNum = PlayerModel.Instance.GoldNum;
    }

    private void InitGoldUI(PlayerModel playerModel)//更新金币UI显示
    {
        prepareView.GoldNumText.text = playerModel.GoldNum.ToString();
    }

    private int lastGoldNum = 0;
    Tweener countTween;
    Tween scaleTween;

    public void UpdateGoldUI()//更新金币UI显示
    {
        if (prepareView.GoldNumText.text == null) return;
        prepareView.GoldNumText.text = nowGoldNum.ToString();

        if(lastGoldNum == nowGoldNum) return;
        countTween?.Kill();
        countTween = DOTween.To(() => lastGoldNum, x => lastGoldNum = x, nowGoldNum, 0.5f)
            .OnUpdate(() =>
            {
                prepareView.GoldNumText.text = lastGoldNum.ToString();
            }).SetEase(Ease.OutQuad);

        scaleTween?.Kill();
        scaleTween = prepareView.GoldNumText.transform.DOPunchScale(
            Vector3.one * 0.3f,  // 冲击方向与强度
            0.3f,             // 持续时间
            vibrato: 5,                // 振动次数（越小越干脆）
            elasticity: 1f             // 弹性系数（1 = 标准弹性）
        );
    }

    private void UpdateWareHouseUI()//根据当前物品类型更新仓库UI显示
    {
        switch (nowItemType)
        {
            case E_ITEM_TYPE.Weapon:
                UpdateWareHouseList(prepareView.WareHouseGrids, BagMgr.Instance.WareHouseForWeapen);
                break;
            case E_ITEM_TYPE.Block:
                UpdateWareHouseList(prepareView.WareHouseGrids, BagMgr.Instance.WareHouseForBlock);
                break;
            case E_ITEM_TYPE.prop:
                UpdateWareHouseList(prepareView.WareHouseGrids, BagMgr.Instance.WareHouseFrProps);
                break;
        }
        UpdateItemTypeText();
    }

    private void UpdateWareHouseList(List<GameObject> ObjList, BagData_SO bagData)//根据仓库数据更新仓库UI显示
    {
        for(int i = 0; i < ObjList.Count && i < bagData.bagList.Count; i++)
        {
            GameObject nowSlot = ObjList[i];
            Transform Item = nowSlot.transform.GetChild(0);
            ItemOnDrag itemOnDrag = Item.GetComponent<ItemOnDrag>();
            itemOnDrag.itemData = bagData.GetBagItem(i).itemData;
            Transform Num = Item.GetChild(0);
            if (bagData.GetBagItem(i).itemData == null)
            {
                Item.gameObject.SetActive(false);
            }
            else
            {
                Item.gameObject.SetActive(true);
                Image Icon = Item.GetComponent<Image>();
                if(Icon != null)
                {
                    Icon.sprite = bagData.GetBagItem(i).itemData.itemIcon;
                }
                else
                {
                    Debug.Log("第" + i + "个Item找不到Image组件");
                }
                Text NumText = Num.GetComponent<Text>();
                if(NumText != null)
                {
                    NumText.text = bagData.GetBagItem(i).itemData.NeedGoldNum.ToString();
                }
                else
                {
                    Debug.Log("第" + i + "个Item找不到NumText组件");
                }
            }
        }
    }

    public void ChangeNowItemType_Left()//切换当前物品类型（左）
    {
        int next = (int)nowItemType + 1;
        if (next >(int)E_ITEM_TYPE.prop)
        {
            next = 0;
        }
        nowItemType = (E_ITEM_TYPE)next;
        UpdateWareHouseUI();
    }

    public void ChangeNowItemType_Right()//切换当前物品类型（右）
    {
        int next = (int)nowItemType - 1;
        if (next < (int)E_ITEM_TYPE.Weapon)
        {
            next = (int)E_ITEM_TYPE.prop;
        }
        nowItemType = (E_ITEM_TYPE)next;
        UpdateWareHouseUI();
    }

    public void UpdateItemTypeText()//根据当前物品类型更新UI显示
    {
        string text = "";
        switch (nowItemType)
        {
            case E_ITEM_TYPE.Weapon:
                text = "武器";
                break;
            case E_ITEM_TYPE.Block:
                text = "方块";
                break;
            case E_ITEM_TYPE.prop:
                text = "道具";
                break;
            default:
                break;
        }
        prepareView.ItemTypeText.text = text;
    }

    public void UpdateBagList(int index, ItemData_SO data)//根据拖动的物品数据更新背包UI显示
    {
        GameObject ImageObj = prepareView.BagGrids[index].transform.GetChild(0).gameObject;
        Text NumText = ImageObj.transform.GetChild(0).gameObject.GetComponent<Text>();
        if (data == null)
        {
            ImageObj.SetActive(false);
            return;
        }
        ImageObj.SetActive(true);
        Image itemIcon = ImageObj.GetComponent<Image>();
        if (itemIcon != null)
        {
            itemIcon.sprite = data.itemIcon;
            NumText.text = BagMgr.Instance.bagData_SO.GetBagItem(index).itemAmount.ToString();
        }
    }

    public bool ChangeNowGoldNum(int ChangeValue)
    {
        nowGoldNum += ChangeValue;
        if(nowGoldNum < 0)
        {
            nowGoldNum -= ChangeValue;
            return false;
        }
        else
        {
            UpdateGoldUI();
            return true;
        }
    }

    public void CrossBtn0()
    {
        WorkFunc_Cross(0);
    }
    public void CrossBtn1()
    {
        WorkFunc_Cross(1);
    }
    public void CrossBtn2()
    {
        WorkFunc_Cross(2);
    }
    public void CrossBtn3()
    {
        WorkFunc_Cross(3);
    }

    private void WorkFunc_Cross(int index)
    {
        int addGoldNum;
        //将当前背包这一栏位的物品的总价值补充到现在金币中
        if (index == 0)
        {
            addGoldNum = BagMgr.Instance.bagData_SO.GetBagItem(index).itemData.NeedGoldNum;
        }
        else
        {
            addGoldNum = BagMgr.Instance.bagData_SO.GetBagItem(index).itemAmount / 
                BagMgr.Instance.bagData_SO.GetBagItem(index).itemData.OneGroupNum *
                BagMgr.Instance.bagData_SO.GetBagItem(index).itemData.NeedGoldNum;
        }
        ChangeNowGoldNum(addGoldNum);
        //清空背包管理器中这一栏位
        BagMgr.Instance.bagData_SO.ClearBagList(index);
        //更新面板
        UpdateBagList(index, null);
    }

    public void CanvasSet(bool isOn)
    {
        for(int i = 0; i < 4; i++)
        {
            prepareView.BagGrids[i].transform.GetChild(0).GetComponent<CanvasGroup>().blocksRaycasts = isOn;
        }
    }

    public void OnReadyBtn()
    {
        IsReadyMsg isReadyMsg = new IsReadyMsg(true);
        UDPClient.Instance.Send(isReadyMsg);
        prepareView.StartGameBtn.interactable = false;
        prepareView.ReadyText.gameObject.SetActive(false);
        prepareView.IsReadyText.gameObject.SetActive(true);
    }
}
