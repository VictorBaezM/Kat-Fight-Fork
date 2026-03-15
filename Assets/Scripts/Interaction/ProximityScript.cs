using Player;
using UnityEngine;

public class PromximityScript : MonoBehaviour, InterfaceInteractable
{
    [SerializeField] private GameObject dialogueCanvas;
    // [SerializeField] private GameObject talkingCamera; // TODO: Set up system to move camera to player and object talking

    private PlayerController _player;

    private void Start()
    {
        if (dialogueCanvas == null)
            Debug.LogError("No dialogue UI set!");

        // Disable UI on game start
        dialogueCanvas.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _player = other.GetComponent<PlayerController>();
            if (_player != null && _player.currentState != PlayerController.PlayerState.Fighting)
            {
                _player.currentState = PlayerController.PlayerState.Interacting;
                _player.SetInteractable(this);
                dialogueCanvas.SetActive(true);
            }
        }
    }

    // What happens when player press the Interact key. Default is E
    public void Interact()
    {
        dialogueCanvas.SetActive(false);

        if (_player != null)
        {
            _player.currentState = PlayerController.PlayerState.Exploring;
            _player.ClearInteractable();
            _player = null;
        }
    }
}