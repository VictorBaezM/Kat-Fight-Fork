using UnityEngine;

public class CollectCatnipQuestStep : QuestStep
{
    [SerializeField] private int catnipCollected = 0;
    [SerializeField] private int catnipToComplete = 1;

    private void OnEnable()
    {
        GameManager.Instance.miscEvents.onCatnipCollected += CatnipCollected;
    }

    private void OnDisable()
    {
        GameManager.Instance.miscEvents.onCatnipCollected -= CatnipCollected;
    }

    private void CatnipCollected()
    {
        if (catnipCollected < catnipToComplete)
        {
            catnipCollected++;
        }

        if (catnipCollected >= catnipToComplete)
        {
            FinishQuestStep();
        }
    }
}
