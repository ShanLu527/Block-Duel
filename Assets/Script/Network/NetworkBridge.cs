//using System.Collections;
//using System.Collections.Generic;
//using System.Linq;
//using Unity.Netcode;
//using UnityEngine;
//using UnityEngine.SceneManagement;

//public class NetworkBridge : NetworkBehaviour
//{
//    public static NetworkBridge Instance { get; private set; }

//    public NetworkVariable<int> mapSeed = new NetworkVariable<int>(0);

//    private void Awake()
//    {
//        if (Instance == null)
//        {
//            Instance = this;
//        }
//        else
//        {
//            Destroy(gameObject);
//        }
//    }

//    public override void OnNetworkSpawn()
//    {
//        base.OnNetworkSpawn();
//        DontDestroyOnLoad(gameObject);
//    }

//    public void MapSeedSet(int seed)
//    {
//        if (IsServer)
//        {
//            if (seed <= 0)
//            {
//                seed = Random.Range(0, 100000);
//            }
//            mapSeed.Value = seed;
//        }
//    }

//    public void SendInitGoldValueClientRpc(int goldValue)
//    {

//    }

//    public void ChangeToPreparePanelClientRpc()
//    {
//        if(GameSetContorller.Instance != null)
//            GameSetContorller.Instance.HideMe();
//        PrepareController.ShowMe("UIPanel/PreparePanel");
//    }

//    #region 网络
//    Dictionary<ulong, bool> readyPlayers = new Dictionary<ulong, bool>(2);
//    bool isLoadingScene = false;

//    [Rpc(SendTo.Server, RequireOwnership = false)]
//    public void PlayerReadyServerRpc(RpcParams rpcParams = default)
//    {
//        ulong clientID = rpcParams.Receive.SenderClientId;
//        readyPlayers[clientID] = true;
//        CheckAllPlayersReady();
//    }

//    private void CheckAllPlayersReady()
//    {
//        // 如果已经发起过加载，则不再重复执行
//        if (isLoadingScene) return;
//        // 获取所有已连接的客户端ID
//        var connectedClients = NetworkManager.Singleton.ConnectedClientsIds;
//        foreach (var clientId in connectedClients)
//        {
//            // 如果任一玩家未准备，则直接返回
//            if (!readyPlayers.ContainsKey(clientId) || !readyPlayers[clientId])
//                return;
//        }
//        // 所有玩家都已准备，开始加载游戏场景
//        isLoadingScene = true;
//        LoadGameScene("GameScene");
//    }

//    private void LoadGameScene(string panth)
//    {
//        var status = NetworkManager.Singleton.SceneManager.LoadScene(panth, LoadSceneMode.Single);
//        if (status != SceneEventProgressStatus.Started)
//        {
//            Debug.LogError($"场景加载失败: {status}");
//        }
//    }

//    private bool isGameEnded = false;  // 防止重复加载场景

//    [Rpc(SendTo.Server, RequireOwnership = false)]
//    public void EndGameServerRpc(RpcParams rpcParams = default)
//    {
//        if (isGameEnded) return;
//        isGameEnded = true;
//        LoadGameScene("EndScene");
//    }
//    #endregion

//    public void DestroyMe()
//    {
//        Destroy(this.gameObject);
//    }
//}