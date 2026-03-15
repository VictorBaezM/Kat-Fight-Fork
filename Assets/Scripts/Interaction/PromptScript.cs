using Player;
using UnityEngine;

public class PromptScript : MonoBehaviour, InterfaceInteractable
{
    [SerializeField] private GameObject promptCanvas;
    [SerializeField] private GameObject dialogueCanvas;

    private PlayerController _player;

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

            _player = other.GetComponent<PlayerController>();
            if (_player != null) _player.SetInteractable(this);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            promptCanvas.SetActive(false);
            dialogueCanvas.SetActive(false);

            _player = other.GetComponent<PlayerController>();
            if (_player != null) _player.ClearInteractable();
        }
    }

    // What happens when player press the Interact key. Default is E
    public void Interact()
    {


        if (_player != null)
        {
            if (_player.currentState == PlayerController.PlayerState.Exploring)
            {
                _player.currentState = PlayerController.PlayerState.Interacting;
            } else
            {
                _player.currentState = PlayerController.PlayerState.Exploring;
            }

            var isDialogueOn = dialogueCanvas.activeSelf;

            dialogueCanvas.SetActive(!isDialogueOn);
            promptCanvas.SetActive(isDialogueOn);
        }
    }
}