using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Guider_Attack : MonoBehaviour
{
    [Header("攻击设置")]
    public GameObject monShell;           // 导游子弹
    public float monShellSpeed = 10f;     // 速度
    public float gapTime = 0.4f;          // 间隔时间
    public float attackRange = 15f;       // 攻击范围
    public float detectInterval = 0.5f;   // 检测敌人的间隔时间

    [Header("可视化")]
    public bool showDebugInfo = true;
    public Color attackRangeColor = Color.red;

    private Transform monFirePoint;        // 开火点
    private Transform currentTarget;      // 当前目标敌人
    private float lastDetectTime;

    void Start()
    {
        monFirePoint = transform.Find("TankRenderers/TankTurret/FirePoint");

        if (monFirePoint == null)
        {
            Debug.LogError("找不到开火点！请检查路径：TankRenderers/TankTurret/FirePoint");
        }

        // 启动攻击协程
        StartCoroutine(AttackRoutine());

        // 定期检测敌人
        lastDetectTime = Time.time;
    }

    void Update()
    {
        if (Time.time - lastDetectTime > detectInterval)
        {
            DetectNearestEnemy();
            lastDetectTime = Time.time;
        }

        if (currentTarget != null)
        {
            // 炮塔转向逻辑可以放这里
            RotateTurretTowardsTarget();
        }
    }

    void RotateTurretTowardsTarget()
    {
        if (currentTarget == null || monFirePoint == null) return;

        Vector3 direction = currentTarget.position - monFirePoint.position;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Transform turret = monFirePoint.parent;
            if (turret != null)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                turret.rotation = Quaternion.Slerp(turret.rotation, targetRotation, Time.deltaTime * 5f);
            }
        }
    }

   //开火函数
    void Fire()
    {
        if (monShell == null || monFirePoint == null) return;

        // 实例化子弹
        GameObject shell = Instantiate(monShell, monFirePoint.position, monFirePoint.rotation);

        // 获取子弹的Rigidbody并施加力
        Rigidbody rb = shell.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.velocity = monFirePoint.forward * monShellSpeed;
        }
    }

    /// <summary>
    /// 检测最近的敌人
    /// </summary>
    void DetectNearestEnemy()
    {
        // 查找带enemies的对象
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Transform nearestEnemy = null;
        float nearestDistance = attackRange;

        foreach (GameObject enemy in enemies)
        {
            if (enemy == null) continue;
            float distance = Vector3.Distance(transform.position, enemy.transform.position);

            if (distance <= attackRange && distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy.transform;
            }
        }

        // 更新目标
        currentTarget = nearestEnemy;
    }

    /// <summary>
    /// 攻击协程，控制射击频率
    /// </summary>
    IEnumerator AttackRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(gapTime);

        while (true)
        {
            if (currentTarget != null && currentTarget.gameObject.activeInHierarchy)
            {
                float distanceToTarget = Vector3.Distance(transform.position, currentTarget.position);
                if (distanceToTarget <= attackRange)
                {
                    Fire();
                }
            }

            yield return wait;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = attackRangeColor;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}