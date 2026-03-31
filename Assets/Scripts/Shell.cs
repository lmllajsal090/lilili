using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shell : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject Explosion1;//爆炸特效1
    public GameObject Explosion2;//爆炸特效2
    private int currentExplosionType;//用0和1来表示特效1和2
    public int atk1;
    public int atk2;
    public int playerId;
    public static float Enemy1 = 0;
    public static float Enemy2 = 0;
    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetExplosionType(int type, GameObject exp1, GameObject exp2)//爆炸特效确立函数
    {
        currentExplosionType = type;
        Explosion1 = exp1;
        Explosion2 = exp2;
    }

    public void SetAtk(int type, int Atk1, int Atk2)
    {
        atk1 =Atk1 ;
        atk2 = Atk2;
    }
    public void OnTriggerEnter(Collider collider)//碰撞函数
    { 
        if (collider.tag == "Enemy")//如果标签为敌人
        {
            Enemy_Hp hp=collider.GetComponent<Enemy_Hp>();
            int damage = currentExplosionType == 0 ? atk1 : atk2;
            if (hp == null)
            {
                return;
            }
            if ((hp.hp - damage) <= 0)
            {
                if (playerId == 1)
                {
                    Enemy1++;
                }
                if (playerId == 2)
                {
                    Enemy2++;
                }
            }
            collider.SendMessage("TakeDamage", damage);//发送广播触发函数
        }
        GameObject prefab=currentExplosionType==0?Explosion1 : Explosion2;//currentExplosionType=0，用特效1
        GameObject.Instantiate(prefab,transform.position,transform.rotation);//实例化爆炸特效
        GameObject.Destroy(this.gameObject);//销毁子弹
       
    }
}
