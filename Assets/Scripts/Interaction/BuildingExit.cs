using System.Collections;
using Player;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BuildingExit : MonoBehaviour, InterfaceInteractable
{
    [SerializeField] private string exteriorScenePath = "Scenes/CityBattle";

    [SerializeField] private GameObject promptCanvas;

    [Header("Audio")]
    [SerializeField] private AudioClip doorSound;

    [SerializeField] private float soundDelay = 0.5f;

    private AudioSource _audioSource;
    private PlayerController _player;

    private void Start()
    {
        if (promptCanvas != null)
            promptCanvas.SetActive(false);

        _audioSource = GetComponent<AudioSource>();
        if (_audioSource == null)
            _audioSource = gameObject.AddComponent<AudioSource>();

        _audioSource.playOnAwake = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (promptCanvas != null)
            promptCanvas.SetActive(true);

        _player = other.GetComponent<PlayerController>();
        if (_player != null)
            _player.SetInteractable(this);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (promptCanvas != null)
            promptCanvas.SetActive(false);

        if (_player != null)
        {
            _player.ClearInteractable();
            _player = null;
        }
    }

    public void Interact()
    {
        if (string.IsNullOrEmpty(exteriorScenePath)) return;

        if (_player != null)
        {
            _player.ClearInteractable();
            _player = null;
        }

        // Save game/player state before transitioning
        if (GameManager.Instance != null)
            GameManager.Instance.SaveStateForTransition(false);

        if (doorSound != null && _audioSource != null)
        {
            _audioSource.PlayOneShot(doorSound);
            StartCoroutine(LoadSceneAfterDelay(soundDelay));
        }
        else
        {
            SceneManager.LoadScene(exteriorScenePath);
        }
    }

    private IEnumerator LoadSceneAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(exteriorScenePath);
    }
}