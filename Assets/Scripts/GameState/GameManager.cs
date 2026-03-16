using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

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

    [Header("UI References")]
    [SerializeField] private GameObject gameOverUI;

    private readonly List<EnemyMovement> _activeEnemies = new List<EnemyMovement>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void RegisterEnemy(EnemyMovement enemy)
    {
        if (!_activeEnemies.Contains(enemy))
            _activeEnemies.Add(enemy);
    }

    public void UnregisterEnemy(EnemyMovement enemy)
    {
        _activeEnemies.Remove(enemy);

        // Check for victory condition (all enemies defeated)
    }

    public int GetEnemyCount()
    {
        return _activeEnemies.Count;
    }

    public void TriggerGameOver()
    {
        if (CurrentState != State.Playing) return;

        CurrentState = State.GameOver;

        // Small delay so the death animation can play
        Invoke(nameof(ShowGameOverUI), 1.5f);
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
}
