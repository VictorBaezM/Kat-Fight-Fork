using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PauseMenuController : MonoBehaviour
{
    public GameObject firstSelected;

    private InputAction pauseAction;

    private CanvasGroup cGroup;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        pauseAction = InputSystem.actions.FindAction("Pause");
        cGroup = GetComponent<CanvasGroup>();
    }

    // Update is called once per frame
    private void Update()
    {
        if (pauseAction != null && pauseAction.WasPerformedThisDynamicUpdate())
        {
            if (cGroup.interactable)
            {
                cGroup.interactable = false;
                cGroup.blocksRaycasts = false;
                cGroup.alpha = 0f;

                Time.timeScale = 1f;
                AudioListener.pause = false;
            }
            else
            {
                cGroup.interactable = true;
                cGroup.blocksRaycasts = true;
                cGroup.alpha = 1f;

                Time.timeScale = 0f;
                AudioListener.pause = true;

                if (firstSelected != null && EventSystem.current != null)
                {
                    EventSystem.current.SetSelectedGameObject(null);
                    EventSystem.current.SetSelectedGameObject(firstSelected);
                }
            }
        }
    }
}