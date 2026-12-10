using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuitMsg : BaseMsg
{
    public override byte[] Writing()
    {
        int nowindex = 0;
        byte[] bytes = new byte[512];
        WriteValue<int>(bytes, GetMsgID(), ref nowindex);
        return bytes;           
    }

    public override int Reading(byte[] buffer, int indexBG)
    {
        return 0;
    }

    public override int GetByteSize()
    {
        return 4 + 4;
    }

    public override int GetMsgID()
    {
        return 1002;
    }
}
