using System.Collections.Generic;
using UnityEngine;

public class PlayerMgr : MonoBehaviour
{
    private string playerPrefabPath = "player"; // Ô¤ÖÆÌåÂ·¾¶
    public Transform StartPos;

    public static PlayerMgr Instance { get; private set; }

    private Dictionary<int, PlayerObj> m_players = new Dictionary<int, PlayerObj>();

    void Awake()
    {
        Instance = this;
    }

    public void CreatePlayer(int id)
    {
        GameObject playerPrefab = Resources.Load<GameObject>(playerPrefabPath);
        PlayerObj player = Instantiate(playerPrefab).GetComponent<PlayerObj>();
        player.transform.position = StartPos.position;
        player.Init(id);
        AddPlayer(id, player);
    }

    public void DestroyPlayer(int id)
    {
        GameObject playerObj = GetPlayer(id)?.gameObject;
        if (playerObj != null)
        {
            Destroy(playerObj);
            RemovePlayer(id);
        }
    }

    public void AddPlayer(int id, PlayerObj player)
    {
        m_players[id] = player;
    }

    public PlayerObj GetPlayer(int id)
    {
        m_players.TryGetValue(id, out PlayerObj player);
        return player;
    }

    public void RemovePlayer(int id)
    {
        m_players.Remove(id);
    }

    public void RecordAllLastPos()
    {
        foreach (var player in m_players.Values)
        {
            player.RecordLastPos();
        }
    }

    public void updateRenderPosition(float inter)
    {
        foreach(var player in m_players.Values)
        {
            if(player != null)
            {
                player.updateRenderPosition(inter);
            }
        }
    }

    public void PlayerMoveFunc(int playerId, FixVector2 moveDir)
    {
        if(playerId == 0)
        {
            Debug.Log("playerId:" + playerId + "moveDir" + moveDir);
        }
        PlayerObj player = GetPlayer(playerId);
        if (player != null)
        {
            player.Move(moveDir, LockStepLogic.lenNum);
        }
    }
}
