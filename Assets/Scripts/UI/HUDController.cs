using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Player;

public class HUDController : MonoBehaviour
{
    [Header("Health")] [SerializeField] private Image healthBarFill;
    [SerializeField] private TextMeshProUGUI healthText;

    [Header("Enemies")] [SerializeField] private TextMeshProUGUI enemyCountText;

    [Header("Timer")] [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private bool showTimer = true;

    private PlayerController _player;
    private float _elapsedTime;
    private bool _timerRunning;

    public float ElapsedTime => _elapsedTime;
    public bool TimerRunning => _timerRunning;

    private int _maxHealth = 100;

    private void Awake()
    {
        if (GameManager.Instance != null && GameManager.Instance.HasStateToRestore)
        {
            _elapsedTime = GameManager.Instance.SavedElapsedTime;
            _timerRunning = GameManager.Instance.SavedTimerWasRunning;
        }
    }

    private void Start()
    {
        _player = FindFirstObjectByType<PlayerController>();

        if (_player != null)
        {
            _player.OnHealthChanged += UpdateHealth;
            UpdateHealth(_player.Health);
        }

        if (GameManager.Instance != null) GameManager.Instance.OnEnemyCountChanged += UpdateEnemyCount;

        if (GameManager.Instance != null && GameManager.Instance.IsInsideBuilding)
        {
            var total = GameManager.Instance.TotalEnemies;
            var defeated = GameManager.Instance.DefeatedEnemyCount;
            UpdateEnemyCount(defeated, total);
        }
        else
        {
            UpdateEnemyCount(0, 0);
        }
        UpdateTimerDisplay();

        if (timerText != null)
            timerText.gameObject.SetActive(showTimer);
    }

    private void OnDestroy()
    {
        if (_player != null)
            _player.OnHealthChanged -= UpdateHealth;

        if (GameManager.Instance != null)
            GameManager.Instance.OnEnemyCountChanged -= UpdateEnemyCount;
    }

    private void Update()
    {
        if (_timerRunning && showTimer)
        {
            _elapsedTime += Time.deltaTime;
            UpdateTimerDisplay();
        }
    }

    public void StartTimer()
    {
        _timerRunning = true;
    }

    public void StopTimer()
    {
        _timerRunning = false;
    }

    private void UpdateHealth(int currentHealth)
    {
        var ratio = (float)currentHealth / _maxHealth;

        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = ratio;
            healthBarFill.color = Color.Lerp(Color.red, Color.green, ratio);
        }

        if (healthText != null)
            healthText.text = $"{currentHealth} / {_maxHealth}";
    }

    private void UpdateEnemyCount(int defeated, int total)
    {
        if (enemyCountText != null)
            enemyCountText.text = $"Enemies defeated: {defeated} / {total}";
    }

    private void UpdateTimerDisplay()
    {
        if (timerText != null)
        {
            var minutes = Mathf.FloorToInt(_elapsedTime / 60f);
            var seconds = Mathf.FloorToInt(_elapsedTime % 60f);
            timerText.text = $"{minutes:00}:{seconds:00}";
        }
    }
}