using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConnectedMsg : BaseMsg
{

    public override byte[] Writing()
    {
        byte[] bytes = new byte[GetByteSize()];
        return bytes;
    }

    public override int Reading(byte[] buffer, int indexBG)
    {
        int index = indexBG;
        return index - indexBG;
    }

    public override int GetByteSize()
    {
        return 4;
    }

    public override int GetMsgID()
    {
        return 1001;
    }
}
