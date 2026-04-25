// Took inspiration and referenced: https://www.youtube.com/watch?v=ZYVED_aLHj0&list=PL3viUl9h9k7-oX3Sz8VvyKCIN24XOXNZR&index=6

using System.Collections.Generic;
using UnityEngine;
using Player;

public class QuestLogUI : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private GameObject questLogPanel;
    [SerializeField] private GameObject contentParent;
    [SerializeField] private GameObject questCardPrefab;

    private Dictionary<string, QuestCardUI> idToCardMap = new Dictionary<string, QuestCardUI>();

    private PlayerController playerController;

    // private void Start()
    // {
    //     playerController = FindFirstObjectByType<PlayerController>();
    // }

    private void OnEnable()
    {
        if (GameManager.Instance == null || GameManager.Instance.questEvents == null)
            return;
        GameManager.Instance.questEvents.onQuestStateChange += QuestStateChange;
        PlayerController.OnQuestLogToggled += ToggleQuestLog;
    }

    private void OnDisable()
    {
        if (GameManager.Instance == null || GameManager.Instance.questEvents == null)
            return;
        GameManager.Instance.questEvents.onQuestStateChange -= QuestStateChange;
        PlayerController.OnQuestLogToggled -= ToggleQuestLog;
    }

    // Updates the quest card info
    private void QuestStateChange(Quest quest)
    {
        QuestCardUI cardUI;

        if (!idToCardMap.ContainsKey(quest.info.id))
        {   
            // We gave it the prefab so it should auto populate
            GameObject newCard = Instantiate(questCardPrefab, contentParent.transform);
            newCard.name = quest.info.id + "_card";
            cardUI = newCard.GetComponent<QuestCardUI>();
            
            idToCardMap.Add(quest.info.id, cardUI);
        }
        else
        {
            cardUI = idToCardMap[quest.info.id];
        }

        cardUI.SetQuestLogInfo(quest);
    }

    private void ToggleQuestLog()
    {
        bool isActive = !questLogPanel.activeSelf;
        questLogPanel.SetActive(isActive);

        // We don't actually want to disable movement I think        
    //     if (playerController != null)
    //     {
    //         if (isActive)
    //         {
    //             playerController.currentState = PlayerController.PlayerState.Interacting;
    //         }
    //         else
    //         {
    //             playerController.currentState = PlayerController.PlayerState.Exploring;
    //         }
    //     }
    }
}