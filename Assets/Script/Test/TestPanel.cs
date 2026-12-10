using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class TestPanel : MonoBehaviour
{
    [Header("²âÊÔ")]
    //public PlayerObj player;

    public Button BtnHost;
    public Button BtnServer;
    public Button BtnClient;

    private void Start()
    {


        BtnHost.onClick.AddListener(() =>
        {
            NetworkManager.Singleton.StartHost();
        });

        BtnServer.onClick.AddListener(() =>
        {
            NetworkManager.Singleton.StartServer();
        });

        BtnClient.onClick.AddListener(() =>
        {
            NetworkManager.Singleton.StartClient();
        });
    }

    //public void Test()
    //{
    //    print("²âÊÔ½øÈë");
    //    player.Wound(2);
    //}
}
