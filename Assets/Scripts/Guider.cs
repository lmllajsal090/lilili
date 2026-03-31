using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Guider : MonoBehaviour
{
    // Start is called before the first frame update

    [Header("向导信息")]
    public float guiderSpeed = 5f;
    public float rotationSpeed = 90f;
    public float arrivalDistance = 2f;
    public bool autoStart = true;

    [Header("可视化")]
    public bool showDebugText=true;
    public Color targetColor= Color.red;

    private Transform currentTarget;
    private int currentWaypointIndex = 0;
    private bool isNavigating=false;
    private Rigidbody tankRigibody;
    private WaypointManager waypointManager;

    //事件系统
    public System.Action OnNavigationStarted;
    public System.Action OnnNavigationCompeletd;
    public System.Action<int> OnWaypointReached;
    void Start()
    {
        tankRigibody = GetComponent<Rigidbody>();
        waypointManager = WaypointManager.Instance;
        if (autoStart && waypointManager.waypoints.Count > 0)
        {
            StartNavigation();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isNavigating && currentTarget != null)
        {
            NavigateToTarget();
            CheckArrival();
        }
    }

    public void StartNavigation()
    {
        if (waypointManager.waypoints.Count == 0)
        {
            Debug.LogWarning("未设置导航点");
            return;
        }
        currentWaypointIndex = 0;
        isNavigating = true;
        SetCurrentTarget(waypointManager.waypoints[0]);
        OnNavigationStarted?.Invoke();
    }

    void SetCurrentTarget(Transform target)
    {
        currentTarget = target;
    }

    //导航逻辑
    void NavigateToTarget()
    {
        Vector3 direction = (currentTarget.position - transform.position).normalized;
        direction.y = 0;
        if (direction != Vector3.zero)
        {
            Quaternion targerRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targerRotation, Time.deltaTime * rotationSpeed);
        }

        Vector3 movement = transform.forward * guiderSpeed * Time.deltaTime;
        if (tankRigibody != null)
        {
            tankRigibody.MovePosition(movement + transform.position);
        }
        else
        {
            transform.Translate(movement);
        }
    }

    void CheckArrival()
    {
        float distanceToTarget = Vector3.Distance(transform.position, currentTarget.position);
        if (distanceToTarget <= arrivalDistance)
        {
            OnWaypointReached?.Invoke(currentWaypointIndex);
            MoveToNextWaypoint();
        }
    }

    void MoveToNextWaypoint()
    {
        if (waypointManager.waypoints.Count == 0)
        {
            StopNavigation();
            OnnNavigationCompeletd?.Invoke();
            return;
        }
        if (currentWaypointIndex + 1 < waypointManager.waypoints.Count)
        {
            currentWaypointIndex++;
            SetCurrentTarget(waypointManager.waypoints[currentWaypointIndex]);
        }
        else if (waypointManager.loop)
        {
            currentWaypointIndex = 0;
            SetCurrentTarget(waypointManager.waypoints[currentWaypointIndex]);
        }
        else
        {
            StopNavigation();
            OnnNavigationCompeletd?.Invoke();
        }
    }

    public void StopNavigation()
    {
        isNavigating = false;
        currentTarget = null;
        Debug.Log($"坦克 {gameObject.name} 停止导航");
#if UNITY_EDITOR
UnityEditor.EditorApplication.isPlaying=false;
#else
        Application.Quit();
#endif
    }
}
