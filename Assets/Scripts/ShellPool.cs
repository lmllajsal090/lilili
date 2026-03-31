using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShellPool : MonoBehaviour
{
    private Queue<GameObject> pool = new Queue<GameObject>();
    public GameObject shellPrefab;

    public GameObject shellPool;
    public float poolSize = 20f;
    public float exSize = 20f;
    public GameObject exPrefab;
    private Queue<GameObject> expool = new Queue<GameObject>();
    public static ShellPool Instance { get; private set; }
    // Start is called before the first frame update


    private void Awake()
    {
        Instance = this;
        PreloadPool();
        exPreloadPool();
    }
    void Start()
    {
        
    }

    void exPreloadPool()
    {
        for (int i = 0; i < exSize; i++)
        {
            GameObject Explosion = Instantiate(exPrefab);
            Explosion.SetActive(false);
            expool.Enqueue(Explosion);
        }
    }
    void PreloadPool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject newShell = Instantiate(shellPrefab);
            newShell.SetActive(false);
            pool.Enqueue(newShell);
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    public GameObject GetShell()
    {
        if (pool.Count > 0)
        {
            GameObject shell = pool.Dequeue();
            shell.SetActive(true);
            return shell;
        }
        else
        {
            GameObject newShell = Instantiate(shellPrefab);
            newShell.SetActive(true);
            return newShell;
        }
    }

    public void ReturnShell(GameObject shell)
    {
        shell.SetActive(false);
        pool.Enqueue(shell);
    }

    public GameObject GetExplosion()
    {
        if (expool.Count > 0)
        {
            GameObject Explosion = expool.Dequeue();
            Explosion.SetActive(true);
            return Explosion;
        }
        else
        {
            GameObject newExplsion = Instantiate(exPrefab);
            newExplsion.SetActive(true);
            return newExplsion;
        }
    }

    public void ReturnExplosion(GameObject Explosion)
    {
        Explosion.SetActive(false);
        expool.Enqueue(Explosion);
    }
}
