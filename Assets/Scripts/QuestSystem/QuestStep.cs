// REFERENCED: https://www.youtube.com/watch?v=UyTJLDGcT64&list=PL3viUl9h9k7-oX3Sz8VvyKCIN24XOXNZR&index=2

using UnityEngine;

// abstract means this class will be inherited by another class and not used directly
public abstract class QuestStep : MonoBehaviour
{
    [SerializeField] private bool isFinished = false;

    protected void FinishQuestStep()
    {
        if (!isFinished)
        {
            isFinished = true;

            // TODO: Want to send our an event in the future to advance quest forward now that we've finished this step.

            Destroy(this.gameObject);
        }
    }
}
