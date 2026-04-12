// REFERENCED: https://www.youtube.com/watch?v=UyTJLDGcT64

using Unity.VisualScripting;
using UnityEngine;

// NOTE: To get references to scriptable objects in the future:
// QuestInfoSO[] allQuests = Resources.LoadALL<QuestInfoSO>("Quests");
// Name and folder location are IMPORTANT


[CreateAssetMenu(fileName = "QuestInfoSO", menuName = "ScriptableObjects/QuestInfoSO", order = 1)]
public class QuestInfoSO : ScriptableObject
{
    [field: SerializeField] public string id { get; private set; }

    [Header("General")]
    public string displayName;

    [UnitHeaderInspectable("Requirements")]
    public int levelRequirement;
    public QuestInfoSO[] questPrerequisites;

    [Header("Steps")]
    public GameObject[] questStepPrefabs;

    [Header("Rewards")]
    // public int goldReward; // Temporary until I figure out how to do dance or something else unlockables.
    public int experienceReward;


    // basically ensures the quest id is always the name of the Scriptable Object asset
    // For example there will only every be 1 quest called FightEnemies.cs or something.
    // And if we want another quest with a similar name it'll be like FightEnemies_1.cs or something.
    // Will need to be reworked if we want quests to share names.
    private void OnValidate()
    {
        #if UNITY_EDITOR
        id = this.name;
        UnityEditor.EditorUtility.SetDirty(this);
        #endif
    }

}
