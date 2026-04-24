using System;
using Dances;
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
    
        private void Awake()
        { 
            foreach (var dance in danceLibrary.Dances)
            {
                var selectDance = Instantiate(selectDancePrefab, contentView);
                selectDance.GetComponent<DanceSelect>().Setup(dance,player);
            }

            eventSystem.firstSelectedGameObject = contentView.GetChild(0).gameObject;
        }

        public void OnBackClicked()
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
    
    
}
