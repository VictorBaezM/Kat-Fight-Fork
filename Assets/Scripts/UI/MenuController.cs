using Player;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    public GameObject creditsPanel;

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
        SceneManager.LoadScene("Scenes/Tutorial");
        Time.timeScale = 1f;
    }

    public void OpenDances()
    {
        if (SceneManager.GetActiveScene().name != "MainMenu")
        {
            if (GameManager.Instance)
            {
                var player = FindFirstObjectByType<PlayerController>();
                var exitPosition = player != null ? player.transform.position : transform.position;
                var facing = player != null ? player.transform.forward : transform.forward;
                facing.y = 0f;
                facing.Normalize();
                GameManager.Instance.SaveExitInfo(
                    SceneManager.GetActiveScene().buildIndex,
                    exitPosition,
                    facing
                );
                GameManager.Instance.SaveStateForTransition(false);
                
                if (player != null)
                {
                    player.ClearInteractable();
                }
            }
        };
        SceneManager.LoadScene("Scenes/DanceEquipMenu");
        Time.timeScale = 1f;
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

    private void SelectUIElement(GameObject element)
    {
        if (element == null || EventSystem.current == null) return;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(element);
    }
}