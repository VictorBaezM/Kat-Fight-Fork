using System.Collections;
using Player;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class DanceMachinePuzzle : MonoBehaviour, InterfaceInteractable
{
    [Header("References")]
    [SerializeField] private GameObject promptCanvas;
    [SerializeField] private GameObject musicController;

    [Header("Puzzle Config")]
    [SerializeField] private int totalBeats = 8;

    [SerializeField] private int hitThreshold = 6;

    [Header("Events")]
    [SerializeField] private UnityEvent onPuzzleStarted;
    [SerializeField] private UnityEvent onPuzzleWon;
    [SerializeField] private UnityEvent onPuzzleLost;

    private const string InteractPrompt = "[E] Dance Battle";
    private const string ResultWin = "You nailed it!";
    private const string ResultLose = "Try again...";
    private const float ResultDisplayTime = 5f;

    private BackgroundMusicController _bgMusic;
    private PlayerController _player;
    private TextMeshProUGUI _promptText;
    private bool _puzzleActive;
    private int _beatsElapsed;
    private int _hitsLanded;
    private BackgroundMusicController.BeatAccuracyMultiplier _lastBeatState;

    private void Start()
    {
        if (promptCanvas != null)
        {
            promptCanvas.SetActive(false);
            _promptText = promptCanvas.GetComponentInChildren<TextMeshProUGUI>();
        }
        if (musicController != null)
            _bgMusic = musicController.GetComponent<BackgroundMusicController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (promptCanvas != null)
        {
            if (_promptText != null) _promptText.text = InteractPrompt;
            promptCanvas.SetActive(true);
        }

        _player = other.GetComponent<PlayerController>();
        if (_player != null) _player.SetInteractable(this);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (promptCanvas != null) promptCanvas.SetActive(false);

        if (_player != null)
        {
            _player.ClearInteractable();
            _player = null;
        }
    }

    public void Interact()
    {
        if (_puzzleActive || _bgMusic == null) return;
        StartCoroutine(RunPuzzle());
    }

    private void UpdatePrompt(string text)
    {
        if (_promptText != null) _promptText.text = text;
    }

    private IEnumerator RunPuzzle()
    {
        _puzzleActive = true;
        _beatsElapsed = 0;
        _hitsLanded = 0;
        _lastBeatState = BackgroundMusicController.BeatAccuracyMultiplier.Bad;

        onPuzzleStarted?.Invoke();
        UpdatePrompt($"Dance! {_hitsLanded}/{hitThreshold}");

        while (_beatsElapsed < totalBeats)
        {
            var current = _bgMusic.onBeat;

            if (_lastBeatState == BackgroundMusicController.BeatAccuracyMultiplier.Bad &&
                current != BackgroundMusicController.BeatAccuracyMultiplier.Bad)
            {
                _beatsElapsed++;

                var beatDeadline = Time.time + 1.0f;
                var scoredThisBeat = false;
                while (Time.time < beatDeadline && !scoredThisBeat)
                {
                    if (_player != null && _player.IsDancing)
                    {
                        var accuracy = _bgMusic.onBeat;
                        if (accuracy == BackgroundMusicController.BeatAccuracyMultiplier.Good ||
                            accuracy == BackgroundMusicController.BeatAccuracyMultiplier.Perfect)
                        {
                            _hitsLanded++;
                            scoredThisBeat = true;
                        }
                    }
                    yield return null;
                }

                UpdatePrompt($"Dance! {_hitsLanded}/{hitThreshold}");
            }

            _lastBeatState = current;
            yield return null;
        }

        var won = _hitsLanded >= hitThreshold;
        UpdatePrompt(won ? ResultWin : ResultLose);

        _puzzleActive = false;

        if (won)
            onPuzzleWon?.Invoke();
        else
            onPuzzleLost?.Invoke();

        yield return new WaitForSeconds(ResultDisplayTime);
        UpdatePrompt(InteractPrompt);
    }
}