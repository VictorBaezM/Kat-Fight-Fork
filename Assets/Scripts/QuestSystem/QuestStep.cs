// REFERENCED: https://www.youtube.com/watch?v=UyTJLDGcT64&list=PL3viUl9h9k7-oX3Sz8VvyKCIN24XOXNZR&index=2

using UnityEngine;

// abstract means this class will be inherited by another class and not used directly
public abstract class QuestStep : MonoBehaviour
{
    [SerializeField] private bool isFinished = false;
    private string questId;
    
    public void InitializeQuestStep(string questId)
    {
        this.questId = questId;
    }

    protected void FinishQuestStep()
    {
        if (!isFinished)
        {
            isFinished = true;
            GameManager.Instance.questEvents.AdvanceQuest(questId);
            Destroy(this.gameObject);
        }
    }
}
