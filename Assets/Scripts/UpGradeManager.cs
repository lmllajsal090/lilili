using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpGradeManager : MonoBehaviour
{
    public static UpGradeManager Instance { get; private set; }
    [Header("基础面板")]
    public float enemykilled1 = 0;
    public float enemykilled2 = 0;
    public float firstGrade = 10;
    public float secondGrade = 20;
    public GameObject player1;
    public GameObject player2;
    private bool switch1 = true;
    private bool switch2 = true;
    private bool switch3 = true;
    private bool switch4 = true;
    // 技能冷却相关
    private bool isSkillActive1 = false;
    private bool isSkillActive2 = false;
    private bool isSkillCooldown1 = false;    // 技能是否冷却中
    private bool isSkillCooldown2 = false;
    private bool isEvolve=false;

    [Header("技能设置")]
    public float skillDuration = 5f;
    public float skillCooldown = 10f;

    // Start is called before the first frame update
    private void Awake()
    {
        Instance = this;
    }

    public bool isUpGrade()
    {
        return isEvolve;
    }

    public void changeIsUpGrade()
    {
        isEvolve= false;    
    }
    void Start()
    {
        // 保存原始射速
        if (player1 != null)
        {
            Tank_Attack atk1 = player1.GetComponent<Tank_Attack>();
        }
        if (player2 != null)
        {
            Tank_Attack atk2 = player2.GetComponent<Tank_Attack>();
        }

        // 定期检查升级
        StartCoroutine(CheckUpgradeRoutine());
    }

    IEnumerator CheckUpgradeRoutine()
    {
        while (true)
        {
            ComputeNumber();
            CheckGrade();
            yield return new WaitForSeconds(1f);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    void ComputeNumber()
    {
        enemykilled1 = Shell.Enemy1+Explosion26.exEnemy1;
        enemykilled2 = Shell.Enemy2+Explosion26.exEnemy2;
    }

    public float EnemiesKilled()
    {
        return enemykilled1 + enemykilled2;
    }
    void CheckGrade()
    {
        if (enemykilled1 >= firstGrade && enemykilled1 < secondGrade && switch1)
        {
            Evolve(player1);
            switch1 = false;
        }
        else if (enemykilled2 >= firstGrade && enemykilled2< secondGrade && switch2)
        {
            Evolve(player2);
            switch2 = false;
        }
        else if (enemykilled1 >= secondGrade&&switch3)
        {
            SecondEvolve(player1);
            switch3 = false;
        }
        else if (enemykilled2 >= secondGrade && switch4)
        {
            SecondEvolve(player2);
            switch4 = false;
        }
    }

    void Evolve(GameObject player)
    {
        if (player == null)
        {
            return; 
        }
        Tank_Hp hp=player.GetComponent<Tank_Hp>();
        hp.hp += 30;
        Tank_Movement move=player.GetComponent<Tank_Movement>();
        move.Speed += 5;
        Debug.Log("到达1级");
        isEvolve = true;
    }

    void SecondEvolve(GameObject player)
    {
        if (player == null) return;
        // 再加点血量
        Tank_Hp hp = player.GetComponent<Tank_Hp>();
        if (hp != null) hp.hp += 50;

        Debug.Log($"{player.name} 已获得技能");
        isEvolve = true;
    }

    // 修改：重写Skill方法为激活技能的方法
    public void ActivateSkill(GameObject player)
    {
        // 玩家1：已二级升级(switch3=false) && 技能没激活 && 技能没冷却
        if (player == player1 && !switch3 && !isSkillActive1 && !isSkillCooldown1)
        {
            StartCoroutine(SkillCoroutine(player1, true));
        }
        // 玩家2：已二级升级(switch4=false) && 技能没激活 && 技能没冷却
        else if (player == player2 && !switch4 && !isSkillActive2 && !isSkillCooldown2)
        {
            StartCoroutine(SkillCoroutine(player2, false));
        }
        else if (player == player1 && switch3)
        {
            Debug.Log("玩家1 尚未获得技能！需要击杀敌人");
        }
        else if (player == player2 && switch4)
        {
            Debug.Log("玩家2 尚未获得技能！需要击杀敌人");
        }
        else if ((player == player1 && isSkillActive1) || (player == player2 && isSkillActive2))
        {
            Debug.Log("技能正在生效中！");
        }
        else if ((player == player1 && isSkillCooldown1) || (player == player2 && isSkillCooldown2))
        {
            Debug.Log("技能冷却中！");
        }
    }

    // 新增：技能协程
    IEnumerator SkillCoroutine(GameObject player, bool isPlayer1)
    {
        Tank_Attack attack = player.GetComponent<Tank_Attack>();
        if (attack == null) yield break;

        // 设置技能激活和冷却状态
        if (isPlayer1)
        {
            isSkillActive1 = true;
            isSkillCooldown1 = true;
        }
        else
        {
            isSkillActive2 = true;
            isSkillCooldown2 = true;
        }

        // 保存原始射速
        float originalGapTime = attack.gapTime;

        // 技能效果：射速变为原来的 1/4（更快射击）
        attack.gapTime = originalGapTime / 4f;
        Debug.Log($"{player.name} 激活技能！射速提升！持续 {skillDuration} 秒");

        // 等待技能持续时间
        yield return new WaitForSeconds(skillDuration);

        // 恢复原始射速
        attack.gapTime = originalGapTime;
        Debug.Log($"{player.name} 技能结束，射速恢复");

        // 技能激活结束
        if (isPlayer1)
        {
            isSkillActive1 = false;
        }
        else
        {
            isSkillActive2 = false;
        }

        // 等待冷却时间
        yield return new WaitForSeconds(skillCooldown);

        // 冷却结束
        if (isPlayer1)
        {
            isSkillCooldown1 = false;
        }
        else
        {
            isSkillCooldown2 = false;
        }
        Debug.Log($"{player.name} 技能冷却结束，可以再次使用");
    }
}
