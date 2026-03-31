using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Shell : MonoBehaviour
{
    // Start is called before the first frame update
    public int atk = 20;
    public GameObject espprefeb;
    // Update is called once per frame
    void Update()
    {

    }

    public void OnTriggerEnter(Collider collider)//碰撞函数
    {
       
        //销毁子弹
        GameObject Explosion = ShellPool.Instance.GetExplosion();
        Explosion.transform.rotation = gameObject.transform.rotation;
        Explosion.transform.position = this.gameObject.transform.position;

        if (collider.tag == "Player")//如果标签为玩家
        {
            collider.SendMessage("TakeDamage", atk);//发送广播触发函数
        }
        ShellPool.Instance.ReturnExplosion(this.gameObject);
    }
}
