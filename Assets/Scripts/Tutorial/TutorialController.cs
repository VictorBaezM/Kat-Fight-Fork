using UnityEngine;
using TMPro;
using System.Runtime.CompilerServices;

public class TutorialController : MonoBehaviour
{
    public enum TutorialType
    {
        PROMPT,
        PROXIMITY,
        ENEMY,
        COLLECTIBLE,
        EXIT
    }

    public GameObject tutorialPanel;
    public TutorialType type;
    private TMP_Text tutorialText;
    private float timerCounter;

    void Start()
    {
        tutorialText = tutorialPanel.transform.GetChild(0).GetComponent<TMP_Text>();
    }

    void Update()
    {
        if (timerCounter > 0)
        {
            timerCounter -= Time.deltaTime;
        }
        if (timerCounter < 0)
        {
            tutorialPanel.SetActive(false);
            timerCounter = 0;
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name.Equals("CatPlayer"))
        {
            timerCounter = 0;
            tutorialPanel.SetActive(true);
            switch (type)
            {
                case TutorialType.PROMPT:
                    tutorialText.text = "Interacting with objects like these will display some dialogue.";
                    break;
                case TutorialType.PROXIMITY:
                    tutorialText.text = "Getting close with objects like this will trigger something.";
                    break;
                case TutorialType.COLLECTIBLE:
                    tutorialText.text = "Here's some catnip! Catnip will heal you. Yum!";
                    break;
                case TutorialType.ENEMY:
                    tutorialText.text = "Bad guys! They'll shoot projectiles at you. Use [Square] or [X] on your controller or [Enter] on your keyboard to parry them back at them - if you want to.";
                    break;
                case TutorialType.EXIT:
                    tutorialText.text = "Got all that? Interact with this arcade machine and let's go!";
                    break;
                default:
                    tutorialText.text = "?";
                    break;
            }
            timerCounter = 2;
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.name.Equals("CatPlayer"))
        {
            tutorialPanel.SetActive(false);
            timerCounter = 0;
        }
    }
}
