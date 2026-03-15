using UnityEngine;

[CreateAssetMenu(fileName = "DialogueNode", menuName = "Scriptable Objects/DialogueNode")]
public class DialogueNode : ScriptableObject
{
    [Header("Content")]
    public string speakerName;

    [TextArea(3, 6)]
    public string dialogueText;

    [Header("Flow")]
    public DialogueNode nextNode;

    public DialogueChoice[] choices;

    /// <summary>
    /// Returns true if this node presents the player with choices.
    /// </summary>
    public bool HasChoices => choices != null && choices.Length > 0;
}

[System.Serializable]
public struct DialogueChoice
{
    [Tooltip("The text shown on the choice button.")]
    public string choiceLabel;

    [Tooltip("The node to jump to when this choice is selected.")]
    public DialogueNode nextNode;
}
