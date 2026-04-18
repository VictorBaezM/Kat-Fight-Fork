// REFERENCED FROM: https://www.youtube.com/watch?v=UyTJLDGcT64&t=1958s

using UnityEngine;
using Player;

// This script is similar to the script written for DialogueInteractable.cs. Theres a chance I can just use that one instead of this one.
[RequireComponent(typeof(SphereCollider))]
public class QuestPoint : MonoBehaviour
{
    [Header("Quest")]
    [SerializeField] private QuestInfoSO questInfoForPoint;

    [Header("Config")]
    [SerializeField] private bool startPoint = true;
    [SerializeField] private bool finishPoint = true;

    private bool playerIsNear = false;
    private string questId;
    private QuestState currentQuestState;
    private QuestIcon questIcon;
    private PlayerController _playerInput;

    private void Awake()
    {
        questId = questInfoForPoint.id;
        questIcon = GetComponentInChildren<QuestIcon>();
    }

    private void OnEnable()
    {
        if (GameManager.Instance == null || GameManager.Instance.questEvents == null)
            return;
        GameManager.Instance.questEvents.onQuestStateChange += QuestStateChange;
    }

    private void OnDisable()
    {
        // We do things slightly different and destroy the game manager on game close so we need this check
        if (GameManager.Instance != null && GameManager.Instance.questEvents != null)
        {
            GameManager.Instance.questEvents.onQuestStateChange -= QuestStateChange;
        }
    }

    private void QuestStateChange(Quest quest)
    {
        // updates quest if id matches
        if (quest.info.id.Equals(questId))
        {
            currentQuestState = quest.state;
            questIcon.SetState(currentQuestState, startPoint, finishPoint);
        }
    }

    // private void OnTriggerEnter(Collider other)
    // {
    //     if (other.CompareTag("Player"))
    //     {
    //         playerIsNear = true;
    //         // Register with the player's interaction system
    //         _playerInput = other.GetComponent<PlayerController>();
    //         if (_playerInput != null) _playerInput.SetInteractable(this);
    //     }      
    // }

    // private void OnTriggerExit(Collider other)
    // {
    //     if (other.CompareTag("Player"))
    //     {
    //         playerIsNear = false;

    //         // Unregister from player
    //         if (_playerInput != null)
    //         {
    //             _playerInput.ClearInteractable();
    //             _playerInput = null;
    //         }
    //     }
    // }

    public void Interact()
    {
        // start or finish quest
        if (currentQuestState.Equals(QuestState.CAN_START) && startPoint)
        {
            GameManager.Instance.questEvents.StartQuest(questId);
        }
        else if (currentQuestState.Equals(QuestState.CAN_FINISH) && finishPoint)
        {
            GameManager.Instance.questEvents.FinishQuest(questId);
        }
    }
}
