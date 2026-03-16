using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public GameObject settingsPanel;
    public GameObject creditsPanel;

    private CanvasGroup pauseMenuCanvasGroup;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pauseMenuCanvasGroup = transform.parent.gameObject.GetComponent<CanvasGroup>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void StartGame()
    {
        SceneManager.LoadScene("Scenes/CityBattle");
        Time.timeScale = 1f;
    }

    public void OpenSettings()
    {
        if (!settingsPanel.activeInHierarchy)
        {
            settingsPanel.SetActive(true);
        }
    }

    public void CloseSettings()
    {
        if (settingsPanel.activeInHierarchy)
        {
            settingsPanel.SetActive(false);
        }
    }

    public void OpenCredits()
    {
        if (!creditsPanel.activeInHierarchy)
        {
            creditsPanel.SetActive(true);
        }
    }

    public void CloseCredits()
    {
        if (creditsPanel.activeInHierarchy)
        {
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
