using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public enum State
    {
        Playing,
        GameOver,
        Victory
    }

    public static GameManager Instance { get; private set; }

    public State CurrentState { get; private set; } = State.Playing;

    public GameObject bossPrefab;

    private GameObject bossEnemy;

    [Header("UI References")] [SerializeField]
    private GameObject victoryUI;

    [SerializeField] private GameObject gameOverUI;

    private readonly List<Enemy> _activeEnemies = new();

    public event Action<int, int> OnEnemyCountChanged;
    public event Action OnAllEnemiesDefeated;

    private int _totalEnemies;
    private bool _totalEnemiesLocked;

    public int TotalEnemies => _totalEnemies;

    // EVENTS FOR QUEST AND LEVELUP
    public PlayerEvents playerEvents;
    public MiscEvents miscEvents;
    public QuestEvents questEvents;
    

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            Debug.LogError("You can only have one Game Manager!");
            return;
        }

        Instance = this;
        StartCoroutine(LockEnemyCountNextFrame());

        playerEvents = new PlayerEvents();
        miscEvents = new MiscEvents();
        questEvents = new QuestEvents();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void RegisterEnemy(Enemy enemy)
    {
        if (!_activeEnemies.Contains(enemy))
            _activeEnemies.Add(enemy);
    }

    public void UnregisterEnemy(Enemy enemy)
    {
        _activeEnemies.Remove(enemy);

        var defeated = _totalEnemies - _activeEnemies.Count;
        OnEnemyCountChanged?.Invoke(defeated, _totalEnemies);

        if (_activeEnemies.Count == 0 && CurrentState == State.Playing)
        {
            if (bossEnemy == null)
            {
                if (bossPrefab != null)
                    bossEnemy = Instantiate(bossPrefab).transform.GetChild(0).gameObject;
            }
            else
            {
                TriggerVictory();
            }
        }
    }

    public int GetEnemyCount()
    {
        return _activeEnemies.Count;
    }

    public void TriggerVictory()
    {
        if (CurrentState != State.Playing) return;

        CurrentState = State.Victory;

        // Small delay so the death animation can play
        Invoke(nameof(ShowVictoryUI), 1.5f);
    }

    public void TriggerGameOver()
    {
        if (CurrentState != State.Playing) return;

        CurrentState = State.GameOver;

        // Small delay so the death animation can play
        Invoke(nameof(ShowGameOverUI), 1.5f);
    }

    private void ShowVictoryUI()
    {
        if (victoryUI != null) victoryUI.SetActive(true);
        FreezeAndUnlockCursor();
    }

    private void ShowGameOverUI()
    {
        if (gameOverUI != null)
            gameOverUI.SetActive(true);

        FreezeAndUnlockCursor();
    }

    private void FreezeAndUnlockCursor()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RetryLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Scenes/MainMenu");
    }

    private IEnumerator LockEnemyCountNextFrame()
    {
        yield return null; // wait one frame so all enemies have called RegisterEnemy()
        _totalEnemies = _activeEnemies.Count;
        _totalEnemiesLocked = true;
    }
}