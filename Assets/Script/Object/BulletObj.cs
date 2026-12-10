using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Tilemaps;
using static UnityEditor.PlayerSettings;

public class BulletObj : NetworkBehaviour
{
    public float Att_MAX;
    public float Att_MIN;
    public bool isOn;

    public Rigidbody2D rb;
    public float bulletSpeed;
    public Transform AttackPos;//用于计算碰撞点的位置

    public ulong shooterId;

    public void OnEnable()
    {
        isOn = true;
        rb.AddForce(Vector2.up * bulletSpeed);
        rb = GetComponent<Rigidbody2D>();
        Invoke("DestroyBullet", 5f);
    }

    public void Start()
    {
        //rb.AddForce(Vector2.up * bulletSpeed);
    }

    public void Update()
    {
        Debug.Log(CheckCollision());
        switch (CheckCollision())
        {
            case -1:
                break;
            case 0:
                GridMgr.Instance.DestroyGrid(nowGridPos);
                DestroyBullet();
                break;
            case 1:
                PlayerMgr.Instance.GetPlayer(NetRoleMgr.Instance.OtherPlayerId).Wound(1);
                break;
        }
    }

    Vector3 nowGridPos = new Vector3();
    public int CheckCollision()
    {
        //判断是否撞到方块上
        int posIntX = Mathf.FloorToInt(AttackPos.position.x);
        int posIntY = Mathf.FloorToInt(AttackPos.position.y);
        nowGridPos.x = AttackPos.position.x;
        nowGridPos.y = AttackPos.position.y;
        nowGridPos.z = AttackPos.position.z;
        TileBase tileBase = GridMgr.Instance.IsSolidAndGetGrid(posIntX, posIntY);
        if (tileBase != null && tileBase == BagMgr.Instance.SampleList_SO.GetBagItem(6).itemData.tileSource)
        {
            return 0;
        }
        //判断是否撞到玩家上
        Vector2 PlayerPos = PlayerMgr.Instance.GetPlayer(NetRoleMgr.Instance.OtherPlayerId).Position.ToVector2();
        Vector2 CollisionSize = PlayerMgr.Instance.GetPlayer(NetRoleMgr.Instance.OtherPlayerId).ColliderSize_V;
        Fix64 halfX = CollisionSize.x / (Fix64)2;
        Fix64 halfY = CollisionSize.y / (Fix64)2;

        int minX = FloorToInt(PlayerPos.x - halfX);
        int maxX = FloorToInt(PlayerPos.x + halfX);
        int minY = FloorToInt(PlayerPos.y - halfY);
        int maxY = FloorToInt(PlayerPos.y + halfY);
        if ((minX <= posIntX && posIntX <= maxX) && (minY <= posIntY && posIntY <= maxY))
        {
            return 1;
        }
        return -1;
    }

    //public void CollisionEnter()
    //{

        //if (collision.gameObject.layer == 6)//6:Ground
        //{
        //    Vector2 hitPoint = collision.contacts[0].point;//获得碰撞点
        //    Vector2 hitNormal = collision.contacts[0].normal;//法线方向

        //    // 沿着法线方向向内偏移一小点，确保点在格子内部
        //    Vector2 adjustedPoint = hitPoint - hitNormal * 0.01f;

        //    // 删除调整后的点对应的格子
        //    GridMgr.Instance.DestroyGrid(adjustedPoint);
        //    PoolMgr.Instance.ReturnObjToPool("Items/Bullet", gameObject);
        //    //GetComponent<NetworkObject>().Despawn();
        //}
        //else if (collision.gameObject.layer == 8)//3:Player
        //{
        //    if (collision.gameObject.TryGetComponent<NetworkObject>(out var netObj))
        //    {
        //        if (netObj.OwnerClientId == this.shooterId)
        //        {
        //            return;
        //        }
        //        else
        //        {
        //            print("进入玩家碰撞检测");
        //            float Att_Num = Random.Range(Att_MIN, Att_MAX);
        //            PlayerObj WoundObj = collision.gameObject.GetComponent<PlayerObj>();
        //            WoundObj.Wound(Att_Num);
        //            print("玩家受到" + Att_Num + "点伤害，血量还剩" + PlayerObj.Instance.Hp);
        //            PoolMgr.Instance.ReturnObjToPool("Items/Bullet", gameObject);
        //        }
        //    }
        //}



    // Fix64 -> int 向下取整（基于 raw 值），与定点实现兼容
    private int FloorToInt(Fix64 v)
    {
        long raw = v.RawValue;
        long one = 1L << Fix64.FRACTIONAL_PLACES;
        if (raw >= 0) return (int)(raw / one);
        // 负数向下取整
        return (int)(-(((-raw) + one - 1) / one));
    }

    private void DestroyBullet()
    {
        if (!isOn) return;
        PoolMgr.Instance.ReturnObjToPool("Items/Bullet", gameObject);
        isOn = false;
    }
}