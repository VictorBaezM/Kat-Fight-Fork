using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Collections;
using Slider = UnityEngine.UI.Slider;
using Dances;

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

    public string nextLevel;
    public string nextLevelName;
    public GameObject bossPrefab;
    public Slider patienceSlider;
    public Boolean pacifist = true;
    private GameObject _bossEnemy;
    [Header("UI References")] [SerializeField]

    private bool _bossSpawned;

    [Header("UI References")]
    private GameObject victoryUI;
    private GameObject victoryUIAlternate;
    private GameObject levelTransitionUI;
    [SerializeField] private GameObject gameOverUI;
    [SerializeField] private DanceLibrary danceLibrary;
    private readonly List<Enemy> _activeEnemies = new();
    private readonly HashSet<string> _defeatedEnemyIds = new();
    
    public event Action<int, int> OnEnemyCountChanged;
    public event Action OnAllEnemiesDefeated;

    private int _totalEnemies;
    private bool _totalEnemiesLocked;
    private int _sceneDefeatedCount;

    public int TotalEnemies => _totalEnemies;
    public int DefeatedEnemyCount => _defeatedEnemyIds.Count;

    // EVENTS FOR QUEST AND LEVELUP
    public PlayerEvents playerEvents;
    public MiscEvents miscEvents;
    public QuestEvents questEvents;

    // ---- Building transition state ----
    private int _savedPlayerHealth;
    private float _savedElapsedTime;
    private bool _savedTimerWasRunning;
    private int _returnSceneBuildIndex;
    private Vector3 _savedDoorPosition;
    private Vector3 _savedExitFacingDirection;
    private bool _isInsideBuilding;

    public int SavedPlayerHealth => _savedPlayerHealth;
    public float SavedElapsedTime => _savedElapsedTime;
    public bool SavedTimerWasRunning => _savedTimerWasRunning;
    public int ReturnSceneBuildIndex => _returnSceneBuildIndex;
    public Vector3 SavedDoorPosition => _savedDoorPosition;
    public Vector3 SavedExitFacingDirection => _savedExitFacingDirection;
    public bool IsInsideBuilding => _isInsideBuilding;
    public bool HasStateToRestore { get; private set; }

    // ---- Level transition state ----
    // GameManager is DontDestroyOnLoad, so these are the authoritative level/XP values
    // across scene loads. PlayerLevelManager mirrors them on Start and writes back via events.
    private int _savedPlayerLevel = 1;
    private int _savedPlayerExperience;
    private bool _isLevelTransition;

    public int SavedPlayerLevel => _savedPlayerLevel;
    public int SavedPlayerExperience => _savedPlayerExperience;
    public bool IsLevelTransition => _isLevelTransition;

    // ---- Menu transition state (e.g. dance equip menu round-trip) ----
    private Vector3 _savedMenuPosition;
    private Vector3 _savedMenuFacing;
    private int _menuReturnSceneIndex;
    private bool _isMenuTransition;

    public Vector3 SavedMenuPosition => _savedMenuPosition;
    public Vector3 SavedMenuFacing => _savedMenuFacing;
    public int MenuReturnSceneIndex => _menuReturnSceneIndex;
    public bool IsMenuTransition => _isMenuTransition;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Instance.nextLevel = nextLevel;
            Instance.nextLevelName = nextLevelName;
            Instance.bossPrefab = bossPrefab;
            Instance.patienceSlider = patienceSlider;
            Destroy(gameObject);
            return;
        }

        Instance = this;

        playerEvents = new PlayerEvents();
        miscEvents = new MiscEvents();
        questEvents = new QuestEvents();

        playerEvents.onPlayerLevelChange += level => _savedPlayerLevel = level;
        playerEvents.onPlayerExperienceChange += xp => _savedPlayerExperience = xp;

        // DontDestroyOnLoad only works on root GameObjects. In our scenes this prefab
        // sits under a "Managers" parent, so we detach before persisting.
        if (transform.parent != null) transform.SetParent(null, true);
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (Instance == this) Instance = null;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        _activeEnemies.Clear();
        _sceneDefeatedCount = 0;
        
        // Clear scene-local event subscribers to prevent leaks from
        // any subscriber that forgot to unsubscribe in OnDisable.
        OnEnemyCountChanged = null;
        OnAllEnemiesDefeated = null;

        if (!_isInsideBuilding)
        {
            _totalEnemiesLocked = false;
            StartCoroutine(LockEnemyCountNextFrame());
        }
    }

    public bool IsEnemyDefeated(string enemyId)
    {
        return _defeatedEnemyIds.Contains(enemyId);
    }

    public void NotifyDefeatedEnemySkipped()
    {
        _sceneDefeatedCount++;
    }

    public void RegisterEnemy(Enemy enemy)
    {
        if (!_activeEnemies.Contains(enemy))
            _activeEnemies.Add(enemy);
    }

    public void UnregisterEnemy(Enemy enemy)
    {
        _defeatedEnemyIds.Add(enemy.UniqueId);
        _activeEnemies.Remove(enemy);

        var defeated = _totalEnemies - _activeEnemies.Count;
        OnEnemyCountChanged?.Invoke(defeated, _totalEnemies);

        if (_activeEnemies.Count == 0 && CurrentState == State.Playing)
        {
            if (!_bossSpawned)
            {
                if (bossPrefab != null)
                {
                    _bossSpawned = true;
                    Instantiate(bossPrefab);
                }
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

    public void RegisterGameOverUI(GameObject ui) => gameOverUI = ui;
    public void RegisterVictoryUI(GameObject ui) => victoryUI = ui;

    public void RegisterVictoryUIAlternate(GameObject ui) => victoryUIAlternate = ui;
    public void RegisterLevelTransitionUI(GameObject ui) => levelTransitionUI = ui;

    public void TriggerVictory()
    {
        if (CurrentState != State.Playing) return;

        CurrentState = State.Victory;

        if (!string.IsNullOrEmpty(nextLevel))
        {
            SaveStateForLevelTransition();
            ShowLevelTransitionUI();
        }
        else
        {
            // Final level: show victory screen after animation delay
            Invoke(nameof(ShowVictoryUI), 1.5f);
        }
    }

    private IEnumerator LoadNextLevelAfterDelay(float delay)
    {
        string targetLevel = nextLevel;
        yield return new WaitForSecondsRealtime(delay);

        CurrentState = State.Playing;
        _defeatedEnemyIds.Clear();
        _activeEnemies.Clear();
        _totalEnemies = 0;
        _totalEnemiesLocked = false;
        _sceneDefeatedCount = 0;
        _bossSpawned = false;
        nextLevel = null;

        Time.timeScale = 1f;
        SceneManager.LoadScene(targetLevel);
    }

    public void TriggerGameOver()
    {
        if (CurrentState != State.Playing) return;

        CurrentState = State.GameOver;

        // Small delay so the death animation can play
        Invoke(nameof(ShowGameOverUI), 1.5f);
    }

    private void ShowLevelTransitionUI()
    {
        if (levelTransitionUI != null)
        {
            var transitionScript = levelTransitionUI.GetComponent<LevelTransitionUI>();
            if (transitionScript != null)
                transitionScript.SetNextLevelName(
                    string.IsNullOrEmpty(nextLevelName) ? nextLevel : nextLevelName);
            levelTransitionUI.SetActive(true);
        }
        FreezeAndUnlockCursor();
    }

    public void LoadNextLevel()
    {
        StartCoroutine(LoadNextLevelAfterDelay(0f));
    }

    private void ShowVictoryUI()
    {
        if (victoryUI != null && pacifist!=true) victoryUI.SetActive(true);
        if (victoryUI != null && pacifist == true) victoryUIAlternate.SetActive(true);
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
        // Stop all looping audio (e.g. enemy walk sounds) before freezing time
        foreach (var source in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
            source.Stop();

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RetryLevel()
    {
        ResetState();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitToMainMenu()
    {
        ResetState();
        Time.timeScale = 1f;
        SceneManager.LoadScene("Scenes/MainMenu");
    }

    private IEnumerator LockEnemyCountNextFrame()
    {
        yield return null; // wait one frame so all enemies have called RegisterEnemy()
        _totalEnemies = _activeEnemies.Count + _sceneDefeatedCount;
        _totalEnemiesLocked = true;
        OnEnemyCountChanged?.Invoke(_sceneDefeatedCount, _totalEnemies);

        // If all enemies were already defeated and the boss was previously spawned
        // (e.g. returning from a building), re-spawn the boss
        if (_activeEnemies.Count == 0 && _bossSpawned && bossPrefab != null
            && CurrentState == State.Playing)
        {
            Instantiate(bossPrefab);
        }
    }

    public void SaveStateForTransition(bool enteringBuilding)
    {
        var player = FindFirstObjectByType<Player.PlayerController>();
        if (player != null) _savedPlayerHealth = player.Health;

        var hud = FindFirstObjectByType<HUDController>();
        if (hud != null)
        {
            _savedElapsedTime = hud.ElapsedTime;
            _savedTimerWasRunning = hud.TimerRunning;
        }

        _isInsideBuilding = enteringBuilding;
        HasStateToRestore = true;
    }

    public void SaveExitInfo(int returnSceneBuildIndex, Vector3 doorPosition, Vector3 exitFacingDirection)
    {
        _returnSceneBuildIndex = returnSceneBuildIndex;
        _savedDoorPosition = doorPosition;
        _savedExitFacingDirection = exitFacingDirection;
    }

    public void ClearTransitionState()
    {
        HasStateToRestore = false;
        _isLevelTransition = false;
        _isMenuTransition = false;
    }

    public void SaveStateForMenuTransition(int returnSceneBuildIndex)
    {
        _isMenuTransition = false;

        var player = FindFirstObjectByType<Player.PlayerController>();
        if (player == null) return;

        _savedPlayerHealth = player.Health;
        _savedMenuPosition = player.transform.position;
        var facing = player.transform.forward;
        facing.y = 0f;
        facing.Normalize();
        _savedMenuFacing = facing;
        _menuReturnSceneIndex = returnSceneBuildIndex;

        var hud = FindFirstObjectByType<HUDController>();
        if (hud != null)
        {
            _savedElapsedTime = hud.ElapsedTime;
            _savedTimerWasRunning = hud.TimerRunning;
        }

        _isMenuTransition = true;
        HasStateToRestore = true;
    }

    private void ResetState()
    {
        CurrentState = State.Playing;
        _defeatedEnemyIds.Clear();
        _activeEnemies.Clear();
        _totalEnemies = 0;
        _totalEnemiesLocked = false;
        _sceneDefeatedCount = 0;
        _bossSpawned = false;
        _isInsideBuilding = false;
        _isLevelTransition = false;
        HasStateToRestore = false;
        _savedPlayerLevel = 1;
        _savedPlayerExperience = 0;
        nextLevel = null;
    }

    public void SaveStateForLevelTransition()
    {
        var player = FindFirstObjectByType<Player.PlayerController>();
        if (player != null) _savedPlayerHealth = player.Health;

        _isLevelTransition = true;
        _isInsideBuilding = false;
        HasStateToRestore = true;
    }
}