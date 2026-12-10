using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PoolMgr
{
    private static readonly PoolMgr instance = new PoolMgr();
    public static PoolMgr Instance => instance;

    private Dictionary<string, List<GameObject>> poolDictionary = new Dictionary<string, List<GameObject>>();

    // 从池中获取对象
    public GameObject GetObjInPool(string Path, Vector3 pos, Quaternion rot)
    {
        if (poolDictionary.TryGetValue(Path, out List<GameObject> pool) && pool.Count > 0)//池中有对象，直接返回
        {
            GameObject obj = pool[0];
            obj.transform.position = pos;
            obj.transform.rotation = rot;
            pool.RemoveAt(0);
            obj.SetActive(true);
            SpawnNetworkObject(obj);//确保对象在网络中生成
            return obj;
        }
        else//池中没有对象，加载资源并生成
        {
            GameObject prefab = Resources.Load<GameObject>(Path);
            if (prefab == null)
            {
                Debug.LogError("无法加载对象");
                return null;
            }
            GameObject obj = GameObject.Instantiate(prefab);
            obj.transform.position = pos;
            obj.transform.rotation = rot;
            obj.name = Path;
            obj.SetActive(true);
            SpawnNetworkObject(obj);
            return obj;
        }
    }

    // 归还对象到池
    public void ReturnObjToPool(string Path, GameObject obj)
    {
        DespawnNetworkObject(obj);//确保对象在网络中移除
        obj.SetActive(false);
        if (poolDictionary.ContainsKey(Path))//如果池中已经有该类对象，直接添加
            poolDictionary[Path].Add(obj);
        else//如果池中没有该类对象，创建列表并添加
            poolDictionary[Path] = new List<GameObject> { obj };
    }

    private void SpawnNetworkObject(GameObject obj)
    {
        var netObj = obj.GetComponent<NetworkObject>();
        if (netObj != null && !netObj.IsSpawned)
        {
            if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer)
                netObj.Spawn();
        }
    }

    private void DespawnNetworkObject(GameObject obj)
    {
        var netObj = obj.GetComponent<NetworkObject>();
        if (netObj != null && netObj.IsSpawned)
        {
            if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer)
                netObj.Despawn(false);    // false 表示不销毁物体，仅从网络同步中移除
        }
    }
}