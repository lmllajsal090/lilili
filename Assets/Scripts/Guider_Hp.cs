using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class Guider_Hp : MonoBehaviour
{
    // Start is called before the first frame update
    [Header("血条")]
    public int hp = 100;//血条

    public GameObject tankExplosion;//坦克爆炸特效
    public AudioClip TankExplosionAudio;//坦克爆炸音效
    public Slider hyslider;//血条ui
    private int hptotal;//满血数值
    void Start()
    {

        hptotal = hp;//获取总血量
    }

    // Update is called once per frame
    public void TakeDamage(int damage)
    {
        hp -= damage;
        hyslider.value = (float)hp / hptotal;//血条用占比表示
        if (hp <= 0)//如果没血了
        {
            AudioSource.PlayClipAtPoint(TankExplosionAudio, transform.position, 3.0f);//生成爆炸音效，在相机附近，更大声
            GameObject.Instantiate(tankExplosion, transform.position + Vector3.up, transform.rotation);//实例化生成爆炸特效
            GameObject.Destroy(this.gameObject);//销毁坦克
#if UNITY_EDITOR
UnityEditor.EditorApplication.isPlaying=false;
#else
            Application.Quit();
#endif
        }
    }
}
