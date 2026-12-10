//using JetBrains.Annotations;
//using UnityEngine;
//using UnityEngine.UI;

//public class MAIN : MonoBehaviour
//{
//    public string serverIp = "127.0.0.1";
//    public int serverPort = 8081;

//    void Start()
//    {
//        // 确保 UDPNetMgr 存在并可用
//        UDPClient mgr = FindObjectOfType<UDPClient>();
//        if (mgr == null)
//        {
//            var obj = new GameObject("UDPNetMgr");
//            mgr = obj.AddComponent<UDPClient>();
//        }
//        // 立即启动客户端
//        UDPClient.Instance.ClientSocket(serverIp, serverPort);
//        Debug.Log("客户端开启");
//    }

//    public void Update()
//    {
//        if (Input.GetKeyDown(KeyCode.Space))
//        {
//            UDPClient.Instance.Close();
//            Debug.Log("客户端已关闭连接");
//        }
//        if (Input.GetKeyDown(KeyCode.A))
//        {
//            PlayerInfo pInfo = new PlayerInfo
//            {
//                playerId = 1,
//                Hp = 100.0f,
//                sex = true,
//                name = "客户端玩家信息发送",
//                pos = new WorldPos { x = 0, y = 0, z = 0 }
//            };
//            UDPClient.Instance.Send(new PlayerMsg { playerID = pInfo.playerId, playerInfo = pInfo });
//            Debug.Log("客户端发送玩家信息");
//        }
//    }

//    void OnDestroy()
//    {
//        UDPClient.Instance?.Close();
//    }
//}