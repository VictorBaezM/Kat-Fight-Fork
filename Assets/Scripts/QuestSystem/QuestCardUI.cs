// Took inspiration and referenced: https://www.youtube.com/watch?v=ZYVED_aLHj0&list=PL3viUl9h9k7-oX3Sz8VvyKCIN24XOXNZR&index=6

using TMPro;
using UnityEngine;

public class QuestCardUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI questDisplayNameText;
    [SerializeField] private TextMeshProUGUI questStatusText;
    [SerializeField] private TextMeshProUGUI rewardText;

    public void SetQuestLogInfo(Quest quest)
    {
        // quest name
        questDisplayNameText.text = quest.info.displayName;
        questStatusText.text = quest.GetFullStatusText();

        // experience reward
        // TODO: add in rewards for like health and unlockables (dances, colors or something)
        if (quest.info.experienceReward > 0)
        {
            rewardText.text = quest.info.experienceReward + " XP";
        }
        else
        {
            rewardText.text = "";
        }

        // quest state color change
        switch (quest.state)
        {
            case QuestState.REQUIREMENTS_NOT_MET:
            case QuestState.CAN_START:
                questDisplayNameText.color = Color.red;
                break;
            case QuestState.IN_PROGRESS:
            case QuestState.CAN_FINISH:
                questDisplayNameText.color = Color.yellow;
                break;
            case QuestState.FINISHED:
                questDisplayNameText.color = Color.green;
                break;
            default:
                Debug.LogWarning("Quest State not recognized by switch statement: " + quest.state);
                break;
        }
    }
}
