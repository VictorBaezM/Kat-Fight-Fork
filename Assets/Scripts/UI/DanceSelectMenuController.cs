using Dances;
using GameState;
using Player;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace UI
{
    public class DanceSelectMenuController : MonoBehaviour
    {
        [SerializeField] private DanceLibrary danceLibrary;
        [SerializeField] private GameObject selectDancePrefab;
        [SerializeField] private Transform contentView;
        [SerializeField] private PlayerController player;
        [SerializeField] private EventSystem eventSystem;
        [SerializeField] private GameStateHandler gameStateHandler;
    
        private void Awake()
        { 
            foreach (var dance in danceLibrary.dances)
            {
                var selectDance = Instantiate(selectDancePrefab, contentView);
                selectDance.GetComponent<DanceSelect>().Setup(dance,player);
            }

            eventSystem.firstSelectedGameObject = contentView.GetChild(0).gameObject;
        }

        public void OnBackClicked()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;

            int returnIndex = (GameManager.Instance != null && GameManager.Instance.IsMenuTransition)
                ? GameManager.Instance.MenuReturnSceneIndex
                : gameStateHandler.ReturnSceneIndex;

            SceneManager.LoadScene(returnIndex, LoadSceneMode.Single);
        }
    }
    
    
}
