using System.Collections;
using UnityEngine;

public class EnemyExplosionDestory : MonoBehaviour
{
    public float lifeTime = 1f;  // 特效显示时间

    void OnEnable()
    {
        StartCoroutine(ReturnToPool());
    }

    IEnumerator ReturnToPool()
    {
        yield return new WaitForSeconds(lifeTime);
        ShellPool.Instance.ReturnExplosion(gameObject);
    }
}
