// REFERENCED FROM: https://www.youtube.com/watch?v=UyTJLDGcT64&t=1958s

using UnityEngine;

[System.Serializable] // because we want to serialize this along with quest data when saving
public class QuestStepState : MonoBehaviour
{
    public string state;

    public QuestStepState(string state)
    {
        this.state = state;
    }

    public QuestStepState()
    {
        this.state = "";
    }
}
