using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Guidr_Shell : MonoBehaviour
{
    // Start is called before the first frame update
    public int atk = 20;
    public GameObject exPrefeb;
    // Update is called once per frame
    void Update()
    {

    }

    public void OnTriggerEnter(Collider collider)//碰撞函数
    {

        GameObject.Destroy(this.gameObject);//销毁子弹
        GameObject.Instantiate(exPrefeb, transform.position, transform.rotation);
        if (collider.tag == "Enemy")//如果标签为玩家
        {
            collider.SendMessage("TakeDamage", atk);//发送广播触发函数
        }
    }
}
