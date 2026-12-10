using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public abstract class BaseModel<T> where T : BaseModel<T>, new()
{
    private static T instance;

    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new T();
            }
            return instance;
        }
    }

    public abstract void Init();//初始化数据
    public abstract void SaveData();//保存数据

    private event UnityAction<T> UnpdateEvent;

    public void AddUpdateListener(UnityAction<T> listener)
    {
        UnpdateEvent += listener;
    }

    public void RemoveUpdateListener(UnityAction<T> listener)
    {
        UnpdateEvent -= listener;
    }

    protected void UpdateInfo()
    {
        UnpdateEvent?.Invoke((T)this);
    }
}
