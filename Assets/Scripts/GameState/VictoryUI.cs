using UnityEngine;

public class VictoryUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;

    private void Start()
    {
        if (gameManager == null)
            gameManager = GameManager.Instance;

        gameObject.SetActive(false);
    }

    public void OnQuitClicked()
    {
        gameManager.QuitToMainMenu();
    }
}
