using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;

    private void Start()
    {
        if (gameManager == null)
            gameManager = GameManager.Instance;

        gameObject.SetActive(false);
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
