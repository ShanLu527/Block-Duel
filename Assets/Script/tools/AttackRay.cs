using System.Globalization;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class AttackRay : MonoBehaviour
{
    public Vector2 dic;
    public Transform attackPos;
    public LineRenderer lineRenderer;
    public float lineLen;
    public float S_lineWidth;
    public float E_lineWidth;

    private PlayerObj localPlayer;  // 新增

    void Start()
    {
        localPlayer = GetComponent<PlayerObj>();  // 获取自身组件
        lineRenderer.enabled = false;
        // ... 其余初始化不变
        lineRenderer.enabled = false;
        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = S_lineWidth;
        lineRenderer.endWidth = E_lineWidth;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = Color.white;
        lineRenderer.endColor = Color.white;
    }

    void Update()
    {
        // 使用 localPlayer.isCharging 而不是 PlayerObj.Instance.isCharging
        if (localPlayer != null && localPlayer.isCharging)
        {
            lineRenderer.enabled = true;
        }
        else
        {
            lineRenderer.enabled = false;
        }

        // ... 其余射线计算不变
        Vector3 startPos = attackPos.position;
        startPos.z = 0;
        Vector2 firePos_S = Mouse.current.position.ReadValue();
        Vector2 firePos_W = Camera.main.ScreenToWorldPoint(firePos_S);
        dic = (firePos_W - (Vector2)startPos).normalized;
        Vector2 endPos = (Vector2)startPos + dic * lineLen;
        lineRenderer.SetPosition(0, (Vector2)startPos);
        lineRenderer.SetPosition(1, endPos);
    }
}
