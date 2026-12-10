using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PrepareView : MonoBehaviour
{
    public Text GoldNumText;//显示金币数量的文本组件

    public List<GameObject> BagGrids;//显示物品列表
    public List<Button> BagCrossBtnList;//背包叉按钮
    public List<GameObject> WareHouseGrids;//显示仓库物品列表

    public Text ItemTypeText;//显示物品类型的文本组件
    public Button RightBtn;//右箭头按钮
    public Button LeftBtn;//左箭头按钮
    public Button StartGameBtn;//开始游戏按钮
    public Text ReadyText;
    public Text IsReadyText;

    public Text DescriptionText;//显示物品描述的文本组件
}