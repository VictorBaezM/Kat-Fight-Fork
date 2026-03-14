using UnityEngine;
using Player;

public class PromximityScript : MonoBehaviour, InterfaceInteractable
{
    [SerializeField] private GameObject dialogueCanvas;
    // [SerializeField] private GameObject talkingCamera; // TODO: Set up system to move camera to player and object talking

    private PlayerInputController playerInput;

    private void Start()
    {   
        if (dialogueCanvas == null)
            Debug.LogError("No dialogue UI set!");

        // Disable UI on game start
        dialogueCanvas.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInput = other.GetComponent<PlayerInputController>();
            if (playerInput != null && !playerInput.talking)
            {
                playerInput.talking = true;
                playerInput.SetInteractable(this);
                dialogueCanvas.SetActive(true);
            }
        }
    }

    // What happens when player press the Interact key. Default is E
    public void Interact()
    {   
        dialogueCanvas.SetActive(false);

        if (playerInput != null)
        {
            playerInput.talking = false;
            playerInput.ClearInteractable();
            playerInput = null;
        }
    }
}
