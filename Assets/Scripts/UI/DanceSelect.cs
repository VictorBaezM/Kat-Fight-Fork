using Dances;
using Player;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI
{
    public class DanceSelect : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI danceName;
        [SerializeField] private TextMeshProUGUI danceLevel;
        [SerializeField] private GameObject equippedIndicator;
        [SerializeField] private TextMeshProUGUI playerLevel;
        [SerializeField] private Image indicatorColor;
        [SerializeField] private DanceLibrary danceLibrary;
        [SerializeField] private TextMeshProUGUI danceDuration;


        private Dance _dance;
        private PlayerController _playerController;
        
        public void Setup(Dance dance, PlayerController playerController)
        {
            _dance = dance;
            _playerController = playerController;
            danceName.text = _dance.displayName;
            danceLevel.text = _dance.level switch
            {
                Dance.DanceLevel.Ok => "Ok",
                Dance.DanceLevel.Good => "Good",
                Dance.DanceLevel.Perfect => "Perfect",
                _ => "Unknown"
            };
            indicatorColor.color = _dance.level switch
            {
                Dance.DanceLevel.Good => Color.blue,
                Dance.DanceLevel.Ok => Color.yellow,
                Dance.DanceLevel.Perfect => Color.green,
                _ => Color.clear
            };
            if (_dance.unlockedAtLevel > 0)
            {
                playerLevel.text = $"Player Level  {_dance.unlockedAtLevel} needed";
            }
            else
            {
                playerLevel.gameObject.SetActive(false);
            }
            danceDuration.text = $"{_dance.Duration:F} seconds";
        }

        public void OnClick()
        {
            if (_dance == null || !danceLibrary.IsUnlocked(_dance)) return;
            danceLibrary.Equip(_dance);
            _playerController.StartDance(_dance.level);
        }
        
        private void Update()
        {
            if (_dance)
            {
                equippedIndicator.SetActive(danceLibrary.GetEquipped(_dance.level).id == _dance.id);
            }
        }
    }
}
