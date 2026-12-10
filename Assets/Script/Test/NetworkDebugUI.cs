using UnityEngine;
using Unity.Netcode;
using UnityEngine.UI; // 如果你用UGUI显示

public class NetworkDebugUI : MonoBehaviour
{
    public Text rttText; // 拖拽你的UI文本到这里

    void Update()
    {
        // 确保网络管理器存在且已连接
        if (UDPClient.Instance != null)
        {
            // 2. 更新UI显示
            if (rttText != null)
            {
                rttText.text = $"{UDPClient.Instance.rttMs} ms";
            }
        }
    }
}