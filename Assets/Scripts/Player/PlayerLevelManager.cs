// REFERENCED from tutorials in playlist of: https://www.youtube.com/watch?v=UyTJLDGcT64&list=PL3viUl9h9k7-oX3Sz8VvyKCIN24XOXNZR&index=2

using UnityEngine;

public class PlayerLevelManager : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private int startingLevel = 1;
    [SerializeField] private int startingExperience = 0;

    private int currentLevel;
    private int currentExperience;

    public int CurrentLevel => currentLevel;
    public int CurrentExperience => currentExperience;

    private void Awake()
    {
        currentLevel = startingLevel;
        currentExperience = startingExperience;
    }

    private void OnEnable()
    {
        if (GameManager.Instance == null || GameManager.Instance.playerEvents == null)
            return;
        GameManager.Instance.playerEvents.onExperienceGained += ExperienceGained;
    }

    private void OnDisable() 
    {
        // Skip if GameManager already gone
        if (GameManager.Instance != null && GameManager.Instance.playerEvents != null)
        {
            GameManager.Instance.playerEvents.onExperienceGained -= ExperienceGained;
        }
    }

    private void Start()
    {
        if (GameManager.Instance != null && GameManager.Instance.HasStateToRestore
            && GameManager.Instance.IsLevelTransition)
        {
            currentLevel = GameManager.Instance.SavedPlayerLevel;
            currentExperience = GameManager.Instance.SavedPlayerExperience;
        }

        GameManager.Instance.playerEvents.PlayerLevelChange(currentLevel);
        GameManager.Instance.playerEvents.PlayerExperienceChange(currentExperience);
    }

    private void ExperienceGained(int experience)
    {
        currentExperience += experience;
        // check if we're ready to level up
        while (currentExperience >= GlobalConstants.experienceToLevelUp)
        {
            currentExperience -= GlobalConstants.experienceToLevelUp;
            currentLevel++;
            GameManager.Instance.playerEvents.PlayerLevelChange(currentLevel);
        }
        GameManager.Instance.playerEvents.PlayerExperienceChange(currentExperience);
    }
}
