using UnityEngine;
using UnityEngine.EventSystems;

public class TutorialPanel : MonoBehaviour
{

    [Header("Gamepad Navigation - First Selected Buttons")]
    public GameObject firstSelectedButton;

    private void OnEnable()
    {
        Time.timeScale = 0f;
        // AudioListener.pause = true;

        SelectUIElement(firstSelectedButton);
    }

    private void OnDisable()
    {
        Time.timeScale = 1f;
        // AudioListener.pause = false;
    }

        private void SelectUIElement(GameObject element)
    {
        if (element == null || EventSystem.current == null) return;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(element);
    }
}