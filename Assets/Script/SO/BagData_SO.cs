using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Bag", menuName = "Inventory/Bag Data")]
public class BagData_SO : ScriptableObject
{
    public List<BagItem> bagList = new List<BagItem>();

    public BagItem GetBagItem(int index)//获取背包物品
    {
        if(index >= 0 && index < bagList.Count)
        {
            return bagList[index];
        }
        else
        {
            return null;
        }
    }

    public bool BagItemNumUpdate(int Num)//更新背包物品数量_用于GamePanel物品选择数量更新
    {
        int index = GamePanel.Instance.nowIndex;
        if (index >= 0 && index < bagList.Count)
        {
            bagList[index].itemAmount += Num;
            if (bagList[index].itemAmount <= 0)
            {
                bagList[index].itemAmount = 0;
            }
        }
        GamePanel.Instance.GridsNumUpdate();
        return true;
    }

    public bool BagItemUpdate(int index, ItemData_SO itemData, int itemAmount)//更新背包物品数据
    {
        if (index >= 0 && index < bagList.Count)
        {
            bagList[index].itemData = itemData;
            bagList[index].itemAmount += itemAmount;
        }
        return true;
    }

    public bool BagItemUpdate(int index, ItemData_SO itemData, int setAmount, bool TRUE)
    {
        if (index >= 0 && index < bagList.Count)
        {
            bagList[index].itemData = itemData;
            bagList[index].itemAmount = setAmount;
        }
        return true;
    }

    public void ClearBagList()
    {
        for (int i = 0; i < bagList.Count; i++)
        {
            BagItemUpdate(i, null, 0, true);
        }
    }

    public void ClearBagList(int index)
    {
        BagItemUpdate(index, null, 0, true);
    }
}

[System.Serializable]
public class BagItem
{
    public ItemData_SO itemData;
    public int itemAmount;
}
