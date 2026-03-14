using UnityEngine;
using Player;

public class PickupScript : MonoBehaviour, InterfaceInteractable
{
    [SerializeField] private GameObject promptCanvas;
    [SerializeField] private string itemName = "Catnip";

    private PlayerInputController playerInput;

    private void Start()
    {   
        if (promptCanvas == null)
            Debug.LogError("No prompt UI set!");

        // Disable UI on game start
        promptCanvas.SetActive(false);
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
        Debug.Log($"You got {itemName}! That good stuff!");

        Destroy(gameObject);

        if (playerInput != null)
        {
            playerInput.ClearInteractable();
            playerInput = null;
        }
    }
}
