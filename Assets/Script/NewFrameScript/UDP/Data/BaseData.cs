using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

public abstract class BaseData
{
    #region 获得所需字节数组小大
    /// <summary>
    /// 获取字节数组容器大小（子类重写）
    /// </summary>
    /// <returns></returns>
    public abstract int GetByteSize();
    #endregion

    #region 序列化
    /// <summary>
    /// 把成员类序列化为对应的字节数组
    /// </summary>
    /// <returns>返回序列化好的字节数组</returns>
    public abstract byte[] Writing();

    /// <summary>
    /// 数据类型的成员变量序列化方法
    /// </summary>
    /// <param name="buffer">存入的字节数组容器</param>
    /// <param name="value">序列化对象</param>
    /// <param name="index">当前容器索引位置</param>
    protected void WriteValue<T>(byte[] buffer, T value, ref int index)
    {
        if (value is byte bt)
        {
            buffer[index] = bt;
            index++;
            return;
        }

        if (value is string str)
        {
            byte[] strBytes = Encoding.UTF8.GetBytes(str);
            WriteValue<int>(buffer, strBytes.Length, ref index);
            strBytes.CopyTo(buffer, index);
            index += strBytes.Length;
            return;
        }

        byte[] newByte = value switch
        {
            int i => BitConverter.GetBytes(i),
            float f => BitConverter.GetBytes(f),
            double d => BitConverter.GetBytes(d),
            long l => BitConverter.GetBytes(l),
            short s => BitConverter.GetBytes(s),
            bool b => BitConverter.GetBytes(b),
            _ => throw new ArgumentException($"未实现序列化转换的类型: {typeof(T)}")
        };

        newByte.CopyTo(buffer, index);
        index += newByte.Length;
    }

    public void WriteData(byte[] buffer, BaseData data, ref int index)
    {
        data.Writing().CopyTo(buffer, index);
        index += data.GetByteSize();
    }
    #endregion

    #region 反序列化
    /// <summary>
    /// 把字节数组反序列化为成员类（子类重写）
    /// </summary>
    /// <param name="buffer">二进制序列化的字节数组</param>
    /// <returns>返回</returns>
    public abstract int Reading(byte[] buffer, int indexBG = 0);

    /// <summary>
    /// 把字节数组反序列化为数据类型的成员变量
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="buffer"></param>
    /// <param name="index"></param>
    /// <returns></returns>
    public T ReadValue<T>(byte[] buffer, ref int index)
    {
        Type type = typeof(T);
        if (type == typeof(int))
        {
            int value = BitConverter.ToInt32(buffer, index);
            index += sizeof(int);
            return (T)(object)value;
        }
        else if (type == typeof(float))
        {
            float value = BitConverter.ToSingle(buffer, index);
            index += sizeof(float);
            return (T)(object)value;
        }
        else if (type == typeof(double))
        {
            double value = BitConverter.ToDouble(buffer, index);
            index += sizeof(double);
            return (T)(object)value;
        }
        else if (type == typeof(long))
        {
            long value = BitConverter.ToInt64(buffer, index);
            index += sizeof(long);
            return (T)(object)value;
        }
        else if (type == typeof(short))
        {
            short value = BitConverter.ToInt16(buffer, index);
            index += sizeof(short);
            return (T)(object)value;
        }
        else if (type == typeof(bool))
        {
            bool value = BitConverter.ToBoolean(buffer, index);
            index += sizeof(bool);
            return (T)(object)value;
        }
        else if (type == typeof(byte))
        {
            return (T)(object)buffer[index++];
        }
        else if (type == typeof(string))
        {
            int length = ReadValue<int>(buffer, ref index);
            string value = Encoding.UTF8.GetString(buffer, index, length);
            index += length;
            return (T)(object)value;
        }
        else
        {
            throw new ArgumentException($"未实现反序列化转换的类型: {typeof(T)}");
        }
    }

    public T ReadData<T>(byte[] buffer, ref int index) where T : BaseData, new()
    {
        T value = new T();
        int read = value.Reading(buffer, index);
        index += read;
        return value;
    }
    #endregion
}