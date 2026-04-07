// REFERENCED FROM: https://www.youtube.com/watch?v=UyTJLDGcT64&list=PL3viUl9h9k7-oX3Sz8VvyKCIN24XOXNZR&index=3

using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    private Dictionary<string, Quest> questMap;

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
    }

    private void OnDisable()
    {
        GameManager.Instance.questEvents.onStartQuest -= StartQuest;
        GameManager.Instance.questEvents.onAdvanceQuest -= AdvanceQuest;
        GameManager.Instance.questEvents.onFinishQuest -= FinishQuest;
    }

    private void Start()
    {
        foreach (Quest quest in questMap.Values)
        {
            GameManager.Instance.questEvents.QuestStateChange(quest);
        }
    }

    private void StartQuest(string id)
    {
        Debug.Log("Start Quest: " + id);
    }

    private void AdvanceQuest(string id)
    {
        Debug.Log("Advance Quest: " + id);
    }

    private void FinishQuest(string id)
    {
        Debug.Log("Finished Quest: " + id);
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
