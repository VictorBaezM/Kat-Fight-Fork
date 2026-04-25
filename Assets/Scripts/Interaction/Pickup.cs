using Player;
using UnityEngine;

public class Pickup : MonoBehaviour, InterfaceInteractable
{
    [SerializeField] private GameObject promptCanvas;
    [SerializeField] private string itemName = "Catnip";

    private PlayerController _player;

    public int experienceReward = 0;

    private void Start()
    {
        if (promptCanvas != null)
            // Disable UI on game start
            promptCanvas.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (promptCanvas != null) promptCanvas.SetActive(true);

            _player = other.GetComponent<PlayerController>();
            if (_player != null) _player.SetInteractable(this);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (promptCanvas != null) promptCanvas.SetActive(false);

            _player = other.GetComponent<PlayerController>();
            if (_player != null) _player.ClearInteractable();
        }
    }

    // What happens when player press the Interact key. Default is E
    public void Interact()
    {
        // Debug.Log($"You got {itemName}! That good stuff!");

        if (itemName == "Catnip")
        {
            _player.Heal(25);
            GameManager.Instance.miscEvents.CatnipCollected();
        }

        GameManager.Instance.playerEvents.ExperienceGained(experienceReward);
        GameManager.Instance.miscEvents.PickedUpItem(itemName);

        if (_player != null)
        {
            _player.ClearInteractable();
            _player = null;
        }

        Destroy(gameObject);
    }
}
