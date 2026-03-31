using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaypointManager : MonoBehaviour
{
    [Header("导航点设置")]
    public List<Transform> waypoints = new List<Transform>();
    public bool loop=false;//是否循环
    public bool drawGizmos = true;//是否在scence中划线
    // Start is called before the first frame update
    public static WaypointManager _instance;
    public static WaypointManager Instance {

        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<WaypointManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("WaypointManager");
                    _instance = go.AddComponent<WaypointManager>();
                }
            }
            return _instance;
        }
    }

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        return;
    }

    public void AddWaypoint(Transform waypoint)
    {
        if (!waypoints.Contains(waypoint))
        {
            waypoints.Add(waypoint);
        }
    }

    public void RemoveWaypoint(Transform waypoint)
    {
        if (waypoints.Contains(waypoint))
        { waypoints.Remove(waypoint); }
    }

    public void ClearWaypoints()
    {
        waypoints.Clear();
    }

    private void OnDrawGizmos()
    {
        if (!drawGizmos || waypoints.Count < 2) return;
        Gizmos.color = Color.yellow;
        for (int i = 0; i < waypoints.Count - 1; i++)
        {
            if (waypoints[i] != null && waypoints[i + 1] != null)
            {
                Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
            }
        }

        Gizmos.color= Color.green;
        foreach (Transform t in waypoints)
        {
            if (t != null)
            {
                Gizmos.DrawSphere(t.position, 0.5f);
            }
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

