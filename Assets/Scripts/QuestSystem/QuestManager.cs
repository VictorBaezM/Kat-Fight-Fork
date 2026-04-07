// REFERENCED FROM: https://www.youtube.com/watch?v=UyTJLDGcT64&list=PL3viUl9h9k7-oX3Sz8VvyKCIN24XOXNZR&index=3

using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    private Dictionary<string, Quest> questMap;
    
    // Quest State requirements section //
    private int currentPlayerLevel;

    private void Awake()
    {
        // Initializes quest map
        questMap = CreateQuestMap();

        // EXAMPLE DEBUG USE
        // Quest quest = GetQuestById("CollectCatnipQuest");
        // Debug.Log(quest.info.displayName);
        // Debug.Log(quest.info.levelRequirement);
        // Debug.Log(quest.state);
        // Debug.Log(quest.CurrentStepExists());
    }

    private void OnEnable()
    {
        GameManager.Instance.questEvents.onStartQuest += StartQuest;
        GameManager.Instance.questEvents.onAdvanceQuest += AdvanceQuest;
        GameManager.Instance.questEvents.onFinishQuest += FinishQuest;

        GameManager.Instance.playerEvents.onPlayerLevelChange += PlayerLevelChange;
    }

    private void OnDisable()
    {
        GameManager.Instance.questEvents.onStartQuest -= StartQuest;
        GameManager.Instance.questEvents.onAdvanceQuest -= AdvanceQuest;
        GameManager.Instance.questEvents.onFinishQuest -= FinishQuest;

        GameManager.Instance.playerEvents.onPlayerLevelChange -= PlayerLevelChange;
    }

    private void Start()
    {
        foreach (Quest quest in questMap.Values)
        {
            GameManager.Instance.questEvents.QuestStateChange(quest);
        }
    }

    private void ChangeQuestState(string id, QuestState state)
    {
        Quest quest = GetQuestById(id);
        quest.state = state;
        GameManager.Instance.questEvents.QuestStateChange(quest);
    }

    private void PlayerLevelChange(int level)
    {
        currentPlayerLevel = level;
    }

    private bool CheckRequirementsMet(Quest quest)
    {
        // quests start true
        bool meetsRequirements = true;

        // check player level requirements
        if (currentPlayerLevel < quest.info.levelRequirement)
        {
            meetsRequirements = false;
        }

        foreach (QuestInfoSO prerequisiteQuestInfo in quest.info.questPrerequisites)
        {
            if (GetQuestById(prerequisiteQuestInfo.id).state != QuestState.FINISHED)
            {
                meetsRequirements = false;
                break; // break to not continue to next quest.
            }
        }

        return meetsRequirements;
    }

    private void Update()
    {
        foreach (Quest quest in questMap.Values)
        {
            if (quest.state == QuestState.REQUIREMENTS_NOT_MET && CheckRequirementsMet(quest))
            {
                ChangeQuestState(quest.info.id, QuestState.CAN_START);
            }
        }
    }

    private void StartQuest(string id)
    {
        // Debug.Log("Start Quest: " + id);
        Quest quest = GetQuestById(id);
        quest.InstantiateCurrentQuestStep(this.transform);
        ChangeQuestState(quest.info.id, QuestState.IN_PROGRESS);
    }

    private void AdvanceQuest(string id)
    {
        // Debug.Log("Advance Quest: " + id);
        Quest quest = GetQuestById(id);
        quest.MoveToNextStep();
        
        if (quest.CurrentStepExists())
        {
            quest.InstantiateCurrentQuestStep(this.transform);
        }
        else // no more steps
        {
            ChangeQuestState(quest.info.id, QuestState.CAN_FINISH);
        }
        
    }

    private void FinishQuest(string id)
    {
        // Debug.Log("Finished Quest: " + id);
        Quest quest = GetQuestById(id);
        ClaimRewards(quest);
        ChangeQuestState(quest.info.id, QuestState.FINISHED);
    }

    // This where we can add rewards like dances, skins as well.
    private void ClaimRewards(Quest quest)
    {
        GameManager.Instance.playerEvents.ExperienceGained(quest.info.experienceReward);
    }

    // Creates quest map or "chain"
    private Dictionary<string, Quest> CreateQuestMap()
    {
        // Looks exactly in Assets/Resources/Quests folder for QuestInfoSO Scriptable Objects
        QuestInfoSO[] allQuests = Resources.LoadAll<QuestInfoSO>("Quests");
        Dictionary<string, Quest> idToQuestMap = new Dictionary<string, Quest>();
        foreach (QuestInfoSO questInfo in allQuests)
        {
            if (idToQuestMap.ContainsKey(questInfo.id))
            {
                Debug.LogWarning("Duplicate ID found when creating quest map: " + questInfo.id);
            }
            idToQuestMap.Add(questInfo.id, new Quest(questInfo));
        }
        return idToQuestMap;
    }

    // Catch errors if we ever try to access a quest id that doesnt exist
    // Whenever we need to access a quest we use this instead of the quest map directly
    private Quest GetQuestById(string id)
    {
        Quest quest = questMap[id];
        if (quest == null)
        {
            Debug.LogError("Id not found in Quest Map: " + id);
        }
        return quest;
    }
}
