using UnityEngine;
using TMPro;

public class TutorialStartpoint : MonoBehaviour
{
    public GameObject tutorialPanel;
    private TMP_Text tutorialText;
    void Start()
    {
        tutorialPanel.SetActive(true);
        tutorialText = tutorialPanel.transform.GetChild(0).GetComponent<TMP_Text>();

        if (tutorialText == null)
        {
            Debug.LogWarning("Cannot find tutorial text element!");
        }

        tutorialText.text = "Welcome to Kat Fight! Move with your joystick or [WASD]. Use the [Square] or [X] button on your controller or [Enter] on your keyboard to dance! This allows you to parry enemy attacks.";
    }

    void Update()
    {
        
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            tutorialPanel.SetActive(false);
        }
    }
}
