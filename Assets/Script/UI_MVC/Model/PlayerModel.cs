using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public class PlayerModel : BaseModel<PlayerModel>
{
    private BagData_SO bagData;

    public BagData_SO BagData
    {
        get
        {
            return bagData;
        }
    }

    private int goldNum;
    private int seedNum;

    public int GoldNum
    {
        get
        {
            return goldNum;
        }
    }

    public int seedNumm
    {
        get
        {
            return seedNum;
        }
    }

    public override void Init()
    {
        //using(FileStream fs = new FileStream(Application.persistentDataPath + "/PlayerData.BD", FileMode.OpenOrCreate, FileAccess.Read))
        //{
        //    BinaryFormatter bf = new BinaryFormatter();
        //    int data = (int)bf.Deserialize(fs);
        //    goldNum = data;
        //}
    }

    public override void SaveData()
    {
        //using (FileStream fs = new FileStream(Application.persistentDataPath + "/PlayerData.BD", FileMode.OpenOrCreate, FileAccess.Write))
        //{
        //    BinaryFormatter bf = new BinaryFormatter();
        //    bf.Serialize(fs, goldNum);
        //    fs.Flush();
        //    fs.Close();
        //}

        UpdateInfo();
    }

    public void ChangeGoldValue(int num)
    {
        goldNum = num;
        SaveData();
    }

    public void ChangeSeedValue(int num)
    {
        seedNum = num;
        SaveData();
    }
}
