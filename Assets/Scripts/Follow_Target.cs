using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Follow_Target : MonoBehaviour//实现摄像头始终对着两名玩家
{
    [Header("玩家")]
    public GameObject Player1;//玩家1
    public GameObject Player2;//玩家2
    [Header("摄像机信息")]
    public float minFov = 60f;//最小视野角度
    public float maxFov = 100f;//最大视野角度
    public float zoomSpeed = 25f;     // 缩放速度
    public float distanceMultiplier = 0.8f; // 距离乘数，调整灵敏度
    public float smoothFollowSpeed = 15f;

    private Vector3 offset;
    private Camera cam;
    private float targetFOV;
    private Vector3 targetPosition;
    private Quaternion targetRotation;
    [Header("单机模式设置")]
    public float followSpeed = 35f;      // 跟随速度
    public Vector3 singlePlayerOffset = new Vector3(0, 10, -15); // 单机模式的相机偏移
    public bool useDynamicOffset = true;  // 是否使用动态偏移（根据坦克朝向）
    public float rotationFollowSpeed = 10f; // 相机旋转跟随速度

    [Header("画面边界")]
    public bool useScreenBounds = true;
    public float edgeThreshold = 0.2f; // 边缘阈值（15%）


    //用于平滑跟随的变量
    private GameObject lastActivePlayer;
    // Start is called before the first frame update
    void Start()
    {
        Vector3 centerPoint = GetCenterPoint();
        offset = transform.position - centerPoint;
        cam = GetComponent<Camera>();
        targetFOV = cam.fieldOfView;
        targetPosition = transform.position;
        if (Player1 != null && Player2 == null)
        {
            // 如果开始就是单机模式，立即初始化相机位置
            InitializeSinglePlayerCamera();
        }
        else
        {
            targetPosition = transform.position;
        }
    }

    void InitializeSinglePlayerCamera()
    {
        GameObject activePlayer = Player1 != null ? Player1 : Player2;
        if (activePlayer == null) return;

        Vector3 tankForward = GetTankForward(activePlayer);
        Vector3 tankRight = activePlayer.transform.right;
        //设置相机位置
        Vector3 initialOffest = (tankForward * Mathf.Abs(singlePlayerOffset.z)) + (Vector3.up * singlePlayerOffset.y) + (singlePlayerOffset.x * tankRight);
        targetPosition = activePlayer.transform.position + initialOffest;
        transform.position = targetPosition;
        //设置相机看向坦克
        Vector3 lookAtPoint = activePlayer.transform.position + activePlayer.transform.forward * 5f;
        targetRotation = Quaternion.LookRotation(lookAtPoint - transform.position);
        transform.rotation = targetRotation;
        targetPosition = transform.position;
    }

    Vector3 GetTankForward(GameObject tank)
    {
        // 因为炮管在Z负方向，所以实际前方是 -forward
        return -tank.transform.forward;
    }

    void LateUpdate()//在update后执行，确保角色先动，之后相机跟随
    {
        if (Player1 == null || Player2 == null)
        {
            // 单机模式处理
            HandleSinglePlayer();
            return;
        }

        // 双人模式
        HandleTwoPlayers();
    }

    void HandleTwoPlayers()
    {

        // 获取两个玩家的中心点
        Vector3 CenterPoint = GetCenterPoint();
        Vector3 targetPos = CenterPoint + offset;
        targetPosition = Vector3.Lerp(targetPosition, targetPos, Time.deltaTime * smoothFollowSpeed);
        transform.position = targetPosition;
        // 相机跟随中心点
        float distance = Vector3.Distance(Player1.transform.position, Player2.transform.position);
        float targetFOVTemp = minFov + (distance * distanceMultiplier);
        targetFOVTemp = Mathf.Clamp(targetFOVTemp, minFov, maxFov);
        // 4. 平滑调整FOV
        targetFOV = Mathf.Lerp(targetFOV, targetFOVTemp, Time.deltaTime * zoomSpeed);
        cam.fieldOfView = targetFOV;  // 直接赋值给相机
    }
    Vector3 GetCenterPoint()
    {
        if (Player1 == null) return Player2.transform.position;
        if (Player2 == null) return Player1.transform.position;
        return (Player1.transform.position + Player2.transform.position) / 2f;
    }

    Vector3 ApplyScreenBoundCorrection(GameObject activePlayer, Vector3 targetPos)
    {
        Vector3 tankScreenPos = cam.WorldToViewportPoint(activePlayer.transform.position);
        bool needCorrection = false;
        Vector3 correctionOffset = Vector3.zero;

        if (tankScreenPos.x < edgeThreshold)
        {
            float offestAmout = (edgeThreshold - tankScreenPos.x) * 8f;
            correctionOffset.x += offestAmout;
            needCorrection = true;
        }
        else if (tankScreenPos.x > 1 - edgeThreshold)
        {
            // 坦克太靠右，相机需要向左移动
            float offsetAmount = (tankScreenPos.x - (1 - edgeThreshold)) * 8f;
            correctionOffset.x -= offsetAmount;
            needCorrection = true;
        }

        // 检查Y轴边界（垂直）
        if (tankScreenPos.y < edgeThreshold)
        {
            // 坦克太靠下，相机需要向上移动
            float offsetAmount = (edgeThreshold - tankScreenPos.y) * 8f;
            correctionOffset.y += offsetAmount;
            needCorrection = true;
        }
        else if (tankScreenPos.y > 1 - edgeThreshold)
        {
            // 坦克太靠上，相机需要向下移动
            float offsetAmount = (tankScreenPos.y - (1 - edgeThreshold)) * 8f;
            correctionOffset.y -= offsetAmount;
            needCorrection = true;
        }
        if (needCorrection)
        {
            Vector3 right = transform.right;
            Vector3 up = transform.up;

            // 根据屏幕比例调整修正强度
            float screenAspect = (float)Screen.width / Screen.height;
            float horizontalStrength = 50f * screenAspect;
            float verticalStrength = 50f;

            Vector3 worldCorrection = (right * correctionOffset.x * horizontalStrength) +
                                  (up * correctionOffset.y * verticalStrength);
            // 限制最大修正距离，避免剧烈跳跃
            worldCorrection = Vector3.ClampMagnitude(worldCorrection, 25f);

            return targetPos + worldCorrection;
        }
        return targetPos;
    }
    void HandleSinglePlayer()
    {
        GameObject activePlayer = Player1 == null ? Player2 : Player1;
        if (activePlayer == null)
        {
            return;
        }

        // 检测是否切换了玩家（用于重新初始化）
        if (lastActivePlayer != activePlayer)
        {
            InitializeSinglePlayerCamera();
            lastActivePlayer = activePlayer;
        }

        // 计算目标相机位置
        Vector3 targetPos = CalculateTargetCameraPosition(activePlayer);

        // 边界修正：确保坦克在视野内
        if (useScreenBounds)
        {
            targetPos = ApplyScreenBoundCorrection(activePlayer, targetPos);
        }

        // 平滑移动到目标位置
        float currentFollowSpeed = CalculateDynamicFollowSpeed(activePlayer)*1.5f;
        targetPosition = Vector3.Lerp(targetPosition, targetPos, Time.deltaTime * currentFollowSpeed);
        transform.position = targetPosition;

        UpdateCameraRotation(activePlayer);

        targetFOV = Mathf.Lerp(targetFOV, 90f, Time.deltaTime * zoomSpeed);
        cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFOV, Time.deltaTime * zoomSpeed);
    }


    Vector3 CalculateTargetCameraPosition(GameObject activePlayer)
    {
        if (useDynamicOffset)
        {
            Vector3 tankForward = GetTankForward(activePlayer);
            Vector3 tankRight = activePlayer.transform.right;
            // 计算动态偏移位置（坦克后方和上方）
            Vector3 dynamicOffset = (tankForward * Mathf.Abs(singlePlayerOffset.z)) +
                                    (Vector3.up * singlePlayerOffset.y) +
                                    (tankRight * singlePlayerOffset.x);
            return activePlayer.transform.position + dynamicOffset;
        }
        else
        {
            // 固定偏移模式
            Vector3 adjustedOffset = new Vector3(singlePlayerOffset.x,
                                                  singlePlayerOffset.y,
                                                  Mathf.Abs(singlePlayerOffset.z));
            return activePlayer.transform.position + adjustedOffset;
        }
    }

    float CalculateDynamicFollowSpeed(GameObject activePlayer)
    {
        if (!useScreenBounds) return followSpeed;

        float tankSpeed = 0f;
        Rigidbody rb = activePlayer.GetComponent<Rigidbody>();
        if (rb != null)
        {
            tankSpeed = rb.velocity.magnitude;
        }
        Vector3 tankScreenPos = cam.WorldToViewportPoint(activePlayer.transform.position);
        Vector3 centerPoint = new Vector3(0.5f, 0.5f, 0);
        //计算与中心点的距离
        float distanceToCenter = Vector3.Distance(tankScreenPos, centerPoint);

        // 根据坦克速度和离中心距离计算跟随速度
        float speedMultiplier = 1f;

        // 速度越快，跟随越快(利用函数进行约分）
        speedMultiplier += Mathf.Clamp01(tankSpeed / 30f) * 4f;
        speedMultiplier += Mathf.Clamp01(distanceToCenter / 0.3f) * 3f;

        // 边界警告，额外提高速度
        if (tankScreenPos.x < edgeThreshold * 1.2 || tankScreenPos.x > 1 - edgeThreshold * 1.2 ||
            tankScreenPos.y < edgeThreshold * 2 || tankScreenPos.y > 1 - edgeThreshold * 2)
        {
            speedMultiplier *= 5f;
        }

        return Mathf.Min(followSpeed * speedMultiplier, 120f); // 限制最大速度
    }

    void UpdateCameraRotation(GameObject activePlayer)
    {
        Vector3 forward = GetTankForward(activePlayer);
        Vector3 lookAtPoint = activePlayer.transform.position + Vector3.up * 2f + forward * 3f;
        targetRotation = Quaternion.LookRotation(lookAtPoint - transform.position);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationFollowSpeed * Time.deltaTime);
    }
}

