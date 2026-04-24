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
        if (promptCanvas != null)
            promptCanvas.SetActive(false);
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

    public void Interact()
    {
        Debug.Log("ExitTutorial: Interact called, loading Level1");
        SceneManager.LoadScene("Scenes/Levels/Level1");
    }
}