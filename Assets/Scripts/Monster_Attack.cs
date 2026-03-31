
using UnityEngine;

public class Monster_Attack : MonoBehaviour
{
    [Header("射击设置")]
    public GameObject monShell;//怪物子弹
    public float monShellSpeed = 10;//速度
    public float gapTime = 0.4f;//间隔时间

    private Transform monFirePoint;//怪物开火点
    private bool isShooting = false;
    private float shootTimer = 0f;

    private EnemyControll enemyControll;
    // Start is called before the first frame update
    void Start()
    {
        monFirePoint = transform.Find("TankRenderers/TankTurret/FirePoint");//寻找开火点，孙对象
        enemyControll = GetComponent<EnemyControll>();//获取状态机引用
    }

    void Update()
    {
        if (!isShooting)
        {
            return;
        }

        shootTimer += Time.deltaTime;
        if (shootTimer >= gapTime)
        {
            shootTimer = 0f;
            Fire();
        }
    }
    void Fire()//开火函数
    {
        //获取当前目标
        Transform target = GetCurrentTarget();

        if (target == null) {
            return;
        }

       float distance=Vector3.Distance(transform.position, target.position);
        float shootRange = GetShootRange();
        if (distance >shootRange)
        {
            return;
        }

        GameObject shell = ShellPool.Instance.GetShell();
        Rigidbody rb = shell.GetComponent<Rigidbody>();
        shell.transform.rotation=monFirePoint.transform.rotation;
        shell.transform.position=monFirePoint.transform.position;
        if (rb != null)
        {
            rb.velocity = monFirePoint.forward * monShellSpeed;
        }
    }

    // Update is called once per frame
    public void StartShooting()
    {
        isShooting=true;
        shootTimer = 0f;
    }

    public void StopShooting()
    {
        isShooting = false;
        shootTimer = 0f;
    }

    private Transform GetCurrentTarget()
    {
        if(enemyControll != null)
        {
            return enemyControll.GetCurrentTarget(); 
        }
        return null;
    }

    private float GetShootRange()
    {
        if(enemyControll != null)
        {
            return enemyControll.attackDistance;
        }
        return 8f;
    }
}
