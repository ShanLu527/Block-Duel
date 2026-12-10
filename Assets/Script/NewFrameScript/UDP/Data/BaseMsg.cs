using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseMsg : BaseData
{
    public override int GetByteSize()
    {
        throw new System.NotImplementedException();
    }

    public override int Reading(byte[] buffer, int indexBG)
    {
        throw new System.NotImplementedException();
    }

    public override byte[] Writing()
    {
        throw new System.NotImplementedException();
    }
    
    public virtual int GetMsgID()
    {
        return 0;
    }
}
