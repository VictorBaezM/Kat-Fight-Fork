using System;
using UnityEngine;


[RequireComponent(typeof(DialogueInteractable))]
[RequireComponent(typeof(QuestPoint))]
public class YuriDialogHandler : MonoBehaviour
{
    private DialogueInteractable _dialogueInteractable;
    private QuestPoint _questPoint;
    [SerializeField] private DialogueTree nextTree;
    [SerializeField] private GameObject glasses;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _questPoint = GetComponent<QuestPoint>();
        _dialogueInteractable = GetComponent<DialogueInteractable>();
    }

    private void OnEnable()
    {
        GameManager.Instance.questEvents.onStartQuest += QuestEventsOnonStartQuest;
        GameManager.Instance.questEvents.onFinishQuest += QuestEventsOnonFinishQuest;
    }

    private void QuestEventsOnonFinishQuest(string quest)
    {
        if (quest != "HelpFindGlasses") return;
        if (glasses) glasses.SetActive(true);
    }

    private void QuestEventsOnonStartQuest(string quest)
    {
        if (quest != "HelpFindGlasses") return;
        
        if (_dialogueInteractable.DialogueTree.name == "YuriDialogTree")
        {
            _dialogueInteractable.SetDialogueTree(nextTree);
        }
    }

    public void OnInteract()
    {
        _questPoint.Interact();
    }
}
