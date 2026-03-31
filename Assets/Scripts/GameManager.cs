using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    private List<Transform> activePlayers = new List<Transform>();
    [Header("游戏状态")]

    public bool isGameover=false;

    private void Awake()
    {
        RefreshPlayers();
        Instance = this;
    }

    public void RefreshPlayers()
    {
        activePlayers.Clear();
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        foreach (GameObject p in players)
        {
            if (p != null) //只保留未销毁的玩家！
                activePlayers.Add(p.transform);
        }
    }

    public bool AreAnyPlayersAlive()
    {
        RefreshPlayers();
        return activePlayers.Count > 1; // 只统计有效的玩家
    }


    public void CheckGameover()
    {
        if (!AreAnyPlayersAlive())
        {
            isGameover = true;
        }
    }

    public Transform GetNearestPlayer(Vector3 myPosition)
    {
        RefreshPlayers(); // 确保 activePlayers 是最新的

        if (activePlayers.Count == 0)
            return null;

        Transform nearest = null;
        float minDist = float.MaxValue;

        foreach (Transform player in activePlayers)
        {
            if (player == null) continue; // 安全检查（虽然 RefreshPlayers 已过滤）

            float dist = Vector3.Distance(player.position, myPosition);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = player;
            }
        }

        return nearest;
    }
    // Start is called before the first frame update


    // Update is called once per frame
    void Update()
    {
        if (isGameover)
        {
#if UNITY_EDITOR
UnityEditor.EditorApplication.isPlaying=false;
#else
            Application.Quit();
#endif
        }
    }

    public IEnumerator CheckGameoverDelayed()
    {
        yield return null; // 等待一帧，确保 Destroy 生效
        CheckGameover();
    }
}
