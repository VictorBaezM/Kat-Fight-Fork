using UnityEngine;
using UnityEngine.Events;
using Player;

public class DialogueInteractable : MonoBehaviour, InterfaceInteractable
{
    [Header("Dialogue")] [SerializeField] private DialogueTree dialogueTree;

    [Header("Prompt")] [SerializeField] private GameObject promptCanvas;

    [Header("References")] [SerializeField]
    private DialogueUIController dialogueUI;


    [Header("Behavior")] [SerializeField] private bool autoStartOnProximity = false;

    [Header("Events")] 
    [SerializeField] private UnityEvent onDialogueFinished;
    [SerializeField] private UnityEvent onInteractTriggered;

    private PlayerController _playerInput;
    private bool _dialogueActive = false;

    public DialogueTree DialogueTree => dialogueTree;
    
    private void Start()
    {
        if (promptCanvas != null)
            promptCanvas.SetActive(false);

        // If dialogueUI wasn't assigned in Inspector, try to find it in the scene
        if (dialogueUI == null)
            dialogueUI = FindFirstObjectByType<DialogueUIController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // Show the "Press E" prompt
        if (promptCanvas != null)
            promptCanvas.SetActive(true);

        // Register with the player's interaction system
        _playerInput = other.GetComponent<PlayerController>();
        if (_playerInput != null) _playerInput.SetInteractable(this);

        if (autoStartOnProximity && !_dialogueActive &&
            _playerInput.currentState != PlayerController.PlayerState.Fighting)
        {
            _dialogueActive = true;
            Interact();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // Don't process exit while dialogue is active (e.g., player jumped)
        if (_dialogueActive) return;

        // Hide prompt
        if (promptCanvas != null)
            promptCanvas.SetActive(false);

        // Unregister from player
        if (_playerInput != null)
        {
            _playerInput.ClearInteractable();
            _playerInput = null;
        }
    }

    public void Interact()
    {
        if (dialogueTree == null || dialogueUI == null)
            // Debug.LogWarning($"DialogueInteractable on {gameObject.name}: missing tree or UI controller.");
            return;

        // Hide the prompt while talking
        if (promptCanvas != null)
            promptCanvas.SetActive(false);

        onInteractTriggered?.Invoke();

        // Start the conversation
        dialogueUI.StartDialogue(dialogueTree, _playerInput, this);
    }

    public void OnDialogueEnded()
    {
        _dialogueActive = false;
        onDialogueFinished?.Invoke();
    }

    public void SetDialogueTree(DialogueTree tree)
    {
        dialogueTree = tree;
    }
}