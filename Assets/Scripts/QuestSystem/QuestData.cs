// REFERENCED FROM: https://www.youtube.com/watch?v=UyTJLDGcT64&t=1958s

using UnityEngine;

[System.Serializable]
// used as modal for our quest data to persist
public class QuestData
{
    public QuestState state;
    public int questStepIndex;
    public QuestStepState[] questStepStates;

    // constructor to take and set quest values
    public QuestData(QuestState state, int questStepIndex, QuestStepState[] questStepStates)
    {
        this.state = state;
        this.questStepIndex = questStepIndex;
        this.questStepStates = questStepStates;
    }
}
