using System.Collections;
using GameState;
using Player;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BuildingEntrance : MonoBehaviour, InterfaceInteractable
{
    [SerializeField] private GameStateHandler gameStateHandler;
    [SerializeField] private string interiorScenePath;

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

        // Add an AudioSource at runtime if one isn't already on the object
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
        if (string.IsNullOrEmpty(interiorScenePath)) return;

        // Save game/player state before transitioning
        // TODO: this should really be handled by the GameManager class
        if (GameManager.Instance != null)
        {
            Vector3 exitPosition = _player != null ? _player.transform.position : transform.position;
            Vector3 facing = _player != null ? _player.transform.forward : transform.forward;
            facing.y = 0f;
            facing.Normalize();
            GameManager.Instance.SaveExitInfo(
                SceneManager.GetActiveScene().buildIndex,
                exitPosition,
                facing
            );
            GameManager.Instance.SaveStateForTransition(true);
        }

        gameStateHandler.ReturnSceneIndex = SceneManager.GetActiveScene().buildIndex;

        if (_player != null)
        {
            _player.ClearInteractable();
            _player = null;
        }

        // Play the door sound, then load after a short delay
        if (doorSound != null && _audioSource != null)
        {
            _audioSource.PlayOneShot(doorSound);
            StartCoroutine(LoadSceneAfterDelay(soundDelay));
        }
        else
        {
            SceneManager.LoadScene(interiorScenePath);
        }
    }

    private IEnumerator LoadSceneAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(interiorScenePath);
    }
}