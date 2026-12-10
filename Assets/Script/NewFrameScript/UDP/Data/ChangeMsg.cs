public class ChangeMsg : BaseMsg
{
    public int MsgID;

    public ChangeMsg()
    {
        MsgID = GetMsgID();
    }

    public override byte[] Writing()
    {
        int index = 0;
        byte[] bytes = new byte[GetByteSize()];
        WriteValue<int>(bytes, MsgID, ref index);
        return bytes;
    }

    public override int Reading(byte[] buffer, int indexBG)
    {
        // 接收端由 UDPClient 已解析并跳过 MsgID（indexBG == 4）
        int index = indexBG;
        return index - indexBG;
    }

    public override int GetByteSize()
    {
        // 包含 MsgID + GoldNum + seed
        return 4;
    }

    public override int GetMsgID()
    {
        return 1004;
    }
}
