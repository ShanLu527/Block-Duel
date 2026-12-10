using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using UnityEngine;

public class CameraParallax : MonoBehaviour
{
    public Transform player;

    Vector2 startPos;
    float startZ;

    Vector2 tarvel => (Vector2)Camera.main.transform.position - startPos;
    float DistanceForSubjet;
    float ClipPlane => Camera.main.transform.position.z + (DistanceForSubjet > 0 ? Camera.main.farClipPlane : Camera.main.nearClipPlane);

    // Start is called before the first frame update
    void Start()
    {
        startPos = (Vector2)transform.position;
        startZ = transform.position.z;
    }
    Vector3 Pos;
    // Update is called once per frame
    void FixedUpdate()
    {
        if (player == null || NetRoleMgr.Instance.MyNetRole == NetRoleMgr.NetRoleType.None) return;
        if(player != null)
        {
            Pos = startPos + tarvel * CalcParallaxNum();
            transform.position = new Vector3(Pos.x, Pos.y, startZ);
        }
    }

    float CalcParallaxNum()
    {
        if(player == null) return 1;
        DistanceForSubjet = transform.position.z - player.transform.position.z;
        float parallaxNum = Mathf.Abs(DistanceForSubjet) / ClipPlane;
        return parallaxNum;
    }

    public void SetPlayer(Transform player)
    {
        this.player = player;
    }
}
