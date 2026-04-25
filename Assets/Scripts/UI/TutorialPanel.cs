using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class TutorialPanel : MonoBehaviour
{

    [Header("Gamepad Navigation - First Selected Buttons")]
    public GameObject firstSelectedButton;

    public GameObject player;
    private PlayerInput playerInput;

    private void Awake()
    {
        // Grab the input component so we don't have to keep searching for it
        if (player != null)
        {
            playerInput = player.GetComponent<PlayerInput>();
        }
    }

    private void OnEnable()
    {
        Time.timeScale = 0f;
        // AudioListener.pause = true;

        if (playerInput != null)
        {
            playerInput.enabled = false;
        }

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

        // Doing this so Cat doesnt start dancing when we click or press enter during tutorial
        // Also prevents quest log from showing up
        if (playerInput != null)
        {
            playerInput.enabled = true;
        }
    }

        private void SelectUIElement(GameObject element)
    {
        if (element == null || EventSystem.current == null) return;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(element);
    }
}