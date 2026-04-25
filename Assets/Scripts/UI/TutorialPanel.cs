using UnityEngine;
using UnityEngine.EventSystems;

public class TutorialPanel : MonoBehaviour
{

    [Header("Gamepad Navigation - First Selected Buttons")]
    public GameObject firstSelectedButton;

    public GameObject player;

    private void OnEnable()
    {
        Time.timeScale = 0f;
        // AudioListener.pause = true;

        gameManager.SetActive(false);
        SelectUIElement(firstSelectedButton);
    }

    private void OnDisable()
    {
        Time.timeScale = 1f;
        // AudioListener.pause = false;
    }

    public void CloseTutorial()
    {
        gameObject.SetActive(false);
        player.SetActive(true); // Doing this so Cat doesnt start dancing when we click or press enter during tutorial
    }

        private void SelectUIElement(GameObject element)
    {
        if (element == null || EventSystem.current == null) return;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(element);
    }
}