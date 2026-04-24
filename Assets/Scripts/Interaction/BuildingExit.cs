using System.Collections;
using GameState;
using Player;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BuildingExit : MonoBehaviour, InterfaceInteractable
{
    [SerializeField] private GameStateHandler gameStateHandler;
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
            StartCoroutine(LoadSceneAfterDelay());
        }
        else
        {
          LoadExitScene(); 
        }
    }

    private void LoadExitScene()
    {
        SceneManager.LoadScene(gameStateHandler.ReturnSceneIndex);
    }

    private IEnumerator LoadSceneAfterDelay()
    {
        yield return new WaitUntil(() => !_audioSource.isPlaying);
        LoadExitScene();
    }
}