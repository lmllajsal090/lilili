using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosion26 : MonoBehaviour
{
    [Header("伤害设置")]
    public int atk = 15;
    public float radius = 3f;
    public string targetTag = "Enemy";
    public int playerId = 0;
    public static float exEnemy1=0;
    public static float exEnemy2=0;
    // Start is called before the first frame update
    void Start()
    {
        DealDamage();
    }

    void DealDamage()//通过OverlapSphere来
    {
        Collider[] colliders=Physics.OverlapSphere(transform.position, radius);
        foreach(Collider collider in colliders)
        {
            if (collider.CompareTag(targetTag))
            {
                Enemy_Hp tank_Hp = collider.GetComponent<Enemy_Hp>();
                if ((tank_Hp.hp - atk) <= 0)
                {
                    if (playerId == 1)
                    {
                        exEnemy1++;
                    }
                    if (playerId == 2)
                    {
                        exEnemy2++;
                    }
                }
                tank_Hp.TakeDamage(atk);
            }

        }
        
    }

   
    // Update is called once per frame
    void Update()
    {
        
    }
}
