using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class LevelTransitionUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private TMP_Text countdownText;

    [Header("Gamepad Navigation")]
    public GameObject firstSelected;

    [Header("Auto-Transition")]
    [SerializeField] private float countdownDuration = 3f;

    private GameManager gameManager;
    private float _timeRemaining;
    private bool _counting;

    private void Start()
    {
        gameManager = GameManager.Instance;
        gameManager.RegisterLevelTransitionUI(gameObject);
        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        _timeRemaining = countdownDuration;
        _counting = true;
        UpdateCountdownDisplay();

        if (firstSelected != null && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstSelected);
        }
    }

    private void Update()
    {
        if (!_counting) return;

        _timeRemaining -= Time.unscaledDeltaTime;
        UpdateCountdownDisplay();

        if (_timeRemaining <= 0f)
        {
            _counting = false;
            OnContinueClicked();
        }
    }

    private void UpdateCountdownDisplay()
    {
        if (countdownText != null)
            countdownText.text = $"Continuing in {Mathf.CeilToInt(Mathf.Max(0f, _timeRemaining))}...";
    }

    public void SetNextLevelName(string levelName)
    {
        if (messageText != null)
            messageText.text = $"But there's more coming...\nLet's go to {levelName}!";
    }

    public void OnContinueClicked()
    {
        _counting = false;
        gameManager.LoadNextLevel();
    }
}
