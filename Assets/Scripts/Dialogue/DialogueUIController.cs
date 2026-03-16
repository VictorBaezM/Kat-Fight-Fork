using UnityEngine;

using TMPro;
using UnityEngine.UI;
using Player;
using UnityEngine.EventSystems;

public class DialogueUIController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject dialoguePanel;

    [SerializeField] private TextMeshProUGUI speakerNameText;

    [SerializeField] private TextMeshProUGUI dialogueBodyText;

    [SerializeField] private Button continueButton;

    [SerializeField] private Transform choicesContainer;

    [SerializeField] private GameObject choiceButtonPrefab;

    private DialogueNode _currentNode;
    private PlayerController _playerInput;

    private DialogueInteractable _sourceInteractable;

    public void StartDialogue(DialogueTree tree, PlayerController playerInput, DialogueInteractable source = null)
    {
        _sourceInteractable = source;

        if (tree == null || tree.startNode == null)
        {
            // Debug.LogWarning("DialogueUIController: Tried to start a null or empty dialogue tree.");
            return;
        }

        _playerInput = playerInput;
        _playerInput.currentState = PlayerController.PlayerState.Interacting;

        dialoguePanel.SetActive(true);
        ShowNode(tree.startNode);
    }

    private void ShowNode(DialogueNode node)
    {
        _currentNode = node;

        speakerNameText.text = string.IsNullOrEmpty(node.speakerName) ? "" : node.speakerName;
        dialogueBodyText.text = node.dialogueText;

        ClearChoices();

        if (node.HasChoices)
        {
            continueButton.gameObject.SetActive(false);
            SpawnChoiceButtons(node);
        }
        else
        {
            continueButton.gameObject.SetActive(true);

            var buttonLabel = continueButton.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonLabel != null)
            {
                buttonLabel.text = node.nextNode != null ? "Continue" : "Close";
            }
        }

        StartCoroutine(SelectButtonNextFrame());
    }

    public void OnContinue()
    {
        if (_currentNode.nextNode != null)
        {
            ShowNode(_currentNode.nextNode);
        }
        else
        {
            EndDialogue();
        }
    }

    private void OnChoiceSelected(DialogueNode nextNode)
    {
        if (nextNode != null)
        {
            ShowNode(nextNode);
        }
        else
        {
            EndDialogue();
        }
    }

    private void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        _currentNode = null;

        StartCoroutine(RestorePlayerControlNextFrame());
    }

    private System.Collections.IEnumerator RestorePlayerControlNextFrame()
    {
        yield return null; // wait one frame so the button press isn't also read as a jump

        if (_playerInput != null && _playerInput.currentState != PlayerController.PlayerState.Fighting)
        {
            _playerInput.currentState = PlayerController.PlayerState.Exploring;
            _playerInput = null;
        }

        if (_sourceInteractable != null)
        {
            _sourceInteractable.OnDialogueEnded();
            _sourceInteractable = null;
        }
    }

    private void SpawnChoiceButtons(DialogueNode node)
    {
        for (int i = 0; i < node.choices.Length; i++)
        {
            DialogueChoice choice = node.choices[i];

            GameObject buttonObj = Instantiate(choiceButtonPrefab, choicesContainer);
            buttonObj.SetActive(true);

            var label = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
            {
                label.text = choice.choiceLabel;
            }

            DialogueNode targetNode = choice.nextNode;
            buttonObj.GetComponent<Button>().onClick.AddListener(() =>
            {
                OnChoiceSelected(targetNode);
            });
        }
    }

    private void ClearChoices()
    {
        foreach (Transform child in choicesContainer)
        {
            Destroy(child.gameObject);
        }
    }

    private System.Collections.IEnumerator SelectButtonNextFrame()
    {
        // Wait until EventSystem is available (may not be ready on scene start)
        while (EventSystem.current == null)
            yield return null;

        // Yield one frame to let newly instantiated buttons lay out
        yield return null;

        GameObject target = null;
        if (_currentNode != null && _currentNode.HasChoices && choicesContainer.childCount > 0)
        {
            target = choicesContainer.GetChild(0).gameObject;
        }
        else if (continueButton != null)
        {
            target = continueButton.gameObject;
        }

        if (target != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(target);
        } else {
            Debug.LogWarning("No button to select for dialogue node: " + _currentNode.dialogueText);
        }
    }
}