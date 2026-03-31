using UnityEngine;
using Cinemachine;

public class SplitScreenManager : MonoBehaviour
{
    public Camera player1Camera;
    public Camera player2Camera;
    public CinemachineVirtualCamera vcTank1;
    public CinemachineVirtualCamera vcTank2;

    public bool isTwoPlayerMode = false;
    void Awake()
    {
        StartCoroutine(DelayedInit());
    }

    System.Collections.IEnumerator DelayedInit()
    {
        yield return null; 
    }
    

    public void SetGameMode(bool twoPlayer)
    {
        isTwoPlayerMode = twoPlayer;
        UpdateSplitScreen();
    }

    void UpdateSplitScreen()
    {
        if (isTwoPlayerMode)
        {
            // 双人模式：左右分屏
            player1Camera.enabled = true;
            player2Camera.enabled = true;

            player1Camera.rect = new Rect(0f, 0f, 0.5f, 1f);   // 左半屏
            player2Camera.rect = new Rect(0.5f, 0f, 0.5f, 1f); // 右半屏

            // 直接设置虚拟相机的目标相机
            vcTank1.m_Follow = GameObject.Find("Tank 1").transform;
            vcTank1.m_LookAt = GameObject.Find("Tank 1").transform;
            vcTank2.m_Follow = GameObject.Find("Tank 2").transform;
            vcTank2.m_LookAt = GameObject.Find("Tank 2").transform;

            vcTank1.gameObject.SetActive(true);
            vcTank2.gameObject.SetActive(true);

            // 确保各自独立工作
            vcTank1.Priority = 10; // 这里优先级可以保留，但主要通过m_Follow和m_LookAt分离
            vcTank2.Priority = 10;  // 或者设置不同的值，确保它们不会互相覆盖
        }
        else
        {
            // 单人模式：全屏 Tank1
            player1Camera.enabled = true;
            player2Camera.enabled = false;

            player1Camera.rect = new Rect(0f, 0f, 1f, 1f);

            vcTank1.m_Follow = GameObject.Find("Tank 1").transform;
            vcTank1.m_LookAt = GameObject.Find("Tank 1").transform;

            vcTank1.gameObject.SetActive(true);
            vcTank2.gameObject.SetActive(false); // 完全禁用
        }
    }
}