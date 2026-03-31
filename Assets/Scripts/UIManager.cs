using Cinemachine;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Button startButton;
    public Button pauseButton;
    public Button exitButton;
    public Button single_Player;
    public Button double_Player;
    public GameObject player2;
    public TextMeshProUGUI enemiesKilled;
    public GameObject GuiderSaying;
    public GameObject EvolveUI;

    public Slider voiceSlider;
    public GameObject gameUIPanel;
    public GameObject stopUIPanel;
    public CinemachineVirtualCamera farCamera;
    public CinemachineVirtualCamera playerCamera;
    public CinemachineVirtualCamera playerCamera2;
    
    private bool isPaused=false;
    private SplitScreenManager screenManager;
    private float currentNumber=0;
    // Start is called before the first frame update
    void Start()
    {
        screenManager = GetComponent<SplitScreenManager>();
        farCamera.gameObject.SetActive(true);
        playerCamera.gameObject.SetActive(false);
        playerCamera2.gameObject.SetActive(false);
        Time.timeScale = 0f;
        single_Player.onClick.AddListener(OnSingle_Player);
        double_Player.onClick.AddListener(OnDouble_Player);
        startButton.onClick.AddListener(OnStartClick);
        pauseButton.onClick.AddListener(OnPauseClick);
        exitButton.onClick.AddListener(OnExitClick);
        voiceSlider.onValueChanged.AddListener(OnVoiceChange);
    }

    // Update is called once per frame
    void Update()
    {
        UpdateEnemiesKilled();
        CheckEvolve();
    }

    public void CheckEvolve()
    {
        if (UpGradeManager.Instance.isUpGrade()) { 
            EvolveUI.SetActive(true);
            Invoke("EvolveUIClose", 1f);
            UpGradeManager.Instance.changeIsUpGrade();
        }
    }

    public void EvolveUIClose()
    {
        EvolveUI.SetActive(false);
    }
    private void UpdateEnemiesKilled()
    {
        currentNumber = UpGradeManager.Instance.EnemiesKilled();
        if (enemiesKilled != null)
        {
            enemiesKilled.text = "enemiesKilled: " + currentNumber.ToString();
        }
    }

    void OnStartClick()
    {
        Time.timeScale = 1f;
        Debug.Log("Start game");
        gameUIPanel.SetActive(false);
        startButton.gameObject.SetActive(false);
        stopUIPanel.SetActive(true);
        farCamera.gameObject.SetActive(false);
        playerCamera.gameObject.SetActive(true);
        playerCamera2.gameObject.SetActive(true);
        Invoke("GuiderSayingSet", 2f);
        Invoke("GuiderSayingDestory", 4f);
    }

    void GuiderSayingDestory()
    {
        GuiderSaying.SetActive(false);
    }

    void GuiderSayingSet()
    {
        GuiderSaying.SetActive(true);
    }
    public void OnPauseClick() {
        if (isPaused)
        {
            Time.timeScale = 1.0f;
            isPaused = false;
            gameUIPanel.SetActive(false);
        }
        else
        {
            isPaused = true;
            Time.timeScale = 0f;
            gameUIPanel.SetActive(true);
        } 
    }

    void OnExitClick()
    {
        Debug.Log("Exit");

#if UNITY_EDITOR
UnityEditor.EditorApplication.isPlaying=false;
#else
        Application.Quit();
#endif
    }

    void OnVoiceChange(float value)
    {
        AudioListener.volume=value;
        PlayerPrefs.SetFloat("GameVolume", value);
        PlayerPrefs.Save();
    }

    void OnSingle_Player()
    {
        screenManager.SetGameMode(false);
        player2.SetActive(false);
    }

    void OnDouble_Player()
    {
       
        player2.SetActive(true);

        StartCoroutine(DelayedUpdateSplitScreen());
    }

    IEnumerator DelayedUpdateSplitScreen()
    {
        yield return null; // 等待一帧，让 player2 先激活
        screenManager.SetGameMode(true); // 再次调用，此时 Tank 2 已激活
    }
}
