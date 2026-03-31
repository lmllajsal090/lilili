using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tank_Rotation : MonoBehaviour//实现坦克的turrent进行转向的问题
{
    // Start is called before the first frame update
    public float RotateSpeed=100f;//转向速度
    private float Direction;//转向方向
    public float Number;//编号，进行两个坦克的按键区分
    private float MaxRotation=30;//最大旋转角度
    private float currentTargetAngle =0f;//当前角度
    void Start()
    {
        transform.localRotation= Quaternion.identity;//先初始化相对坦克，不进行任何旋转，利用四元数，使旋转更平滑，避免万象节锁死
        currentTargetAngle = 0f;//初始化当前角度
    }

    // Update is called once per frame
    void Update()
    {

        Direction = 0;

        if (Number == 2)//编号为2，q与e进行控制
        {
            if (Input.GetKey(KeyCode.Q))
                Direction = -1;
            if (Input.GetKey(KeyCode.E))
                Direction = 1;
        }

        if (Number == 1)//小键盘1与2控制
        {
            if (Input.GetKey(KeyCode.Keypad1))
                Direction = -1;
            if (Input.GetKey(KeyCode.Keypad2))
                Direction = 1;
        }
        currentTargetAngle += Direction * RotateSpeed * Time.deltaTime;//角度变化
        currentTargetAngle=Mathf.Clamp(currentTargetAngle,-MaxRotation,MaxRotation);//限制最大旋转角
        Quaternion targetLocalAngle = Quaternion.Euler(0, currentTargetAngle, 0);//进行定义
        transform.localRotation = Quaternion.RotateTowards(transform.localRotation, targetLocalAngle, RotateSpeed*Time.deltaTime);//旋转
    }
}
