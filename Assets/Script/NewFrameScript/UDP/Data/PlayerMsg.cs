using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMsg : BaseMsg
{
    public int playerID;
    public PlayerInfo playerInfo;

    public override byte[] Writing()
    {
        int index = 0;
        byte[] bytes = new byte[GetByteSize()];
        WriteValue<int>(bytes, GetMsgID(), ref index);
        WriteValue<int>(bytes, playerID, ref index);
        WriteData(bytes, playerInfo, ref index);
        return bytes;
    }

    public override int Reading(byte[] buffer, int indexBG)
    {
        int index = indexBG;
        playerID =  ReadValue<int>(buffer, ref index);
        playerInfo = ReadData<PlayerInfo>(buffer, ref index);
        return index - indexBG;
    }
    
    public override int GetByteSize()
    {
        return 4 + 4 + playerInfo.GetByteSize();
    }

    public override int GetMsgID()
    {
        return 1001;
    }
}
