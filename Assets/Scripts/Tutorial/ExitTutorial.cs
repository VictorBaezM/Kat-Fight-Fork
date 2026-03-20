using Player;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitTutorial : MonoBehaviour, InterfaceInteractable
{
    public GameObject promptCanvas;
    private string itemName = "Exit Tutorial";

    private PlayerController _player;

    private void Start()
    {
        if (promptCanvas == null)
            // Debug.LogError("No prompt UI set!");

            // Disable UI on game start
            promptCanvas.SetActive(false);
    }

    // Update is called once per frame
    private void Update()
    {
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

            _player = other.GetComponent<PlayerController>();
            if (_player != null) _player.ClearInteractable();
        }
    }

    // What happens when player press the Interact key. Default is E
    public void Interact()
    {
        // Debug.Log($"Exiting tutorial!");

        Destroy(gameObject);

        SceneManager.LoadScene("Scenes/Level1");
    }
}