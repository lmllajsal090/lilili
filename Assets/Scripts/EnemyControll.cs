using UnityEngine;
 public enum EnemySimpleState//枚举不同状态
    {
        Idle,//保持静止
        Chase,//追逐
        Attack//进攻
    }
public class EnemyControll : MonoBehaviour
{
   public EnemySimpleState currentState=EnemySimpleState.Idle;

    private Navmesh navmesh;
    private Monster_Attack attack;
    private Monster_Rotate rotate;

    [Header("状态参数")]
    public float chaseDistance = 15f;
    public float attackDistance = 8f;

    private Transform player;
    // Start is called before the first frame update
    void Start()
    {
        navmesh=GetComponent<Navmesh>();
        rotate=GetComponent<Monster_Rotate>();
        attack=GetComponent<Monster_Attack>();
    }
    
    public Transform GetCurrentTarget()
    { return player; }
    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance != null)
        {
            player = GameManager.Instance.GetNearestPlayer(transform.position);
        }
        if (player == null) return;
        float distance=Vector3.Distance(transform.position, player.position);
        EnemySimpleState shouldBeState;
        if (distance <= attackDistance)
        {
            shouldBeState = EnemySimpleState.Attack;
        }
        else if (distance <= chaseDistance)
        {
            shouldBeState = EnemySimpleState.Chase;
        }
        else
        {
            shouldBeState=EnemySimpleState.Idle;
        }

        if (shouldBeState != currentState)
        {
            ExitState(currentState);//退出当前状态
            currentState = shouldBeState;
            OnEnterState(currentState);//转换状态
        }

        switch (currentState)//当处在状态中根据枚举，执行函数
        {
            case EnemySimpleState.Idle:
                UpdateIdle(); break;
            case EnemySimpleState.Attack:
                UpdateAttack(); break;
            case EnemySimpleState.Chase:
                UpdateChase(); break;
        }
    }

    void OnEnterState(EnemySimpleState state)//进入状态的切换
    {
        switch (state)
        {
            case EnemySimpleState.Idle:
                Debug.Log($"{name} 进入闲置状态");
                if (navmesh != null) navmesh.StopMoving();
                break;
            case EnemySimpleState.Attack:
                Debug.Log($"{name}进入攻击状态");
                if (navmesh!=null) navmesh.StopMoving();
                if (attack != null) attack.StartShooting();
                break;
            case EnemySimpleState.Chase:
                Debug.Log($"{name}进入追踪状态");
                if (navmesh != null) navmesh.ResumeMoving();
                break;
        }
    }

    void ExitState(EnemySimpleState state)//退出状态，执行
    {
        switch (state)
        {
            case EnemySimpleState.Attack:
                if (attack != null) attack.StopShooting();
                break;
        }
    }

    void UpdateIdle()
    {
        //表不执行
    }

    void UpdateChase()
    {
        if (navmesh != null && player != null)
        {
            navmesh.MoveTo(player.position);//调用脚本方法
        }
    }

    //攻击设置
    void UpdateAttack()
    {
        if (rotate != null && player != null)
        {
            // 只负责瞄准，射击由 attack 自己的 Update 自动处理
            rotate.AimAt(player);
        }
    }
}
