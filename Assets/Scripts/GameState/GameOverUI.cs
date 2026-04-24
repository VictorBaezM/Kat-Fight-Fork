using UnityEngine;
using UnityEngine.EventSystems;

public class GameOverUI : MonoBehaviour
{
    [Header("References")] [SerializeField]
    private GameManager gameManager;

    [Header("Gamepad Navigation")]
    public GameObject firstSelected;

    private void Start()
    {
        gameManager = GameManager.Instance;

        gameManager.RegisterGameOverUI(gameObject);
        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if (firstSelected != null && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstSelected);
        }
    }

    public void OnRetryClicked()
    {
        gameManager.RetryLevel();
    }

    public void OnQuitClicked()
    {
        gameManager.QuitToMainMenu();
    }
}