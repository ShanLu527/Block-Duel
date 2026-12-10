using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PlayerCameraSetter : MonoBehaviour
{
    private static PlayerCameraSetter instance;
    public static PlayerCameraSetter Instance => instance;

    public void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        instance = this;
    }

    public CinemachineVirtualCamera myCamera;
    public CinemachineConfiner2D confiner2D;

    public List<CameraParallax> list = new List<CameraParallax>();

    // 将 StartCameraSetter 方法从 static 改为实例方法，修复 CS0120 错误
    public void StartCameraSetter()
    {
        if (myCamera == null)
        {
            myCamera = GameObject.FindObjectOfType<CinemachineVirtualCamera>();
        }
        if (myCamera != null)
        {
            myCamera.Follow = PlayerMgr.Instance.GetPlayer(NetRoleMgr.Instance.LocalPlayerId).transform;
            myCamera.LookAt = PlayerMgr.Instance.GetPlayer(NetRoleMgr.Instance.LocalPlayerId).transform;
            if (confiner2D == null)
            {
                confiner2D = myCamera.GetComponent<CinemachineConfiner2D>();
                if (confiner2D != null)
                {
                    var obj = GameObject.FindGameObjectWithTag("Bounds");
                    if (obj != null)
                    {
                        confiner2D.m_BoundingShape2D = obj.GetComponent<Collider2D>();
                    }
                    confiner2D.InvalidateCache();
                }
            }
        }
        else
        {
            print("找不到相机");
        }

        for (int i = 0; i < list.Count; i++)
        {
            if (NetRoleMgr.Instance.LocalPlayerId == -1) return;
            list[i].SetPlayer(PlayerMgr.Instance.GetPlayer(NetRoleMgr.Instance.LocalPlayerId).transform);
        }
    }
}
