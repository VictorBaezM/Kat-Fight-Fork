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

    private PlayerController _player;

    private void Start()
    {
        if (promptCanvas != null)
            promptCanvas.SetActive(false);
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

        if (doorSound != null)
            PlaySoundAcrossScenes(doorSound);

        SceneManager.LoadScene(gameStateHandler.ReturnSceneIndex);
    }

    private void PlaySoundAcrossScenes(AudioClip clip)
    {
        GameObject tempAudio = new GameObject("TempDoorSound");
        AudioSource source = tempAudio.AddComponent<AudioSource>();
        source.clip = clip;
        source.Play();
        DontDestroyOnLoad(tempAudio);
        Destroy(tempAudio, clip.length);
    }
}