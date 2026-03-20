using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    public GameObject creditsPanel;

    private CanvasGroup pauseMenuCanvasGroup;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        pauseMenuCanvasGroup = transform.parent.gameObject.GetComponent<CanvasGroup>();
        mainMenuPanel = transform.gameObject;
    }

    // Update is called once per frame
    private void Update()
    {
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Scenes/Tutorial");
        Time.timeScale = 1f;
    }

    public void OpenSettings()
    {
        if (!settingsPanel.activeInHierarchy)
        {
            mainMenuPanel.SetActive(false);
            settingsPanel.SetActive(true);
        }
    }

    public void CloseSettings()
    {
        if (settingsPanel.activeInHierarchy)
        {
            mainMenuPanel.SetActive(true);
            settingsPanel.SetActive(false);
        }
    }

    public void OpenCredits()
    {
        if (!creditsPanel.activeInHierarchy)
        {
            mainMenuPanel.SetActive(false);
            creditsPanel.SetActive(true);
        }
    }

    public void CloseCredits()
    {
        if (creditsPanel.activeInHierarchy)
        {
            mainMenuPanel.SetActive(true);
            creditsPanel.SetActive(false);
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
        pauseMenuCanvasGroup.interactable = false;
        pauseMenuCanvasGroup.blocksRaycasts = false;
        pauseMenuCanvasGroup.alpha = 0f;
    }

    public void QuitToTitle()
    {
        SceneManager.LoadScene("Scenes/MainMenu");
        Time.timeScale = 0f;
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}