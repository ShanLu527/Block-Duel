using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class InputData : BaseData
{
    public int frameNum;
    public int playerId;
    public int keys;//÷∏¡Ó—⁄¬Î

    public InputData()
    {

    }

    public InputData(int frameNum, int playerID, int keys)
    {
        this.frameNum = frameNum;
        this.playerId = playerID;
        this.keys = keys;
    }

    public override int GetByteSize()
    {
        int size = 0;
        size += sizeof(int);
        size += sizeof(int);
        size += sizeof(int);
        return size;
    }

    public override int Reading(byte[] buffer, int indexBG = 0)
    {
        int index = indexBG;
        frameNum = ReadValue<int>(buffer, ref index);
        playerId = ReadValue<int>(buffer, ref index);
        keys = ReadValue<int>(buffer, ref index);
        return index - indexBG;
    }

    public override byte[] Writing()
    {
        int index = 0;
        byte[] buffer = new byte[GetByteSize()];
        WriteValue<int>(buffer, frameNum, ref index);
        WriteValue<int>(buffer, playerId, ref index);
        WriteValue<int>(buffer, keys, ref index);
        return buffer;
    }
}

public static class KeyMask
{
    public const int KeyMask_Up = 1 << 0;
    public const int KeyMask_Down = 1 << 1;
    public const int KeyMask_Left = 1 << 2;
    public const int KeyMask_Right = 1 << 3;

    public const int KeyMask_Grid = 1 << 4;
    public const int KeyMask_Charge = 1 << 5;
    public const int KeyMask_Run = 1 << 6;
    public const int KeyMask_Shoot = 1 << 7;

}
