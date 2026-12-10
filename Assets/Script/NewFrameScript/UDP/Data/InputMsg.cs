using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputMsg : BaseMsg
{
    public int MsgID;
    public InputData inputData;
    public long sendTimeTicks;

    public InputMsg(int frameNum = -1, int playerID = -1, int keys = -1)
    {
        MsgID = GetMsgID();
        inputData = new InputData(frameNum, playerID, keys);
    }

    public InputMsg(InputData inputData)
    {
        MsgID = GetMsgID();
        this.inputData = inputData;
    }

    public override int GetByteSize()
    {
        return 4 + inputData.GetByteSize() + 8;
    }

    public override int Reading(byte[] buffer, int indexBG)
    {
        int index = indexBG;
        inputData = ReadData<InputData>(buffer, ref index);
        sendTimeTicks = ReadValue<long>(buffer, ref index);
        return index - indexBG;
    }

    public override byte[] Writing()
    {
        int index = 0;
        byte[] bytes = new byte[GetByteSize()];
        WriteValue<int>(bytes, MsgID, ref index);
        WriteData(bytes, inputData, ref index);
        WriteValue<long>(bytes, sendTimeTicks, ref index);
        return bytes;
    }

    public override int GetMsgID()
    {
        return 1005;
    }
}
