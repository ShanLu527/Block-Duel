public class ChangeUIMsg : BaseMsg
{
    public int MsgID;
    public int GoldNum;
    public int seed;

    public ChangeUIMsg(int GoldNum = -1, int seed = -1)
    {
        MsgID = GetMsgID();
        this.GoldNum = GoldNum;
        this.seed = seed;
    }

    public override byte[] Writing()
    {
        int index = 0;
        byte[] bytes = new byte[GetByteSize()];
        WriteValue<int>(bytes, MsgID, ref index);
        WriteValue<int>(bytes, GoldNum, ref index);
        WriteValue<int>(bytes, seed, ref index);
        return bytes;
    }

    public override int Reading(byte[] buffer, int indexBG)
    {
        // 接收端由 UDPClient 已解析并跳过 MsgID（indexBG == 4）
        int index = indexBG;
        GoldNum = ReadValue<int>(buffer, ref index);
        seed = ReadValue<int>(buffer, ref index);
        return index - indexBG;
    }

    public override int GetByteSize()
    {
        // 包含 MsgID + GoldNum + seed
        return 4 + 4 + 4;
    }

    public override int GetMsgID()
    {
        return 1002;
    }
}