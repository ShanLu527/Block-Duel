

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Unity.Netcode;
using UnityEditor.Timeline.Actions;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;

public class GridMgr : NetworkBehaviour
{
    private static GridMgr instance;

    public static GridMgr Instance => instance;

    protected virtual void Awake()
    {
        instance = this as GridMgr;
    }

    //public InputAction action;

    [Header("地图组件")]
    public Tilemap map;
    public Grid grid;

    public Dictionary<Vector2Int, bool> mapDic = new Dictionary<Vector2Int, bool>();

    public bool IsSolid(FixVector3 WorldPos)
    {
        Vector3Int cellPos = grid.WorldToCell(WorldPos.ToVector3());
        Vector2Int cellPos_2 = new Vector2Int(cellPos.x, cellPos.y);
        if (!mapDic.ContainsKey(cellPos_2)) return false;
        if (mapDic[cellPos_2])   return true;
        else    return false;
    }

    public bool IsSolid(FixVector2 WorldPos)
    {
        Vector3Int cellPos = grid.WorldToCell(WorldPos.ToVector2());
        Vector2Int cellPos_2 = new Vector2Int(cellPos.x, cellPos.y);
        if (!mapDic.ContainsKey(cellPos_2)) return false;
        if (mapDic[cellPos_2]) return true;
        else return false;
    }

    public bool IsSolid(int gridX, int gridY)
    {
        Vector2Int cellPos_2 = new Vector2Int(gridX, gridY);
        if (!mapDic.ContainsKey(cellPos_2)) return false;
        if (mapDic[cellPos_2]) return true;
        else return false;
    }

    public TileBase IsSolidAndGetGrid(int gridX, int gridY)
    {
        if (!IsSolid(gridX, gridY)) return null;
        return  GetGrid(gridX, gridY);
    }

    private void Update()
    {

    }

    public TileBase GetGrid(int gridX, int gridY)
    {
        return map.GetTile(new Vector3Int(gridX, gridY, 0));
    }    

    public TileBase GetGrid(Vector3Int CellPos)
    {
        return map.GetTile(CellPos);
    }

    public void SetMapTile(Vector3Int position, TileBase tile)
    {
        if(tile == null) return;
        Vector2Int trans = new Vector2Int(position.x, position.y);
        mapDic.Add(trans, true);
        map.SetTile(position, tile);
    }

    public void ClearTile(Vector3Int position)
    {
        Vector2Int trans = new Vector2Int(position.x, position.y);
        if (!mapDic.ContainsKey(trans)) return;
        mapDic.Remove(trans);
        map.SetTile(position, null);
    }

    public void ClearMap()
    {
        foreach (Vector2Int pos in mapDic.Keys)
        {
            Vector3Int VI = new Vector3Int(pos.x, pos.y, 0);
            map.SetTile(VI, null);
        }
        mapDic.Clear();
    }

    #region 建造方块
    public void CreateGrid(Vector3 WorldPos, TileBase tile, int ItemID)
    {
        ItemData_SO data = BagMgr.Instance.SampleList_SO.GetBagItem(ItemID).itemData;
        BagMgr.Instance.bagData_SO.BagItemNumUpdate(-1);

        Vector3Int cellPos = grid.WorldToCell(WorldPos);
        cellPos.z = 0;
        SetMapTile(cellPos, tile);
    }

    public void CreateGrid(Vector3Int cellPos, TileBase tile, int ItemID)
    {
        ItemData_SO data = BagMgr.Instance.SampleList_SO.GetBagItem(ItemID).itemData;
        BagMgr.Instance.bagData_SO.BagItemNumUpdate(-1);

        SetMapTile(cellPos, tile);
    }
    #endregion

    #region 销毁方块
    public void DestroyGrid(Vector3 WorldPos)
    {
        BagMgr.Instance.bagData_SO.BagItemNumUpdate(+1);
        Vector3Int cellPos = grid.WorldToCell(WorldPos);
        cellPos.z = 0;
        ClearTile(cellPos);
    }

    public void DestroyGrid(Vector3Int cellPos)
    {
        BagMgr.Instance.bagData_SO.BagItemNumUpdate(+1);
        ClearTile(cellPos);
    }
    #endregion
}
