using UnityEngine;
using Player;

public class PromptScript : MonoBehaviour, InterfaceInteractable
{
    [SerializeField] private GameObject promptCanvas;
    [SerializeField] private GameObject dialogueCanvas;

    private PlayerInputController playerInput;

    private void Start()
    {   
        if (promptCanvas == null)
            Debug.LogError("No prompt UI set!");
        if (dialogueCanvas == null)
            Debug.LogError("No dialogue UI set!");

        // Disable UI on game start
        promptCanvas.SetActive(false);
        dialogueCanvas.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            promptCanvas.SetActive(true);

            playerInput = other.GetComponent<PlayerInputController>();
            if (playerInput != null)
            {
                playerInput.SetInteractable(this);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            promptCanvas.SetActive(false);
            dialogueCanvas.SetActive(false);

            playerInput = other.GetComponent<PlayerInputController>();
            if (playerInput != null)
            {
                playerInput.ClearInteractable();
            }
        }
    }

    // What happens when player press the Interact key. Default is E
    public void Interact()
    {   
        bool isDialogueOn = dialogueCanvas.activeSelf;

        dialogueCanvas.SetActive(!isDialogueOn);
        promptCanvas.SetActive(isDialogueOn);
    }
}
