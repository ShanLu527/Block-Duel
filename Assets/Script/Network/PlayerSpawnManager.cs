using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PlayerSpawnManager : MonoBehaviour
{
    public static PlayerSpawnManager Instance { get; private set; }
    public bool IsPlayerSpawned => currentPlayer != null;
    public Transform currentPlayer;
    // Start is called before the first frame update
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (currentPlayer != null)
            return;
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.LocalClient != null)
        {
            // 通过NetworkManager获取本地玩家的NetworkObject
            NetworkObject localPlayerNetworkObject = NetworkManager.Singleton.LocalClient.PlayerObject;
            if (localPlayerNetworkObject != null)
            {
                // 然后你就可以从这个NetworkObject获取它的Transform，或者其他你自定义的脚本组件
                currentPlayer = localPlayerNetworkObject.transform;
            }
        }
    }

    //private void OnClientConnected(ulong clientId)
    //{
    //    if (clientId == NetworkManager.Singleton.LocalClientId)
    //    {
    //        StartCoroutine(WaitForLocalPlayer());
    //    }
    //}

    //private System.Collections.IEnumerator WaitForLocalPlayer()
    //{
    //    // 等待最多3秒，每帧检测一次
    //    for (int i = 0; i < 300; i++)
    //    {
    //        var localPlayer = NetworkManager.Singleton.SpawnManager.GetLocalPlayerObject();
    //        if (localPlayer != null)
    //        {
    //            currentPlayer = localPlayer.transform;
    //            yield break;
    //        }
    //        yield return null;
    //    }
    //    Debug.LogWarning("等待本地玩家生成超时！");
    //}

    //// Update is called once per frame
    //void Update()
    //{

    //}
    private void Update()
    {
        // 确保NetworkManager存在并且本地客户端存在
        if (currentPlayer != null)
            return;
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.LocalClient != null)
        {
            // 通过NetworkManager获取本地玩家的NetworkObject
            NetworkObject localPlayerNetworkObject = NetworkManager.Singleton.LocalClient.PlayerObject;
            if (localPlayerNetworkObject != null)
            {
                // 然后你就可以从这个NetworkObject获取它的Transform，或者其他你自定义的脚本组件
                currentPlayer = localPlayerNetworkObject.transform;
            }
        }
    }
}
