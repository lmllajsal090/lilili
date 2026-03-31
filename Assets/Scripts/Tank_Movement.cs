using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tank_Movement : MonoBehaviour
{
    // Start is called before the first frame update
    public float Speed = 5f;//移动速度
    public float TurnSpeed = 90f;//转向速度
    public float Number;//游戏编号，决定移动键与开火键,技能键
    public KeyCode skillKey2 = KeyCode.Q;
    public KeyCode skillKey1 = KeyCode.Keypad0;
    private Rigidbody rig;
    private UpGradeManager upgradeManager;
    void Start()
    {
        rig=GetComponent<Rigidbody>();
        upgradeManager= FindObjectOfType<UpGradeManager>();
    }

    // Update is called once per frame
    void FixedUpdate()//通过把insepector中input进行修改，复制加上更改命名，分成两类按键
    {
        float v = Input.GetAxis("Vertical"+Number);
        rig.velocity=transform.forward*v*Speed;
        float h = Input.GetAxis("Horizontal"+Number);
        transform.Rotate(0, h * TurnSpeed * Time.fixedDeltaTime, 0);
        if (Number == 1)
        {
            if (Input.GetKeyDown(skillKey1))
            {
                upgradeManager.ActivateSkill(gameObject);
            }
        }
        if (Number == 2)
        {
            if (Input.GetKeyDown(skillKey2))
            {
                upgradeManager.ActivateSkill(gameObject);
            }
        }
    }
}
