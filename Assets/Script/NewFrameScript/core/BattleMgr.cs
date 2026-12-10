using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;

public class BattleMgr : MonoBehaviour
{
    private static BattleMgr instance;
    public static BattleMgr Instance => instance;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    private LockStepLogic lockStepLogic = null;
    public List<InputData> inputBufferList = new List<InputData>();
    public bool isBattleStarted = false;
    void Start()
    {
        Init();
    }

    public void Init()
    {
        lockStepLogic = new LockStepLogic();
        lockStepLogic.SetBattleLogic(this);
    }

    public void StartBattle()
    {
        if (isBattleStarted) return;
        isBattleStarted = true;
        // 根据角色分配本地 ID 并创建两个玩家
        if (NetRoleMgr.Instance.MyNetRole == NetRoleMgr.NetRoleType.Host)
        {
            NetRoleMgr.Instance.LocalPlayerId = 0;           // 房主自己 ID = 0
            NetRoleMgr.Instance.OtherPlayerId = 1;
            PlayerMgr.Instance.CreatePlayer(0);              // 房主的玩家
            PlayerMgr.Instance.CreatePlayer(1);              // 对手（客户端）的玩家

            PlayerCameraSetter.Instance.StartCameraSetter();
            InputMgr.Instance.StartInput();                  // 房主开始接收输入
        }
        else // Client
        {
            // ★ 实际应由房主分配，这里先固定为 1 方便测试 ★
            NetRoleMgr.Instance.LocalPlayerId = 1;          // 客户端自己 ID = 1
            NetRoleMgr.Instance.OtherPlayerId = 0;
            PlayerMgr.Instance.CreatePlayer(1);              // 客户端自己的玩家
            PlayerMgr.Instance.CreatePlayer(0);              // 对手（房主）的玩家

            PlayerCameraSetter.Instance.StartCameraSetter();
            InputMgr.Instance.StartInput(); // 客户端开始接收输入
        }

        //lockStepLogic.Init();

    }

    void Update()
    {
        lockStepLogic.CoreLogicUpdate();
    }

    public void frameLockLogic()
    {
        // 记录所有玩家上一帧位置
        PlayerMgr.Instance.RecordAllLastPos();
        InputMgr.Instance.LogicInputUpdate();
        // 遍历并执行已到达帧号的指令
        for (int i = inputBufferList.Count - 1; i >= 0; i--)
        {
            InputData cmd = inputBufferList[i];
            if (cmd.frameNum <= LockStepLogic.frameNum)
            {
                FixVector2 moveDir = releaseMask(cmd.playerId, cmd.keys);
                PlayerMgr.Instance.PlayerMoveFunc(cmd.playerId, moveDir);
                inputBufferList.RemoveAt(i);
            }
        }
    }

    public void updateRenderPosition(float inter)
    {
        PlayerMgr.Instance.updateRenderPosition(inter);
    }


    [Header("解析的鼠标坐标")]
    public Vector3 mousePos;
    public FixVector2 releaseMask(int playerID, int keys)
    {
        FixVector2 up = new FixVector2(Fix64.Zero, Fix64.One);
        FixVector2 down = new FixVector2(Fix64.Zero, -Fix64.One);
        FixVector2 left = new FixVector2(-Fix64.One, Fix64.Zero);
        FixVector2 right = new FixVector2(Fix64.One, Fix64.Zero);

        FixVector2 moveDir = FixVector2.Zero;
        if ((keys & KeyMask.KeyMask_Up) != 0) moveDir += up;
        //if ((keys & KeyMask.KeyMask_Down) != 0) moveDir += down;
        if ((keys & KeyMask.KeyMask_Left) != 0) moveDir += left;
        if ((keys & KeyMask.KeyMask_Right) != 0) moveDir += right;

        if (PlayerMgr.Instance.GetPlayer(playerID) != null)
        {
            if ((keys & KeyMask.KeyMask_Grid) != 0)
            {
                PlayerMgr.Instance.GetPlayer(playerID).DoGrid();
            }

            if ((keys & KeyMask.KeyMask_Run) != 0)
            {
                PlayerMgr.Instance.GetPlayer(playerID).DoRun(true);
            }
            else
            {
                PlayerMgr.Instance.GetPlayer(playerID).DoRun(false);
            }

            if ((keys & KeyMask.KeyMask_Charge) != 0)
            {
                PlayerMgr.Instance.GetPlayer(playerID).Charging(true);
            }
            else
            {
                PlayerMgr.Instance.GetPlayer(playerID).Charging(false);
            }

            if ((keys & KeyMask.KeyMask_Shoot) != 0)
            {
                PlayerMgr.Instance.GetPlayer(playerID).Shoot(true);
            }
            else
            {
                PlayerMgr.Instance.GetPlayer(playerID).Shoot(false);
            }
        }

        if (FixVector2.SqrMagnitude(moveDir) > Fix64.Zero)
        {
            moveDir = moveDir.GetNormalized(); // FixVector2 已有此方法
        }
        //Debug.Log($"releaseMask: keys={keys}, moveDir=({moveDir.x}, {moveDir.y})");
        return moveDir;
    }
}