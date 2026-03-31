
using UnityEngine;
using UnityEngine.AI;

public class Navmesh : MonoBehaviour//利用unity的插件，实现寻路功能
{
    private NavMeshAgent agent;
  
   
    // Start is called before the first frame update
    [Header("移动设置")]
    public float stoppingDistance = 8f;
   
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.stoppingDistance = stoppingDistance;
        agent.autoBraking = true;  // 自动刹车，到达停止距离后停止
        agent.updatePosition = true;
        agent.updateRotation = false;
    }

    // Update is called once per frame
   
   
   public bool IsMoving
    {
        get
        {
            if(agent==null)return false;
            return !agent.isStopped && agent.velocity.magnitude > 0.1f;
        }
    }
    public void MoveTo(Vector3 target)
    {
        if (agent != null)
        {
            if (agent.isStopped) agent.isStopped = false;
            agent.SetDestination(target);
        }
    }

    public void StopMoving()
    {
        if (agent != null)
        {
            agent.isStopped = true;
            agent.ResetPath();//清空原路径
        }
    }

    public void ResumeMoving()
    {
        if (agent == null)
        {
            return;
        }
        if (agent.isStopped)
        {
            agent.isStopped = false;
        }
    }

    public float RemainingDistance
    {
        get
        {
            if(agent == null||agent.hasPath)return 0f;  
            return agent.remainingDistance;
        }
    }
}
