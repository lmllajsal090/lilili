using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class Enemy_Instatiate : MonoBehaviour
{
    [Header("怪物样本")]
    public GameObject EnemyPrefeb;
    private float LastTime;
    [Header("检测间隔")]
    public float GapTime = 0.5f;
    public float Distance = 30f;
    [Header("最大敌人数")]
    public float MaxEnemeies = 5f;
    [Header("标签设置（必填）")]
    public string groundTag = "Ground";        // 地面的标签
    public string obstacleTag = "Obstacles";    // 障碍物的标签
    public string enemyTag = "Enemy";           // 敌人的标签

    void CheckSpawn()
    {
        int EnemyCount = GameObject.FindGameObjectsWithTag("Enemy").Length;
        if (EnemyCount >= MaxEnemeies)
        {
            return;
        }
        Transform nearestPlayer = GameManager.Instance.GetNearestPlayer(transform.position);
        if (nearestPlayer == null)
        {
            return;
        }
        for (int i = 0; i < 10; i++)  // 最多尝试10次
        {
            Vector3 SpawnPos = GetRandomPositionAroundPlayer(nearestPlayer);
            if (IsPositionSafe(SpawnPos))
            {
                Instantiate(EnemyPrefeb, SpawnPos, Quaternion.identity);
                return;  // 生成成功，退出循环
            }
        }
    }

    Vector3 GetRandomPositionAroundPlayer(Transform player)
    {
        Vector2 randomCircle = Random.insideUnitCircle.normalized * Distance;
        Vector3 spawnEnemys = player.position + new Vector3(randomCircle.x, 0, randomCircle.y);//2d转3d
        RaycastHit[] hit = Physics.RaycastAll(spawnEnemys + Vector3.up * 10f, Vector3.down, 20f);
        System.Array.Sort(hit, (a, b) => a.distance.CompareTo(b.distance));
        foreach (RaycastHit a in hit)
        {
            if (a.collider.CompareTag(groundTag))
            {
                spawnEnemys.y = a.point.y;
                return spawnEnemys;
            }
        }
        return spawnEnemys;

    }

    bool IsPositionSafe(Vector3 position)
    {
        bool FoundGround = false;
        RaycastHit groundHit;
        if (Physics.Raycast(position + Vector3.up * 1f, Vector3.down, out groundHit, 6f))
        {
            if (groundHit.collider.CompareTag(groundTag))
            {
                position.y = groundHit.point.y;
                FoundGround = true;
            }
        }
        if (!FoundGround) return false;
        Collider[] colliders = Physics.OverlapSphere(position, 1f);
        foreach (Collider collider in colliders)
        {
            if (collider.CompareTag(enemyTag) || collider.CompareTag(obstacleTag))
            {
                return false;
            }

            // 可选：也不要离玩家太近
            if (collider.CompareTag("Player") &&
                Vector3.Distance(position, collider.transform.position) < 3f)
            {
                return false;
            }
        }

       
        return true;
    }
    // Update is called once per frame
    void Update()
    {
        if (Time.time - LastTime > GapTime)
        {
            LastTime = Time.time;
            CheckSpawn();
        }
    }

}


