using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class IsReadyMsg : BaseMsg
{
    public int MsgID;
    public bool isReady;

    public IsReadyMsg(bool isReady)
    {
        MsgID = GetMsgID();
        this.isReady = isReady;
    }

    public override byte[] Writing()
    {
        int index = 0;
        byte[] bytes = new byte[GetByteSize()];
        WriteValue<int>(bytes, MsgID, ref index);
        WriteValue<bool>(bytes, isReady, ref index);
        return bytes;
    }

    public override int Reading(byte[] buffer, int indexBG)
    {
        int index = indexBG;
        isReady = ReadValue<bool>(buffer, ref index);
        return index - indexBG;
    }

    public override int GetByteSize()
    {
        // MsgID + isReady
        return 4 + 1;
    }

    public override int GetMsgID()
    {
        return 1003;
    }
}
