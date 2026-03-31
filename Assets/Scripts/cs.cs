using UnityEngine;

public class GameControl : MonoBehaviour
{
    // 游戏逻辑：玩家跳跃
    public void PlayerJump()
    {
        Debug.Log("UI按钮触发：玩家跳跃！");
        GetComponent<Rigidbody>().AddForce(Vector3.up * 5f, ForceMode.Impulse);
    }

    // 游戏逻辑：暂停游戏
    public void PauseGame()
    {
        Time.timeScale = 0; // 时间停止=游戏暂停
        Debug.Log("UI触发：游戏已暂停");
    }
}
