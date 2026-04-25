using UnityEngine;

public class TutorialPanel : MonoBehaviour
{
    private void OnEnable()
    {
        Time.timeScale = 0f;
        // AudioListener.pause = true;
    }

    private void OnDisable()
    {
        Time.timeScale = 1f;
        // AudioListener.pause = false;
    }

    public void CloseTutorial()
    {
        gameObject.SetActive(false);
    }
}