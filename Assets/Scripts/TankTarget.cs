using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowTank : MonoBehaviour
{
    public Transform tank;
    public float height = 5f;

    void LateUpdate()
    {
        transform.position = new Vector3(tank.position.x, tank.position.y + height, tank.position.z - 4.39f);
    }
}