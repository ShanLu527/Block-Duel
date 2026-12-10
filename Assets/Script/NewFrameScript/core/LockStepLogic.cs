using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LockStepLogic
{
    float tillRawTimes = 0f;//真实时间

    float nextLogicTimes = 0f;//下一个逻辑帧时间

    float logicTimesLen = 0f;//逻辑帧间隔时间

    float interNum = 0f;//插值参数

    public static Fix64 lenNum;

    public static int frameNum = 0;//游戏帧号

    private BattleMgr battleLogic = null;

    public LockStepLogic()
    {
        Init();
    }

    public void Init()
    {
        lenNum = Fix64.FromRaw(273);
        tillRawTimes = 0f;
        nextLogicTimes = 0f;
        logicTimesLen = (float)lenNum;
        interNum = 0f;
    }

    public void CoreLogicUpdate()
    {
        float deltaTime = UnityEngine.Time.deltaTime;

        tillRawTimes += deltaTime;
        while(tillRawTimes >= nextLogicTimes)
        {
            Debug.Log($"帧循环进行中，帧号：{frameNum}");
            battleLogic.frameLockLogic();

            nextLogicTimes += logicTimesLen;//确定下一个逻辑帧时间

            frameNum++;//帧号加1
        }

        interNum = (tillRawTimes + logicTimesLen - nextLogicTimes)/logicTimesLen;

        //渲染层根据插值更新
        battleLogic.updateRenderPosition(interNum);
    }

    public void SetBattleLogic(BattleMgr battleLogic)
    {
        this.battleLogic = battleLogic;
    }
}
