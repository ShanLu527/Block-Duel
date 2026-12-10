using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class ClientController : BaseController<ClientController>
{
    private ClientView clientView;
    public string hostIPAddress;

    protected override void Awake()
    {
        base.Awake();
        clientView = this.GetComponent<ClientView>();
        if (clientView == null)
        {
            Debug.LogError("ClientView组件未找到");
        }
    }

    public void Start()
    {
        clientView.IP_Input.onValidateInput += ValidateIPChar;
        clientView.IP_Input.onEndEdit.AddListener((value) =>
        {
            hostIPAddress = clientView.IP_Input.text;
            Debug.Log(clientView.IP_Input.text);
        });
    }

    private char ValidateIPChar(string text, int charIndex, char addedChar)
    {
        // 只允许数字和点
        if (char.IsDigit(addedChar) || addedChar == '.')
            return addedChar;
        return '\0'; // 拒绝其他字符
    }

    public void OnBeginBtn()
    {
        NetRoleMgr.Instance.MyNetRole = NetRoleMgr.NetRoleType.Client;
        Debug.Log(hostIPAddress);
        GameNetMgr.Instance.BeClient(hostIPAddress, 8081);
        ConnectedMsg connectedMsg = new ConnectedMsg();
        UDPClient.Instance.Send(connectedMsg);
        ConnectedSuccess();
    }

    public void ConnectedSuccess()
    {
        clientView.Aria.gameObject.SetActive(false);
        clientView.text.gameObject.SetActive(true);
    }
}
