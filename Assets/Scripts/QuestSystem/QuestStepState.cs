// REFERENCED FROM: https://www.youtube.com/watch?v=UyTJLDGcT64&t=1958s

using UnityEngine;

[System.Serializable] // because we want to serialize this along with quest data when saving
public class QuestStepState
{
    public string state;
    public string status; // We're using this as description as well

    public QuestStepState(string state, string status)
    {
        this.state = state;
        this.status = status;
    }

    public QuestStepState()
    {
        this.state = "";
        this.status = "";
    }
}
