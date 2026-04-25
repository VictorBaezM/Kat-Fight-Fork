// REFERENCED FROM: https://www.youtube.com/watch?v=UyTJLDGcT64&list=PL3viUl9h9k7-oX3Sz8VvyKCIN24XOXNZR&index=2

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerLevelUI : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private Slider xpSlider;
    [SerializeField] private TextMeshProUGUI xpText;
    [SerializeField] private TextMeshProUGUI levelText;

    private void OnEnable()
    {
        if (GameManager.Instance == null || GameManager.Instance.playerEvents == null)
            return;
        GameManager.Instance.playerEvents.onPlayerExperienceChange += PlayerExperienceChange;
        GameManager.Instance.playerEvents.onPlayerLevelChange += PlayerLevelChange;
    }

    private void Start()
    {
        // Seed the UI from GameManager's cached values so a fresh scene shows the
        // correct level/XP even if PlayerLevelManager's broadcast arrives later or
        // was missed due to Awake-order races.
        if (GameManager.Instance == null) return;
        PlayerLevelChange(GameManager.Instance.SavedPlayerLevel);
        PlayerExperienceChange(GameManager.Instance.SavedPlayerExperience);
    }

    private void OnDisable() 
    {
        // Skip if GameManager already gone
        if (GameManager.Instance != null && GameManager.Instance.playerEvents != null)
        {
            GameManager.Instance.playerEvents.onPlayerExperienceChange -= PlayerExperienceChange;
            GameManager.Instance.playerEvents.onPlayerLevelChange -= PlayerLevelChange;
        }
    }

    private void PlayerExperienceChange(int experience) 
    {
        xpSlider.value = (float) experience / (float) 100;
        xpText.text = experience + " / " + GlobalConstants.experienceToLevelUp;
    }

    private void PlayerLevelChange(int level) 
    {
        levelText.text = "Level " + level;
    }
}