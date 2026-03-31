using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tank_Attack : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject shellPrefeb;//子弹预制体
    public KeyCode fireKey = KeyCode.Space;//开火键
    private Transform firePoint;//开火地点
    public float shellSpeed = 10;//子弹初始速度
    public  float gapTime=0.3f;//间隔时间
    public float lastTime=-0.3f;
    public AudioClip shotAudio;//射击音乐
    public static int currentExplosionType = 0;//用来切换武器，通过0到1的变化
    public KeyCode switchKey = KeyCode.K;//切换武器的按键
    public GameObject explosion1;//爆炸特效1
    public GameObject explosion2;//爆炸特效2
    public int Atk1;
    public int Atk2;
    void Start()
    {
        firePoint = transform.Find("TankRenderers/TankTurret/FirePoint");//寻找子对象
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(switchKey))//如果按下切换键
        {
            currentExplosionType = 1 - currentExplosionType;//0到1根据武器变化
            Debug.Log("切换到: " + currentExplosionType);
        }//切换武器逻辑
        if (Input.GetKeyDown(fireKey))
        {
            
            if (Time.time - lastTime > gapTime)
            {
                lastTime = Time.time;
                AudioSource.PlayClipAtPoint(shotAudio, transform.position, 3.0f);//音乐初始化地
                GameObject shell = GameObject.Instantiate(shellPrefeb, firePoint.position, firePoint.rotation) as GameObject;//实例化子弹
                Shell shellScripts = shell.GetComponent<Shell>();//获取子弹上的Shell脚本
                if (shellScripts != null)
                {
                    shellScripts.SetExplosionType(currentExplosionType, explosion1, explosion2);//调用shell的函数，进行切换
                    shellScripts.SetAtk(currentExplosionType, Atk1, Atk2);
                }
                shell.GetComponent<Rigidbody>().velocity = shell.transform.forward * shellSpeed;//子弹速度
            }
        }
    }
}
