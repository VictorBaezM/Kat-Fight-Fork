using UnityEngine;

public class CollectCatnipQuestStep : QuestStep
{
    [SerializeField] private int catnipCollected = 0;
    [SerializeField] private int catnipToComplete = 1;

    private void Start()
    {
        // force the status to update when quest starts
        UpdateState(); 
    }

    private void OnEnable()
    {
        if (GameManager.Instance == null || GameManager.Instance.miscEvents == null)
            return;
        GameManager.Instance.miscEvents.onCatnipCollected += CatnipCollected;
    }

    private void OnDisable()
    {
        if (GameManager.Instance == null || GameManager.Instance.miscEvents == null)
            return;
        GameManager.Instance.miscEvents.onCatnipCollected -= CatnipCollected;
    }

    private void CatnipCollected()
    {
        if (catnipCollected < catnipToComplete)
        {
            catnipCollected++;
            UpdateState();
        }

        if (catnipCollected >= catnipToComplete)
        {
            FinishQuestStep();
        }
    }

    // function for convenience when saving state
    private void UpdateState()
    {
        string state = catnipCollected.ToString();
        string status = "Collected " + catnipCollected + " / " + catnipToComplete + " catnip.";
        ChangeState(state, status);
    }

    // TODO: PLace in Try Catch
    protected override void SetQuestStepState(string state)
    {
        this.catnipCollected = System.Int32.Parse(state);
        UpdateState();
    }
}
