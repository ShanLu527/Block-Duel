using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class PlayerInfo : BaseData
{
    public int playerId;
    public float Hp;
    public bool sex;
    public string name;
    public WorldPos pos;

    public override int GetByteSize()
    {
        int size = 0;
        size += sizeof(int); // playerId
        size += sizeof(float); // Hp
        size += sizeof(bool); // sex
        size += sizeof(int); // name length
        size += Encoding.UTF8.GetByteCount(name ?? string.Empty); // name
        size += (pos != null) ? pos.GetByteSize() : 0; // WorldPos size
        return size;
    }

    public override int Reading(byte[] buffer, int indexBG = 0)

    {
        int index = indexBG;
        playerId = ReadValue<int>(buffer, ref index);
        Hp = ReadValue<float>(buffer, ref index);
        sex = ReadValue<bool>(buffer, ref index);
        name = ReadValue<string>(buffer, ref index);
        pos = ReadData<WorldPos>(buffer, ref index);
        // 返回已读取的字节数
        return index - indexBG;
    }

    public override byte[] Writing()
    {
        int index = 0;
        byte[] buffer = new byte[GetByteSize()];
        WriteValue<int>(buffer, playerId, ref index);
        WriteValue<float>(buffer, Hp, ref index);
        WriteValue<bool>(buffer, sex, ref index);
        WriteValue<string>(buffer, name ?? string.Empty, ref index);
        if (pos == null) pos = new WorldPos();
        WriteData(buffer, pos, ref index);
        return buffer;
    }
}

public class WorldPos : BaseData
{
    public int x;
    public int y;
    public int z;

    public override int GetByteSize()
    {
        return sizeof(int) * 3;
    }

    public override int Reading(byte[] buffer, int indexBG = 0)
    {
        int index = indexBG;
        x = ReadValue<int>(buffer, ref index);
        y = ReadValue<int>(buffer, ref index);
        z = ReadValue<int>(buffer, ref index);
        return index - indexBG;
    }

    public override byte[] Writing()
    {
        byte[] buffer = new byte[GetByteSize()];
        int index = 0;
        WriteValue<int>(buffer, x, ref index);
        WriteValue<int>(buffer, y, ref index);
        WriteValue<int>(buffer, z, ref index);
        return buffer;
    }
}