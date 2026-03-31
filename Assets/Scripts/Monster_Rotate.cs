using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Monster_Rotate : MonoBehaviour//坦克的自动转向功能瞄准敌方
{
    // Start is called before the first frame update
    public Transform Turret;
    public float turnSpeed = 1f;
    public float aimTherdangle = 5f;
    public bool IsAimed {  get; private set; }
    private Transform aimTarget;

    public void AimAt(Transform Target)
    {
        aimTarget = Target;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (aimTarget == null) return;
        Vector3 dir = aimTarget.position- transform.position;
        if (dir != Vector3.zero)
        {
            dir.y = 0;
            Quaternion targetRotation = Quaternion.LookRotation(dir);
            Turret.rotation = Quaternion.Slerp(Turret.rotation, targetRotation, turnSpeed * Time.deltaTime);
            float angle=Quaternion.Angle(Turret.rotation, targetRotation);
            IsAimed = angle<aimTherdangle;
        }
        else
        {
            IsAimed=false;
        }
    }

    public void StopAiming()
    {
        aimTarget = null;
        IsAimed = false;
    }
}
