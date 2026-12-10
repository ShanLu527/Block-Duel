using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using Unity.VisualScripting;
using UnityEditor.Timeline.Actions;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class InputMgr : MonoBehaviour
{
    private static InputMgr instance;
    public static InputMgr Instance => instance;

    public List<InputData> inputBufferList;

    public PlayerInput playerInput;
    public InputAction runAction;
    public InputAction attackAction;
    public InputAction gridAction;

    [Header("获取的输入方向")]
    public Vector2 moveDir;

    public void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        inputBufferList = new List<InputData>();
    }

    public void StartInput()
    {
        if (PlayerMgr.Instance.GetPlayer(NetRoleMgr.Instance.LocalPlayerId) != null)
        {
            PlayerObj player = PlayerMgr.Instance.GetPlayer(NetRoleMgr.Instance.LocalPlayerId);
            playerInput = this.GetComponent<PlayerInput>();
            runAction = playerInput.actions.FindAction("Run");
            runAction.started += GetRunStart;
            runAction.canceled += GetRunEnd;
            runAction.performed += GetRunPerformed;

            gridAction.started += GetGridStart;
            gridAction.canceled += GetGridEnd;
            gridAction.performed += GetGridPerformed;

            //attackAction.started += GetAttackStart;
            //attackAction.canceled += GetAttackEnd;
            ////attackAction.performed += GetAttackPerformed;
            if (attackAction != null)
            {
                attackAction.performed += GetAttackPerformed;
                attackAction.canceled += GetAttackEnd;
            }
        }
    }

    public void GetMoveInput(InputAction.CallbackContext context)
    {
        moveDir = context.ReadValue<Vector2>();
    }

    public bool isGrid;
    public bool isCharging;
    public bool isShoot;
    public bool isShooted;
    public bool isRun;
    private bool gridPressedEvent;
    private bool RunPressedEvent;

    //方块方法
    public void GetGridStart(InputAction.CallbackContext context)
    {
        isGrid = true;
    }

    public void GetGridEnd(InputAction.CallbackContext context)
    {
        isGrid = false;
    }

    public void GetGridPerformed(InputAction.CallbackContext context)
    {
        gridPressedEvent = true;
    }

    //奔跑方法
    public void GetRunStart(InputAction.CallbackContext context)
    {
        isRun = true;
    }

    public void GetRunEnd(InputAction.CallbackContext context)
    {
        isRun = false;
        RunPressedEvent = false;
    }

    public void GetRunPerformed(InputAction.CallbackContext context)
    {
        RunPressedEvent = true;
    }

    public void GetAttackPerformed(InputAction.CallbackContext context)
    {
        isCharging = true;
    }

    public void GetAttackEnd(InputAction.CallbackContext context)
    {
        isCharging = false;
        isShoot = true;
        Invoke("Func", 0.06f);
    }

    public void Func()
    {
        isShoot = false;
    }

    // 保留字段但不再复用作为每帧的数据载体（避免引用覆盖问题）
    InputData nowData = new InputData();
    public void Update()
    {
        if (inputBufferList.Count > 0)
        {
            InputMsg inputMsg = new InputMsg(inputBufferList[0]);
            inputMsg.sendTimeTicks = DateTime.UtcNow.Ticks;
            UDPClient.Instance.Send(inputMsg);
            inputBufferList.RemoveAt(0);
            //if (NetRoleMgr.Instance.MyNetRole == NetRoleMgr.NetRoleType.Host)
            //{
            //    // 房主原先通过 Update 转移，这里保留以兼容非逻辑路径（网络/回放等）
            //    //BattleMgr.Instance.inputBufferList.Add(inputBufferList[0]);
            //    InputMsg inputMsg = new InputMsg(inputBufferList[0]);
            //    UDPClient.Instance.Send(inputMsg);
            //    inputBufferList.RemoveAt(0);
            //}
            //else if (NetRoleMgr.Instance.MyNetRole == NetRoleMgr.NetRoleType.Client)
            //{
            //    //TODO 网络模块
            //    InputMsg inputMsg = new InputMsg(inputBufferList[0]);
            //    UDPClient.Instance.Send(inputMsg);
            //    inputBufferList.RemoveAt(0);
            //}
        }
    }

    public void LogicInputUpdate()
    {
        // 每帧创建新的 InputData 实例，避免复用导致的覆盖/丢失
        InputData frameData = new InputData();
        frameData.frameNum = LockStepLogic.frameNum;
        frameData.playerId = NetRoleMgr.Instance.LocalPlayerId;
        frameData.keys = 0;

        // 方向输入（保留原逻辑）
        if (moveDir.magnitude > 0.1f)
        {
            if (moveDir.y > 0.5f) frameData.keys |= KeyMask.KeyMask_Up;
            if (moveDir.y < -0.5f) frameData.keys |= KeyMask.KeyMask_Down;
            if (moveDir.x < -0.5f) frameData.keys |= KeyMask.KeyMask_Left;
            if (moveDir.x > 0.5f) frameData.keys |= KeyMask.KeyMask_Right;
        }

        // Grid 与移动无关：如果当前帧被按下或 performed 事件发生，设置 Grid 标志
        if (isGrid || gridPressedEvent) frameData.keys |= KeyMask.KeyMask_Grid;
        if (isCharging) frameData.keys |= KeyMask.KeyMask_Charge;
        if (isShoot)
        {
            frameData.keys |= KeyMask.KeyMask_Shoot;
            isCharging = false;
        }
        if(isRun || RunPressedEvent) frameData.keys |= KeyMask.KeyMask_Run;

        //// 直接在逻辑帧里把输入写入主逻辑的缓冲（Host 直接写入BattleMgr，Client本地缓存）
        //if (NetRoleMgr.Instance.MyNetRole == NetRoleMgr.NetRoleType.Host)
        //{
        //    BattleMgr.Instance.inputBufferList.Add(frameData);
        //}
        //else
        //{
        //    // 客户端仍放入本地缓冲以便网络发送
            inputBufferList.Add(frameData);
        //}

        // 消耗一次性 performed 事件，保证一次点击只发送一次
        gridPressedEvent = false;
    }

   public void OnEnable()
    {
        // 绑定移动输入（若 playerInput 已存在）
        if (playerInput != null)
        {
            playerInput.enabled = true;
            playerInput.actions["Move"].performed += GetMoveInput;
            //playerInput.actions["Move"].canceled += GetMoveInput;
        }
        if (attackAction != null)
            attackAction.Enable();
        if (gridAction != null)
            gridAction.Enable();
    }

    public void OnDisable()
    {
        if (playerInput != null)
            playerInput.enabled = false;
        if (attackAction != null)
            attackAction.Disable();
        if (gridAction != null)
            gridAction.Disable();
    }
}