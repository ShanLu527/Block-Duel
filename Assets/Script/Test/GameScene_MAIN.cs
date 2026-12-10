using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameScene_MAIN : MonoBehaviour
{
    public void Start()
    {
        //生成玩家
        BattleMgr.Instance.StartBattle();
        //帧同步核心逻辑对接
    }
}