using UnityEngine;
using UnityEngine.UI;

public class BattleEnvController : MonoBehaviour
{
    public CharacteAgent agentA;
    public CharacteAgent agentB;
    public Text agentATxt;
    public Text agentBTxt;
    public float winAward = 10000f;
    public float lostAward = -10000f;
    public float finalWinnerBonus = 30000f; // 最终胜利奖励
    public float finalLoserPenalty = -10000f; // 最终失败惩罚

    private int scoreA = 0;
    private int scoreB = 0;

    public void OnAgentDeath(CharacteAgent loser)
    {
        CharacteAgent winner = (loser == agentA) ? agentB : agentA;

        // 计算得分
        if (loser == agentA)
            scoreB++;
        else
            scoreA++;

        // 更新 UI
        agentATxt.text = $"A: {scoreA}";
        agentBTxt.text = $"B: {scoreB}";

        // 当前回合奖励
        winner.AddReward(winAward);
        loser.AddReward(lostAward);
        // 检查是否有人赢到 2 局
        if (scoreA >= 2 || scoreB >= 2)
        {
            // 判断总胜者
            if (scoreA > scoreB)
            {
                agentA.AddReward(finalWinnerBonus);
                agentB.AddReward(finalLoserPenalty);
                Debug.Log("最终胜者：A");
            }
            else if (scoreB > scoreA)
            {
                agentB.AddReward(finalWinnerBonus);
                agentA.AddReward(finalLoserPenalty);
                Debug.Log("最终胜者：B");
            }
            else
            {
                // 理论上不会平局，但防止异常
                agentA.AddReward(finalWinnerBonus / 2);
                agentB.AddReward(finalWinnerBonus / 2);
                Debug.Log("比赛平局");
            }

            // 结束当前系列赛
            agentA.EndEpisode();
            agentB.EndEpisode();

            // 重置分数
            scoreA = 0;
            scoreB = 0;
        }
        else
        {
            // 继续下一局
            agentA.OnEpisodeBegin();
            agentB.OnEpisodeBegin();
        }

        agentATxt.text = $"A: {scoreA}";
        agentBTxt.text = $"B: {scoreB}";
    }
}
