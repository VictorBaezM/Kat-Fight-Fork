using UnityEngine;
using Player;

public class PromptScript : MonoBehaviour, InterfaceInteractable
{
    public GameObject promptCanvas;
    public GameObject dialogueCanvas;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   
        if (promptCanvas == null)
            Debug.LogError("No prompt UI set!");
        if (dialogueCanvas == null)
            Debug.LogError("No dialogue UI set!");

        // Disable UI on game start
        promptCanvas.SetActive(false);
        dialogueCanvas.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            promptCanvas.SetActive(true);

            var playerInput = other.GetComponent<PlayerInputController>();
            if (playerInput != null)
            {
                playerInput.SetInteractable(this);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            promptCanvas.SetActive(false);
            dialogueCanvas.SetActive(false);

            var playerInput = other.GetComponent<PlayerInputController>();
            if (playerInput != null)
            {
                playerInput.SetInteractable(this);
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
