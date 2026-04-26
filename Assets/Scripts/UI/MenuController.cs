using GameState;
using Player;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    public GameObject creditsPanel;
    public GameStateHandler gameStateHandler;

    [Header("Gamepad Navigation - First Selected Buttons")]
    public GameObject mainMenuFirstSelected;
    public GameObject creditsFirstSelected;

    private CanvasGroup pauseMenuCanvasGroup;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        pauseMenuCanvasGroup = transform.parent.gameObject.GetComponent<CanvasGroup>();
        mainMenuPanel = transform.gameObject;
        SelectUIElement(mainMenuFirstSelected);
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene("Scenes/Tutorial");
    }

    public void OpenDances()
    {
        var currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        gameStateHandler.ReturnSceneIndex = currentSceneIndex;

        if (GameManager.Instance != null)
            GameManager.Instance.SaveStateForMenuTransition(currentSceneIndex);

        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene("Scenes/DanceEquipMenu", LoadSceneMode.Single);
    }

    public void OpenSettings()
    {
        if (!settingsPanel.activeInHierarchy)
        {
            mainMenuPanel.SetActive(false);
            settingsPanel.SetActive(true);
            SelectUIElement(mainMenuFirstSelected);
        }
    }

    public void CloseSettings()
    {
        if (settingsPanel.activeInHierarchy)
        {
            mainMenuPanel.SetActive(true);
            settingsPanel.SetActive(false);
            SelectUIElement(mainMenuFirstSelected);
        }
    }

    public void OpenCredits()
    {
        if (!creditsPanel.activeInHierarchy)
        {
            mainMenuPanel.SetActive(false);
            creditsPanel.SetActive(true);
            SelectUIElement(creditsFirstSelected);
        }
    }

    public void CloseCredits()
    {
        if (creditsPanel.activeInHierarchy)
        {
            mainMenuPanel.SetActive(true);
            creditsPanel.SetActive(false);
            SelectUIElement(mainMenuFirstSelected);
        }
    }

    public void OpenPauseMenu()
    {
        Time.timeScale = 0f;
    }

    public void ClosePauseMenu()
    {
        // TODO: Eventually add a pause here so the player doesn't get blindsided
        Time.timeScale = 1f;
        AudioListener.pause = false;
        pauseMenuCanvasGroup.interactable = false;
        pauseMenuCanvasGroup.blocksRaycasts = false;
        pauseMenuCanvasGroup.alpha = 0f;
    }

    public void QuitToTitle()
    {
        AudioListener.pause = false;
        if (GameManager.Instance != null)
            GameManager.Instance.QuitToMainMenu();
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("Scenes/MainMenu");
        }
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void SelectUIElement(GameObject element)
    {
        if (element == null || EventSystem.current == null) return;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(element);
    }
}