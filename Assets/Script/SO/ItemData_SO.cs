using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

//public enum E_ETEM_TYPE
//{
//    Weapon,//武器（可持有）
//    Block,//方块（可放置）
//    prop,//道具（一次性）
//}

[CreateAssetMenu(fileName ="New Item", menuName = "Inventory/Item Data")]
public class ItemData_SO : ScriptableObject
{
    public int itemID;
    public string itemName;
    public int NeedGoldNum;

    public E_ITEM_TYPE itemType;

    public Sprite itemIcon;

    public bool isStackable;
    public int itemAmount;

    [TextArea]
    public string itemDescription = "";

    [Header("Block")]
    public Tile tileSource;
    public float CreateCD;
    public int OneGroupNum;

    [Header("Weapon")]
    public float CD;
}
