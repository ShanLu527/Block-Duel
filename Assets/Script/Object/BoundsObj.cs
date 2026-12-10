using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoundsObj : MonoBehaviour
{
    private PlayerObj player;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        print("碰撞进入");
        player = collision.GetComponent<PlayerObj>();
        if(player != null)
        {
            print("玩家死亡函数进入");
            player.Dead();
        }
    }
}
